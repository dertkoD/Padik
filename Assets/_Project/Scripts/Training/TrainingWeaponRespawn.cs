using Padik.Combat;
using UnityEngine;

namespace Padik.Training
{
    [DisallowMultipleComponent]
    public sealed class TrainingWeaponRespawn : MonoBehaviour
    {
        [SerializeField, Tooltip("Timing settings for this training station.")]
        private TrainingApartmentConfig config;
        [SerializeField, Tooltip("Reusable pickup at this station. Keep its root active after collection.")]
        private WeaponPickup pickup;

        private void OnEnable()
        {
            pickup.OnCollected += ScheduleRespawn;
            if (pickup.IsCollected)
                ScheduleRespawn();
        }

        private void OnDisable()
        {
            pickup.OnCollected -= ScheduleRespawn;
            CancelInvoke(nameof(Respawn));
        }

        private void ScheduleRespawn() => Invoke(nameof(Respawn), config.WeaponRespawnDelay);

        private void Respawn() => pickup.Rearm();
    }
}
