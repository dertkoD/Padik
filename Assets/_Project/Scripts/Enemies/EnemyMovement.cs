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
        [SerializeField, Min(0.1f)] private float pushDeceleration = 16f;

        private Transform root;
        private Bounds area;
        private float fallSpeed;
        private Vector3 pushVelocity;

        public Vector3 SpawnPosition { get; private set; }
        public Quaternion SpawnRotation { get; private set; }
        public Bounds PursuitArea => area;
        public bool AtSpawn => HorizontalOffset(SpawnPosition).sqrMagnitude <= 0.09f;

        private void Awake()
        {
            root = transform;
            SpawnPosition = root.position;
            SpawnRotation = root.rotation;
            area = new Bounds(SpawnPosition + areaOffset, areaSize);
        }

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
                Vector3 min = area.min;
                Vector3 max = area.max;
                point.x = Mathf.Clamp(point.x, min.x, max.x);
                point.z = Mathf.Clamp(point.z, min.z, max.z);
                Vector3 offset = HorizontalOffset(point);
                if (offset.sqrMagnitude > 0.001f)
                {
                    horizontal = Vector3.ClampMagnitude(offset, config.MovementSpeed * deltaTime);
                    Face(point);
                }
            }

            fallSpeed = body.isGrounded ? -2f : fallSpeed + Physics.gravity.y * deltaTime;
            Vector3 push = pushVelocity * deltaTime;
            pushVelocity = Vector3.MoveTowards(
                pushVelocity, Vector3.zero, pushDeceleration * deltaTime);
            
            CollisionFlags collisions = body.Move(
                horizontal + push + Vector3.up * (fallSpeed * deltaTime));
            
            if ((collisions & CollisionFlags.Sides) != 0)
                pushVelocity = Vector3.zero;
            
            return horizontal.sqrMagnitude > 0f ? Vector3.Dot(HorizontalOffset(start), -horizontal.normalized) : 0f;
        }
        
        public void ApplyKnockback(Vector3 direction, float speed)
        {
            direction.y = 0f;

            if (speed > 0f && direction.sqrMagnitude > 0.0001f)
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
