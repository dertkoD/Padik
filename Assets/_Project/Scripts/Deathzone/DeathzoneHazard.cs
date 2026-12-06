using UnityEngine;

namespace Padik.Deathzone
{
    [DisallowMultipleComponent]
    public sealed class DeathzoneHazard : MonoBehaviour
    {
        [SerializeField] private DeathzoneController controller;
        [SerializeField] private DeathzoneCheckpoint checkpoint;

        private void OnTriggerEnter(Collider other) => controller.Contact(checkpoint, other);
    }
}
