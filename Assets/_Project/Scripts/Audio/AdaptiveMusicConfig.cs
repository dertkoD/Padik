using UnityEngine;

namespace Padik.Audio
{
    [CreateAssetMenu(menuName = "Padik/Audio/Adaptive Music Config")]
    public sealed class AdaptiveMusicConfig : ScriptableObject
    {
        [SerializeField, Tooltip("The music clip that loops throughout the level.")]
        private AudioClip musicClip;

        [SerializeField, Range(0f, 1f), Tooltip("Overall music gain applied to both exploration and combat.")]
        private float masterMusicVolume = 1f;

        [SerializeField, Range(0f, 1f), Tooltip("Music gain during exploration, multiplied by the master gain.")]
        private float explorationVolume = .4f;

        [SerializeField, Range(0f, 1f), Tooltip("Music gain during combat, multiplied by the master gain.")]
        private float combatVolume = 1f;

        [SerializeField, Range(10f, 22000f), Tooltip("Low-pass cutoff in Hz while exploring. Lower values sound muffled.")]
        private float explorationCutoffFrequency = 800f;

        [SerializeField, Range(10f, 22000f), Tooltip("Low-pass cutoff in Hz during combat.")]
        private float combatCutoffFrequency = 22000f;

        [SerializeField, Min(0f), Tooltip("Real-time seconds to bring music into combat from the current mix.")]
        private float combatEnterDuration = .4f;

        [SerializeField, Min(0f), Tooltip("Real-time seconds to fade music back to exploration.")]
        private float combatExitDuration = 1.5f;

        [SerializeField, Min(0f), Tooltip("Real-time seconds with no threats before fading back to exploration.")]
        private float combatExitDelay = 3f;

        public AudioClip MusicClip => musicClip;
        public float MasterMusicVolume => masterMusicVolume;
        public float ExplorationVolume => explorationVolume;
        public float CombatVolume => combatVolume;
        public float ExplorationCutoffFrequency => explorationCutoffFrequency;
        public float CombatCutoffFrequency => combatCutoffFrequency;
        public float CombatEnterDuration => combatEnterDuration;
        public float CombatExitDuration => combatExitDuration;
        public float CombatExitDelay => combatExitDelay;
    }
}
