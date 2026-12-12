using UnityEngine;

namespace Padik.Safezones
{
    [DisallowMultipleComponent]
    public sealed class Safezone : MonoBehaviour
    {
        [SerializeField] private SafezoneConfig config;
        [SerializeField] private SafezoneMarker marker;

        private void Awake() => marker.Apply(config);
    }
}
