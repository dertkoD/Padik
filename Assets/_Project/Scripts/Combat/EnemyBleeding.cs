using System;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class EnemyBleeding : MonoBehaviour
    {
        [SerializeField] private EnemyHealth health;

        private BleedConfig active;
        private double nextTick;
        private double endsAt;
        private Vector3 localContact;

        private void OnEnable()
        {
            health.OnDefeated += Clear;
            health.OnHealthReset += Clear;
        }

        private void OnDisable()
        {
            health.OnDefeated -= Clear;
            health.OnHealthReset -= Clear;
            active = null;
        }

        internal void Apply(BleedConfig config, Vector3 hitPoint)
        {
            if (!config.IsValid || !health.CanReceiveDamage)
                return;

            double now = Time.timeAsDouble;
            if (active == null)
            {
                active = config;
                nextTick = now + config.TickInterval;
                endsAt = now + config.Duration;
                enabled = true;
            }
            else
            {
                // Refresh the lifetime without replacing the running effect or moving its next tick.
                endsAt = Math.Max(endsAt, now + config.Duration);
            }

            localContact = transform.InverseTransformPoint(hitPoint);
        }

        private void Update()
        {
            if (active == null || !health.CanReceiveDamage)
            {
                Clear();
                return;
            }

            double now = Time.timeAsDouble;
            // Include a tick exactly at the end of the effect.
            double tickLimit = Math.Min(now, endsAt) + 0.000001d;
            while (nextTick <= tickLimit)
            {
                Vector3 hitPoint = transform.TransformPoint(localContact);
                nextTick += active.TickInterval;
                health.ReceiveDamage(new DamageInfo(active.DamagePerTick, AttackType.BleedTick, hitPoint,
                    hitPoint, Vector3.up, true, bleeding: active));

                if (!isActiveAndEnabled)
                    return;
            }

            if (now >= endsAt)
                Clear();
        }

        private void Clear() => enabled = false;
    }
}
