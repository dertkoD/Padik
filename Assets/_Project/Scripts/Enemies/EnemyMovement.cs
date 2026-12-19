using Padik.Combat;
using UnityEngine;
using UnityEngine.AI;

namespace Padik.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyMovement : MonoBehaviour
    {
        [SerializeField] private EnemyConfig config;
        [SerializeField] private CharacterController body;
        [SerializeField] private Vector3 areaOffset = new(0f, 0.5f, 0f);
        [SerializeField] private Vector3 areaSize = new(5f, 3f, 12f);

        private Transform root;
        private Bounds area;
        private float fallSpeed;
        private float airborneGravity;
        private Vector3 pushVelocity;
        private readonly EnemyKickImpact kickImpact = new();
        private EnemyGroup group;
        private const float PathRefreshInterval = 0.25f;
        private const float NavMeshSampleRadius = 0.5f;
        private const float CornerReachDistance = 0.1f;

        public Vector3 SpawnPosition { get; private set; }
        public Quaternion SpawnRotation { get; private set; }
        public Bounds PursuitArea => area;
        internal bool IsAirborne => airborneGravity > 0f;
        internal bool HasForcedMovement => kickImpact.IsActive || IsAirborne;
        public bool AtSpawn => HorizontalOffset(SpawnPosition).sqrMagnitude <= 0.09f;
        internal Vector3 Position => root.position;
        internal float BodyRadius { get; private set; }
        internal float BodyHeight { get; private set; }
        private readonly Vector3[] pathCorners = new Vector3[32];
        private NavMeshPath pursuitPath;
        private double nextPathRefresh;
        private int pathCornerCount;
        private int nextPathCorner;
        private Vector3 FeetPosition =>
            body.transform.TransformPoint(body.center - Vector3.up * (body.height * 0.5f));

        private void Awake()
        {
            root = transform;
            SpawnPosition = root.position;
            SpawnRotation = root.rotation;
            area = new Bounds(SpawnPosition + areaOffset, areaSize);
            BodyRadius = body.radius + body.skinWidth;
            BodyHeight = body.height;
            pursuitPath = new NavMeshPath();
        }

        internal void SetGroup(EnemyGroup enemyGroup) => group = enemyGroup;

        public bool Contains(Vector3 ground)
        {
            Vector3 offset = ground - SpawnPosition;
            offset.y = 0f;
            return area.Contains(ground) && offset.sqrMagnitude <= config.MaximumPursuitDistance * config.MaximumPursuitDistance;
        }

        public bool IsWithinHorizontalRange(Vector3 point, float range) => HorizontalOffset(point).sqrMagnitude <= range * range;

        public void Face(Vector3 point)
        {
            Vector3 direction = HorizontalOffset(point);
            if (direction.sqrMagnitude > 0.001f)
                root.rotation = Quaternion.LookRotation(direction);
        }

        public void FaceSpawn() => root.rotation = SpawnRotation;

        public float Step(float deltaTime, Vector3? destination = null, bool clampToArea = true,
            bool stayOnNavMesh = false, float? speedOverride = null)
        {
            if (!body.enabled)
                return 0f;

            if (kickImpact.IsActive)
            {
                StepKickKnockback(deltaTime);
                return 0f;
            }

            Vector3 start = root.position;
            Vector3 horizontal = Vector3.zero;
            if (!IsAirborne && destination is { } point)
            {
                Vector3 offset = HorizontalOffset(point);
                if (offset.sqrMagnitude > 0.001f)
                {
                    float speed = speedOverride ?? config.MovementSpeed;
                    horizontal = Vector3.ClampMagnitude(offset, speed * deltaTime);
                    Face(point);
                }
            }

            // Pursuit bounds constrain AI destinations, not external impulses.
            bool pushed = pushVelocity.sqrMagnitude > 0f;
            Vector3 step = horizontal + pushVelocity * deltaTime;
            pushVelocity = Vector3.MoveTowards(pushVelocity, Vector3.zero, config.KnockbackDeceleration * deltaTime);
            if (step.sqrMagnitude > 0f)
            {
                if (group != null && !IsAirborne)
                    step = group.SeparateStep(this, start, step);

                if (clampToArea && !pushed)
                {
                    Vector3 end = start + step;
                    Vector3 min = area.min;
                    Vector3 max = area.max;
                    // An actor just outside the bounds can retreat at its normal step speed.
                    end.x = Mathf.Clamp(end.x, Mathf.Min(start.x, min.x), Mathf.Max(start.x, max.x));
                    end.z = Mathf.Clamp(end.z, Mathf.Min(start.z, min.z), Mathf.Max(start.z, max.z));
                    step = end - start;
                }
            }
            
            if (!IsAirborne && pushed && step.sqrMagnitude > 0f && !HasFloorAlongPush(step))
            {
                pushVelocity = Vector3.zero;
                step = Vector3.zero;
            }

            if (!IsAirborne && stayOnNavMesh && step.sqrMagnitude > 0f &&
                !TryGetWalkableLine(FeetPosition + step, 0.05f, out _))
            {
                step = Vector3.zero;
            }
            
            CollisionFlags collisions = MoveWithGravity(step, deltaTime);
            if ((collisions & CollisionFlags.Sides) != 0)
                pushVelocity = Vector3.zero;

            return horizontal.sqrMagnitude > 0f ? Vector3.Dot(HorizontalOffset(start), -horizontal.normalized) : 0f;
        }

        internal bool TryBeginKickKnockback(EnemyHealth health, Vector3 direction, CombatConfig kickConfig,
            DamageableRegistry damageables)
        {
            float speed = IsAirborne ? kickConfig.AirborneKickKnockbackSpeed : kickConfig.KickKnockbackSpeed;
            if (!isActiveAndEnabled || !body.enabled || !TryGetPushVelocity(direction, speed, out var push))
                return false;

            pushVelocity = push;
            kickImpact.Begin(health, kickConfig, damageables, Mathf.Cos(body.slopeLimit * Mathf.Deg2Rad));
            return true;
        }

        private void StepKickKnockback(float deltaTime)
        {
            if (deltaTime <= 0f)
                return;

            Vector3 step = pushVelocity * deltaTime;
            if (!IsAirborne && body.isGrounded && !HasFloorAlongPush(step))
            {
                CancelKickKnockback();
                MoveWithGravity(Vector3.zero, deltaTime);
                return;
            }

            Vector3 start = root.position;
            kickImpact.BeginStep(pushVelocity);
            CollisionFlags flags = MoveWithGravity(step, deltaTime);
            Vector3 remainingVelocity = kickImpact.ResolveStep(start, root.position - start, step, flags);
            if (!kickImpact.IsActive)
                return;

            pushVelocity = Vector3.MoveTowards(remainingVelocity, Vector3.zero, config.KnockbackDeceleration * deltaTime);
            if (pushVelocity.sqrMagnitude < 0.0001f)
                CancelKickKnockback();
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (kickImpact.IsMoving)
                kickImpact.Collect(hit.collider, hit.point, hit.normal);
        }

        internal bool TryBeginUppercutLaunch(CombatConfig settings)
        {
            if (!isActiveAndEnabled || !body.enabled || IsAirborne ||
                !float.IsFinite(settings.UppercutLaunchSpeed) || settings.UppercutLaunchSpeed <= 0f ||
                !float.IsFinite(settings.UppercutGravity) || settings.UppercutGravity <= 0f)
                return false;

            fallSpeed = settings.UppercutLaunchSpeed;
            airborneGravity = settings.UppercutGravity;
            return true;
        }

        private CollisionFlags MoveWithGravity(Vector3 step, float deltaTime)
        {
            if (!IsAirborne)
            {
                fallSpeed = body.isGrounded ? -2f : fallSpeed + Physics.gravity.y * deltaTime;
                return body.Move(step + Vector3.up * (fallSpeed * deltaTime));
            }

            float nextFallSpeed = fallSpeed - airborneGravity * deltaTime;
            float verticalDelta = (fallSpeed + nextFallSpeed) * 0.5f * deltaTime;
            fallSpeed = nextFallSpeed;
            CollisionFlags flags = body.Move(step + Vector3.up * verticalDelta);
            if (verticalDelta > 0f && (flags & CollisionFlags.Above) != 0)
                fallSpeed = Mathf.Min(0f, fallSpeed);
            else if (verticalDelta <= 0f && (flags & CollisionFlags.Below) != 0)
                EndAirborne();

            return flags;
        }

        private void EndAirborne()
        {
            airborneGravity = 0f;
            fallSpeed = 0f;
        }

        internal void CancelKickKnockback()
        {
            if (!kickImpact.IsActive)
                return;

            kickImpact.Clear();
            pushVelocity = Vector3.zero;
        }

        internal void CancelForcedMovement()
        {
            CancelKickKnockback();
            if (IsAirborne)
                EndAirborne();
        }

        private void OnDisable() => CancelForcedMovement();

        public void ApplyKnockback(Vector3 direction, float speed)
        {
            if (!TryGetPushVelocity(direction, speed, out var push))
                return;

            CancelKickKnockback();
            pushVelocity = push;
        }

        private static bool TryGetPushVelocity(Vector3 direction, float speed, out Vector3 push)
        {
            direction.y = 0f;
            if (float.IsFinite(speed) && speed > 0f && direction.sqrMagnitude > 0.0001f)
            {
                push = direction.normalized * speed;
                return true;
            }

            push = Vector3.zero;
            return false;
        }

        public void SetPhysicalPresence(bool present)
        {
            CancelForcedMovement();
            pushVelocity = Vector3.zero;
            body.enabled = present;
            fallSpeed = 0f;
        }

        private Vector3 HorizontalOffset(Vector3 point)
        {
            Vector3 result = point - root.position;
            result.y = 0f;
            return result;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube((Application.isPlaying ? SpawnPosition : transform.position) + areaOffset, areaSize);
        }

        public void FollowPursuitPath(float deltaTime, double now, Vector3 targetGround, bool stayOnNavMesh = false)
        {
            if (now >= nextPathRefresh)
            {
                nextPathRefresh = now + PathRefreshInterval;
                RefreshPursuitPath(targetGround);
            }

            float reachSquared = CornerReachDistance * CornerReachDistance;
            while (nextPathCorner < pathCornerCount && HorizontalOffset(pathCorners[nextPathCorner]).sqrMagnitude <= reachSquared)
            {
                nextPathCorner++;
            }
            
            if (nextPathCorner < pathCornerCount)
                Step(deltaTime, pathCorners[nextPathCorner],
                    clampToArea: false, stayOnNavMesh: stayOnNavMesh);
            else
                Step(deltaTime);
            
        }

        private void RefreshPursuitPath(Vector3 targetGround)
        {
            pathCornerCount = 0;
            nextPathCorner = 0;

            Vector3 localFeet = body.center - Vector3.up * (body.height * 0.5f);
            Vector3 feet = body.transform.TransformPoint(localFeet);
            
            if (!NavMesh.SamplePosition(feet, out var start, NavMeshSampleRadius, NavMesh.AllAreas)
                || !NavMesh.SamplePosition(targetGround, out var goal, NavMeshSampleRadius, NavMesh.AllAreas))
                return;
            
            if (!NavMesh.CalculatePath(start.position, goal.position, NavMesh.AllAreas, pursuitPath))
                return;

            pathCornerCount = pursuitPath.GetCornersNonAlloc(pathCorners);
            nextPathCorner = 1;
        }
        
        private bool HasFloorAlongPush(Vector3 step)
        {
            // Sample the path, including a small margin ahead of the feet near ledges.
            Vector3 feet = FeetPosition;
            float margin = Mathf.Max(.1f, body.skinWidth);
            float rise = body.stepOffset + margin;
            float length = step.magnitude + margin;
            int samples = Mathf.CeilToInt(length / Mathf.Max(.2f, BodyRadius * .5f));
            Vector3 increment = step.normalized * (length / samples);
            for (int i = 0; i < samples; i++)
            {
                Vector3 origin = feet + increment + Vector3.up * rise;
                if (!Physics.Raycast(origin, Vector3.down, out var floor, rise * 2f,
                        Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ||
                    floor.collider == body || floor.normal.y < .6f)
                    return false;
                feet = floor.point;
            }
            return true;
        }

        private bool TryGetWalkableLine(Vector3 destination, float tolerance, out Vector3 point)
        {
            point = default;

            if (!NavMesh.SamplePosition(FeetPosition, out var from, NavMeshSampleRadius, NavMesh.AllAreas) ||
                !NavMesh.SamplePosition(destination, out var to, NavMeshSampleRadius, NavMesh.AllAreas))
                return false;

            Vector3 snap = to.position - destination;
            snap.y = 0f;

            if (snap.sqrMagnitude > tolerance * tolerance ||
                NavMesh.Raycast(from.position, to.position, out _, NavMesh.AllAreas))
                return false;

            point = to.position;
            return true;
        }
        
        public bool TryGetWaitingOrbitPoint(Vector3 candidate, out Vector3 point)
        {
            return TryGetWalkableLine(candidate, 0.2f, out point)
                   && Mathf.Abs(point.y - FeetPosition.y) <= 0.25f;
        }
    }
}
