using System.Reflection;
using NUnit.Framework;
using Padik.Combat;
using Padik.Health;
using UnityEditor;
using UnityEngine;

namespace Padik.Tests
{
    public sealed class PlayerHealthTests
    {
        private GameObject player;
        private PlayerHealthConfig config;
        private PlayerHealth health;

        [SetUp]
        public void SetUp()
        {
            player = new GameObject("PlayerHealth test");
            config = ScriptableObject.CreateInstance<PlayerHealthConfig>();
            health = player.AddComponent<PlayerHealth>();
            using var settings = new SerializedObject(health);
            settings.FindProperty("config").objectReferenceValue = config;
            settings.ApplyModifiedPropertiesWithoutUndo();
            InitializeHealth();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(player);
            Object.DestroyImmediate(config);
        }

        [Test]
        public void StartsWithFullHealth()
        {
            Assert.That(health.CurrentHealth, Is.EqualTo(10));
            Assert.That(health.MaxHealth, Is.EqualTo(10));
            Assert.That(health.IsDead, Is.False);
        }

        [TestCase(float.Epsilon, 1)]
        [TestCase(9.9f, 1)]
        [TestCase(10f, 1)]
        [TestCase(10.1f, 2)]
        [TestCase(20f, 2)]
        public void IncomingDamageRoundsUpToWholeCells(float damageUnits, int cells)
        {
            Assert.That(health.TakeDamage(damageUnits), Is.EqualTo(cells));
            Assert.That(health.CurrentHealth, Is.EqualTo(10 - cells));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void InvalidDamageLeavesHealthUnchanged(float damageUnits)
        {
            int changes = 0;
            health.OnHealthChanged += (_, _) => changes++;

            Assert.That(health.TakeDamage(damageUnits), Is.Zero);
            Assert.That(health.CurrentHealth, Is.EqualTo(10));
            Assert.That(changes, Is.Zero);
        }

        [Test]
        public void RestorationReportsActualHealthGained()
        {
            int restorations = 0;
            health.OnHealthRestored += () => restorations++;
            Assert.That(health.Restore(1), Is.Zero);
            Assert.That(health.TakeDamage(20f), Is.EqualTo(2));
            Assert.That(health.Restore(-1), Is.Zero);
            Assert.That(restorations, Is.Zero);
            Assert.That(health.Restore(1), Is.EqualTo(1));
            Assert.That(health.Restore(int.MaxValue), Is.EqualTo(1));
            Assert.That(health.Restore(1), Is.Zero);
            Assert.That(restorations, Is.EqualTo(2));
            Assert.That(health.CurrentHealth, Is.EqualTo(10));
        }

        [Test]
        public void LethalDamageClampsToZeroAndSignalsDeathOnce()
        {
            int deaths = 0;
            int changes = 0;
            health.OnHealthChanged += (current, maximum) =>
            {
                Assert.That(current, Is.Zero);
                Assert.That(maximum, Is.EqualTo(10));
                changes++;
            };
            health.OnDied += () =>
            {
                Assert.That(health.IsDead, Is.True);
                Assert.That(changes, Is.EqualTo(1));
                deaths++;
            };

            Assert.That(health.TakeDamage(float.MaxValue), Is.EqualTo(10));
            Assert.That(health.TakeDamage(10f), Is.Zero);
            Assert.That(health.Restore(10), Is.Zero);
            Assert.That(health.CurrentHealth, Is.Zero);
            Assert.That(deaths, Is.EqualTo(1));
        }

        [Test]
        public void StartingHealthAndDamageScaleComeFromConfig()
        {
            using var settings = new SerializedObject(config);
            settings.FindProperty("maximumHealth").intValue = 6;
            settings.FindProperty("damageUnitsPerHealthPoint").intValue = 5;
            settings.ApplyModifiedPropertiesWithoutUndo();
            int restorations = 0;
            health.OnHealthRestored += () => restorations++;
            InitializeHealth();

            Assert.That(restorations, Is.Zero);
            Assert.That(health.MaxHealth, Is.EqualTo(6));
            Assert.That(health.CurrentHealth, Is.EqualTo(6));
            Assert.That(health.TakeDamage(10f), Is.EqualTo(2));
        }

        [Test]
        public void DamageReceiverPreservesBlockAndConvertsNormalHits()
        {
            var combatConfig = ScriptableObject.CreateInstance<CombatConfig>();
            try
            {
                var block = player.AddComponent<PlayerBlock>();
                using var blockSettings = new SerializedObject(block);
                blockSettings.FindProperty("config").objectReferenceValue = combatConfig;
                blockSettings.FindProperty("facing").objectReferenceValue = player.transform;
                blockSettings.ApplyModifiedPropertiesWithoutUndo();

                var receiver = player.AddComponent<PlayerDamageReceiver>();
                using var receiverSettings = new SerializedObject(receiver);
                receiverSettings.FindProperty("health").objectReferenceValue = health;
                receiverSettings.FindProperty("playerBlock").objectReferenceValue = block;
                receiverSettings.ApplyModifiedPropertiesWithoutUndo();

                var normalHit = new DamageInfo(10f, AttackType.Light, Vector3.forward,
                    Vector3.zero, Vector3.back, false);

                var setBlocking = typeof(PlayerBlock).GetMethod("SetBlocking", BindingFlags.Instance | BindingFlags.NonPublic);
                setBlocking.Invoke(block, new object[] { true });
                Assert.That(receiver.ReceiveDamage(normalHit).Outcome, Is.EqualTo(DamageOutcome.Blocked));
                Assert.That(health.CurrentHealth, Is.EqualTo(10));

                setBlocking.Invoke(block, new object[] { false });
                var result = receiver.ReceiveDamage(normalHit);
                Assert.That(result.Outcome, Is.EqualTo(DamageOutcome.Applied));
                Assert.That(result.AppliedDamage, Is.EqualTo(1));
                Assert.That(health.CurrentHealth, Is.EqualTo(9));
            }
            finally
            {
                Object.DestroyImmediate(combatConfig);
            }
        }

        private void InitializeHealth()
        {
            // Edit Mode does not invoke the MonoBehaviour's Awake when adding the component.
            typeof(PlayerHealth).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(health, null);
        }
    }
}
