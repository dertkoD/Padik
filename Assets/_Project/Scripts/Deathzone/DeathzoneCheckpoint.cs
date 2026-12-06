using UnityEngine;

namespace Padik.Deathzone
{
    [DisallowMultipleComponent]
    public sealed class DeathzoneCheckpoint : MonoBehaviour
    {
        [SerializeField, Min(1), Tooltip("Ordered route index. Crossing a checkpoint already reached does not move the boundary.")]
        private int index = 1;
        [SerializeField] private DeathzoneController controller;
        [SerializeField] private DeathzoneView view;
        [SerializeField] private GameObject hazards;

        public int Index => index;

        private void OnTriggerEnter(Collider other) => controller.Reach(this, other);

        internal void SetActive(bool visible, bool lethal, DeathzoneConfig config)
        {
            view.SetVisible(visible, config);
            SetHazardsEnabled(lethal);
        }

        internal void SetHazardsEnabled(bool enabled) => hazards.SetActive(enabled);
    }
}
