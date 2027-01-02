using UnityEngine;

namespace Padik.Training
{
    [DisallowMultipleComponent]
    public sealed class TrainingTargetRespawner : MonoBehaviour
    {
        [SerializeField, Tooltip("Targets in this section. One target resets alone. Multiple targets reset together after the last defeat.")]
        private TrainingTarget[] targets;

        private bool resetPending;

        private void OnEnable()
        {
            foreach (var target in targets)
                target.Health.OnDefeated += CheckForReset;
        }

        private void OnDisable()
        {
            foreach (var target in targets)
                target.Health.OnDefeated -= CheckForReset;
        }

        private void CheckForReset()
        {
            foreach (var target in targets)
                if (!target.Health.IsDefeated)
                    return;

            resetPending = true;
        }

        private void LateUpdate()
        {
            // Let the hit, defeat listeners and kill counter finish before reusing these opponents.
            if (!resetPending)
                return;

            resetPending = false;
            foreach (var target in targets)
                target.Respawn();
        }
    }
}
