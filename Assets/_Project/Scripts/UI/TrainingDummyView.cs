using Padik.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class TrainingDummyView : MonoBehaviour
    {
        [SerializeField] private string title = "Training Dummy";
        [SerializeField] private EnemyHealth health;
        [SerializeField] private TrainingDummyDamageReceiver receiver;
        [SerializeField] private Text label;
        [SerializeField] private EnemySpriteView spriteView;
        [SerializeField] private TrainingAttackProbe attackProbe;
        [SerializeField, Min(0f)] private float hitDuration = 0.24f;
        [SerializeField, Min(0f)] private float attackDuration = 0.18f;

        private DamageResult? previousHit;

        private void Awake()
        {
#if !UNITY_EDITOR && !DEVELOPMENT_BUILD
            gameObject.SetActive(false);
#endif
        }

        private void OnEnable()
        {
            health.OnHealthChanged += HealthChanged;
            health.OnHealthReset += ResetAppearance;
            receiver.OnHitResolved += ShowHit;
            if (attackProbe != null)
            {
                attackProbe.OnAttackWindupChanged += ShowWindup;
                attackProbe.OnTestAttackResolved += ShowAttack;
            }

            spriteView.SetState(health.IsDefeated ? EnemySpriteState.Defeated : EnemySpriteState.Idle);
            RenderLabel();
        }

        private void OnDisable()
        {
            health.OnHealthChanged -= HealthChanged;
            health.OnHealthReset -= ResetAppearance;
            receiver.OnHitResolved -= ShowHit;
            if (attackProbe != null)
            {
                attackProbe.OnAttackWindupChanged -= ShowWindup;
                attackProbe.OnTestAttackResolved -= ShowAttack;
            }
        }

        private void HealthChanged(float current, float max)
        {
            if (health.IsDefeated)
                spriteView.SetState(EnemySpriteState.Defeated);

            RenderLabel();
        }

        private void ResetAppearance()
        {
            previousHit = null;
            spriteView.ResetAppearance();
            RenderLabel();
        }

        private void ShowHit(DamageResult result)
        {
            previousHit = result;
            if (result.Outcome == DamageOutcome.Blocked)
                spriteView.ShowReaction(EnemySpriteState.Blocking, hitDuration);
            else if (result.Outcome == DamageOutcome.Applied)
                spriteView.ShowReaction(EnemySpriteState.Hit, hitDuration);

            RenderLabel();
        }

        private void ShowWindup(bool active)
        {
            if (!health.IsDefeated)
                spriteView.SetState(active ? EnemySpriteState.AttackWindup : EnemySpriteState.Idle);
        }

        private void ShowAttack(DamageResult _) => spriteView.ShowReaction(EnemySpriteState.Attacking, attackDuration);

        private void RenderLabel()
        {
            string status = health.IsDefeated ? "DEFEATED" : previousHit switch
            {
                { Outcome: DamageOutcome.Blocked } => "BLOCKED",
                { Outcome: DamageOutcome.Applied } hit => $"-{hit.AppliedDamage:0.##} HP",
                _ => "READY"
            };
            label.text = $"{title}\n{health.CurrentHealth:0.##} / {health.MaxHealth:0.##} HP   {status}";
        }
    }
}
