using Padik.Combat;
using UnityEngine;

namespace Padik.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyAttack : MonoBehaviour
    {
        [SerializeField] private EnemyConfig config;
        [SerializeField] private EnemyHealth health;
        [SerializeField] private Transform attackOrigin;
        [SerializeField] private EnemyDetection detection;

        private Transform source;
        private float arcCosine;

        private void Awake()
        {
            source = transform;
            arcCosine = Mathf.Cos(config.AttackArc * 0.5f * Mathf.Deg2Rad);
        }

        public DamageResult Execute(EnemyTarget target, Vector3 committedDirection)
        {
            if (health.IsDefeated || target == null || !target.IsAvailable)
                return DamageResult.Rejected;

            Vector3 origin = attackOrigin.position;
            Vector3 horizontal = target.AimPosition - origin;
            horizontal.y = 0f;
            if (horizontal.sqrMagnitude > config.AttackRange * config.AttackRange
                || (horizontal.sqrMagnitude > 0.000001f && Vector3.Dot(horizontal.normalized, committedDirection) < arcCosine)
                || !detection.TrySee(origin, target, out var hit))
                return DamageResult.Rejected;

            return target.DamageReceiver.ReceiveDamage(new DamageInfo(config.AttackDamage, AttackType.Light, origin,
                hit.point, (hit.point - origin).normalized, false, source));
        }

        private void OnDrawGizmosSelected()
        {
            if (config == null || attackOrigin == null)
                return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(attackOrigin.position, config.AttackRange);
        }
    }
}
