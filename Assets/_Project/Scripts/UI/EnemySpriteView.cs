using System;
using System.Collections;
using UnityEngine;

namespace Padik.UI
{
    public enum EnemySpriteState { Idle, Moving, AttackWindup, Attacking, Blocking, Hit, Stunned, Defeated, Alert, Recovery, WaitingForAttack }

    [DisallowMultipleComponent]
    public sealed class EnemySpriteView : MonoBehaviour
    {
        [Serializable]
        private struct Appearance
        {
            public Sprite Sprite;
            public Color Tint;
        }

        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Appearance idle;
        [SerializeField] private Appearance moving;
        [SerializeField] private Sprite alternateWalkSprite;
        [SerializeField] private Appearance attackWindup;
        [SerializeField] private Appearance attacking;
        [SerializeField] private Appearance blocking;
        [SerializeField] private Appearance hit;
        [SerializeField] private Appearance stunned;
        [SerializeField] private Appearance defeated;
        [SerializeField] private Appearance alert;
        [SerializeField] private Appearance recovery;
        [SerializeField] private Vector3 defeatedScale = new(1f, 0.2f, 1f);
        [SerializeField] private Vector3 defeatedOffset = new(0f, -1.85f, 0f);

        private EnemySpriteState baseState;
        private double reactionEnds;
        private Coroutine reaction;
        private Transform spritePose;
        private Vector3 uprightPosition;
        private Vector3 uprightScale;
        private Color waitingTint;
        private Vector3 previousPosition;
        private float walkElapsed;

        private void Awake()
        {
            spritePose = spriteRenderer.transform;
            uprightPosition = spritePose.localPosition;
            uprightScale = spritePose.localScale;
        }

        private void OnEnable()
        {
            previousPosition = transform.position;
            walkElapsed = 0f;
            Render(baseState);
        }
        
        private void LateUpdate()
        {
            Vector3 position = transform.position;
            Vector3 displacement = position - previousPosition;
            previousPosition = position;
            displacement.y = 0f;

            bool canShowWalk = baseState is EnemySpriteState.Moving
                or EnemySpriteState.WaitingForAttack;

            if (!canShowWalk || reaction != null || moving.Sprite == null)
            {
                walkElapsed = 0f;
                return;
            }

            if (displacement.sqrMagnitude <= 0.000001f)
            {
                walkElapsed = 0f;
                spriteRenderer.sprite = idle.Sprite;
                return;
            }

            walkElapsed += Time.deltaTime;
            int frame = Mathf.FloorToInt(walkElapsed / 0.12f);
            spriteRenderer.sprite = frame % 2 == 0 || alternateWalkSprite == null
                ? moving.Sprite
                : alternateWalkSprite;
        }
        private void OnDisable() => StopReaction();

        public void SetState(EnemySpriteState state) => SetState(state, default);

        internal void SetState(EnemySpriteState state, Color tint)
        {
            if (state == baseState)
                return;

            baseState = state;
            if (state == EnemySpriteState.WaitingForAttack)
                waitingTint = tint;
            if (state == EnemySpriteState.Defeated)
                StopReaction();

            if (reaction == null && isActiveAndEnabled)
                Render(state);
        }

        public void ShowReaction(EnemySpriteState state, float duration)
        {
            if (!isActiveAndEnabled || baseState == EnemySpriteState.Defeated || duration <= 0f)
                return;

            Render(state);
            reactionEnds = Time.timeAsDouble + duration;
            reaction ??= StartCoroutine(ReturnToState());
        }

        public void ResetAppearance()
        {
            StopReaction();
            baseState = EnemySpriteState.Idle;
            if (isActiveAndEnabled)
                Render(baseState);
        }

        private IEnumerator ReturnToState()
        {
            do { yield return null; } while (Time.timeAsDouble < reactionEnds);
            reaction = null;
            Render(baseState);
        }

        private void StopReaction()
        {
            if (reaction == null)
                return;

            StopCoroutine(reaction);
            reaction = null;
        }

        private void Render(EnemySpriteState state)
        {
            Appearance appearance = state switch
            {
                EnemySpriteState.Moving => moving,
                EnemySpriteState.AttackWindup => attackWindup,
                EnemySpriteState.Attacking => attacking,
                EnemySpriteState.Blocking => blocking,
                EnemySpriteState.Hit => hit,
                EnemySpriteState.Stunned => stunned,
                EnemySpriteState.Defeated => defeated,
                EnemySpriteState.Alert => alert,
                EnemySpriteState.Recovery => recovery,
                EnemySpriteState.WaitingForAttack => new Appearance { Sprite = idle.Sprite, Tint = waitingTint },
                _ => idle
            };

            spriteRenderer.sprite = appearance.Sprite != null ? appearance.Sprite : idle.Sprite;
            spriteRenderer.color = appearance.Tint.a > 0f ? appearance.Tint : idle.Tint;
            bool collapsed = state == EnemySpriteState.Defeated;
            spritePose.localScale = collapsed ? Vector3.Scale(uprightScale, defeatedScale) : uprightScale;
            spritePose.localPosition = collapsed ? uprightPosition + defeatedOffset : uprightPosition;
        }
    }
}
