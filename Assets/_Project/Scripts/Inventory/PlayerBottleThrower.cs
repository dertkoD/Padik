using System;
using UnityEngine;
using Padik.Combat;

namespace Padik.Inventory
{
    public sealed class PlayerBottleThrower : MonoBehaviour
    {
        [SerializeField] private BottleProjectile bottlePrefab;
        [SerializeField] private Transform bottleHoldPoint;
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Collider playerCollider;
        [SerializeField, Min(0.1f)] private float throwSpeed = 22f;
        [SerializeField] private DamageableRegistry damageables;
        [SerializeField] private PlayerBurp burp;
        
        private BottleProjectile heldBottle;

        public bool TryEquip()
        {
            if (!isActiveAndEnabled || heldBottle != null ||
                bottlePrefab == null || bottleHoldPoint == null ||
                aimCamera == null || playerCollider == null
                || (burp != null && burp.IsPending))
                return false;
            
            heldBottle = Instantiate(bottlePrefab, bottleHoldPoint, false);
            heldBottle.transform.SetLocalPositionAndRotation(
                Vector3.zero, Quaternion.identity);
            
            return true;
        }

        public bool TryThrow()
        {
            if (heldBottle == null)
                return false;

            BottleProjectile bottle = heldBottle;
            heldBottle = null;
            bottle.Launch( aimCamera.transform.forward * throwSpeed, playerCollider, damageables);
            burp?.StartCountdown();
            return true;
        }

        private void OnDisable()
        {
            if (heldBottle != null)
                Destroy(heldBottle.gameObject);
            
            heldBottle = null;
        }
    }
}
