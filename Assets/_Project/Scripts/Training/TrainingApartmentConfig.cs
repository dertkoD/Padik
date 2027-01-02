using UnityEngine;

namespace Padik.Training
{
    [CreateAssetMenu(menuName = "Padik/Training/Apartment Config")]
    public sealed class TrainingApartmentConfig : ScriptableObject
    {
        [SerializeField, Min(0f), Tooltip("Game seconds from a successful pickup until another weapon becomes available at the station.")]
        private float weaponRespawnDelay = 1f;

        [SerializeField, Min(0f), Tooltip("Game seconds from kicking out the practice door until it and its target can reset once both spawn points are clear.")]
        private float doorResetDelay = 5f;

        public float WeaponRespawnDelay => weaponRespawnDelay;
        public float DoorResetDelay => doorResetDelay;
    }
}
