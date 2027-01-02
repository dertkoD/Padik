using System;
using Padik.Player;
using Padik.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Padik.Combat
{
    [Serializable]
    public sealed class MeleeWeaponController
    {
        [Header("Debug")]
        [SerializeField] private MeleeWeaponView prefab;

        [Header("References")]
        [SerializeField] private AudioSource sound;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerHandsView hands;
        [SerializeField] private Camera eye;
        [SerializeField] private Transform aim;
        [SerializeField] private DamageableRegistry registry;
        [SerializeField] private LayerMask layers;
        [SerializeField, Tooltip("Inactive projectiles for quick throws. Each becomes reusable after impact or expiry.")]
        private WeaponProjectile[] throwProjectiles = Array.Empty<WeaponProjectile>();

        private MeleeWeaponView view;
        private MeleeWeaponView source;

        private MeleeWeaponConfig config;
        private MeleeAttack attack;
        private MeleeSweep sweep;

        private PlayerWeapon weapon;

        private Action<float, bool> report;

        private bool final;
        private bool waiting;

        private int next;

        public int Remaining { get; private set; }

        public bool Active =>
            view != null && view.gameObject.activeSelf;

        public bool Busy => attack != null;

        public bool CanBlock =>
            !Busy && config != null && config.canBlock;

        internal bool CanThrow => Active && config.CanThrow && throwProjectiles.Length > 0;

        internal static bool ShortcutPressed =>
            Keyboard.current != null &&
            Keyboard.current.oKey.wasPressedThisFrame;

        internal void ReadShortcut(
            PlayerWeapon equipment,
            Action<float, bool> resolved)
        {
            if (Busy || Time.timeScale <= 0f)
                return;

            if (Active)
            {
                Close();
                return;
            }

            TryEquip(prefab, equipment, resolved);
        }

        internal bool TryEquip(
            MeleeWeaponView item,
            PlayerWeapon equipment,
            Action<float, bool> resolved)
        {
            if (Active ||
                Busy ||
                item == null ||
                item.Config == null ||
                equipment == null ||
                equipment.Equipped != null ||
                hands == null ||
                eye == null ||
                aim == null ||
                registry == null ||
                Time.timeScale <= 0f)
                return false;

            if (view == null || source != item)
            {
                if (view != null)
                    UnityEngine.Object.Destroy(view.gameObject);

                source = item;

                view = UnityEngine.Object.Instantiate(
                    item,
                    hands.transform.parent,
                    false);

                view.transform.SetSiblingIndex(
                    hands.transform.GetSiblingIndex() + 1);

                view.gameObject.SetActive(false);

                view.Bind(
                    movement,
                    eye,
                    sound,
                    Contact,
                    EndSwing);
            }

            config = item.Config;

            weapon = equipment;

            report = resolved;

            sweep ??= new MeleeSweep(
                registry,
                weapon.Body,
                layers);

            Remaining = Mathf.Max(1, config.durability);

            next = 0;

            view.gameObject.SetActive(true);

            if (!view.Ready())
            {
                view.gameObject.SetActive(false);

                Remaining = 0;

                Debug.LogError(
                    "Invalid melee weapon configuration. " +
                    "Check animator states and attack settings.",
                    item);

                return false;
            }

            hands.SetMeleeOverlayActive(true);

            equipment.MeleeInHands = true;

            view.Equip();

            return true;
        }

        internal bool TryThrow()
        {
            if (!CanThrow || Busy || Remaining <= 0 || Time.timeScale <= 0f)
                return false;

            foreach (var projectile in throwProjectiles)
            {
                if (projectile == null || projectile.gameObject.activeSelf)
                    continue;

                Close();
                projectile.Launch(aim.position, aim.forward, weapon.Body, registry, config);
                return true;
            }

            return false;
        }

        internal void Swing()
        {
            if (!Active || Busy || Remaining <= 0)
                return;

            final = config.useFinisher && Remaining == 1;

            attack = final
                ? config.finisher
                : config.attacks[next];

            waiting = true;

            view.BeginSwing(attack);
        }

        private void Contact()
        {
            if (!Active || !Busy || !waiting)
                return;

            waiting = false;

            AttackType attackType = final
                ? AttackType.MeleeFinisher
                : AttackType.MeleeSweep;

            float damage = sweep.Resolve(
                aim,
                attack,
                attackType,
                final,
                view.ShowContact);

            if (!Active || !Busy)
                return;

            if (damage > 0f)
            {
                Remaining--;

                view.Impact(attack);
            }

            report?.Invoke(damage, final);
        }

        private void EndSwing()
        {
            if (!Busy)
                return;

            string idle = attack.idleAfter;

            if (!final)
                next = (next + 1) % config.attacks.Length;

            attack = null;

            waiting = false;

            if (Remaining == 0)
            {
                Close();
                return;
            }

            view.Idle(idle);
        }

        internal void Close()
        {
            attack = null;

            waiting = false;

            Remaining = 0;

            if (weapon != null)
                weapon.MeleeInHands = false;

            if (Active)
                view.gameObject.SetActive(false);

            if (hands != null)
                hands.SetMeleeOverlayActive(false);
        }
    }
}
