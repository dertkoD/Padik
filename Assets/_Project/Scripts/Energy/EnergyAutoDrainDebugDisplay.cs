using Padik.Deathzone;
using Padik.Enemies;
using Padik.Interaction;
using Padik.Safezones;
using UnityEngine;

namespace Padik.Energy
{
    [DisallowMultipleComponent]
    public sealed class EnergyAutoDrainDebugDisplay : MonoBehaviour
    {
        [SerializeField] private EnergyAutoDrain autoDrain;
        [SerializeField] private MailboxInteractionProbe mailbox;
        [SerializeField] private DeathzoneController deathzone;
        [SerializeField] private PlayerSafezone safezone;
        [SerializeField] private EnemyGroup enemyGroup;
        [SerializeField] private EnemyGroup secondaryEnemyGroup;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private static readonly Rect Panel = new(12f, 78f, 245f, 194f);
        private static readonly Rect Label = new(22f, 86f, 225f, 178f);
        private static readonly Rect GroupPanel = new(12f, 78f, 245f, 254f);
        private static readonly Rect GroupLabel = new(22f, 86f, 225f, 238f);
        private readonly GUIContent content = new();
        private double nextRefresh;

        private void OnEnable() => nextRefresh = 0d;

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint)
                return;

            double now = Time.unscaledTimeAsDouble;
            if (now >= nextRefresh)
            {
                nextRefresh = now + 0.2d;
                bool enabled = autoDrain.IsAutoDrainEnabled;
                string nextDrain = enabled
                    ? $"{autoDrain.SecondsUntilNextDrain:F1} s{(Time.timeScale == 0f ? " (paused)" : "")}"
                    : "—";
                content.text = $"Auto drain: {enabled}\nDrain amount: {autoDrain.DrainAmount:0.##}"
                    + $"\nDrain interval: {autoDrain.DrainInterval:0.##} s\nNext drain: {nextDrain}";
                if (mailbox != null)
                    content.text += $"\nMailbox searches: {mailbox.InteractionCount}";
                if (deathzone != null)
                    content.text += $"\nDeathzone active: {deathzone.IsActive}\nCurrent checkpoint: {deathzone.CurrentCheckpoint}"
                        + $"\nHighest checkpoint reached: {deathzone.HighestCheckpointReached}";
                if (safezone != null)
                    content.text += $"\nInside Safezone: {safezone.IsInside}\nSafezone active: {safezone.HasActiveZone}"
                        + $"\nAuto drain protected: {safezone.IsAutoDrainProtected}";
                if (enemyGroup != null)
                    content.text += FormatGroup(enemyGroup);
                if (secondaryEnemyGroup != null)
                    content.text += FormatGroup(secondaryEnemyGroup);
            }

            bool showsGroups = enemyGroup != null || secondaryEnemyGroup != null;
            GUI.Box(showsGroups ? GroupPanel : Panel, GUIContent.none);
            GUI.Label(showsGroups ? GroupLabel : Label, content);
        }

        private static string FormatGroup(EnemyGroup group)
        {
            group.GetMemberCounts(out int alive, out int waiting);
            return $"\n{group.name}\nAttacking: {group.ActiveAttackers}/{group.MaximumActiveAttackers}  Waiting: {waiting}  Alive: {alive}";
        }
#endif
    }
}
