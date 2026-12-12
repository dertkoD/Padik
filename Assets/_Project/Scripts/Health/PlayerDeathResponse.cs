using Padik.Player;
using UnityEngine;

namespace Padik.Health
{
    [DisallowMultipleComponent]
    public sealed class PlayerDeathResponse : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerLook look;

        private void OnEnable() => health.OnDied += LockControls;
        private void OnDisable() => health.OnDied -= LockControls;

        private void LockControls()
        {
            movement.SetMovementEnabled(false);
            look.SetLookEnabled(false);
        }
    }
}
