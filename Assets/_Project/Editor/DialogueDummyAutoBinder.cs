using System.Collections.Generic;
using Padik.Combat;
using Padik.Interaction;
using Padik.Player;
using Padik.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Padik.Editor
{
    [InitializeOnLoad]
    internal static class DialogueDummyAutoBinder
    {
        // Stable across moves and renames of the DialogueDummy prefab.
        private const string PrefabGuid = "4fc4a611011157c46bdfce0fdc881eba";
        private static readonly HashSet<NpcDialogue> Pending = new();

        static DialogueDummyAutoBinder()
        {
            ObjectChangeEvents.changesPublished += OnObjectsChanged;
        }

        private static void OnObjectsChanged(ref ObjectChangeEventStream changes)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            string prefabPath = AssetDatabase.GUIDToAssetPath(PrefabGuid);
            if (string.IsNullOrEmpty(prefabPath))
                return;

            for (int i = 0; i < changes.length; i++)
            {
                if (changes.GetEventType(i) != ObjectChangeKind.CreateGameObjectHierarchy)
                    continue;

                changes.GetCreateGameObjectHierarchyEvent(i, out var created);
                if (!created.scene.IsValid() || EditorSceneManager.IsPreviewScene(created.scene) ||
                    EditorUtility.EntityIdToObject(created.entityId) is not GameObject root)
                    continue;

                foreach (var npc in root.GetComponentsInChildren<NpcDialogue>(true))
                {
                    if (PrefabUtility.GetNearestPrefabInstanceRoot(npc.gameObject) == npc.gameObject &&
                        PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(npc.gameObject) == prefabPath)
                        Pending.Add(npc);
                }
            }

            if (Pending.Count == 0)
                return;

            EditorApplication.delayCall -= BindPending;
            EditorApplication.delayCall += BindPending;
        }

        private static void BindPending()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
            {
                foreach (var npc in Pending)
                {
                    if (npc != null && npc.gameObject.scene.isLoaded)
                        Bind(npc);
                }
            }

            Pending.Clear();
        }

        private static void Bind(NpcDialogue npc)
        {
            var registration = npc.GetComponent<InteractableRegistration>();
            var damage = npc.GetComponent<DamageableRegistration>();
            var billboards = npc.GetComponentsInChildren<BillboardView>(true);
            bool missing = IsEmpty(npc, "panel") || IsEmpty(registration, "registry") || IsEmpty(damage, "registry");

            foreach (var billboard in billboards)
                missing |= IsEmpty(billboard, "targetCamera");

            if (!missing)
                return;

            var scene = npc.gameObject.scene;
            var panel = FindPanel(scene);
            var input = ReadReference<PlayerInputReader>(panel, "gameplayInput");
            var player = input != null && input.gameObject.scene == scene ? input.gameObject : null;
            var interaction = player != null ? player.GetComponent<PlayerInteraction>() : null;
            var registry = ReadReference<InteractionRegistry>(interaction, "registry");
            var camera = ReadReference<Camera>(interaction, "aimCamera");
            var damageRegistry = player != null ? player.GetComponent<DamageableRegistry>() : null;

            if (panel == null || registry == null || registry.gameObject.scene != scene ||
                camera == null || camera.gameObject.scene != scene || (damage != null && damageRegistry == null))
            {
                Debug.LogWarning("DialogueDummy could not auto-bind. The scene needs one active DialoguePanel and its configured player, registries and camera.", npc);
                return;
            }

            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Bind DialogueDummy");
            Fill(npc, "panel", panel);
            Fill(registration, "registry", registry);
            Fill(damage, "registry", damageRegistry);

            foreach (var billboard in billboards)
                Fill(billboard, "targetCamera", camera.transform);

            Undo.CollapseUndoOperations(group);
        }

        private static DialoguePanel FindPanel(Scene scene)
        {
            DialoguePanel match = null;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var panel in root.GetComponentsInChildren<DialoguePanel>())
                {
                    if (!panel.enabled)
                        continue;
                    if (match != null)
                        return null;

                    match = panel;
                }
            }

            return match;
        }

        private static T ReadReference<T>(Component owner, string field) where T : Object
        {
            return owner == null ? null : new SerializedObject(owner).FindProperty(field)?.objectReferenceValue as T;
        }

        private static bool IsEmpty(Component owner, string field)
        {
            if (owner == null)
                return false;

            var property = new SerializedObject(owner).FindProperty(field);
            return property != null && property.objectReferenceValue == null;
        }

        private static void Fill(Component owner, string field, Object value)
        {
            if (owner == null)
                return;

            var data = new SerializedObject(owner);
            var property = data.FindProperty(field);
            if (property == null || property.objectReferenceValue != null)
                return;

            property.objectReferenceValue = value;
            data.ApplyModifiedProperties();
            PrefabUtility.RecordPrefabInstancePropertyModifications(owner);
        }
    }
}
