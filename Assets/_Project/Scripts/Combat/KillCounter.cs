using System;
using System.Collections.Generic;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class KillCounter : MonoBehaviour
    {
        private readonly HashSet<EnemyHealth> defeated = new();

        public int Kills => defeated.Count;

        public event Action<int> OnKillsChanged;

        private void OnEnable() => EnemyHealth.OnAnyDefeated += CountDefeat;
        private void OnDisable() => EnemyHealth.OnAnyDefeated -= CountDefeat;

        private void CountDefeat(EnemyHealth enemy)
        {
            if (enemy.gameObject.scene == gameObject.scene && defeated.Add(enemy))
                OnKillsChanged?.Invoke(Kills);
        }
    }
}
