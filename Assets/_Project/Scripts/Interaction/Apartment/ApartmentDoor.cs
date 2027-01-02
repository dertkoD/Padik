using System;
using Padik.Combat;
using UnityEngine;
using UnityEngine.AI;

namespace Padik.Interaction
{
    [DisallowMultipleComponent]
    public sealed class ApartmentDoor : MonoBehaviour, IDamageable
    {
        [SerializeField] private AudioSource knockSource;
        [SerializeField] private AudioClip knockClip;
        [SerializeField] private DoorFlight flight;
        [SerializeField, Tooltip("Optional carving obstacle that blocks the doorway only while the door is mounted.")]
        private NavMeshObstacle navigationObstacle;
        [SerializeField, Tooltip("Optional stationary navigation link to activate only after this door leaves its frame.")]
        private GameObject openPassageLink;

        private bool kickedOut;

        public bool CanReceiveDamage => isActiveAndEnabled && !kickedOut;
        public event Action OnKickedOut;
        public static event Action<Vector3> NavigationChanged;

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
                    SetObstacle(false, transform.position);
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
            SetObstacle(true, pose.position);
        }

        private void SetObstacle(bool mounted, Vector3 doorway)
        {
            if (navigationObstacle == null || navigationObstacle.enabled == mounted)
                return;

            navigationObstacle.enabled = mounted;
            if (openPassageLink != null)
                openPassageLink.SetActive(!mounted);
            NavigationChanged?.Invoke(doorway);
        }

        private void Knock()
        {
            if (knockSource != null && knockClip != null)
                knockSource.PlayOneShot(knockClip);
        }
    }
}
