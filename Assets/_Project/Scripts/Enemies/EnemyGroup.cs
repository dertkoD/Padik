using System;
using UnityEngine;

namespace Padik.Enemies
{
    [DisallowMultipleComponent]
    public sealed class EnemyGroup : MonoBehaviour
    {
        [SerializeField] private EnemyGroupConfig config;
        [SerializeField] private EnemyStateMachine[] members = Array.Empty<EnemyStateMachine>();

        private struct Member
        {
            public EnemyStateMachine Agent;
            public Vector3 Approach;
            public Vector3 Sidestep;
            public bool SideClear;
            public double NextSideCheck;
        }

        private Member[] roster;
        private int memberCount;

        public EnemyGroupConfig Config => config;
        public int MaximumActiveAttackers => Mathf.Max(1, config.MaximumActiveAttackers);
        public int ActiveAttackers { get; private set; }

        private void Awake()
        {
            roster = new Member[members.Length];
            foreach (EnemyStateMachine member in members)
                if (member != null && member.TryJoinGroup(this))
                    roster[memberCount++].Agent = member;
        }

        private void OnEnable() => RefreshAttackSlots();
        private void OnDisable() => RefreshAttackSlots();

        internal void AlertAllies(EnemyStateMachine source, EnemyTarget target)
        {
            if (!isActiveAndEnabled || !config.ShareAggression)
                return;

            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine member = roster[i].Agent;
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
                EnemyStateMachine member = roster[i].Agent;
                if (member == null || !member.HasAttackSlot)
                    continue;

                if (assigned < maximum && member.CanHoldAttackSlot)
                    assigned++;
                else
                    member.SetAttackSlot(false);
            }

            for (int i = 0; i < memberCount && assigned < maximum; i++)
            {
                EnemyStateMachine member = roster[i].Agent;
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
                EnemyStateMachine member = roster[i].Agent;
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
                EnemyStateMachine member = roster[i].Agent;
                if (member == null || member == waiting || !member.HasAttackSlot)
                    continue;

                Vector3 attacker = member.Movement.Position - target;
                float projection = Vector3.Dot(attacker, direction);
                if (projection > 0f)
                    distance = Mathf.Max(distance, projection + config.MinimumEnemySeparation);
            }

            return target + direction * distance;
        }

        internal Vector3 SeparateStep(EnemyMovement mover, Vector3 start, Vector3 step, float maxStep = 0f)
        {
            for (int i = 0; i < memberCount; i++)
            {
                if (roster[i].Agent == null || roster[i].Agent.Movement != mover)
                    continue;

                step = MakeRoom(ref roster[i], start, step, maxStep);
                break;
            }

            // Apply the usual separation to the final step, including any change of lane.
            if (step.sqrMagnitude <= 0f)
                return step;

            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine member = roster[i].Agent;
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

        private Vector3 MakeRoom(ref Member self, Vector3 start, Vector3 step, float maxStep)
        {
            EnemyStateMachine agent = self.Agent;
            bool waiting = agent.State == EnemyState.WaitingForAttack && !agent.HasAttackSlot;
            bool pursuing = agent.State == EnemyState.Chase && agent.HasAttackSlot;
            self.Approach = pursuing ? step.normalized : Vector3.zero;
            if ((!waiting && !pursuing) || !agent.CanHoldAttackSlot || maxStep <= 0f)
                return step;

            EnemyMovement mover = agent.Movement;
            Vector3 side = Vector3.zero;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine other = roster[i].Agent;
                if (other == null || other == agent || !other.IsAlive)
                    continue;
                if (waiting && (!other.HasAttackSlot || other.State != EnemyState.Chase))
                    continue;

                // Waiting members clear an approaching attacker's lane even during an orbit pause.
                Vector3 approach = waiting ? -roster[i].Approach : self.Approach;
                Vector3 offset = start - other.Movement.Position;
                if (Mathf.Abs(offset.y) >= Mathf.Max(mover.BodyHeight, other.Movement.BodyHeight))
                    continue;

                float ahead = -Vector3.Dot(approach, offset);
                float clearance = mover.BodyRadius + other.Movement.BodyRadius;
                float range = Mathf.Max(clearance, config.MinimumEnemySeparation) + mover.BodyRadius;
                if (ahead <= 0f || ahead > range || ahead >= nearest)
                    continue;

                Vector3 right = new(approach.z, 0f, -approach.x);
                float lateral = Vector3.Dot(offset, right);
                if (Mathf.Abs(lateral) >= clearance)
                    continue;

                nearest = ahead;
                side = lateral < 0f ? -right : right;
            }

            if (side == Vector3.zero)
                return step;

            // Probe a single side per interval. If blocked, try the other side next time.
            double now = Time.timeAsDouble;
            if (now >= self.NextSideCheck)
            {
                if (!self.SideClear && Vector3.Dot(self.Sidestep, side) > 0f)
                    side = -side;
                self.Sidestep = side;
                self.SideClear = mover.CanSteerTo(start + side * mover.BodyRadius);
                self.NextSideCheck = now + Mathf.Max(0.1f, config.WaitingOrbitPause);
            }

            if (!self.SideClear)
                return step;

            return self.Sidestep * (waiting ? maxStep : step.magnitude);
        }
        
        internal int GetWaitingSide(EnemyStateMachine waiting)
        {
            int side = 1;

            for (int i = 0; i < memberCount; i++)
            {
                EnemyStateMachine member = roster[i].Agent;
                if (member == waiting)
                    break;

                if (member != null && member.IsAlive && member.IsHostile && !member.HasAttackSlot)
                    side = -side;
            }

            return side;
        }
    }
}
