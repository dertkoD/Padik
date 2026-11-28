using Padik.Energy;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class PlayerBlock : MonoBehaviour
    {
        [SerializeField] private CombatConfig config;
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private Transform facing;

        public bool IsBlocking { get; private set; }

        internal void SetBlocking(bool active) => IsBlocking = active && !energy.IsDepleted;

        internal void Tick(float deltaTime)
        {
            if (IsBlocking)
                energy.Drain(config.BlockEnergyPerSecond * deltaTime);
        }

        public bool Blocks(in DamageInfo damage) =>
            IsBlocking && !energy.IsDepleted && BlockDirection.CanBlock(facing, damage, config.FrontalBlockAngle);
    }
}
