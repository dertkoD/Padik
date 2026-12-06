using System.Collections.Generic;
using Padik.Energy;
using Padik.Safezones;
using UnityEngine;

namespace Padik.Deathzone
{
    [DisallowMultipleComponent]
    public sealed class DeathzoneController : MonoBehaviour
    {
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private Collider playerCollider;
        [SerializeField] private DeathzoneConfig config;
        [SerializeField] private PlayerSafezone safezone;

        private readonly HashSet<DeathzoneHazard> contacts = new();
        private DeathzoneCheckpoint current;

        public bool IsActive => current != null;
        public int CurrentCheckpoint => IsActive ? current.Index : 0;
        public int HighestCheckpointReached { get; private set; }

        private void OnEnable()
        {
            energy.OnRunStarted += ResetProgress;
            if (safezone != null)
                safezone.OnDeathzoneProtectionChanged += RecheckContacts;
        }

        private void OnDisable()
        {
            energy.OnRunStarted -= ResetProgress;
            if (safezone != null)
                safezone.OnDeathzoneProtectionChanged -= RecheckContacts;
            ResetProgress();
        }

        internal void Reach(DeathzoneCheckpoint checkpoint, Collider other)
        {
            if (!isActiveAndEnabled || other != playerCollider || energy.IsDepleted || checkpoint.Index <= HighestCheckpointReached)
                return;

            if (current != null)
                current.SetActive(false, config);

            contacts.Clear();
            current = checkpoint;
            HighestCheckpointReached = checkpoint.Index;
            current.SetActive(true, config);
        }

        internal void Contact(DeathzoneCheckpoint checkpoint, DeathzoneHazard hazard, Collider other)
        {
            if (other != playerCollider || checkpoint != current || energy.IsDepleted)
                return;

            if (hazard.AllowsSafezoneShelter && safezone != null && safezone.ProtectsFromDeathzoneAtPlayer())
            {
                contacts.Add(hazard);
                return;
            }

            energy.Drain(energy.CurrentEnergy);
        }

        internal void Exit(DeathzoneHazard hazard, Collider other)
        {
            if (other == playerCollider)
                contacts.Remove(hazard);
        }

        private void RecheckContacts()
        {
            if (contacts.Count == 0 || !isActiveAndEnabled || energy.IsDepleted || safezone.ProtectsFromDeathzoneAtPlayer())
                return;

            foreach (DeathzoneHazard hazard in contacts)
            {
                if (!hazard.Overlaps(playerCollider))
                    continue;

                energy.Drain(energy.CurrentEnergy);
                return;
            }
        }

        private void ResetProgress()
        {
            if (current != null)
                current.SetActive(false, config);

            current = null;
            HighestCheckpointReached = 0;
            contacts.Clear();
        }
    }
}
