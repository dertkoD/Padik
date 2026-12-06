using UnityEngine;

namespace Padik.Player
{
    [DefaultExecutionOrder(-10)]
    [DisallowMultipleComponent]
    public sealed class PlayerLook : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader input;
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;
        [SerializeField, Range(-89f, 0f)] private float minimumPitch = -85f;
        [SerializeField, Range(0f, 89f)] private float maximumPitch = 85f;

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

            Vector2 mouseDelta = input.Look * mouseSensitivity;
            transform.Rotate(Vector3.up, mouseDelta.x, Space.World);
            pitch = Mathf.Clamp(pitch - mouseDelta.y, minimumPitch, maximumPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private static void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
