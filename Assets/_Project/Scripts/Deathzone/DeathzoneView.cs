using UnityEngine;

namespace Padik.Deathzone
{
    [DisallowMultipleComponent]
    public sealed class DeathzoneView : MonoBehaviour
    {
        [SerializeField] private Renderer boundary;
        [SerializeField] private Renderer consumedSpace;

        internal void SetVisible(bool visible, DeathzoneConfig config)
        {
            if (visible)
            {
                boundary.sharedMaterial = config.BlackMaterial;
                consumedSpace.sharedMaterial = config.BlackMaterial;
            }

            boundary.enabled = visible;
            consumedSpace.enabled = visible && config.ShowConsumedSpace;
        }
    }
}
