using System;
using Padik.Energy;
using Padik.Player;
using UnityEngine;

namespace Padik.Safezones
{
    [DisallowMultipleComponent]
    public sealed class PlayerSafezone : MonoBehaviour
    {
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private EnergyAutoDrain autoDrain;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private CharacterController body;
        [SerializeField] private Safezone[] zones = Array.Empty<Safezone>();

        private bool[] wasInside;
        private Vector3 footOffset;
        private Transform bodyTransform;
        private Vector3 lastFootPosition;
        private bool started;
        private bool resumeAutoDrain;

        public bool IsInside { get; private set; }
        public bool HasActiveZone { get; private set; }
        public bool IsAutoDrainProtected { get; private set; }
        public bool IsEnemyProtected { get; private set; }
        public bool IsDeathzoneProtected { get; private set; }
        public event Action OnDeathzoneProtectionChanged;

        private void Awake()
        {
            wasInside = new bool[zones.Length];
            bodyTransform = body.transform;
            footOffset = body.center - Vector3.up * (body.height * 0.5f);
        }

        private void OnEnable()
        {
            movement.OnMovementStep += OnMovementStep;
            foreach (Safezone zone in zones)
                zone.OnActivityChanged += Refresh;
            if (started)
                Refresh();
        }

        private void Start()
        {
            started = true;
            Refresh();
        }

        private void OnDisable()
        {
            movement.OnMovementStep -= OnMovementStep;
            foreach (Safezone zone in zones)
                zone.OnActivityChanged -= Refresh;
            Array.Clear(wasInside, 0, wasInside.Length);
            IsInside = HasActiveZone = IsEnemyProtected = false;
            ApplyDrainProtection(false);
            ApplyDeathzoneProtection(false);
        }

        public bool ProtectsFromDeathzoneAtPlayer()
        {
            if (!isActiveAndEnabled)
                return false;

            Vector3 position = bodyTransform.TransformPoint(footOffset);
            foreach (Safezone zone in zones)
                if (zone.Config.ProtectFromDeathzone && zone.Contains(position))
                    return true;
            return false;
        }

        private void OnMovementStep(Vector3 start, Vector3 end, float travelSeconds)
        {
            if (started && lastFootPosition != end)
                RefreshAt(end);
        }

        private void Refresh()
        {
            if (started)
                RefreshAt(bodyTransform.TransformPoint(footOffset));
        }

        private void RefreshAt(Vector3 position)
        {
            lastFootPosition = position;
            bool active = false;
            bool inside = false;
            bool drainProtection = false;
            bool enemyProtection = false;
            bool deathzoneProtection = false;
            float restore = 0f;

            for (int i = 0; i < zones.Length; i++)
            {
                Safezone zone = zones[i];
                active |= zone.IsActive;
                bool contains = zone.Contains(position);
                if (contains)
                {
                    SafezoneConfig config = zone.Config;
                    inside = true;
                    drainProtection |= config.SuspendAutoDrain;
                    enemyProtection |= config.ProtectFromEnemies;
                    deathzoneProtection |= config.ProtectFromDeathzone;
                    if (!wasInside[i])
                        restore = Mathf.Max(restore, config.EnergyRestore);
                }

                wasInside[i] = contains;
            }

            HasActiveZone = active;
            IsInside = inside;
            IsEnemyProtected = enemyProtection;
            ApplyDrainProtection(drainProtection);
            if (restore > 0f)
                energy.Restore(restore);
            ApplyDeathzoneProtection(deathzoneProtection);
        }

        private void ApplyDrainProtection(bool protect)
        {
            if (IsAutoDrainProtected == protect)
                return;

            IsAutoDrainProtected = protect;
            if (protect)
                resumeAutoDrain = autoDrain.IsAutoDrainEnabled;

            autoDrain.SetAutoDrainEnabled(!protect && resumeAutoDrain);
        }

        private void ApplyDeathzoneProtection(bool protect)
        {
            if (IsDeathzoneProtected == protect)
                return;

            IsDeathzoneProtected = protect;
            OnDeathzoneProtectionChanged?.Invoke();
        }
    }
}
