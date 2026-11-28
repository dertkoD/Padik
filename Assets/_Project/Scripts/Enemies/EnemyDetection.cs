using UnityEngine;

namespace Padik.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyDetection : MonoBehaviour
    {
        [SerializeField] private EnemyConfig config;
        [SerializeField] private Transform detectionOrigin;
        [SerializeField] private LayerMask sightLayers = Physics.DefaultRaycastLayers;

        private float fieldCosine;
        private float distanceSquared;
        private double nextSample;

        public bool IsVisible { get; private set; }
        public float Distance { get; private set; }
        public Vector3 LastSeenPosition { get; private set; }
        public bool HasLastSeenPosition { get; private set; }
        public uint Samples { get; private set; }

        private void Awake()
        {
            fieldCosine = Mathf.Cos(config.FieldOfView * 0.5f * Mathf.Deg2Rad);
            distanceSquared = config.DetectionDistance * config.DetectionDistance;
        }

        public bool Sample(double now, EnemyTarget target, bool requireFieldOfView)
        {
            if (now < nextSample)
                return false;

            nextSample = now + config.DetectionInterval;
            Samples++;
            Vector3 offset = target.AimPosition - detectionOrigin.position;
            float squared = offset.sqrMagnitude;
            Distance = Mathf.Sqrt(squared);
            IsVisible = squared <= distanceSquared
                && (!requireFieldOfView || IsFacing(offset))
                && TrySee(detectionOrigin.position, target, out _);
            if (IsVisible)
            {
                LastSeenPosition = target.GroundPosition;
                HasLastSeenPosition = true;
            }
            return true;
        }

        public void Clear()
        {
            IsVisible = HasLastSeenPosition = false;
            Distance = 0f;
        }

        public bool TrySee(Vector3 origin, EnemyTarget target, out RaycastHit hit)
        {
            Vector3 offset = target.AimPosition - origin;
            float distance = offset.magnitude;
            hit = default;
            return distance > 0.001f
                && Physics.Raycast(origin, offset / distance, out hit, distance + 0.01f, sightLayers, QueryTriggerInteraction.Ignore)
                && hit.collider == target.Body;
        }

        private bool IsFacing(Vector3 offset)
        {
            offset.y = 0f;
            return offset.sqrMagnitude < 0.000001f || Vector3.Dot(detectionOrigin.forward, offset.normalized) >= fieldCosine;
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null || detectionOrigin == null)
                return;

            Vector3 origin = detectionOrigin.position;
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(origin, config.DetectionDistance);
            float half = config.FieldOfView * 0.5f;
            Gizmos.DrawRay(origin, Quaternion.AngleAxis(-half, Vector3.up) * detectionOrigin.forward * config.DetectionDistance);
            Gizmos.DrawRay(origin, Quaternion.AngleAxis(half, Vector3.up) * detectionOrigin.forward * config.DetectionDistance);
        }
    }
}
