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
        [SerializeField] private Text debugLabel;

        private DamageResult? incomingHit;

        private void OnEnable()
        {
            combat.OnStateChanged += ChangeState;
            combat.OnAttackResolved += ResolveAttack;
            combat.OnCombatReset += ResetHistory;
            damageReceiver.OnDamageReceived += ShowIncoming;
            ChangeState(combat.State);
        }

        private void OnDisable()
        {
            combat.OnStateChanged -= ChangeState;
            combat.OnAttackResolved -= ResolveAttack;
            combat.OnCombatReset -= ResetHistory;
            damageReceiver.OnDamageReceived -= ShowIncoming;
        }

        private void ChangeState(CombatState state) => RenderDebug();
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
            string state = combat.State is CombatState.Charging or CombatState.BottleCharging ? "Idle" : combat.State.ToString();
            debugLabel.text = $"Combat {state}\nBlock {(combat.State == CombatState.Blocking ? "On" : "Off")}\n"
                + $"Last attack {last}\nIncoming {incoming}";
        }
    }
}
