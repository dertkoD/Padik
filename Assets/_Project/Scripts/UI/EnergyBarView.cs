using Padik.Energy;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class EnergyBarView : MonoBehaviour
    {
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private RectTransform fill;
        [SerializeField] private Text valueLabel;

        private int displayedCurrent = -1;
        private int displayedMaximum = -1;

        private void OnEnable()
        {
            energy.OnEnergyChanged += Render;
            energy.OnRunStarted += RenderCurrentEnergy;
            RenderCurrentEnergy();
        }

        private void OnDisable()
        {
            energy.OnEnergyChanged -= Render;
            energy.OnRunStarted -= RenderCurrentEnergy;
        }

        private void RenderCurrentEnergy()
        {
            Render(energy.CurrentEnergy, energy.MaxEnergy);
        }

        private void Render(float current, float maximum)
        {
            fill.anchorMax = new Vector2(current / maximum, 1f);

            int shownCurrent = Mathf.CeilToInt(current);
            int shownMaximum = Mathf.CeilToInt(maximum);
            if (shownCurrent == displayedCurrent && shownMaximum == displayedMaximum)
                return;

            displayedCurrent = shownCurrent;
            displayedMaximum = shownMaximum;
            valueLabel.text = $"{shownCurrent} / {shownMaximum}";
        }
    }
}
