using System;
using Padik.Safezones;
using UnityEngine;

namespace Padik.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyMovement : MonoBehaviour
    {
        [SerializeField] private EnemyConfig config;
        [SerializeField] private CharacterController body;
        [SerializeField] private Vector3 areaOffset = new(0f, 0.5f, 0f);
        [SerializeField] private Vector3 areaSize = new(5f, 3f, 12f);
        [SerializeField] private Safezone[] safezones = Array.Empty<Safezone>();

        private Transform root;
        private Bounds area;
        private float fallSpeed;
        private Vector3 pushVelocity;
        private EnemyGroup group;

        public Vector3 SpawnPosition { get; private set; }
        public Quaternion SpawnRotation { get; private set; }
        public Bounds PursuitArea => area;
        public bool AtSpawn => HorizontalOffset(SpawnPosition).sqrMagnitude <= 0.09f;
        internal Vector3 Position => root.position;
        internal float BodyRadius { get; private set; }
        internal float BodyHeight { get; private set; }

        private void Awake()
        {
            root = transform;
            SpawnPosition = root.position;
            SpawnRotation = root.rotation;
            area = new Bounds(SpawnPosition + areaOffset, areaSize);
            BodyRadius = body.radius + body.skinWidth;
            BodyHeight = body.height;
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

        public float Step(float deltaTime, Vector3? destination = null)
        {
            if (!body.enabled)
                return 0f;

            Vector3 start = root.position;
            Vector3 horizontal = Vector3.zero;
            if (destination is { } point)
            {
                Vector3 offset = HorizontalOffset(point);
                if (offset.sqrMagnitude > 0.001f)
                {
                    horizontal = Vector3.ClampMagnitude(offset, config.MovementSpeed * deltaTime);
                    Face(point);
                }
            }

            Vector3 step = horizontal + pushVelocity * deltaTime;
            pushVelocity = Vector3.MoveTowards(pushVelocity, Vector3.zero, config.KnockbackDeceleration * deltaTime);
            if (step.sqrMagnitude > 0f)
            {
                if (group != null)
                    step = group.SeparateStep(this, start, step);

                Vector3 end = start + step;
                Vector3 min = area.min;
                Vector3 max = area.max;
                // An actor just outside the bounds can retreat at its normal step speed.
                end.x = Mathf.Clamp(end.x, Mathf.Min(start.x, min.x), Mathf.Max(start.x, max.x));
                end.z = Mathf.Clamp(end.z, Mathf.Min(start.z, min.z), Mathf.Max(start.z, max.z));
                step = end - start;

                foreach (Safezone safezone in safezones)
                {
                    if (safezone == null || !safezone.BlocksEnemyStep(start, step, BodyRadius))
                        continue;

                    step = Vector3.zero;
                    pushVelocity = Vector3.zero;
                    break;
                }
            }

            fallSpeed = body.isGrounded ? -2f : fallSpeed + Physics.gravity.y * deltaTime;
            CollisionFlags collisions = body.Move(step + Vector3.up * (fallSpeed * deltaTime));
            if ((collisions & CollisionFlags.Sides) != 0)
                pushVelocity = Vector3.zero;

            return horizontal.sqrMagnitude > 0f ? Vector3.Dot(HorizontalOffset(start), -horizontal.normalized) : 0f;
        }

        public void ApplyKnockback(Vector3 direction, float speed)
        {
            direction.y = 0f;

            if (float.IsFinite(speed) && speed > 0f && direction.sqrMagnitude > 0.0001f)
                pushVelocity = direction.normalized * speed;
        }

        public void SetPhysicalPresence(bool present)
        {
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
    }
}
