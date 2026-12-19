using UnityEngine;

namespace Padik.Combat
{
    [DisallowMultipleComponent]
    public sealed class EnemyBloodVfx : MonoBehaviour
    {
        [SerializeField] private EnemyHealth health;
        [SerializeField] private BloodHitConfig config;
        [SerializeField] private ParticleSystem particles;

        private Transform emitter;

        private void Awake() => emitter = particles.transform;

        private void OnEnable() => health.OnDamageApplied += EmitHit;

        private void OnDisable()
        {
            health.OnDamageApplied -= EmitHit;
            particles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void EmitHit(DamageInfo hit)
        {
            int count = hit.AttackType == AttackType.BleedTick
                ? (hit.Bleeding != null ? hit.Bleeding.TickParticles : 0)
                : config.GetParticleCount(hit.Amount);
            if (count <= 0)
                return;

            Vector3 direction = hit.Direction;
            if (direction.sqrMagnitude < 0.0001f)
                direction = hit.HitPosition - hit.AttackerPosition;
            if (direction.sqrMagnitude < 0.0001f)
                direction = transform.forward;

            Vector3 sprayDirection = direction.normalized + hit.LateralDirection * config.PunchLateralWeight;
            emitter.SetPositionAndRotation(hit.HitPosition, Quaternion.LookRotation(sprayDirection));
            if (!particles.isPlaying)
                particles.Play(false);
            particles.Emit(count);
        }
    }
}
