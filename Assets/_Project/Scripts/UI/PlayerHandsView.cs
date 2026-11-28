using Padik.Combat;
using Padik.Energy;
using UnityEngine;
using UnityEngine.UI;

namespace Padik.UI
{
    [DisallowMultipleComponent]
    public sealed class PlayerHandsView : MonoBehaviour
    {
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private CombatConfig combatConfig;
        [SerializeField] private PlayerHandsConfig config;
        [SerializeField] private Image leftHand;
        [SerializeField] private Image rightHand;

        private RectTransform leftRect;
        private RectTransform rightRect;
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
        private bool nextLightIsLeft = true;

        private void Awake()
        {
            leftRect = leftHand.rectTransform;
            rightRect = rightHand.rectTransform;
        }

        private void OnEnable()
        {
            leftRect.sizeDelta = rightRect.sizeDelta = config.HandSize;
            leftHand.color = config.LeftTint;
            rightHand.color = config.RightTint;
            combat.OnStateChanged += ShowCombatState;
            combat.OnChargeProgress += ShowCharge;
            combat.OnAttackExecuted += PlayAttack;
            combat.OnCombatReset += ResetAppearance;
            energy.OnEnergyDepleted += HideHands;
            ShowCombatState(combat.State);
        }

        private void OnDisable()
        {
            combat.OnStateChanged -= ShowCombatState;
            combat.OnChargeProgress -= ShowCharge;
            combat.OnAttackExecuted -= PlayAttack;
            combat.OnCombatReset -= ResetAppearance;
            energy.OnEnergyDepleted -= HideHands;
            HideHands();
        }

        private void LateUpdate()
        {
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

        private void ShowCombatState(CombatState state)
        {
            if (energy.IsDepleted)
            {
                HideHands();
                return;
            }

            animatedHand = null;
            leftHand.enabled = rightHand.enabled = true;
            leftRect.anchoredPosition = config.LeftIdle;
            rightRect.anchoredPosition = config.RightIdle;
            SetTransform(leftRect, 0f, 1f);
            SetTransform(rightRect, 0f, 1f);
            leftHand.sprite = config.LeftSprites.Idle;
            rightHand.sprite = config.RightSprites.Idle;

            if (state == CombatState.Blocking)
            {
                leftRect.anchoredPosition = config.LeftBlock;
                rightRect.anchoredPosition = config.RightBlock;
                SetTransform(leftRect, -12f, 1f);
                SetTransform(rightRect, 12f, 1f);
                leftHand.sprite = config.LeftSprites.Blocking != null ? config.LeftSprites.Blocking : config.LeftSprites.Idle;
                rightHand.sprite = config.RightSprites.Blocking != null ? config.RightSprites.Blocking : config.RightSprites.Idle;
            }
            else if (state == CombatState.Charging)
            {
                rightHand.sprite = config.RightSprites.Charging != null ? config.RightSprites.Charging : config.RightSprites.Idle;
                ShowCharge(combat.ChargeProgress);
            }
        }

        private void ShowCharge(float progress)
        {
            rightRect.anchoredPosition = Vector2.Lerp(config.RightIdle, config.RightCharged, progress);
            SetTransform(rightRect, -9f * progress, 1f);
        }

        private void PlayAttack(AttackType type)
        {
            bool heavy = type == AttackType.Heavy;
            bool useLeft = !heavy && nextLightIsLeft;
            if (!heavy)
                nextLightIsLeft = !nextLightIsLeft;

            Image hand = useLeft ? leftHand : rightHand;
            PlayerHandsConfig.HandSprites sprites = useLeft ? config.LeftSprites : config.RightSprites;
            Sprite attackSprite = heavy ? sprites.HeavyAttack : sprites.LightAttack;
            hand.sprite = attackSprite != null ? attackSprite : sprites.Idle;
            animatedHand = useLeft ? leftRect : rightRect;
            attackRest = useLeft ? config.LeftIdle : config.RightIdle;
            attackStart = heavy ? config.RightCharged : attackRest;
            Vector2 lightStep = config.LightDisplacement;
            if (!useLeft)
                lightStep.x = -lightStep.x;

            attackPeak = attackRest + (heavy ? config.HeavyDisplacement : lightStep);
            attackDuration = heavy ? Mathf.Min(config.HeavyDuration, combatConfig.HeavyRecovery)
                : Mathf.Min(config.LightDuration, combatConfig.LightRecovery);
            extensionFraction = heavy ? config.HeavyExtensionFraction : config.LightExtensionFraction;
            attackStartedAt = Time.timeAsDouble;
            animatedHand.anchoredPosition = attackStart;
            attackStartTilt = heavy ? -9f : 0f;
            attackPeakTilt = heavy ? 18f : useLeft ? -12f : 12f;
            attackPeakScale = heavy ? 1.14f : 1.07f;
            SetTransform(animatedHand, attackStartTilt, 1f);
        }

        private void HideHands()
        {
            animatedHand = null;
            leftHand.enabled = rightHand.enabled = false;
        }

        private void ResetAppearance()
        {
            nextLightIsLeft = true;
            ShowCombatState(combat.State);
        }

        private static float Ease(float time) => time * time * (3f - 2f * time);

        private static void SetTransform(RectTransform hand, float tilt, float scale)
        {
            hand.localRotation = Quaternion.Euler(0f, 0f, tilt);
            hand.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
