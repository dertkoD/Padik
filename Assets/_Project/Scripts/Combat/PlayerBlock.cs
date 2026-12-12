using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class PlayerBlock : MonoBehaviour
    {
        [SerializeField] private CombatConfig config;
        [SerializeField] private Transform facing;

        public bool IsBlocking { get; private set; }

        internal void SetBlocking(bool active) => IsBlocking = active;

        public bool Blocks(in DamageInfo damage) =>
            IsBlocking && BlockDirection.CanBlock(facing, damage, config.FrontalBlockAngle);
    }
}
