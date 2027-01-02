using System;
using Padik.Combat;
using UnityEngine;

namespace Padik.Interaction
{
    [DisallowMultipleComponent]
    public sealed class ApartmentDoor : MonoBehaviour, IDamageable
    {
        [SerializeField] private AudioSource knockSource;
        [SerializeField] private AudioClip knockClip;
        [SerializeField] private DoorFlight flight;

        private bool kickedOut;

        public bool CanReceiveDamage => isActiveAndEnabled && !kickedOut;
        public event Action OnKickedOut;

        public DamageResult ReceiveDamage(in DamageInfo damage)
        {
            if (!CanReceiveDamage || !damage.IsValid)
                return DamageResult.Rejected;

            switch (damage.AttackType)
            {
                case AttackType.Light:
                    Knock();
                    return DamageResult.Applied(0f);
                
                case AttackType.Heavy:
                case AttackType.Kick:
                    kickedOut = true;
                    if (flight != null)
                        flight.Launch(damage);
                    else
                        gameObject.SetActive(false);
                    OnKickedOut?.Invoke();
                    return DamageResult.Applied(0f);
                
                default:
                    return DamageResult.Rejected;
            }
        }

        internal void Remount(Pose pose)
        {
            if (!kickedOut)
                return;

            if (flight != null)
                flight.Remount(pose);
            else
                gameObject.SetActive(true);
            kickedOut = false;
        }

        private void Knock()
        {
            if (knockSource != null && knockClip != null)
                knockSource.PlayOneShot(knockClip);
        }
    }
}
