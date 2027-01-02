using UnityEngine;

namespace Padik.Training
{
    [DisallowMultipleComponent]
    public sealed class TrainingTargetRespawner : MonoBehaviour
    {
        [SerializeField, Tooltip("Shared settings for the respawn delay of this training section.")]
        private TrainingApartmentConfig config;

        [SerializeField, Tooltip("Targets in this section. One target resets alone. Multiple targets reset together after the last defeat.")]
        private TrainingTarget[] targets;

        private bool resetPending;

        private void OnEnable()
        {
            foreach (var target in targets)
                target.Health.OnDefeated += CheckForReset;

            if (resetPending)
                CheckForReset();
        }

        private void OnDisable()
        {
            foreach (var target in targets)
                target.Health.OnDefeated -= CheckForReset;

            CancelInvoke(nameof(Respawn));
        }

        private void CheckForReset()
        {
            foreach (var target in targets)
                if (!target.Health.IsDefeated)
                    return;

            resetPending = true;
            Invoke(nameof(Respawn), config.EnemyRespawnDelay);
        }

        private void Respawn()
        {
            resetPending = false;
            foreach (var target in targets)
                target.Respawn();
        }
    }
}
