using Padik.Energy;
using UnityEngine;

namespace Padik.Deathzone
{
    [DisallowMultipleComponent]
    public sealed class DeathzoneController : MonoBehaviour
    {
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private Collider playerCollider;
        [SerializeField] private DeathzoneConfig config;

        private DeathzoneCheckpoint current;
        private bool playerProtected;

        public bool IsActive => current != null;
        public int CurrentCheckpoint => IsActive ? current.Index : 0;
        public int HighestCheckpointReached { get; private set; }

        private void OnEnable() => energy.OnRunStarted += ResetProgress;

        private void OnDisable()
        {
            energy.OnRunStarted -= ResetProgress;
            ResetProgress();
        }

        /// <summary>Suspends lethal contacts while retaining the active boundary and its progress.</summary>
        public void SetPlayerProtected(bool isProtected)
        {
            if (playerProtected == isProtected)
                return;

            playerProtected = isProtected;
            if (current != null)
                current.SetHazardsEnabled(!playerProtected);
        }

        internal void Reach(DeathzoneCheckpoint checkpoint, Collider other)
        {
            if (!isActiveAndEnabled || other != playerCollider || energy.IsDepleted || checkpoint.Index <= HighestCheckpointReached)
                return;

            if (current != null)
                current.SetActive(false, false, config);

            current = checkpoint;
            HighestCheckpointReached = checkpoint.Index;
            current.SetActive(true, !playerProtected, config);
        }

        internal void Contact(DeathzoneCheckpoint checkpoint, Collider other)
        {
            if (checkpoint == current && other == playerCollider && !playerProtected && !energy.IsDepleted)
                energy.Drain(energy.CurrentEnergy);
        }

        private void ResetProgress()
        {
            if (current != null)
                current.SetActive(false, false, config);

            current = null;
            HighestCheckpointReached = 0;
            playerProtected = false;
        }
    }
}
