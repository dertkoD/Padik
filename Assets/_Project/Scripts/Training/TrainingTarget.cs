using Padik.Combat;
using Padik.Enemies;
using Padik.UI;
using UnityEngine;

namespace Padik.Training
{
    [DisallowMultipleComponent]
    public sealed class TrainingTarget : MonoBehaviour
    {
        [SerializeField, Tooltip("Health of the reusable training opponent.")]
        private EnemyHealth health;

        [SerializeField, Tooltip("Enemy controller that retains hit reactions and movement with autonomous combat disabled.")]
        private EnemyStateMachine enemy;

        [SerializeField, Tooltip("Sprite view to restore when the opponent is reset.")]
        private EnemySpriteView appearance;

        internal EnemyHealth Health => health;

        private void Awake()
        {
            enemy.SetAutomaticAggression(false);
            enemy.SetAutonomousCombatEnabled(false);
        }

        public void Respawn()
        {
            enemy.ResetAtSpawn();
            appearance.ResetAppearance();
        }
    }
}
