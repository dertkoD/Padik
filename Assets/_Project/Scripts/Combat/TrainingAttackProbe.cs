using System;
using System.Collections;
using Padik.Interaction;
using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class TrainingAttackProbe : MonoBehaviour, IInteractable
    {
        [SerializeField] private EnemyHealth health;
        [SerializeField] private Transform attackOrigin;
        [SerializeField] private PlayerDamageReceiver target;
        [SerializeField] private Collider targetCollider;
        [SerializeField, Min(0.01f)] private float delay = 0.75f;
        [SerializeField, Min(0.01f)] private float attackRange = 8f;
        [SerializeField, Min(0f)] private float damage = 10f;
        [SerializeField] private LayerMask obstacleLayers = Physics.DefaultRaycastLayers;

        private Coroutine pending;

        public string Prompt => "Test Attack";
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public bool CanInteract => isActiveAndEnabled && pending == null && !health.IsDefeated
            && target != null && target.CanReceiveDamage;
#else
        public bool CanInteract => false;
#endif
        public event Action<DamageResult> OnTestAttackResolved;
        public event Action<bool> OnAttackWindupChanged;

        public void Interact()
        {
            if (!CanInteract)
                return;

            pending = StartCoroutine(AttackAfterDelay());
            OnAttackWindupChanged?.Invoke(true);
        }

        private void OnDisable()
        {
            if (pending == null)
                return;

            StopCoroutine(pending);
            EndWindup();
        }

        private IEnumerator AttackAfterDelay()
        {
            double due = Time.timeAsDouble + Mathf.Max(0.01f, delay);
            do
            {
                yield return null;
                if (health.IsDefeated)
                {
                    EndWindup();
                    yield break;
                }
            }
            while (Time.timeAsDouble < due);

            EndWindup();
            if (target == null || !target.CanReceiveDamage || targetCollider == null || !targetCollider.enabled)
                yield break;

            Vector3 origin = attackOrigin.position;
            Vector3 offset = targetCollider.bounds.center - origin;
            float distance = offset.magnitude;
            if (distance <= 0.001f || distance > attackRange)
                yield break;

            Vector3 direction = offset / distance;
            if (!Physics.Raycast(origin, direction, out var hit, distance, obstacleLayers, QueryTriggerInteraction.Ignore)
                || hit.collider != targetCollider)
                yield break;

            var info = new DamageInfo(damage, AttackType.Light, origin, hit.point, direction, false);
            DamageResult result = target.ReceiveDamage(info);
            OnTestAttackResolved?.Invoke(result);
        }

        private void EndWindup()
        {
            pending = null;
            OnAttackWindupChanged?.Invoke(false);
        }
    }
}
