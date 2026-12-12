using Padik.Health;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class HealthHud : MonoBehaviour
    {
        [SerializeField] private PlayerHealth health;
        [SerializeField] private RectTransform row;
        [SerializeField] private Image cellPrefab;
        [SerializeField] private Color filledColor = new(0.85f, 0.12f, 0.14f, 1f);
        [SerializeField] private Color emptyColor = new(0.17f, 0.12f, 0.13f, 1f);

        private Image[] cells;

        private void OnEnable()
        {
            health.OnHealthChanged += Render;
            if (cells != null)
                Render(health.CurrentHealth, health.MaxHealth);
        }

        private void Start()
        {
            cells = new Image[health.MaxHealth];
            for (int i = 0; i < cells.Length; i++)
                cells[i] = Instantiate(cellPrefab, row, false);

            Render(health.CurrentHealth, health.MaxHealth);
        }

        private void OnDisable() => health.OnHealthChanged -= Render;

        private void Render(int current, int maximum)
        {
            if (cells == null)
                return;

            for (int i = 0; i < maximum; i++)
                cells[i].color = i < current ? filledColor : emptyColor;
        }
    }
}
