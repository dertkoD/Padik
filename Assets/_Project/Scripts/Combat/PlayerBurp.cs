using System;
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

        [SerializeField] private BeerCombatConfig config;

        private readonly HashSet<EnemyHealth> affected = new();
        private Collider[] overlapBuffer = new Collider[32];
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

            timeLeft = config.BurpDelay;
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
            int count;
            while ((count = Physics.OverlapSphereNonAlloc(center, config.BurpRadius, overlapBuffer,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) == overlapBuffer.Length)
            {
                Array.Resize(ref overlapBuffer, overlapBuffer.Length * 2);
            }

            for (int i = 0; i < count; i++)
            {
                Collider hit = overlapBuffer[i];
                overlapBuffer[i] = null;
                if (!damageables.TryResolve(hit, out var target) ||
                    target is not EnemyHealth enemy)
                    continue;

                Vector3 offset = hit.bounds.center - center;

                if (Mathf.Abs(offset.y) > config.BurpVerticalRange || !affected.Add(enemy))
                    continue;

                if (new Vector2(offset.x, offset.z).sqrMagnitude < 0.0001f)
                    offset = transform.forward;

                enemy.ApplyControl(config.BurpStunDuration, offset, config.BurpPushSpeed);
            }

            affected.Clear();
        }
    }
}