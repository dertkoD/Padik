using UnityEngine;

namespace Padik.Safezones
{
    [DisallowMultipleComponent]
    public sealed class SafezoneMarker : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Light pointLight;

        internal void Apply(SafezoneConfig config)
        {
            spriteRenderer.color = config.MarkerColor;
            Bounds spriteBounds = spriteRenderer.sprite.bounds;
            Transform spriteTransform = spriteRenderer.transform;
            float scale = config.MarkerSize / spriteBounds.size.y;
            Vector3 position = spriteTransform.localPosition;
            position.y = -spriteBounds.min.y * scale;
            spriteTransform.localPosition = position;
            spriteTransform.localScale = new Vector3(config.MarkerSize / spriteBounds.size.x, scale, 1f);
            pointLight.color = config.LightColor;
            pointLight.intensity = config.LightIntensity;
            pointLight.range = config.LightRange;
            pointLight.shadows = config.CastShadows ? LightShadows.Soft : LightShadows.None;
        }
    }
}
