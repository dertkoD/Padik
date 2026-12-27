using System.Collections.Generic;
using Padik.Combat;
using Padik.Enemies;
using UnityEngine;

namespace Padik.Audio
{
    [DisallowMultipleComponent]
    public sealed class AdaptiveMusicController : MonoBehaviour
    {
        [SerializeField] private AdaptiveMusicConfig config;
        [SerializeField] private AudioSource music;
        [SerializeField] private AudioLowPassFilter lowPass;
        [SerializeField] private EnemyTarget playerTarget;
        [SerializeField] private PlayerCombat playerCombat;

        private readonly HashSet<EnemyStateMachine> threats = new();
        private double exitAt;
        private double transitionStartedAt;
        private float transitionDuration;
        private float transitionFrom;
        private float transitionTo;
        private float mix;
        private float explorationLogCutoff;
        private float combatLogCutoff;
        private bool transitioning;
        private bool started;

        private void OnEnable()
        {
            EnemyStateMachine.OnEngagementChanged += HandleEngagement;
            playerCombat.OnAttackResolved += HandlePlayerAttack;

            foreach (var enemy in EnemyStateMachine.ActiveEngagements)
                if (enemy.EngagedTarget == playerTarget)
                    threats.Add(enemy);

            if (started)
                StartMusic();
        }

        private void Start()
        {
            started = true;
            StartMusic();
        }

        private void OnDisable()
        {
            EnemyStateMachine.OnEngagementChanged -= HandleEngagement;
            playerCombat.OnAttackResolved -= HandlePlayerAttack;
            threats.Clear();
            transitioning = false;
            exitAt = double.PositiveInfinity;
            music.Stop();
        }

        private void StartMusic()
        {
            mix = transitionTo = 0f;
            transitioning = false;
            exitAt = double.PositiveInfinity;
            explorationLogCutoff = Mathf.Log(config.ExplorationCutoffFrequency);
            combatLogCutoff = Mathf.Log(config.CombatCutoffFrequency);
            ApplyMix();

            music.clip = config.MusicClip;
            if (music.clip != null)
                music.Play();

            if (threats.Count != 0)
                EnterCombat(Time.unscaledTimeAsDouble);
        }

        private void HandleEngagement(EnemyStateMachine enemy)
        {
            bool previouslyEngaged = threats.Count != 0;
            if (enemy.EngagedTarget == playerTarget)
                threats.Add(enemy);
            else
                threats.Remove(enemy);

            if (!started)
                return;

            bool currentlyEngaged = threats.Count != 0;
            if (previouslyEngaged == currentlyEngaged)
                return;

            double now = Time.unscaledTimeAsDouble;
            if (currentlyEngaged)
                EnterCombat(now);
            else
                exitAt = now + config.CombatExitDelay;
        }

        private void HandlePlayerAttack(AttackReport report)
        {
            // A single lethal strike can end a fight before the enemy ever enters an alert state.
            if (!started || threats.Count != 0 || !report.HitEnemy || report.Outcome != AttackOutcome.Hit)
                return;

            double now = Time.unscaledTimeAsDouble;
            EnterCombat(now);
            exitAt = now + config.CombatExitDelay;
        }

        private void EnterCombat(double now)
        {
            exitAt = double.PositiveInfinity;
            if (transitionTo != 1f)
                BeginTransition(1f, config.CombatEnterDuration, now);
        }

        private void Update()
        {
            if (!transitioning && double.IsPositiveInfinity(exitAt))
                return;

            double now = Time.unscaledTimeAsDouble;
            if (now >= exitAt)
            {
                exitAt = double.PositiveInfinity;
                BeginTransition(0f, config.CombatExitDuration, now);
            }

            if (!transitioning)
                return;

            float progress = Mathf.Clamp01((float)(now - transitionStartedAt) / transitionDuration);
            mix = Mathf.Lerp(transitionFrom, transitionTo, progress);
            ApplyMix();
            transitioning = progress < 1f;
        }

        private void BeginTransition(float goal, float duration, double now)
        {
            transitionFrom = mix;
            transitionTo = goal;
            transitionStartedAt = now;
            transitionDuration = duration;
            transitioning = duration > 0f && mix != goal;
            if (!transitioning)
            {
                mix = goal;
                ApplyMix();
            }
        }

        private void ApplyMix()
        {
            music.volume = config.MasterMusicVolume * Mathf.Lerp(config.ExplorationVolume, config.CombatVolume, mix);
            lowPass.cutoffFrequency = mix <= 0f ? config.ExplorationCutoffFrequency
                : mix >= 1f ? config.CombatCutoffFrequency
                : Mathf.Exp(Mathf.Lerp(explorationLogCutoff, combatLogCutoff, mix));
        }
    }
}
