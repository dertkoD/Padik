using Padik.Interaction;
using UnityEngine;

namespace Padik.Energy
{
    [DisallowMultipleComponent]
    public sealed class StairEnergyDebugDisplay : MonoBehaviour
    {
        [SerializeField] private StairEnergyConsumer consumer;
        [SerializeField] private MailboxInteractionProbe mailbox;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private static readonly Rect Panel = new(12f, 78f, 245f, 80f);
        private static readonly Rect Label = new(22f, 86f, 225f, 66f);
        private readonly GUIContent content = new();
        private float nextRefresh;

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint)
                return;

            if (Time.unscaledTime >= nextRefresh)
            {
                nextRefresh = Time.unscaledTime + 0.2f;
                content.text = $"Stair zone: {(consumer.IsInsideStairZone ? "Yes" : "No")}\n"
                    + $"Consuming: {(consumer.IsConsuming ? "Yes" : "No")}\n"
                    + $"Stair rate: {consumer.EnergyPerSecond:F1} / s";
                if (mailbox != null)
                    content.text += $"\nMailbox searches: {mailbox.InteractionCount}";
            }

            GUI.Box(Panel, GUIContent.none);
            GUI.Label(Label, content);
        }
#endif
    }
}
