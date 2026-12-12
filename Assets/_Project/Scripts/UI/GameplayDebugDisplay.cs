using Padik.Enemies;
using Padik.Interaction;
using System.Text;
using UnityEngine;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class GameplayDebugDisplay : MonoBehaviour
    {
        [SerializeField] private MailboxInteractionProbe mailbox;
        [SerializeField] private EnemyGroup enemyGroup;
        [SerializeField] private EnemyGroup secondaryEnemyGroup;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private static readonly Rect Panel = new(12f, 78f, 245f, 126f);
        private static readonly Rect Label = new(22f, 86f, 225f, 110f);
        private readonly GUIContent content = new();
        private readonly StringBuilder text = new(160);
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
                text.Clear();
                if (mailbox != null)
                    text.Append("Mailbox searches: ").Append(mailbox.InteractionCount).AppendLine();
                AppendGroup(enemyGroup);
                AppendGroup(secondaryEnemyGroup);
                content.text = text.ToString();
            }

            if (content.text.Length == 0)
                return;

            GUI.Box(Panel, GUIContent.none);
            GUI.Label(Label, content);
        }

        private void AppendGroup(EnemyGroup group)
        {
            if (group == null)
                return;

            group.GetMemberCounts(out int alive, out int waiting);
            text.AppendLine(group.name);
            text.Append("Attacking: ").Append(group.ActiveAttackers).Append('/').Append(group.MaximumActiveAttackers)
                .Append("  Waiting: ").Append(waiting).Append("  Alive: ").Append(alive).AppendLine();
        }
#endif
    }
}
