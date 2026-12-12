using Padik.Combat;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class BlockChargesHud : MonoBehaviour
    {
        [SerializeField] private PlayerBlock playerBlock;
        [SerializeField] private Image cellPrefab;
        [SerializeField] private Sprite cellSprite;
        [SerializeField] private Color filledColor = new(0.4f, 0.75f, 0.85f, 1f);
        [SerializeField] private Color emptyColor = new(0.17f, 0.22f, 0.26f, 1f);

        private Image[] cells;

        private void OnEnable()
        {
            playerBlock.OnChargesChanged += Render;
            Render(playerBlock.Charges);
        }

        private void Start()
        {
            cells = new Image[playerBlock.MaximumCharges];
            for (int i = 0; i < cells.Length; i++)
            {
                Image cell = Instantiate(cellPrefab, transform, false);
                cell.sprite = cellSprite;
                cell.rectTransform.sizeDelta = new Vector2(20f, 7f);
                cells[i] = cell;
            }

            Render(playerBlock.Charges);
        }

        private void OnDisable() => playerBlock.OnChargesChanged -= Render;

        private void Render(int charges)
        {
            if (cells == null)
                return;

            for (int i = 0; i < cells.Length; i++)
                cells[i].color = i < charges ? filledColor : emptyColor;
        }
    }
}
