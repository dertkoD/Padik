using UnityEngine;

namespace Padik.Combat
{
    internal sealed class HitStopController
    {
        private const float FreezeScale = 0.0001f;

        private float previousScale;
        private double releaseAt;

        public bool Active { get; private set; }

        public bool Due => Active &&
                           (Time.timeScale != FreezeScale ||
                            Time.realtimeSinceStartupAsDouble >= releaseAt);

        public void Begin(float seconds)
        {
            if (seconds <= 0f ||
                Active ||
                Time.timeScale <= FreezeScale)
                return;

            previousScale = Time.timeScale;

            releaseAt = Time.realtimeSinceStartupAsDouble + seconds;

            Active = true;

            Time.timeScale = FreezeScale;
        }

        public void Release()
        {
            if (Active && Time.timeScale == FreezeScale)
                Time.timeScale = previousScale;

            Active = false;
        }
    }
}