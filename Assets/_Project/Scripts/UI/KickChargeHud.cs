using Padik.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class KickChargeHud : MonoBehaviour
    {
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private Image fill;
        [SerializeField] private Image kickCooldownFill;

        private void OnEnable()
        {
            combat.OnStateChanged += OnCombatStateChanged;
            combat.OnAttackExecuted += OnAttackExecuted;
            combat.OnCombatReset += UpdateKickCooldown;
            fill.fillAmount = combat.ChargeProgress;
            UpdateKickCooldown();
        }

        private void OnDisable()
        {
            combat.OnStateChanged -= OnCombatStateChanged;
            combat.OnAttackExecuted -= OnAttackExecuted;
            combat.OnCombatReset -= UpdateKickCooldown;
            fill.fillAmount = 0f;
        }

        private void LateUpdate()
        {
            if (combat.State is CombatState.Charging or CombatState.WeaponCharging)
                fill.fillAmount = combat.ChargeProgress;
            if (kickCooldownFill != null && kickCooldownFill.fillAmount < 1f)
                UpdateKickCooldown();
        }

        private void OnAttackExecuted(AttackType attackType, PunchHand hand)
        {
            if (attackType == AttackType.Kick)
                UpdateKickCooldown();
        }

        private void UpdateKickCooldown()
        {
            if (kickCooldownFill != null)
                kickCooldownFill.fillAmount = combat.KickCooldownProgress;
        }

        private void OnCombatStateChanged(CombatState state)
        {
            if (state is not (CombatState.Charging or CombatState.WeaponCharging))
                fill.fillAmount = 0f;
        }
    }
}
