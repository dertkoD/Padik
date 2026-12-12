using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using Padik.Combat;
using UnityEditor;
using UnityEngine;

namespace Padik.Tests
{
    public sealed class PlayerBlockTests
    {
        private GameObject owner;
        private CombatConfig config;
        private PlayerBlock block;

        [SetUp]
        public void SetUp()
        {
            owner = new GameObject("PlayerBlock test");
            config = ScriptableObject.CreateInstance<CombatConfig>();
            block = owner.AddComponent<PlayerBlock>();
            using var settings = new SerializedObject(block);
            settings.FindProperty("config").objectReferenceValue = config;
            settings.FindProperty("facing").objectReferenceValue = owner.transform;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(owner);
            Object.DestroyImmediate(config);
        }

        [Test]
        public void TwoFrontHitsAreAbsorbedAndTheThirdBreaksTheBlock()
        {
            int breaks = 0;
            block.OnBlockBroken += () => breaks++;
            SetBlocking(true);

            Assert.That(TryBlock(FrontHit()), Is.True);
            Assert.That(block.Charges, Is.EqualTo(1));
            Assert.That(TryBlock(FrontHit()), Is.True);
            Assert.That(block.Charges, Is.Zero);
            Assert.That(TryBlock(FrontHit()), Is.False);
            Assert.That(block.IsBlocking, Is.False);
            Assert.That(TryBlock(FrontHit()), Is.False);
            Assert.That(breaks, Is.EqualTo(1));
        }

        [Test]
        public void TogglingBlockKeepsSpentChargesAndRestorationNotifiesOnce()
        {
            var observed = new List<int>();
            block.OnChargesChanged += observed.Add;
            SetBlocking(true);
            Assert.That(TryBlock(FrontHit()), Is.True);

            SetBlocking(false);
            SetBlocking(true);
            Assert.That(block.Charges, Is.EqualTo(1));
            Invoke("RestoreCharges");
            Invoke("RestoreCharges");

            Assert.That(block.Charges, Is.EqualTo(2));
            Assert.That(observed, Is.EqualTo(new[] { 1, 2 }));
        }

        [Test]
        public void HeavyBypassAndRearHitsDoNotSpendBlockCharges()
        {
            SetBlocking(true);

            Assert.That(TryBlock(new DamageInfo(20f, AttackType.Heavy,
                Vector3.forward, Vector3.zero, Vector3.back, false)), Is.False);
            Assert.That(TryBlock(new DamageInfo(10f, AttackType.Light,
                Vector3.forward, Vector3.zero, Vector3.back, true)), Is.False);
            Assert.That(TryBlock(new DamageInfo(10f, AttackType.Light,
                Vector3.back, Vector3.zero, Vector3.forward, false)), Is.False);
            Assert.That(block.Charges, Is.EqualTo(2));
            Assert.That(block.IsBlocking, Is.True);
        }

        private static DamageInfo FrontHit() =>
            new(10f, AttackType.Light, Vector3.forward, Vector3.zero, Vector3.back, false);

        private void SetBlocking(bool active) => Invoke("SetBlocking", active);
        private bool TryBlock(DamageInfo hit) => (bool)Invoke("TryBlock", hit);

        private object Invoke(string method, params object[] arguments) =>
            typeof(PlayerBlock).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(block, arguments);
    }
}
