using Padik.Player;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace Padik.Rendering
{
    public sealed class RadialBlurRendererFeature : ScriptableRendererFeature
    {
        [SerializeField] private Material material;
        private RadialBlurPass pass;

        public override void Create() => pass = new RadialBlurPass();

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            Camera camera = renderingData.cameraData.camera;
            if (material == null || camera.cameraType != CameraType.Game
                || !PlayerRadialBlur.TryGetSettings(camera, out var settings))
                return;

            pass.Prepare(material, settings);
            renderer.EnqueuePass(pass);
        }

        private sealed class RadialBlurPass : ScriptableRenderPass
        {
            private const string PassName = "Padik Radial Motion Blur";
            private static readonly int BlurSettings = Shader.PropertyToID("_PadikRadialBlur");
            private static readonly int BlitTexture = Shader.PropertyToID("_BlitTexture");
            private static readonly int BlitScaleBias = Shader.PropertyToID("_BlitScaleBias");
            private readonly MaterialPropertyBlock properties = new();
            private Material material;
            private Vector4 settings;

            private sealed class PassData
            {
                public TextureHandle Source;
                public Material Material;
                public MaterialPropertyBlock Properties;
                public Vector4 Settings;
            }

            public RadialBlurPass()
            {
                renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing;
                requiresIntermediateTexture = true;
                profilingSampler = new ProfilingSampler(PassName);
            }

            public void Prepare(Material passMaterial, Vector4 parameters)
            {
                material = passMaterial;
                settings = parameters;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                var resources = frameData.Get<UniversalResourceData>();
                if (resources.isActiveTargetBackBuffer)
                    return;

                TextureHandle source = resources.activeColorTexture;
                var descriptor = renderGraph.GetTextureDesc(source);
                descriptor.name = PassName;
                descriptor.clearBuffer = false;
                TextureHandle destination = renderGraph.CreateTexture(descriptor);

                using (var builder = renderGraph.AddRasterRenderPass<PassData>(PassName, out var data, profilingSampler))
                {
                    data.Source = source;
                    data.Material = material;
                    data.Settings = settings;
                    data.Properties = properties;
                    builder.UseTexture(source, AccessFlags.Read);
                    builder.SetRenderAttachment(destination, 0, AccessFlags.WriteAll);
                    builder.SetRenderFunc(static (PassData data, RasterGraphContext context) =>
                    {
                        data.Properties.SetTexture(BlitTexture, data.Source);
                        data.Properties.SetVector(BlitScaleBias, new Vector4(1f, 1f, 0f, 0f));
                        data.Properties.SetVector(BlurSettings, data.Settings);
                        context.cmd.DrawProcedural(Matrix4x4.identity, data.Material, 0, MeshTopology.Triangles, 3, 1, data.Properties);
                    });
                }

                // The rest of URP reads this result directly, avoiding a second full-screen copy.
                resources.cameraColor = destination;
            }
        }
    }
}
