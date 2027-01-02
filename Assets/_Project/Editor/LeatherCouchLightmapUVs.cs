using UnityEditor;
using UnityEngine;

namespace Padik.Editor
{
    // The FBX importer merges some of this model's UV0 seams on LOD1–3
    // when Generate Lightmap UVs is enabled. Unwrap the imported meshes instead.
    internal sealed class LeatherCouchLightmapUVs : AssetPostprocessor
    {
        private const string ModelPath =
            "Assets/StylArts/StylizedHouseInterior/HDRP/Art/Meshes/SM_LeatherCouch.fbx";

        private void OnPostprocessModel(GameObject root)
        {
            if (assetPath != ModelPath || ((ModelImporter)assetImporter).generateSecondaryUV)
                return;

            UnwrapParam.SetDefaults(out var settings);
            settings.packMargin = 0.004f;
            foreach (var filter in root.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = filter.sharedMesh;
                if (mesh != null && mesh.name.StartsWith("SM_LeatherCouch_LOD", System.StringComparison.Ordinal))
                    Unwrapping.GenerateSecondaryUVSet(mesh, settings);
            }
        }
    }
}
