using System;
using UnityEngine;

namespace Padik.Player
{
    [CreateAssetMenu(menuName = "Padik/Player/Game Feel", fileName = "PlayerGameFeelConfig")]
    public sealed class PlayerGameFeelConfig : ScriptableObject
    {
        [Serializable]
        public struct CombatImpulse
        {
            [Tooltip("Enables this camera reaction for the corresponding combat event.")]
            public bool Enabled;
            [Min(0.01f), Tooltip("Time in scaled seconds for the visual impulse to settle.")]
            public float Duration;
            [Tooltip("Peak translation in camera-local Unity units along right, up and forward.")]
            public Vector3 Displacement;

            public CombatImpulse(float duration, Vector3 displacement)
            {
                Enabled = true;
                Duration = duration;
                Displacement = displacement;
            }
        }

        [field: Header("Movement presentation")]
        [field: SerializeField, Min(0f), Tooltip("Ignore grounded movement below this speed in Unity units per scaled second.")]
        public float MovementDeadZone { get; private set; } = 0.1f;
        [field: SerializeField, Min(0.01f), Tooltip("Scaled seconds for the bob amplitude to return from full strength to zero.")]
        public float BobSettleDuration { get; private set; } = 0.12f;
        [field: SerializeField, Min(0f), Tooltip("Vertical bob cycles per scaled second at full movement speed. Horizontal sway runs at half that rate.")]
        public float BobFrequency { get; private set; } = 2.8f;

        [field: Header("Head bob")]
        [field: SerializeField, Tooltip("Apply movement bob to the first-person view.")]
        public bool HeadBobEnabled { get; private set; } = true;
        [field: SerializeField, Min(0f), Tooltip("Maximum vertical camera bob in Unity units at full grounded speed.")]
        public float VerticalHeadBob { get; private set; } = 0.065f;
        [field: SerializeField, Min(0f), Tooltip("Maximum sideways camera bob in Unity units at full grounded speed.")]
        public float HorizontalHeadBob { get; private set; } = 0.03f;
        [field: SerializeField, Min(0f), Tooltip("Maximum combined view translation from bob and impulses in Unity units. Keep it within the player's camera clearance.")]
        public float MaximumCameraOffset { get; private set; } = 0.13f;

        [field: Header("Hands and weapon bob")]
        [field: SerializeField, Tooltip("Bob the hands and held weapon using a parent offset separate from attack poses.")]
        public bool HandsBobEnabled { get; private set; } = true;
        [field: SerializeField, Tooltip("Maximum sideways and vertical hand bob in reference Canvas pixels at full grounded speed.")]
        public Vector2 HandsBobAmplitude { get; private set; } = new(4.8f, 8f);

        [field: Header("Movement FOV")]
        [field: SerializeField, Tooltip("Widen the Cinemachine lens during forward movement.")]
        public bool DynamicFovEnabled { get; private set; } = true;
        [field: SerializeField, Range(1f, 179f), Tooltip("Vertical FOV in degrees at full forward speed. The idle FOV comes from PlayerCameraConfig.")]
        public float ForwardFieldOfView { get; private set; } = 74f;
        [field: SerializeField, Min(0.01f), Tooltip("Scaled seconds to transition between the base and full forward field of view.")]
        public float FovTransitionDuration { get; private set; } = 0.15f;

        [field: Header("Combat impulses")]
        [field: SerializeField, Tooltip("Camera reaction to a successful light attack.")]
        public CombatImpulse LightHit { get; private set; } = new(0.08f, new Vector3(0f, -0.0135f, -0.0405f));
        [field: SerializeField, Tooltip("Camera reaction to a successful kick, including a door break.")]
        public CombatImpulse KickHit { get; private set; } = new(0.15f, new Vector3(0f, 0.045f, -0.117f));
        [field: SerializeField, Tooltip("Small upward camera impulse after a successful uppercut on an enemy.")]
        public CombatImpulse UppercutHit { get; private set; } = new(0.10f, new Vector3(0f, 0.035f, 0f));
        [field: SerializeField, Tooltip("Camera reaction to a successful melee hit with the bottle.")]
        public CombatImpulse BottleHit { get; private set; } = new(0.12f, new Vector3(0.0432f, -0.016f, -0.0592f));
        [field: SerializeField, Tooltip("Camera reaction when a block prevents all incoming damage.")]
        public CombatImpulse Block { get; private set; } = new(0.09f, new Vector3(0f, 0.018f, -0.0405f));
        [field: SerializeField, Tooltip("Camera reaction when an incoming hit breaks the block. Takes priority over same-frame damage shake.")]
        public CombatImpulse BlockBreak { get; private set; } = new(0.16f, new Vector3(0f, -0.0468f, -0.1062f));
        [field: SerializeField, Tooltip("Camera reaction to health loss. The lateral displacement alternates between left and right.")]
        public CombatImpulse IncomingDamage { get; private set; } = new(0.18f, new Vector3(0.0768f, -0.0208f, -0.0224f));

        [field: Header("Damage vignette")]
        [field: SerializeField, Tooltip("Flash the screen edges only when the player loses health.")]
        public bool DamageVignetteEnabled { get; private set; } = true;
        [field: SerializeField, Tooltip("Color of the screen-edge tint, applied to the local Volume profile.")]
        public Color DamageVignetteColor { get; private set; } = new(0.64f, 0.015f, 0.019f, 1f);
        [field: SerializeField, Range(0f, 1f), Tooltip("Peak intensity of the damage vignette at full Volume weight, from 0 to 1.")]
        public float DamageVignetteIntensity { get; private set; } = 0.42f;
        [field: SerializeField, Min(0.01f), Tooltip("Scaled seconds for the damage vignette to fade completely after a hit.")]
        public float DamageVignetteFade { get; private set; } = 0.35f;

        [field: Header("Healing vignette")]
        [field: SerializeField, Tooltip("Flash the HUD edges on actual healing. Damage takes priority in the same frame.")]
        public bool HealingVignetteEnabled { get; private set; } = true;
        [field: SerializeField, Tooltip("Screen edge color when health is restored.")]
        public Color HealingVignetteColor { get; private set; } = new Color32(88, 255, 132, 255);
        [field: SerializeField, Range(0f, 1f), Tooltip("Peak opacity of the healing gradient at the screen edges.")]
        public float HealingVignetteIntensity { get; private set; } = 0.55f;

        [field: SerializeField, Min(0f), Tooltip("Seconds at peak healing opacity before the fade begins, independent of hitstop.")]
        public float HealingVignetteHold { get; private set; } = 0.1f;
        [field: SerializeField, Min(0.01f), Tooltip("Seconds to fade out after the hold, independent of hitstop.")]
        public float HealingVignetteFade { get; private set; } = 0.5f;

        [field: Header("Melee hitstop")]
        [field: SerializeField, Tooltip("Briefly slow the game after a punch, kick, knife stab, or bottle melee strike damages an enemy.")]
        public bool HitstopEnabled { get; private set; } = true;
        [field: SerializeField, Range(0.01f, 1f), Tooltip("Temporary game time scale. Values at or above the current time scale leave it unchanged.")]
        public float HitstopTimeScale { get; private set; } = 0.15f;
        [field: SerializeField, Min(0f), Tooltip("Real seconds of slowdown after a light punch or knife stab damages an enemy. Zero disables this reaction.")]
        public float LightHitstopDuration { get; private set; } = 0.04f;
        [field: SerializeField, Min(0f), Tooltip("Real seconds of slowdown after a kick damages an enemy. Zero disables this reaction.")]
        public float KickHitstopDuration { get; private set; } = 0.075f;
        [field: SerializeField, Min(0f), Tooltip("Real seconds of slowdown after an uppercut damages an enemy. Zero disables this reaction.")]
        public float UppercutHitstopDuration { get; private set; } = 0.075f;
        [field: SerializeField, Min(0f), Tooltip("Real seconds of slowdown after a bottle melee strike damages an enemy. Zero disables this reaction.")]
        public float BottleHitstopDuration { get; private set; } = 0.055f;

        [field: Header("Forward radial blur")]
        [field: SerializeField, Tooltip("Enable world-only radial blur driven by grounded forward speed.")]
        public bool RadialBlurEnabled { get; private set; } = true;
        [field: SerializeField, Range(0f, 0.1f), Tooltip("Maximum radial sample displacement in normalized screen UV units at full grounded forward speed.")]
        public float RadialBlurIntensity { get; private set; } = 0.025f;
        [field: SerializeField, Range(0f, 0.99f), Tooltip("Radius kept sharp around the screen center, where 1 is the distance to an edge midpoint in normalized screen coordinates.")]
        public float RadialBlurClearRadius { get; private set; } = 0.25f;
        [field: SerializeField, Min(0f), Tooltip("Unscaled seconds of continuous grounded forward movement before radial blur starts fading in.")]
        public float RadialBlurActivationDelay { get; private set; } = 0.45f;
        [field: SerializeField, Min(0.01f), Tooltip("Unscaled seconds for the blur to fade in from zero to full strength.")]
        public float RadialBlurFadeIn { get; private set; } = 0.15f;
        [field: SerializeField, Min(0.01f), Tooltip("Unscaled seconds for the blur to fade out from full strength after stopping.")]
        public float RadialBlurFadeOut { get; private set; } = 0.15f;
        [field: SerializeField, Range(5, 7), Tooltip("Number of texture taps in blurred areas, including the original pixel. The clear center uses one tap.")]
        public int RadialBlurSamples { get; private set; } = 7;
    }
}
