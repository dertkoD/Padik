using Padik.Interaction;
using UnityEngine;

namespace Padik.Energy
{
    [DisallowMultipleComponent]
    public sealed class EnergyAutoDrainDebugDisplay : MonoBehaviour
    {
        [SerializeField] private EnergyAutoDrain autoDrain;
        [SerializeField] private MailboxInteractionProbe mailbox;

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private static readonly Rect Panel = new(12f, 78f, 245f, 100f);
        private static readonly Rect Label = new(22f, 86f, 225f, 84f);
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
            }

            GUI.Box(Panel, GUIContent.none);
            GUI.Label(Label, content);
        }
#endif
    }
}
