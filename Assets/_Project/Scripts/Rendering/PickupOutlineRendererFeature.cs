using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Padik.Rendering
{
    public sealed class PickupOutlineRendererFeature : ScriptableRendererFeature
    {
        [SerializeField] private PickupOutlineConfig config;
        [SerializeField] private Material material;

        private OutlinePass pass;

        public override void Create() => pass = new OutlinePass();

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            var cameraData = renderingData.cameraData;
            if (material == null || config == null || !config.Enabled || config.OutlineWidth <= 0f ||
                config.OutlineOpacity <= 0f || cameraData.cameraType != CameraType.Game ||
                cameraData.renderType != CameraRenderType.Base || PickupOutlineTarget.Active.Count == 0)
                return;

            if (pass.Prepare(cameraData.camera, material, config))
                renderer.EnqueuePass(pass);
        }

        private sealed class OutlinePass : ScriptableRenderPass
        {
            private static readonly int Mask = Shader.PropertyToID("_PickupMask");
            private static readonly int Outline = Shader.PropertyToID("_PickupOutline");
            private static readonly int Glow = Shader.PropertyToID("_PickupGlow");
            private static readonly int Region = Shader.PropertyToID("_PickupOutlineRegion");
            private static readonly int WeaponColor = Shader.PropertyToID("_WeaponOutlineColor");
            private static readonly int HealthColor = Shader.PropertyToID("_HealthOutlineColor");

            private readonly Plane[] frustum = new Plane[6];
            private readonly List<Draw> draws = new(32);
            private readonly MaterialPropertyBlock properties = new();
            private Material material;
            private PickupOutlineConfig config;
            private Vector4 region;

            private readonly struct Draw
            {
                public readonly Renderer Renderer;
                public readonly int SubMeshes;
                public readonly int Pass;

                public Draw(Renderer renderer, int subMeshes, int pass)
                {
                    Renderer = renderer;
                    SubMeshes = subMeshes;
                    Pass = pass;
                }
            }

            private sealed class MaskData
            {
                public Material Material;
                public List<Draw> Draws;
            }

            private sealed class OutlineData
            {
                public Material Material;
                public MaterialPropertyBlock Properties;
                public TextureHandle Mask;
                public Color Weapon;
                public Color Health;
                public Vector4 Outline;
                public Vector4 Glow;
                public Vector4 Region;
            }

            public OutlinePass()
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
                requiresIntermediateTexture = true;
                ConfigureInput(ScriptableRenderPassInput.Depth);
            }

            public bool Prepare(Camera camera, Material source, PickupOutlineConfig settings)
            {
                material = source;
                config = settings;
                draws.Clear();
                GeometryUtility.CalculateFrustumPlanes(camera, frustum);
                Vector2 minimum = Vector2.one;
                Vector2 maximum = Vector2.zero;

                foreach (var target in PickupOutlineTarget.Active)
                {
                    if (target.Surfaces == null)
                        continue;

                    int kind = target.OutlineKind == PickupOutlineTarget.Kind.Health ? 1 : 0;
                    foreach (var surface in target.Surfaces)
                    {
                        var renderer = surface.Renderer;
                        if (renderer == null || !renderer.enabled || renderer.forceRenderingOff ||
                            !renderer.gameObject.activeInHierarchy ||
                            (camera.cullingMask & (1 << renderer.gameObject.layer)) == 0 ||
                            !GeometryUtility.TestPlanesAABB(frustum, renderer.bounds))
                            continue;

                        int spriteOffset = renderer is SpriteRenderer ? 2 : 0;
                        draws.Add(new Draw(renderer, surface.SubMeshCount, kind + spriteOffset));
                        IncludeViewportBounds(camera, renderer.bounds, ref minimum, ref maximum);
                    }
                }

                // Cover both target Y orientations, including cameras that render into a texture.
                float bottom = Mathf.Min(minimum.y, 1f - maximum.y);
                region = new Vector4(minimum.x, bottom, maximum.x, 1f - bottom);
                return draws.Count > 0;
            }

            private static void IncludeViewportBounds(Camera camera, Bounds bounds, ref Vector2 minimum, ref Vector2 maximum)
            {
                Vector3 low = bounds.min;
                Vector3 high = bounds.max;
                for (int corner = 0; corner < 8; corner++)
                {
                    var position = new Vector3((corner & 1) == 0 ? low.x : high.x,
                        (corner & 2) == 0 ? low.y : high.y, (corner & 4) == 0 ? low.z : high.z);
                    Vector3 viewport = camera.WorldToViewportPoint(position);
                    if (viewport.z <= camera.nearClipPlane)
                    {
                        minimum = Vector2.zero;
                        maximum = Vector2.one;
                        return;
                    }

                    minimum = Vector2.Min(minimum, viewport);
                    maximum = Vector2.Max(maximum, viewport);
                }
            }

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frameData)
            {
                var resources = frameData.Get<UniversalResourceData>();
                TextureHandle sceneDepth = resources.cameraDepthTexture;
                if (!sceneDepth.IsValid())
                    return;

                TextureHandle color = resources.activeColorTexture;
                var maskDesc = graph.GetTextureDesc(color);
                maskDesc.name = "Pickup Outline Mask";
                maskDesc.colorFormat = GraphicsFormat.R16G16_SFloat;
                maskDesc.msaaSamples = MSAASamples.None;
                maskDesc.bindTextureMS = false;
                maskDesc.clearBuffer = true;
                maskDesc.clearColor = Color.clear;
                maskDesc.filterMode = FilterMode.Point;
                TextureHandle mask = graph.CreateTexture(maskDesc);

                var depthDesc = maskDesc;
                depthDesc.name = "Pickup Outline Mask Depth";
                depthDesc.colorFormat = GraphicsFormat.None;
                depthDesc.depthBufferBits = DepthBits.Depth16;
                TextureHandle depth = graph.CreateTexture(depthDesc);

                using (var builder = graph.AddRasterRenderPass<MaskData>("Pickup Outline Mask", out var data))
                {
                    data.Material = material;
                    data.Draws = draws;
                    builder.UseTexture(sceneDepth, AccessFlags.Read);
                    builder.SetRenderAttachment(mask, 0, AccessFlags.Write);
                    builder.SetRenderAttachmentDepth(depth, AccessFlags.ReadWrite);
                    builder.SetRenderFunc(static (MaskData data, RasterGraphContext context) =>
                    {
                        foreach (var draw in data.Draws)
                            for (int subMesh = 0; subMesh < draw.SubMeshes; subMesh++)
                                context.cmd.DrawRenderer(draw.Renderer, data.Material, subMesh, draw.Pass);
                    });
                }

                var cameraDescriptor = frameData.Get<UniversalCameraData>().cameraTargetDescriptor;
                float pixelScale = cameraDescriptor.height / 1080f;
                float width = config.OutlineWidth * pixelScale;
                float glowWidth = config.GlowOpacity > 0f ? config.GlowWidth * pixelScale : 0f;
                using (var builder = graph.AddRasterRenderPass<OutlineData>("Pickup Outline Composite", out var data))
                {
                    data.Material = material;
                    data.Properties = properties;
                    data.Mask = mask;
                    data.Weapon = config.WeaponOutlineColor;
                    data.Health = config.HealthOutlineColor;
                    data.Outline = new Vector4(width, config.OutlineOpacity, cameraDescriptor.width, cameraDescriptor.height);
                    data.Glow = new Vector4(glowWidth, config.GlowOpacity, 0f, 0f);
                    data.Region = region;
                    builder.UseTexture(mask, AccessFlags.Read);
                    builder.UseTexture(sceneDepth, AccessFlags.Read);
                    builder.SetRenderAttachment(color, 0, AccessFlags.ReadWrite);
                    builder.SetRenderFunc(static (OutlineData data, RasterGraphContext context) =>
                    {
                        data.Properties.SetTexture(Mask, data.Mask);
                        data.Properties.SetColor(WeaponColor, data.Weapon);
                        data.Properties.SetColor(HealthColor, data.Health);
                        data.Properties.SetVector(Outline, data.Outline);
                        data.Properties.SetVector(Glow, data.Glow);
                        data.Properties.SetVector(Region, data.Region);
                        context.cmd.DrawProcedural(Matrix4x4.identity, data.Material, 4,
                            MeshTopology.Triangles, 3, 1, data.Properties);
                    });
                }
            }
        }
    }
}
