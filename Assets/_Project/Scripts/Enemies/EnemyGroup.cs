using System;
using UnityEngine;

namespace Padik.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyGroup : MonoBehaviour
    {
        [SerializeField] private EnemyGroupConfig config;
        [SerializeField] private EnemyStateMachine[] members = Array.Empty<EnemyStateMachine>();

        private EnemyStateMachine[] roster;
        private int memberCount;

        public EnemyGroupConfig Config => config;
        public int MaximumActiveAttackers => Mathf.Max(1, config.MaximumActiveAttackers);
        public int ActiveAttackers { get; private set; }

        private void Awake()
        {
            roster = new EnemyStateMachine[members.Length];
            foreach (EnemyStateMachine member in members)
                if (member != null && member.TryJoinGroup(this))
                    roster[memberCount++] = member;
        }

        private void OnEnable() => RefreshAttackSlots();
        private void OnDisable() => RefreshAttackSlots();

        internal void AlertAllies(EnemyStateMachine source, EnemyTarget target)
        {
            if (!isActiveAndEnabled || !config.ShareAggression)
                return;

            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine member = roster[i];
                if (member != source && member.IsAlive)
                    member.AcceptGroupAlert(target);
            }
        }

        internal void RefreshAttackSlots()
        {
            if (roster == null)
                return;

            int maximum = isActiveAndEnabled ? MaximumActiveAttackers : 0;
            int assigned = 0;
            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine member = roster[i];
                if (member == null || !member.HasAttackSlot)
                    continue;

                if (assigned < maximum && member.CanHoldAttackSlot)
                    assigned++;
                else
                    member.SetAttackSlot(false);
            }

            for (int i = 0; i < memberCount && assigned < maximum; i++)
            {
                EnemyStateMachine member = roster[i];
                if (member == null || member.HasAttackSlot || !member.CanHoldAttackSlot)
                    continue;

                member.SetAttackSlot(true);
                assigned++;
            }

            ActiveAttackers = assigned;
        }

        public void GetMemberCounts(out int alive, out int waiting)
        {
            alive = waiting = 0;
            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine member = roster[i];
                if (member == null || !member.IsAlive)
                    continue;

                alive++;
                if (member.State == EnemyState.WaitingForAttack)
                    waiting++;
            }
        }

        internal Vector3 GetWaitingPosition(EnemyStateMachine waiting, Vector3 target, Vector3 position, Vector3 spawn)
        {
            Vector3 lane = position - target;
            lane.y = 0f;
            if (lane.sqrMagnitude < 0.001f)
            {
                lane = spawn - target;
                lane.y = 0f;
            }

            Vector3 direction = lane.normalized;
            float distance = config.WaitingDistance;
            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine member = roster[i];
                if (member == null || member == waiting || !member.HasAttackSlot)
                    continue;

                Vector3 attacker = member.Movement.Position - target;
                float projection = Vector3.Dot(attacker, direction);
                if (projection > 0f)
                    distance = Mathf.Max(distance, projection + config.MinimumEnemySeparation);
            }

            return target + direction * distance;
        }

        internal Vector3 SeparateStep(EnemyMovement mover, Vector3 start, Vector3 step)
        {
            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine member = roster[i];
                if (member == null || !member.IsAlive || member.Movement == mover)
                    continue;

                EnemyMovement other = member.Movement;
                Vector3 offset = start - other.Position;
                if (Mathf.Abs(offset.y) >= Mathf.Max(mover.BodyHeight, other.BodyHeight))
                    continue;

                offset.y = 0f;
                float square = offset.sqrMagnitude;
                float approach = Vector3.Dot(offset, step);
                if (approach >= 0f || square < 0.0001f)
                    continue;

                float spacing = Mathf.Max(config.MinimumEnemySeparation, mover.BodyRadius + other.BodyRadius);
                float closest = Mathf.Min(1f, -approach / step.sqrMagnitude);
                if ((offset + step * closest).sqrMagnitude < spacing * spacing)
                    step -= offset * (approach / square);
            }

            return step;
        }
        
        internal int GetWaitingSide(EnemyStateMachine waiting)
        {
            int side = 1;

            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine member = roster[i];
                if (member == waiting)
                    break;

                if (member != null && member.IsAlive && member.IsHostile && !member.HasAttackSlot)
                    side = -side;
            }

            return side;
        }
    }
}
