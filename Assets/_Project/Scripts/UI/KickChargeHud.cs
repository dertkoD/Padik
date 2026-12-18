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

        private void OnEnable()
        {
            combat.OnStateChanged += OnCombatStateChanged;
            fill.fillAmount = combat.ChargeProgress;
        }

        private void OnDisable()
        {
            combat.OnStateChanged -= OnCombatStateChanged;
            fill.fillAmount = 0f;
        }

        private void LateUpdate()
        {
            if (combat.State is CombatState.Charging or CombatState.BottleCharging)
                fill.fillAmount = combat.ChargeProgress;
        }

        private void OnCombatStateChanged(CombatState state)
        {
            if (state is not (CombatState.Charging or CombatState.BottleCharging))
                fill.fillAmount = 0f;
        }
    }
}
