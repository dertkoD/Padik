using System;
using System.Collections.Generic;
using Padik.Interaction;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace Padik.Editor
{
    // The default Humanoid settings also serve other scenes. Only this bake uses Gopnik clearance.
    public static class ApartmentNavigationBake
    {
        [MenuItem("Tools/Padik/Bake apartment navigation")]
        public static void Bake()
        {
            Scene scene = SceneManager.GetActiveScene();
            if (Application.isPlaying || scene.path != "Assets/Scenes/MVPScene_EnvironmentAdded.unity")
                throw new InvalidOperationException("Open MVPScene_EnvironmentAdded in Edit Mode first.");

            NavMeshSurface surface = null;
            foreach (var candidate in NavMeshSurface.activeSurfaces)
                if (candidate.gameObject.scene == scene && candidate.name == "NavMeshApartment")
                    surface = candidate;

            if (!surface || !surface.navMeshData || surface.transform.rotation != Quaternion.identity)
                throw new InvalidOperationException("Expected the unrotated NavMeshApartment surface with its saved data.");

            var settings = surface.GetBuildSettings();
            settings.agentHeight = 4.6f;
            settings.agentRadius = 0.82f;
            settings.agentClimb = 0.52f;
            settings.agentSlope = 40f;
            var sources = new List<NavMeshBuildSource>();
            NavMeshBuilder.CollectSources((Transform)null, surface.layerMask, surface.useGeometry,
                surface.defaultArea, new List<NavMeshBuildMarkup>(), sources);

            for (int i = sources.Count - 1; i >= 0; i--)
            {
                var source = sources[i];
                var c = source.component;
                if (!c || c.gameObject.scene != scene || c.transform.root.name == "TrainingApartment" ||
                    c.GetComponent<ApartmentDoor>() || c.GetComponent<NavMeshObstacle>() ||
                    c is CharacterController)
                {
                    sources.RemoveAt(i);
                    continue;
                }

                // Retain collision volumes as obstructions without generating paths on their tops.
                if (IsObstacle(c))
                {
                    source.area = NavMesh.GetAreaFromName("Not Walkable");
                    sources[i] = source;
                }
            }

            foreach (var volume in surface.GetComponentsInChildren<NavMeshModifierVolume>())
            {
                if (!volume.isActiveAndEnabled || !volume.AffectsAgentType(surface.agentTypeID))
                    continue;
                var t = volume.transform;
                sources.Add(new NavMeshBuildSource
                {
                    shape = NavMeshBuildSourceShape.ModifierBox,
                    transform = Matrix4x4.TRS(t.TransformPoint(volume.center), t.rotation, Vector3.one),
                    size = Vector3.Scale(volume.size, t.lossyScale),
                    area = volume.area
                });
            }

            var data = surface.navMeshData;
            surface.RemoveData();
            try
            {
                if (!NavMeshBuilder.UpdateNavMeshData(data, settings, sources, new Bounds(surface.center, surface.size)))
                    throw new InvalidOperationException("Could not update NavMeshApartment.");
                EditorUtility.SetDirty(data);
                AssetDatabase.SaveAssetIfDirty(data);
            }
            finally
            {
                surface.AddData();
            }
        }

        private static bool IsObstacle(Component c)
        {
            string name = c.name;
            if (name.StartsWith("SM_Carpet", StringComparison.Ordinal))
                return false;
            return c.transform.root.name == "Environment" || name.StartsWith("SM_", StringComparison.Ordinal) ||
                name.StartsWith("Roof", StringComparison.Ordinal) || name == "Wall" ||
                name.StartsWith("Wall (", StringComparison.Ordinal) || name.StartsWith("ProBuilder Pillar", StringComparison.Ordinal) ||
                name.StartsWith("ProBuilder Polygon (1)", StringComparison.Ordinal);
        }
    }
}
