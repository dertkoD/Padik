using Padik.Combat;
using Padik.Interaction;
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
        // Limit bursts when a whole group sees the player in the same frame.
        private const int SearchesPerFrame = 2;
        private static int searchFrame, searches;

        public Vector3 SpawnPosition { get; private set; }
        public Quaternion SpawnRotation { get; private set; }
        public Bounds PursuitArea => area;
        internal bool IsAirborne => airborneGravity > 0f;
        internal bool HasForcedMovement => kickImpact.IsActive || IsAirborne || pushVelocity.sqrMagnitude > 0f;
        public bool AtSpawn => HorizontalOffset(SpawnPosition).sqrMagnitude <= 0.09f
            && Mathf.Abs(root.position.y - SpawnPosition.y) <= config.NavigationHeightTolerance;
        internal Vector3 Position => root.position;
        internal float BodyRadius { get; private set; }
        internal float BodyHeight { get; private set; }
        private readonly Vector3[] pathCorners = new Vector3[64];
        private NavMeshPath pursuitPath;
        private double nextPathRefresh;
        private int pathCornerCount;
        private int nextPathCorner;
        private Vector3 requestedGoal;
        private double checkProgressAt;
        private Vector3 progressOrigin;
        private bool hasRequest, retryPath;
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

        private void OnEnable() => ApartmentDoor.NavigationChanged += DoorChanged;

        private void DoorChanged(Vector3 doorway)
        {
            if (!hasRequest)
                return;

            // A partial path can end several corridors from the newly opened shortcut.
            if (retryPath || (doorway - root.position).sqrMagnitude <= config.DetectionDistance * config.DetectionDistance ||
                (doorway - requestedGoal).sqrMagnitude <= config.DetectionDistance * config.DetectionDistance)
            {
                InvalidatePath();
                // Carving takes effect on the next navigation update.
                nextPathRefresh = Time.timeAsDouble + Time.deltaTime;
            }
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
            if (!HasForcedMovement && destination is { } point)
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
            if (group != null && !IsAirborne && !pushed)
                step = group.SeparateStep(this, start, step, config.MovementSpeed * deltaTime);

            if (step.sqrMagnitude > 0f)
            {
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

            if (!IsAirborne && !pushed && (stayOnNavMesh || step != horizontal) && step.sqrMagnitude > 0f &&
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

            InvalidatePath();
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

            InvalidatePath();
            fallSpeed = settings.UppercutLaunchSpeed;
            airborneGravity = settings.UppercutGravity;
            return true;
        }

        private CollisionFlags MoveWithGravity(Vector3 step, float deltaTime)
        {
            if (!IsAirborne)
            {
                fallSpeed = body.isGrounded ? -2f : fallSpeed + Physics.gravity.y * deltaTime;
                float drop = fallSpeed * deltaTime;
                // Follow descending ramps without losing contact at pursuit speed.
                if (body.isGrounded && hasRequest && !HasForcedMovement)
                    drop = Mathf.Min(drop, -step.magnitude);
                return body.Move(step + Vector3.up * drop);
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
            InvalidatePath();
            pushVelocity = Vector3.zero;
            CancelKickKnockback();
            if (IsAirborne)
                EndAirborne();
        }

        private void OnDisable()
        {
            ApartmentDoor.NavigationChanged -= DoorChanged;
            CancelForcedMovement();
        }

        public void ApplyKnockback(Vector3 direction, float speed)
        {
            if (!TryGetPushVelocity(direction, speed, out var push))
                return;

            CancelKickKnockback();
            InvalidatePath();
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

        internal void InvalidatePath()
        {
            hasRequest = false;
            nextPathRefresh = 0;
            checkProgressAt = 0;
            pathCornerCount = nextPathCorner = 0;
        }

        private static bool ReserveSearch()
        {
            if (searchFrame != Time.frameCount)
            {
                searchFrame = Time.frameCount;
                searches = 0;
            }

            if (searches >= SearchesPerFrame)
                return false;
            searches++;
            return true;
        }

        public void FollowPursuitPath(float deltaTime, double now, Vector3 targetGround)
        {
            if (HasForcedMovement || !body.enabled || deltaTime <= 0f)
            {
                Step(deltaTime);
                return;
            }

            bool shifted = (requestedGoal - targetGround).sqrMagnitude >=
                config.TargetRepathDistance * config.TargetRepathDistance;
            if (now >= nextPathRefresh && (!hasRequest || shifted ||
                (retryPath && nextPathCorner >= pathCornerCount)) && ReserveSearch())
                RefreshPursuitPath(now, targetGround);

            while (nextPathCorner < pathCornerCount)
            {
                Vector3 corner = pathCorners[nextPathCorner];
                float distance = HorizontalOffset(corner).magnitude;
                if (distance <= config.CornerReachDistance &&
                    Mathf.Abs(FeetPosition.y - corner.y) <= config.NavigationHeightTolerance)
                {
                    nextPathCorner++;
                    continue;
                }

                // Moving the goal must not reset a stationary pursuer's watchdog.
                if (checkProgressAt == 0 || HorizontalOffset(progressOrigin).sqrMagnitude >=
                    config.CornerReachDistance * config.CornerReachDistance)
                {
                    progressOrigin = root.position;
                    checkProgressAt = now + config.PathStuckTimeout;
                }
                else if (now >= checkProgressAt)
                {
                    // Physical obstruction or displacement from the corridor. Stop pushing into it.
                    pathCornerCount = 0;
                    retryPath = true;
                    nextPathRefresh = now + config.PathRetryDelay;
                    break;
                }

                Step(deltaTime, corner, clampToArea: false);
                return;
            }

            checkProgressAt = 0;
            Step(deltaTime);
        }

        private void RefreshPursuitPath(double now, Vector3 targetGround)
        {
            hasRequest = true;
            requestedGoal = targetGround;
            nextPathCorner = pathCornerCount = 0;
            retryPath = true;
            nextPathRefresh = now + config.PathRetryDelay;
            if (!TrySampleFloor(FeetPosition, out var start) || !TrySampleFloor(targetGround, out var goal) ||
                !NavMesh.CalculatePath(start.position, goal.position, NavMesh.AllAreas, pursuitPath) ||
                pursuitPath.status == NavMeshPathStatus.PathInvalid)
                return;

            // Keep the first corner when off the mesh after an impact. Walk back to it normally.
            pathCornerCount = pursuitPath.GetCornersNonAlloc(pathCorners);
            retryPath = pursuitPath.status == NavMeshPathStatus.PathPartial || pathCornerCount == pathCorners.Length;
            if (!retryPath)
                nextPathRefresh = now + config.PathRefreshInterval;
        }

        private bool TrySampleFloor(Vector3 feet, out NavMeshHit hit)
        {
            if (!NavMesh.SamplePosition(feet, out hit, config.NavigationSampleRadius, NavMesh.AllAreas) ||
                Mathf.Abs(hit.position.y - feet.y) > config.NavigationHeightTolerance)
                return false;

            // A wide search can otherwise pick the floor on the far side of a thin wall.
            Vector3 lift = Vector3.up * (BodyHeight * 0.5f);
            return (hit.position - feet).sqrMagnitude <= body.skinWidth * body.skinWidth ||
                !Physics.Linecast(feet + lift, hit.position + lift, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore);
        }

        internal bool CanSteerTo(Vector3 point) =>
            TryGetWalkableLine(FeetPosition + HorizontalOffset(point), 0.2f, out _);
        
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

            if (!NavMesh.SamplePosition(FeetPosition, out var from, config.NavigationSampleRadius, NavMesh.AllAreas) ||
                Mathf.Abs(from.position.y - FeetPosition.y) > config.NavigationHeightTolerance ||
                !NavMesh.SamplePosition(destination, out var to, config.NavigationSampleRadius, NavMesh.AllAreas) ||
                Mathf.Abs(to.position.y - destination.y) > config.NavigationHeightTolerance)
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
