using System.Collections;
using UnityEngine;

namespace Padik.Combat
{
    internal static class DefeatSlide
    {
        public static void Start(
            EnemyHealth enemy,
            Vector3 feet,
            Vector3 direction,
            float distance,
            int layers)
        {
            enemy.StartCoroutine(
                SlideOnFloor(
                    enemy,
                    feet,
                    direction,
                    distance,
                    layers));
        }

        private static IEnumerator SlideOnFloor(
            EnemyHealth enemy,
            Vector3 feet,
            Vector3 direction,
            float distance,
            int layers)
        {
            Transform root = enemy.transform;
            Vector3 offset = root.position - feet;

            float previous = 0f;
            const float duration = 0.3f;

            for (float elapsed = 0f;
                 elapsed < duration && enemy.IsDefeated;)
            {
                yield return null;

                if (!enemy.IsDefeated)
                    yield break;

                elapsed = Mathf.Min(
                    duration,
                    elapsed + Time.deltaTime);

                float t = 1f - elapsed / duration;

                float next = distance * (1f - t * t);

                float step = next - previous;

                if (step < 0.0001f)
                    continue;

                if (Physics.SphereCast(
                    feet + Vector3.up * 0.8f,
                    0.65f,
                    direction,
                    out _,
                    step + 0.05f,
                    layers,
                    QueryTriggerInteraction.Ignore))
                {
                    yield break;
                }

                Vector3 destination = feet + direction * step;

                if (!Physics.Raycast(
                    destination + Vector3.up * 0.35f,
                    Vector3.down,
                    out var floor,
                    0.7f,
                    layers,
                    QueryTriggerInteraction.Ignore) ||
                    floor.normal.y < 0.8f)
                {
                    yield break;
                }

                feet = floor.point;
                root.position = feet + offset;
                previous = next;
            }
        }
    }
}