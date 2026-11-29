using System.Collections.Generic;
using Padik.Combat;
using Padik.Energy;
using UnityEngine;


namespace Padik.Inventory
{
    [DisallowMultipleComponent]
    public sealed class PlayerBurp : MonoBehaviour
    {
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private Collider playerBody;
        [SerializeField] private DamageableRegistry damageables;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip burpSound;

        [SerializeField, Min(0.1f)] private float delay = 3f;
        [SerializeField, Min(0.1f)] private float radius = 6f;
        [SerializeField, Min(0f)] private float verticalRange = 2.5f;
        [SerializeField, Min(0f)] private float stunDuration = 1.75f;
        [SerializeField, Min(0f)] private float pushSpeed = 5f;

        private readonly HashSet<EnemyHealth> affected = new();
        private float timeLeft;

        public bool IsPending => timeLeft > 0f;

        private void OnEnable()
        {
            energy.OnEnergyDepleted += Cancel;
            energy.OnRunStarted += Cancel;
            Cancel();
        }

        private void OnDisable()
        {
            energy.OnEnergyDepleted -= Cancel;
            energy.OnRunStarted -= Cancel;
            Cancel();
        }

        public void StartCountdown()
        {
            if (!isActiveAndEnabled || energy.IsDepleted || IsPending)
                return;

            timeLeft = delay;
        }

        private void Update()
        {
            if (!IsPending)
                return;

            timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);

            if (timeLeft > 0f)
                return;

            Cancel();
            ReleaseBurp();
        }

        private void Cancel()
        {
            timeLeft = 0f;
        }

        private void ReleaseBurp()
        {
            if (audioSource != null && burpSound != null)
                audioSource.PlayOneShot(burpSound);

            Vector3 center = playerBody.bounds.center;
            var hits = Physics.OverlapSphere(
                center, radius, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);

            affected.Clear();

            foreach (var hit in hits)
            {
                if (!damageables.TryResolve(hit, out var target) ||
                    target is not EnemyHealth enemy)
                    continue;

                Vector3 offset = hit.bounds.center - center;

                if (Mathf.Abs(offset.y) > verticalRange || !affected.Add(enemy))
                    continue;

                if (new Vector2(offset.x, offset.z).sqrMagnitude < 0.0001f)
                    offset = transform.forward;

                enemy.ApplyControl(stunDuration, offset, pushSpeed);
            }

            affected.Clear();
        }
    }
}