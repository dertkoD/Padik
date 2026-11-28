using System.Collections.Generic;
using NUnit.Framework;
using Padik.Energy;
using UnityEditor;
using UnityEngine;

namespace Padik.Tests
{
    public sealed class PlayerEnergyTests
    {
        private GameObject player;
        private PlayerEnergy energy;

        [SetUp]
        public void SetUp()
        {
            player = new GameObject("PlayerEnergy test");
            energy = player.AddComponent<PlayerEnergy>();
            energy.BeginNewRun();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(player);
        }

        [Test]
        public void NewRunStartsWithFullEnergy()
        {
            Assert.That(energy.CurrentEnergy, Is.EqualTo(100f));
            Assert.That(energy.MaxEnergy, Is.EqualTo(100f));
            Assert.That(energy.NormalizedEnergy, Is.EqualTo(1f));
            Assert.That(energy.IsDepleted, Is.False);
        }

        [Test]
        public void TrySpendRequiresEnoughEnergy()
        {
            Assert.That(energy.HasEnough(32.5f), Is.True);
            Assert.That(energy.TrySpend(32.5f), Is.True);
            Assert.That(energy.CurrentEnergy, Is.EqualTo(67.5f));
            Assert.That(energy.HasEnough(67.51f), Is.False);
            Assert.That(energy.TrySpend(67.51f), Is.False);
            Assert.That(energy.CurrentEnergy, Is.EqualTo(67.5f));
        }

        [Test]
        public void DamageAndRestorationRespectLimits()
        {
            energy.TakeDamage(30.5f);
            energy.Restore(12.5f);
            Assert.That(energy.CurrentEnergy, Is.EqualTo(82f));
            Assert.That(energy.NormalizedEnergy, Is.EqualTo(0.82f).Within(0.0001f));
            energy.Restore(50f);
            Assert.That(energy.CurrentEnergy, Is.EqualTo(100f));
            energy.Drain(150f);
            Assert.That(energy.CurrentEnergy, Is.EqualTo(0f));
        }

        [TestCase(-1f)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        [TestCase(float.NegativeInfinity)]
        public void InvalidInputDoesNotChangeEnergy(float value)
        {
            energy.Drain(20f);
            int changes = 0;
            energy.OnEnergyChanged += (_, _) => changes++;

            Assert.That(energy.HasEnough(value), Is.False);
            Assert.That(energy.TrySpend(value), Is.False);
            energy.Drain(value);
            energy.TakeDamage(value);
            energy.Restore(value);

            Assert.That(energy.CurrentEnergy, Is.EqualTo(80f));
            Assert.That(changes, Is.Zero);
        }

        [Test]
        public void ChangeEventOnlyReportsActualChanges()
        {
            var changes = new List<(float current, float max)>();
            energy.OnEnergyChanged += (current, max) => changes.Add((current, max));

            energy.BeginNewRun();
            energy.Restore(1f);
            energy.Drain(0f);
            energy.TrySpend(10.25f);
            energy.TrySpend(100f);
            energy.Restore(5f);

            Assert.That(changes, Is.EqualTo(new[] { (89.75f, 100f), (94.75f, 100f) }));
        }

        [Test]
        public void DepletionLocksEnergyUntilTheNextRun()
        {
            int defeats = 0;
            energy.OnEnergyDepleted += () => defeats++;

            Assert.That(energy.TrySpend(100f), Is.True);
            energy.TakeDamage(5f);
            energy.Drain(5f);
            energy.Restore(100f);
            Assert.That(energy.TrySpend(0f), Is.False);
            Assert.That(energy.IsDepleted, Is.True);
            Assert.That(energy.CurrentEnergy, Is.Zero);
            Assert.That(defeats, Is.EqualTo(1));

            energy.BeginNewRun();
            Assert.That(energy.CurrentEnergy, Is.EqualTo(100f));
            Assert.That(energy.IsDepleted, Is.False);
            energy.TakeDamage(100f);
            Assert.That(defeats, Is.EqualTo(2));
        }

        [Test]
        public void NewRunUsesConfiguredLimits()
        {
            using var settings = new SerializedObject(energy);
            settings.FindProperty("maxEnergy").floatValue = 80f;
            settings.FindProperty("startingEnergy").floatValue = 90f;
            settings.ApplyModifiedPropertiesWithoutUndo();
            energy.BeginNewRun();

            Assert.That(energy.CurrentEnergy, Is.EqualTo(80f));
            Assert.That(energy.MaxEnergy, Is.EqualTo(80f));
        }
    }
}
