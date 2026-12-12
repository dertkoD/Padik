using System;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class PlayerBlock : MonoBehaviour
    {
        [SerializeField] private CombatConfig config;
        [SerializeField] private Transform facing;

        private int spentCharges;

        public bool IsBlocking { get; private set; }
        public int MaximumCharges => config.MaximumBlockCharges;
        public int Charges => Mathf.Max(0, MaximumCharges - spentCharges);

        public event Action<int> OnChargesChanged;
        public event Action OnBlockBroken;

        internal void SetBlocking(bool active) => IsBlocking = active;

        internal bool TryBlock(in DamageInfo damage)
        {
            if (!IsBlocking || !BlockDirection.CanBlock(facing, damage, config.FrontalBlockAngle))
                return false;

            if (Charges == 0)
            {
                IsBlocking = false;
                OnBlockBroken?.Invoke();
                return false;
            }

            spentCharges++;
            OnChargesChanged?.Invoke(Charges);
            return true;
        }

        internal void RestoreCharges()
        {
            if (spentCharges == 0)
                return;

            spentCharges = 0;
            OnChargesChanged?.Invoke(Charges);
        }
    }
}
