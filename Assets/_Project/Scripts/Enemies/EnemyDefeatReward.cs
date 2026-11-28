using Padik.Combat;
using Padik.Energy;
using UnityEngine;

namespace Padik.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyDefeatReward : MonoBehaviour
    {
        [SerializeField] private EnemyConfig config;
        [SerializeField] private EnemyHealth health;
        [SerializeField] private EnemyTarget player;
        [SerializeField] private PlayerEnergy recipient;

        private bool creditedToPlayer;
        private bool issued;

        private void OnEnable()
        {
            health.OnDamageApplied += RecordDefeatSource;
            health.OnDefeated += Award;
            health.OnHealthReset += ResetReward;
        }

        private void OnDisable()
        {
            health.OnDamageApplied -= RecordDefeatSource;
            health.OnDefeated -= Award;
            health.OnHealthReset -= ResetReward;
        }

        private void RecordDefeatSource(DamageInfo damage)
        {
            if (health.IsDefeated)
                creditedToPlayer = player != null && damage.Source == player.Identity;
        }

        private void Award()
        {
            if (issued || !creditedToPlayer || recipient == null)
                return;

            issued = true;
            recipient.Restore(config.EnergyReward);
        }

        private void ResetReward() => issued = creditedToPlayer = false;
    }
}
