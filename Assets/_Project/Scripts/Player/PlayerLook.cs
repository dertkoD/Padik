using UnityEngine;

namespace Padik.Player
{
    [DefaultExecutionOrder(-10)]
    [DisallowMultipleComponent]
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private PlayerCameraConfig config;

        private bool lookEnabled = true;
        private float pitch;
        private CursorLockMode previousCursorLock;
        private bool previousCursorVisibility;

        public void SetLookEnabled(bool enabled)
        {
            lookEnabled = enabled;
        }

        private void OnEnable()
        {
            pitch = Mathf.DeltaAngle(0f, cameraPivot.localEulerAngles.x);
            previousCursorLock = Cursor.lockState;
            previousCursorVisibility = Cursor.visible;
            LockCursor();
        }

        private void OnDisable()
        {
            Cursor.lockState = previousCursorLock;
            Cursor.visible = previousCursorVisibility;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && isActiveAndEnabled && input.isActiveAndEnabled)
                LockCursor();
        }

        private void Update()
        {
            if (!lookEnabled)
                return;

            Vector2 mouseDelta = input.Look * config.MouseSensitivity;
            transform.Rotate(Vector3.up, mouseDelta.x, Space.World);
            pitch = Mathf.Clamp(pitch - mouseDelta.y, config.MinimumPitch, config.MaximumPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private static void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
