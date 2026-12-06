using UnityEngine;

namespace Padik.Deathzone
{
    [DisallowMultipleComponent]
    public sealed class DeathzoneHazard : MonoBehaviour
    {
        [SerializeField] private DeathzoneController controller;
        [SerializeField] private DeathzoneCheckpoint checkpoint;
        [SerializeField] private Collider volume;
        [SerializeField] private bool allowsSafezoneShelter;

        internal bool AllowsSafezoneShelter => allowsSafezoneShelter;

        internal bool Overlaps(Collider other) => isActiveAndEnabled && volume.bounds.Intersects(other.bounds);

        private void OnTriggerEnter(Collider other) => controller.Contact(checkpoint, this, other);
        private void OnTriggerExit(Collider other) => controller.Exit(this, other);
    }
}
