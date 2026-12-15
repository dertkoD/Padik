using System;
using Padik.Player;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class MeleeWeaponView : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private MeleeWeaponConfig tuning;

        [Header("Weapon")]
        [SerializeField] private Animator pose;
        [SerializeField] private RectTransform grip;

        [Header("Effects")]
        [SerializeField] private Animator screen;
        [SerializeField] private Animator firstSpark;

        public MeleeWeaponConfig Config => tuning;

        private PlayerMovement movement;
        private Camera eye;

        private readonly WeaponSway sway = new();
        private readonly HitStopController stop = new();

        private WeaponEffects effects;

        private Action contact;
        private Action finished;

        private MeleeAttack current;

        private bool ending;

        internal void Bind(
            PlayerMovement movement,
            Camera eye,
            AudioSource sound,
            Action contact,
            Action finished)
        {
            this.movement = movement;
            this.eye = eye;

            this.contact = contact;
            this.finished = finished;

            effects = new WeaponEffects(
                screen,
                firstSpark,
                eye,
                sound);
        }

        internal bool Ready()
        {
            if (tuning == null ||
                pose == null ||
                grip == null ||
                pose.runtimeAnimatorController == null ||
                tuning.attacks == null ||
                tuning.attacks.Length == 0)
                return false;

            if (!pose.isInitialized)
                pose.Rebind();

            if (!HasState(tuning.idle))
                return false;

            foreach (MeleeAttack attack in tuning.attacks)
            {
                if (!ValidAttack(attack))
                    return false;
            }

            return !tuning.useFinisher ||
                   ValidAttack(tuning.finisher);
        }

        private bool HasState(string state)
        {
            if (string.IsNullOrEmpty(state))
                return false;

            return pose.HasState(
                       0,
                       Animator.StringToHash(state)) ||
                   pose.HasState(
                       0,
                       Animator.StringToHash(
                           pose.GetLayerName(0) + "." + state));
        }

        private bool ValidAttack(MeleeAttack attack)
        {
            return attack != null &&
                   HasState(attack.animationState) &&
                   HasState(attack.idleAfter);
        }

        internal void Equip()
        {
            sway.Reset(eye, grip);

            Idle(tuning.idle);
        }

        internal void Idle(string state)
        {
            pose.Play(state, 0, 0f);
        }

        internal void BeginSwing(MeleeAttack attack)
        {
            current = attack;

            effects.Clear();

            pose.Play(attack.animationState, 0, 0f);
        }

        // Animation Events
        public void Contact()
        {
            contact?.Invoke();
        }

        public void EndSwing()
        {
            ending = current != null;
        }

        internal void ShowContact(int index, Vector3 world)
        {
            effects.ShowContact(
                index,
                world,
                current?.effect);
        }

        internal void Impact(MeleeAttack attack)
        {
            effects.Impact(attack, tuning.volume);

            stop.Begin(attack.hitstop);

            if (!stop.Active)
                return;

            pose.speed = 0f;

            if (attack.effectHold > 0f)
            {
                effects.SetSpeed(
                    attack.effectHold / attack.hitstop);
            }
        }

        private void Thaw()
        {
            if (!stop.Active)
                return;

            stop.Release();

            pose.speed = 1f;

            effects.SetSpeed(1f);
        }

        private void LateUpdate()
        {
            if (effects == null)
                return;

            if (stop.Due)
                Thaw();

            if (!stop.Active && Time.deltaTime > 0f)
            {
                sway.Tick(
                    Time.deltaTime,
                    eye,
                    grip,
                    movement,
                    tuning,
                    current != null);
            }

            effects.ProjectContacts();

            if (current == null || stop.Active)
                return;

            if (!ending)
            {
                AnimatorStateInfo state =
                    pose.GetCurrentAnimatorStateInfo(0);

                if (state.normalizedTime < 1f)
                    return;

                Debug.LogWarning(
                    "Missing EndSwing event on " +
                    current.animationState, this);
            }

            ending = false;

            current = null;

            effects.Clear();

            finished?.Invoke();
        }

        private void OnDisable()
        {
            Thaw();

            effects?.Clear();

            ending = false;

            current = null;
        }
    }
}