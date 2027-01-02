using UnityEngine;

namespace Padik.Interaction
{
    [CreateAssetMenu(menuName = "Padik/Pickup Visual Config")]
    public sealed class PickupVisualConfig : ScriptableObject
    {
        [SerializeField, Min(0.01f), Tooltip("Uniform scale multiplier for ground weapon sprites only.")]
        private float weaponSpriteScale = 1.4f;
        [SerializeField, Min(0.01f), Tooltip("Uniform scale multiplier for health pickup sprites.")]
        private float healthSpriteScale = 1.25f;
        [SerializeField, Tooltip("World-space vertical offset in units above each authored sprite position.")]
        private float visualLift = 0.3f;
        [SerializeField, Min(0.01f), Tooltip("Multiplier for the two horizontal dimensions of each authored weapon trigger.")]
        private float weaponTriggerScale = 1.5f;
        [SerializeField, Min(0.01f), Tooltip("Multiplier for the two horizontal dimensions of each authored health trigger.")]
        private float healthTriggerScale = 1.3f;

        // Once in Awake, including on training pickups which may be rearmed many times.
        internal void Apply(Transform sprite, BoxCollider trigger, bool isHealth)
        {
            sprite.localScale *= isHealth ? healthSpriteScale : weaponSpriteScale;
            sprite.position += Vector3.up * visualLift;

            // A few instances are lying on their side. Keep their most vertical local axis intact.
            Vector3 up = trigger.transform.InverseTransformDirection(Vector3.up);
            int vertical = Mathf.Abs(up.x) > Mathf.Abs(up.y) ? 0 : 1;
            if (Mathf.Abs(up.z) > Mathf.Abs(up[vertical]))
                vertical = 2;

            Vector3 size = trigger.size;
            float height = size[vertical];
            size *= isHealth ? healthTriggerScale : weaponTriggerScale;
            size[vertical] = height;
            trigger.size = size;
        }
    }
}
