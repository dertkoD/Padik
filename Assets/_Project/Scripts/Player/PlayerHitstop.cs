using Padik.Combat;
using Padik.Health;
using UnityEngine;

namespace Padik.Player
{
    [DefaultExecutionOrder(-20)]
    [DisallowMultipleComponent]
    public sealed class PlayerHitstop : MonoBehaviour
    {
        [SerializeField] private PlayerGameFeelConfig config;
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private PlayerHealth health;

        private bool active;
        private float previousScale;
        private float appliedScale;
        private double endsAt;

        private void OnEnable()
        {
            combat.OnAttackResolved += OnAttackResolved;
            health.OnDied += Stop;
        }

        private void OnDisable()
        {
            combat.OnAttackResolved -= OnAttackResolved;
            health.OnDied -= Stop;
            Stop();
        }

        private void Update()
        {
            if (active && (!config.HitstopEnabled || Time.timeScale != appliedScale || Time.realtimeSinceStartupAsDouble >= endsAt))
                Stop();
        }

        private void OnAttackResolved(AttackReport hit)
        {
            if (active || !config.HitstopEnabled || health.IsDead || !hit.HitEnemy || hit.Outcome != AttackOutcome.Hit)
                return;

            float duration = hit.Type switch
            {
                AttackType.Light or AttackType.KnifeMelee => config.LightHitstopDuration,
                AttackType.Kick => config.KickHitstopDuration,
                AttackType.Uppercut => config.UppercutHitstopDuration,
                AttackType.WeaponMelee => config.BottleHitstopDuration,
                _ => 0f
            };

            float scale = config.HitstopTimeScale;
            if (duration <= 0f || scale <= 0f || Time.timeScale <= scale)
                return;

            previousScale = Time.timeScale;
            appliedScale = scale;
            endsAt = Time.realtimeSinceStartupAsDouble + duration;
            active = true;
            Time.timeScale = appliedScale;
        }

        private void Stop()
        {
            if (!active)
                return;

            active = false;
            // Another owner may have paused or rescaled the game during the hit.
            if (Time.timeScale == appliedScale)
                Time.timeScale = previousScale;
        }
    }
}
