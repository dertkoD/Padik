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
            fill.fillAmount = combat.KickChargeProgress;
        }

        private void OnDisable()
        {
            combat.OnStateChanged -= OnCombatStateChanged;
            fill.fillAmount = 0f;
        }

        private void LateUpdate()
        {
            if (combat.State == CombatState.Charging)
                fill.fillAmount = combat.KickChargeProgress;
        }

        private void OnCombatStateChanged(CombatState state)
        {
            if (state != CombatState.Charging)
                fill.fillAmount = 0f;
        }
    }
}
