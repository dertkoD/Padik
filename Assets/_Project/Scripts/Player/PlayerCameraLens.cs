using Unity.Cinemachine;
using UnityEngine;

namespace Padik.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerCameraLens : MonoBehaviour
    {
        [SerializeField] private PlayerCameraConfig config;
        [SerializeField] private CinemachineCamera firstPersonCamera;

        private void OnEnable() => firstPersonCamera.Lens.FieldOfView = config.BaseFieldOfView;
    }
}
