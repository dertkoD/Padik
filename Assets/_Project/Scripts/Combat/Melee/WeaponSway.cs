using Padik.Player;
using UnityEngine;

namespace Padik.Combat
{
    internal sealed class WeaponSway
    {
        private Vector3 lastAngles;
        private Vector2 turn;

        private float phase;

        public void Reset(Camera eye, RectTransform grip)
        {
            lastAngles = eye.transform.eulerAngles;

            phase = 0f;
            turn = Vector2.zero;

            grip.anchoredPosition = Vector2.zero;
        }

        public void Tick(
            float deltaTime,
            Camera eye,
            RectTransform grip,
            PlayerMovement movement,
            MeleeWeaponConfig config,
            bool busy)
        {
            Vector3 angles = eye.transform.eulerAngles;

            Vector2 delta = new Vector2(
                -Mathf.DeltaAngle(lastAngles.y, angles.y),
                Mathf.DeltaAngle(lastAngles.x, angles.x));

            lastAngles = angles;

            float speed = movement == null
                ? 0f
                : Mathf.Clamp01(
                    movement.GroundedVelocity.magnitude /
                    Mathf.Max(0.01f, movement.MovementSpeed));

            phase = Mathf.Repeat(
                phase + speed * config.strideRate *
                2f * Mathf.PI * deltaTime,
                2f * Mathf.PI);

            turn = busy
                ? Vector2.zero
                : Vector2.ClampMagnitude(
                    turn * Mathf.Exp(-11f * deltaTime) +
                    delta * (config.sway / 16f),
                    config.sway);

            Vector2 walk = new Vector2(
                Mathf.Sin(phase) * 0.75f,
                -Mathf.Cos(2f * phase));

            Vector2 target = busy
                ? Vector2.zero
                : (turn + walk * (config.bob * speed)) *
                  (grip.rect.height / 720f);

            grip.anchoredPosition = Vector2.Lerp(
                grip.anchoredPosition,
                target,
                1f - Mathf.Exp(-(busy ? 26f : 16f) * deltaTime));
        }
    }
}