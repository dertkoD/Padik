using Padik.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class CombatHudView : MonoBehaviour
    {
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private PlayerDamageReceiver damageReceiver;
        [SerializeField] private GameObject chargePanel;
        [SerializeField] private RectTransform chargeFill;
        [SerializeField] private Text chargeLabel;
        [SerializeField] private Text debugLabel;

        private DamageResult? incomingHit;

        private void OnEnable()
        {
            combat.OnStateChanged += ChangeState;
            combat.OnChargeProgress += ChangeProgress;
            combat.OnHeavyAttackReady += ShowReady;
            combat.OnAttackResolved += ResolveAttack;
            combat.OnCombatReset += ResetHistory;
            damageReceiver.OnDamageReceived += ShowIncoming;
            ChangeState(combat.State);
        }

        private void OnDisable()
        {
            combat.OnStateChanged -= ChangeState;
            combat.OnChargeProgress -= ChangeProgress;
            combat.OnHeavyAttackReady -= ShowReady;
            combat.OnAttackResolved -= ResolveAttack;
            combat.OnCombatReset -= ResetHistory;
            damageReceiver.OnDamageReceived -= ShowIncoming;
            chargePanel.SetActive(false);
        }

        private void ChangeState(CombatState state)
        {
            bool charging = state == CombatState.Charging;
            chargePanel.SetActive(charging);
            if (charging)
            {
                ChangeProgress(combat.ChargeProgress);
                chargeLabel.text = combat.ChargeProgress >= 1f ? "Heavy ready" : "Charging";
            }
            RenderDebug();
        }

        private void ChangeProgress(float progress) => chargeFill.anchorMax = new Vector2(progress, 1f);
        private void ShowReady() => chargeLabel.text = "Heavy ready";
        private void ResolveAttack(AttackReport report) => RenderDebug();

        private void ShowIncoming(DamageInfo damage, DamageResult result)
        {
            incomingHit = result;
            RenderDebug();
        }

        private void ResetHistory()
        {
            incomingHit = null;
            RenderDebug();
        }

        private void RenderDebug()
        {
            if (debugLabel == null || !debugLabel.gameObject.activeInHierarchy)
                return;

            string last = combat.LastAttack is { } attack
                ? $"{attack.Type} / {attack.Outcome} / {attack.AppliedDamage:0.##}"
                : "—";
            string incoming = incomingHit is { } hit
                ? $"{hit.Outcome} / {hit.AppliedDamage:0.##}"
                : "—";
            debugLabel.text = $"Combat {combat.State}\nBlock {(combat.State == CombatState.Blocking ? "On" : "Off")}\n"
                + $"Last attack {last}\nIncoming {incoming}";
        }
    }
}
