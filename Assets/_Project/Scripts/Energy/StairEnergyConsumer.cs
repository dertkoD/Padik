using System.Collections.Generic;
using Padik.Player;
using UnityEngine;

namespace Padik.Energy
{
    [DisallowMultipleComponent]
    public sealed class StairEnergyConsumer : MonoBehaviour
    {
        private static readonly IComparer<Vector2> ByIntervalStart =
            Comparer<Vector2>.Create(static (left, right) => left.x.CompareTo(right.x));

        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private PlayerMovement movement;
        [SerializeField, Min(0f)] private float energyPerSecond = 13.5f;

        private readonly List<StairEnergyZone> zones = new();
        private readonly List<Vector2> intervals = new();

        public bool IsInsideStairZone { get; private set; }
        public bool IsConsuming { get; private set; }
        public float EnergyPerSecond => energyPerSecond;

        private void OnEnable()
        {
            movement.OnMovementStep += Consume;
        }

        private void OnDisable()
        {
            movement.OnMovementStep -= Consume;
            IsInsideStairZone = false;
            IsConsuming = false;
        }

        internal void Register(StairEnergyZone zone)
        {
            zones.Add(zone);
            if (intervals.Capacity < zones.Count)
                intervals.Capacity = zones.Count;
        }

        internal void Unregister(StairEnergyZone zone)
        {
            zones.Remove(zone);
        }

        private void Consume(Vector3 start, Vector3 end, float travelSeconds)
        {
            IsInsideStairZone = false;
            IsConsuming = false;
            bool measureTravel = travelSeconds > 0f && !energy.IsDepleted && energyPerSecond > 0f;
            intervals.Clear();
            foreach (StairEnergyZone zone in zones)
            {
                if (zone.Measure(start, end, measureTravel, out bool endInside, out Vector2 interval))
                    intervals.Add(interval);
                IsInsideStairZone |= endInside;
            }

            if (intervals.Count == 0)
                return;

            float usage = energyPerSecond * travelSeconds * CoveredFraction();
            float before = energy.CurrentEnergy;
            energy.Drain(usage);
            IsConsuming = energy.CurrentEnergy < before;
        }

        private float CoveredFraction()
        {
            if (intervals.Count == 1)
                return intervals[0].y - intervals[0].x;

            intervals.Sort(ByIntervalStart);
            float length = 0f;
            Vector2 merged = intervals[0];
            for (int i = 1; i < intervals.Count; i++)
            {
                Vector2 next = intervals[i];
                if (next.x > merged.y)
                {
                    length += merged.y - merged.x;
                    merged = next;
                }
                else
                {
                    merged.y = Mathf.Max(merged.y, next.y);
                }
            }

            return length + merged.y - merged.x;
        }
    }
}
