using Padik.Combat;
using Padik.Enemies;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class EnemyStatusView : MonoBehaviour
    {
        [SerializeField] private EnemyConfig config;
        [SerializeField] private EnemyStateMachine enemy;
        [SerializeField] private EnemyDetection detection;
        [SerializeField] private EnemyHealth health;
        [SerializeField] private EnemySpriteView appearance;
        [SerializeField] private RectTransform display;
        [SerializeField] private Text healthLabel;
        [SerializeField] private bool showDiagnostics = true;
        [SerializeField, Min(0f)] private float defeatedDisplayHeight = 1.5f;

        private int displayedDistance = -1;
        private bool displayedSight;
        private Vector3 normalDisplayPosition;

        private void Awake() => normalDisplayPosition = display.anchoredPosition3D;

        private void OnEnable()
        {
            enemy.OnStateChanged += ShowState;
            enemy.OnPerceptionSampled += UpdatePerception;
            enemy.OnAttackSlotChanged += RenderLabel;
            health.OnHealthChanged += UpdateHealth;
            health.OnDamageApplied += FlashHit;
            ShowState(enemy.State);
        }

        private void OnDisable()
        {
            enemy.OnStateChanged -= ShowState;
            enemy.OnPerceptionSampled -= UpdatePerception;
            enemy.OnAttackSlotChanged -= RenderLabel;
            health.OnHealthChanged -= UpdateHealth;
            health.OnDamageApplied -= FlashHit;
        }

        private void ShowState(EnemyState state)
        {
            appearance.SetState(state switch
            {
                EnemyState.Alert => EnemySpriteState.Alert,
                EnemyState.Chase => EnemySpriteState.Moving,
                EnemyState.AttackWindup => EnemySpriteState.AttackWindup,
                EnemyState.AttackLunge or EnemyState.Attack => EnemySpriteState.Attacking,
                EnemyState.Recovery => EnemySpriteState.Recovery,
                EnemyState.HitReaction => EnemySpriteState.Hit,
                EnemyState.Stunned => EnemySpriteState.Stunned,
                EnemyState.Defeated => EnemySpriteState.Defeated,
                EnemyState.WaitingForAttack => EnemySpriteState.WaitingForAttack,
                _ => EnemySpriteState.Idle
            }, enemy.Group != null ? enemy.Group.Config.WaitingColor : default);
            /*Vector3 position = normalDisplayPosition;
            if (state == EnemyState.Defeated)
                position.y = defeatedDisplayHeight;
            display.anchoredPosition3D = position;*/
            display.gameObject.SetActive(state != EnemyState.Defeated);
            RenderLabel();
        }

        private void FlashHit(DamageInfo _) 
        {
            if (!health.IsDefeated && enemy.State is not (EnemyState.HitReaction or EnemyState.Stunned))
                appearance.ShowReaction(EnemySpriteState.Hit, config.HitReactionDuration);
        }

        private void UpdateHealth(float current, float max) => RenderLabel();

        private void UpdatePerception()
        {
            if (showDiagnostics && (displayedSight != detection.IsVisible || displayedDistance != Mathf.RoundToInt(enemy.TargetDistance)))
                RenderLabel();
        }

        private void RenderLabel()
        {
            displayedSight = detection.IsVisible;
            displayedDistance = showDiagnostics ? Mathf.RoundToInt(enemy.TargetDistance) : 0;
            string label = showDiagnostics
                ? $"Gopnik  {health.CurrentHealth:0.#}/{health.MaxHealth:0.#} HP\n{enemy.State}  {displayedDistance}m  LOS {(displayedSight ? "Yes" : "No")}"
                : $"Gopnik  {health.CurrentHealth:0.#}/{health.MaxHealth:0.#} HP";
            if (showDiagnostics && enemy.Group != null)
                label += $"\n{enemy.Group.name}\nHas attack slot: {enemy.HasAttackSlot}";
            healthLabel.text = label;
        }
    }
}
