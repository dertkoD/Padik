using UnityEngine;

namespace Padik.Energy
{
    [DisallowMultipleComponent]
    public sealed class StairEnergyZone : MonoBehaviour
    {
        [SerializeField] private BoxCollider volume;
        [SerializeField] private StairEnergyConsumer consumer;

        private Transform volumeTransform;
        private Bounds localBounds;

        private void OnEnable()
        {
            if (volume == null || consumer == null)
                return;

            volumeTransform = volume.transform;
            localBounds = new Bounds(volume.center, volume.size);
            consumer.Register(this);
        }

        private void OnDisable()
        {
            if (consumer != null)
                consumer.Unregister(this);
        }

        // Intersect the foot path with the oriented trigger, including paths that cross its edge.
        internal bool Measure(Vector3 start, Vector3 end, bool measureTravel,
            out bool endInside, out Vector2 interval)
        {
            endInside = false;
            interval = new Vector2(0f, 1f);
            if (volumeTransform == null || !volume.enabled || !volumeTransform.gameObject.activeInHierarchy)
                return false;

            Matrix4x4 worldToLocal = volumeTransform.worldToLocalMatrix;
            Vector3 localEnd = worldToLocal.MultiplyPoint3x4(end);
            endInside = localBounds.Contains(localEnd);
            if (!measureTravel)
                return false;

            Vector3 localStart = worldToLocal.MultiplyPoint3x4(start);
            Vector3 delta = localEnd - localStart;
            Vector3 min = localBounds.min;
            Vector3 max = localBounds.max;
            return ClipAxis(localStart.x, delta.x, min.x, max.x, ref interval)
                && ClipAxis(localStart.y, delta.y, min.y, max.y, ref interval)
                && ClipAxis(localStart.z, delta.z, min.z, max.z, ref interval);
        }

        private static bool ClipAxis(float start, float delta, float min, float max, ref Vector2 interval)
        {
            if (Mathf.Abs(delta) < 0.000001f)
                return start >= min && start <= max;

            float first = (min - start) / delta;
            float second = (max - start) / delta;
            interval.x = Mathf.Max(interval.x, Mathf.Min(first, second));
            interval.y = Mathf.Min(interval.y, Mathf.Max(first, second));
            return interval.y > interval.x;
        }

        private void OnDrawGizmos()
        {
            if (volume == null)
                return;

            Matrix4x4 previousMatrix = Gizmos.matrix;
            Color previousColor = Gizmos.color;
            Gizmos.matrix = volume.transform.localToWorldMatrix;
            Gizmos.color = new Color(1f, 0.65f, 0.15f, 0.12f);
            Gizmos.DrawCube(volume.center, volume.size);
            Gizmos.color = new Color(1f, 0.65f, 0.15f, 0.95f);
            Gizmos.DrawWireCube(volume.center, volume.size);
            Gizmos.matrix = previousMatrix;
            Gizmos.color = previousColor;
        }
    }
}
