using System;
using UnityEngine;

namespace Padik.Safezones
{
    [DisallowMultipleComponent]
    public sealed class Safezone : MonoBehaviour
    {
        [SerializeField] private BoxCollider volume;
        [SerializeField] private SafezoneConfig config;
        [SerializeField] private SafezoneMarker marker;

        private Matrix4x4 worldToLocal;
        private Bounds localBounds;
        private Vector3 localRadiusPerUnit;
        private bool deactivated;

        public SafezoneConfig Config => config;
        public bool IsActive => isActiveAndEnabled && !deactivated;
        public event Action OnActivityChanged;

        private void Awake()
        {
            worldToLocal = volume.transform.worldToLocalMatrix;
            localBounds = new Bounds(volume.center, volume.size);
            localRadiusPerUnit = new Vector3(
                new Vector2(worldToLocal.m00, worldToLocal.m02).magnitude,
                0f,
                new Vector2(worldToLocal.m20, worldToLocal.m22).magnitude);
            marker.Apply(config);
        }

        private void OnEnable()
        {
            marker.gameObject.SetActive(!deactivated);
            if (!deactivated)
                OnActivityChanged?.Invoke();
        }

        private void OnDisable()
        {
            if (marker != null)
                marker.gameObject.SetActive(false);
            if (!deactivated)
                OnActivityChanged?.Invoke();
        }

        public void Deactivate()
        {
            if (deactivated)
                return;

            deactivated = true;
            marker.gameObject.SetActive(false);
            OnActivityChanged?.Invoke();
        }

        internal bool Contains(Vector3 position) => IsActive && localBounds.Contains(worldToLocal.MultiplyPoint3x4(position));

        internal bool BlocksEnemyStep(Vector3 start, Vector3 displacement, float radius)
        {
            if (!IsActive || !config.ProtectFromEnemies)
                return false;

            Vector3 localStart = worldToLocal.MultiplyPoint3x4(start);
            Vector3 localStep = worldToLocal.MultiplyVector(displacement);
            Bounds padded = localBounds;
            padded.Expand(localRadiusPerUnit * (2f * radius));
            if (padded.Contains(localStart))
            {
                Vector3 offset = localStart - padded.center;
                offset.y = 0f;
                // An actor overlapping an enabled boundary can retreat.
                return Vector3.Dot(offset, localStep) <= 0f && padded.Contains(localStart + localStep);
            }

            return padded.IntersectRay(new Ray(localStart, localStep), out float distance)
                && distance <= localStep.magnitude;
        }

        private void OnDrawGizmosSelected()
        {
            if (volume == null)
                return;

            Matrix4x4 previous = Gizmos.matrix;
            Gizmos.matrix = volume.transform.localToWorldMatrix;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(volume.center, volume.size);
            Gizmos.matrix = previous;
        }
    }
}
