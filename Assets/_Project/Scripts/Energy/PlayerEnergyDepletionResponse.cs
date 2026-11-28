using Padik.Player;
using UnityEngine;

namespace Padik.Energy
{
    [DisallowMultipleComponent]
    public sealed class PlayerEnergyDepletionResponse : MonoBehaviour
    {
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerLook look;

        private bool controlsLocked;

        private void OnEnable()
        {
            energy.OnEnergyDepleted += ApplyControlLock;
            energy.OnRunStarted += ApplyControlLock;
            ApplyControlLock();
        }

        private void OnDisable()
        {
            energy.OnEnergyDepleted -= ApplyControlLock;
            energy.OnRunStarted -= ApplyControlLock;
        }

        private void ApplyControlLock()
        {
            bool lockControls = energy.IsDepleted;
            if (controlsLocked == lockControls)
                return;

            controlsLocked = lockControls;
            movement.SetMovementEnabled(!controlsLocked);
            look.SetLookEnabled(!controlsLocked);
        }
    }
}
