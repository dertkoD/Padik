using UnityEngine;

namespace Padik.Combat
{
    internal static class BlockDirection
    {
        public static bool CanBlock(Transform facing, in DamageInfo damage, float angle)
        {
            if (damage.BypassesBlock || damage.AttackType is AttackType.Heavy or AttackType.Kick)
                return false;

            Vector3 towardAttacker = damage.AttackerPosition - facing.position;
            towardAttacker.y = 0f;
            if (towardAttacker.sqrMagnitude < 0.0001f)
            {
                towardAttacker = -damage.Direction;
                towardAttacker.y = 0f;
            }

            if (towardAttacker.sqrMagnitude < 0.0001f)
                return false;

            Vector3 forward = facing.forward;
            forward.y = 0f;
            float frontalDot = Mathf.Cos(angle * 0.5f * Mathf.Deg2Rad);
            return Vector3.Dot(forward.normalized, towardAttacker.normalized) >= frontalDot;
        }
    }
}
