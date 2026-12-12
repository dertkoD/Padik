using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class KickableProp : MonoBehaviour, IDamageable
    {
        [SerializeField] private Rigidbody body;
        [SerializeField] private CombatConfig config;

        public bool CanReceiveDamage => isActiveAndEnabled && !body.isKinematic;

        public DamageResult ReceiveDamage(in DamageInfo damage)
        {
            if (!CanReceiveDamage || !damage.IsValid || damage.AttackType != AttackType.Kick)
                return DamageResult.Rejected;

            Vector3 direction = body.worldCenterOfMass - damage.AttackerPosition;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
                direction = Vector3.ProjectOnPlane(damage.Direction, Vector3.up);

            body.AddForce(direction.normalized * config.KickObjectImpulse, ForceMode.Impulse);
            return DamageResult.Applied(0f);
        }
    }
}
