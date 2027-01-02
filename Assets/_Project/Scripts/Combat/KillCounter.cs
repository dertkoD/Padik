using System;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class KillCounter : MonoBehaviour
    {
        public int Kills { get; private set; }

        public event Action<int> OnKillsChanged;

        private void OnEnable() => EnemyHealth.OnAnyDefeated += CountDefeat;
        private void OnDisable() => EnemyHealth.OnAnyDefeated -= CountDefeat;

        private void CountDefeat(EnemyHealth enemy)
        {
            // EnemyHealth raises this once per life, including each life of a reused target.
            if (enemy.gameObject.scene != gameObject.scene)
                return;

            Kills++;
            OnKillsChanged?.Invoke(Kills);
        }
    }
}
