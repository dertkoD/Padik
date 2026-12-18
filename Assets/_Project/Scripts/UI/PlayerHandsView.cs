using Padik.Combat;
using Padik.Health;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class PlayerHandsView : MonoBehaviour
    {
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private PlayerHealth health;
        [SerializeField] private CombatConfig combatConfig;
        [SerializeField] private PlayerHandsConfig config;
        [SerializeField] private Image leftHand;
        [SerializeField] private Image rightHand;
        [SerializeField] private Image kickLeg;
        [SerializeField] private PlayerWeapon weapon;
        [SerializeField] private GameObject weaponVisual;
        [SerializeField] private GameObject knifeVisual;

        private RectTransform leftRect;
        private RectTransform rightRect;
        private RectTransform kickRect;
        private RectTransform animatedHand;
        private Vector2 attackStart;
        private Vector2 attackPeak;
        private Vector2 attackRest;
        private double attackStartedAt;
        private float attackDuration;
        private float extensionFraction;
        private float attackStartTilt;
        private float attackPeakTilt;
        private float attackPeakScale;
        private bool showingKnifeThrust;
        private bool meleeOverlayActive;

        private void Awake()
        {
            leftRect = leftHand.rectTransform;
            rightRect = rightHand.rectTransform;
            kickRect = kickLeg.rectTransform;
        }

        private void OnEnable()
        {
            leftRect.sizeDelta = rightRect.sizeDelta = config.HandSize;
            leftHand.color = config.LeftTint;
            rightHand.color = config.RightTint;
            kickRect.sizeDelta = config.KickLegSize;
            kickLeg.color = config.KickLegTint;
            kickLeg.sprite = config.KickLegSprite;
            combat.OnStateChanged += ShowCombatState;
            combat.OnAttackExecuted += PlayAttack;
            combat.OnCombatReset += ResetAppearance;
            health.OnDied += HideHands;
            weapon.OnEquipmentChanged += RefreshWeapon;
            ShowCombatState(combat.State);
        }

        private void OnDisable()
        {
            combat.OnStateChanged -= ShowCombatState;
            combat.OnAttackExecuted -= PlayAttack;
            combat.OnCombatReset -= ResetAppearance;
            health.OnDied -= HideHands;
            weapon.OnEquipmentChanged -= RefreshWeapon;
            HideHands();
        }

        private void LateUpdate()
        {
            if (combat.State == CombatState.Charging)
            {
                rightRect.anchoredPosition = config.RightIdle + config.UppercutWindupOffset * Ease(combat.UppercutChargeProgress);
                return;
            }

            if (combat.State == CombatState.WeaponCharging)
            {
                float windup = Ease(combat.WeaponChargeProgress);
                rightRect.anchoredPosition = config.RightIdle + config.BottleChargeDisplacement * windup;
                SetTransform(rightRect, config.BottleChargeTilt * windup, 1f);
                return;
            }

            if (animatedHand == null)
                return;

            float progress = (float)(Time.timeAsDouble - attackStartedAt) / attackDuration;
            if (progress >= 1f)
            {
                ShowCombatState(combat.State);
                return;
            }

            bool extending = progress < extensionFraction;
            float phase = extending ? Ease(progress / extensionFraction)
                : Ease((progress - extensionFraction) / (1f - extensionFraction));
            animatedHand.anchoredPosition = extending ? Vector2.Lerp(attackStart, attackPeak, phase)
                : Vector2.Lerp(attackPeak, attackRest, phase);
            float tilt = extending ? Mathf.Lerp(attackStartTilt, attackPeakTilt, phase) : Mathf.Lerp(attackPeakTilt, 0f, phase);
            float scale = extending ? Mathf.Lerp(1f, attackPeakScale, phase) : Mathf.Lerp(attackPeakScale, 1f, phase);
            SetTransform(animatedHand, tilt, scale);
        }

        internal void SetMeleeOverlayActive(bool active)
        {
            if (meleeOverlayActive == active)
                return;

            meleeOverlayActive = active;
            if (isActiveAndEnabled)
                ShowCombatState(combat.State);
        }

        private void ShowCombatState(CombatState state)
        {
            if (health.IsDead || meleeOverlayActive)
            {
                HideHands();
                return;
            }

            animatedHand = null;
            showingKnifeThrust = false;
            leftHand.enabled = rightHand.enabled = true;
            kickLeg.enabled = false;
            leftRect.anchoredPosition = config.LeftIdle;
            rightRect.anchoredPosition = config.RightIdle;
            SetTransform(leftRect, 0f, 1f);
            SetTransform(rightRect, 0f, 1f);
            leftHand.sprite = config.LeftSprites.Idle;
            rightHand.sprite = config.RightSprites.Idle;
            RefreshWeapon();

            if (state == CombatState.Blocking)
            {
                leftRect.anchoredPosition = config.LeftBlock;
                rightRect.anchoredPosition = config.RightBlock;
                SetTransform(leftRect, -12f, 1f);
                SetTransform(rightRect, 12f, 1f);
                leftHand.sprite = config.LeftSprites.Blocking != null ? config.LeftSprites.Blocking : config.LeftSprites.Idle;
                rightHand.sprite = config.RightSprites.Blocking != null ? config.RightSprites.Blocking : config.RightSprites.Idle;
            }
        }

        private void PlayAttack(AttackType type, PunchHand punchHand)
        {
            attackStartedAt = Time.timeAsDouble;
            if (type == AttackType.Kick)
            {
                PlayKick();
                return;
            }

            if (type == AttackType.Uppercut)
            {
                PlayUppercut();
                return;
            }

            if (type is AttackType.WeaponMelee or AttackType.Projectile or AttackType.KnifeMelee or AttackType.KnifeProjectile)
            {
                PlayWeaponGesture(type);
                return;
            }

            bool useLeft = punchHand == PunchHand.Left;

            Image hand = useLeft ? leftHand : rightHand;
            PlayerHandsConfig.HandSprites sprites = useLeft ? config.LeftSprites : config.RightSprites;
            hand.sprite = sprites.LightAttack != null ? sprites.LightAttack : sprites.Idle;
            animatedHand = useLeft ? leftRect : rightRect;
            attackRest = useLeft ? config.LeftIdle : config.RightIdle;
            attackStart = attackRest;
            Vector2 lightStep = config.LightDisplacement;
            if (!useLeft)
                lightStep.x = -lightStep.x;

            attackPeak = attackRest + lightStep;
            attackDuration = Mathf.Min(config.LightDuration, combatConfig.LightRecovery);
            extensionFraction = config.LightExtensionFraction;
            animatedHand.anchoredPosition = attackStart;
            attackStartTilt = 0f;
            attackPeakTilt = useLeft ? -12f : 12f;
            attackPeakScale = 1.07f;
            SetTransform(animatedHand, attackStartTilt, 1f);
        }

        private void PlayUppercut()
        {
            animatedHand = rightRect;
            attackRest = config.RightIdle;
            attackStart = attackRest + config.UppercutWindupOffset;
            attackPeak = attackRest + config.UppercutPeakOffset;
            attackDuration = Mathf.Max(0.01f, Mathf.Min(config.UppercutDuration, combatConfig.UppercutRecovery));
            extensionFraction = config.UppercutExtensionFraction;
            attackStartTilt = attackPeakTilt = 0f;
            attackPeakScale = 1.07f;
            rightRect.anchoredPosition = attackStart;
        }

        private void PlayKick()
        {
            HideHands();
            kickLeg.enabled = true;
            animatedHand = kickRect;
            attackStart = attackRest = config.KickLegRest;
            attackPeak = config.KickLegExtended;
            attackDuration = Mathf.Min(config.KickDuration, combatConfig.KickRecovery);
            extensionFraction = config.KickExtensionFraction;
            attackStartTilt = attackPeakTilt = 0f;
            attackPeakScale = 1f;
            kickRect.anchoredPosition = attackStart;
            SetTransform(kickRect, 0f, 1f);
        }

        private void PlayWeaponGesture(AttackType type)
        {
            bool throwing = type is AttackType.Projectile or AttackType.KnifeProjectile;
            showingKnifeThrust = type == AttackType.KnifeMelee;
            animatedHand = rightRect;
            attackStart = attackRest = config.RightIdle;
            attackPeak = attackStart + (type switch
            {
                AttackType.Projectile or AttackType.KnifeProjectile => config.WeaponThrowDisplacement,
                AttackType.KnifeMelee => config.KnifeThrustDisplacement,
                _ => config.WeaponSwingDisplacement
            });
            attackDuration = throwing ? config.WeaponThrowDuration : Mathf.Max(0.01f, weapon.Equipped.MeleeRecovery);
            extensionFraction = config.LightExtensionFraction;
            attackStartTilt = 0f;
            attackPeakTilt = type switch
            {
                AttackType.Projectile or AttackType.KnifeProjectile => -28f,
                AttackType.KnifeMelee => config.KnifeThrustTilt,
                _ => -48f
            };
            attackPeakScale = 1.07f;
            rightRect.anchoredPosition = attackStart;
            SetTransform(rightRect, attackStartTilt, 1f);
        }

        private void RefreshWeapon()
        {
            var equipped = weapon.Equipped;
            weaponVisual.SetActive(!health.IsDead && equipped != null && equipped.Kind == WeaponKind.Bottle);
            if (knifeVisual != null)
                knifeVisual.SetActive(!health.IsDead && (showingKnifeThrust || (equipped != null && equipped.Kind == WeaponKind.Knife)));
        }

        private void HideHands()
        {
            animatedHand = null;
            leftHand.enabled = rightHand.enabled = false;
            kickLeg.enabled = false;
            weaponVisual.SetActive(false);
            showingKnifeThrust = false;
            if (knifeVisual != null)
                knifeVisual.SetActive(false);
        }

        private void ResetAppearance() => ShowCombatState(combat.State);

        private static float Ease(float time) => time * time * (3f - 2f * time);

        private static void SetTransform(RectTransform hand, float tilt, float scale)
        {
            hand.localRotation = Quaternion.Euler(0f, 0f, tilt);
            hand.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
