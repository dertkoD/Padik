using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Padik.Player
{
    [DefaultExecutionOrder(10)]
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;

        private InputActionAsset runtimeActions;
        private InputActionMap gameplay;
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction interactAction;
        private InputAction attackAction;
        private InputAction blockAction;
        private InputAction kickAction;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private InputAction kickCooldownToggleAction;
#endif
        private enum CombatButton { Attack, Block, Kick }
        private readonly List<(CombatButton Button, bool Pressed, double Time)> combatChanges = new(16);
        private InputControl heldAttack;
        private InputControl heldBlock;
        private InputControl heldKick;
        private InputControl suppressedAttack;
        private InputControl suppressedBlock;
        private InputControl suppressedKick;
        private bool combatInputFocused = true;
        private int deviceCancellationFrame = -1;

        public Vector2 Move => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 Look => lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
        public bool InteractPressedThisFrame =>
            interactAction != null && interactAction.enabled && interactAction.WasPressedThisFrame();
        public bool IsAttackHeld => combatInputFocused && attackAction.enabled
            && heldAttack is ButtonControl { isPressed: true };

        public event Action<double> OnAttackPressed;
        public event Action<double> OnAttackReleased;
        public event Action<bool, double> OnBlockChanged;
        public event Action<double> OnKickPressed;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public event Action OnKickCooldownTogglePressed;
#endif
        public event Action OnCombatInputCancelled;

        private void Awake()
        {
            runtimeActions = Instantiate(inputActions);
            gameplay = runtimeActions.FindActionMap("Gameplay", throwIfNotFound: true);
            moveAction = gameplay.FindAction("Move", throwIfNotFound: true);
            lookAction = gameplay.FindAction("Look", throwIfNotFound: true);
            interactAction = gameplay.FindAction("Interact", throwIfNotFound: true);
            attackAction = gameplay.FindAction("Attack", throwIfNotFound: true);
            blockAction = gameplay.FindAction("Block", throwIfNotFound: true);
            kickAction = gameplay.FindAction("Kick", throwIfNotFound: true);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            kickCooldownToggleAction = gameplay.AddAction("DebugToggleKickCooldown", InputActionType.Button, "<Keyboard>/l");
#endif
        }

        private void OnEnable()
        {
            attackAction.performed += ReadAttack;
            blockAction.performed += ReadBlock;
            kickAction.performed += ReadKick;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            kickCooldownToggleAction.performed += ReadKickCooldownToggle;
#endif
            InputSystem.onActionChange += HandleActionChange;
            InputSystem.onDeviceChange += HandleDeviceChange;
            gameplay.Enable();
        }

        private void OnDisable()
        {
            InputSystem.onActionChange -= HandleActionChange;
            InputSystem.onDeviceChange -= HandleDeviceChange;
            CancelCombatInput(false);
            gameplay.Disable();
            attackAction.performed -= ReadAttack;
            blockAction.performed -= ReadBlock;
            kickAction.performed -= ReadKick;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            kickCooldownToggleAction.performed -= ReadKickCooldownToggle;
#endif
        }

        // Pass-through bindings report both button values. Cancellation has its own path.
        private void ReadAttack(InputAction.CallbackContext context)
        {
            if (ReadCombatButton(context, ref heldAttack, ref suppressedAttack, out bool pressed))
                combatChanges.Add((CombatButton.Attack, pressed, context.time));
        }

        private void ReadBlock(InputAction.CallbackContext context)
        {
            if (ReadCombatButton(context, ref heldBlock, ref suppressedBlock, out bool pressed))
                combatChanges.Add((CombatButton.Block, pressed, context.time));
        }

        private void ReadKick(InputAction.CallbackContext context)
        {
            if (ReadCombatButton(context, ref heldKick, ref suppressedKick, out bool pressed) && pressed)
                combatChanges.Add((CombatButton.Kick, true, context.time));
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void ReadKickCooldownToggle(InputAction.CallbackContext context)
        {
            if (combatInputFocused)
                OnKickCooldownTogglePressed?.Invoke();
        }
#endif

        private void Update()
        {
            // Input System callbacks arrive before Update. Resolve combat after look and movement.
            for (int i = 0; i < combatChanges.Count; i++)
            {
                var change = combatChanges[i];
                if (change.Button == CombatButton.Block)
                    OnBlockChanged?.Invoke(change.Pressed, change.Time);
                else if (change.Button == CombatButton.Kick)
                    OnKickPressed?.Invoke(change.Time);
                else if (change.Pressed)
                    OnAttackPressed?.Invoke(change.Time);
                else
                    OnAttackReleased?.Invoke(change.Time);
            }

            combatChanges.Clear();
        }

        private bool ReadCombatButton(InputAction.CallbackContext context, ref InputControl held,
            ref InputControl suppressed, out bool pressed)
        {
            pressed = context.ReadValueAsButton();
            if (!combatInputFocused)
                return false;

            var control = context.control;
            if (suppressed == control)
            {
                // ResetDevice notifies its listeners, then sends a synthetic neutral value
                // synchronously. Only a later release can rearm a held button.
                if (!pressed && Time.frameCount != deviceCancellationFrame)
                    suppressed = null;
                return false;
            }

            if (pressed && held == null)
            {
                held = control;
                return true;
            }
            if (!pressed && held == control)
            {
                held = null;
                return true;
            }
            return false;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            combatInputFocused = hasFocus;
            if (!hasFocus && isActiveAndEnabled)
                CancelCombatInput(true);
        }

        private void HandleActionChange(object changed, InputActionChange change)
        {
            if ((change == InputActionChange.ActionMapDisabled && ReferenceEquals(changed, gameplay))
                || (change == InputActionChange.ActionDisabled &&
                    (ReferenceEquals(changed, attackAction) || ReferenceEquals(changed, blockAction) ||
                        ReferenceEquals(changed, kickAction))))
                CancelCombatInput(false);
        }

        private void HandleDeviceChange(InputDevice device, InputDeviceChange change)
        {
            if (device != heldAttack?.device && device != heldBlock?.device && device != heldKick?.device
                && device != suppressedAttack?.device && device != suppressedBlock?.device && device != suppressedKick?.device)
                return;

            if (change is InputDeviceChange.SoftReset or InputDeviceChange.HardReset or InputDeviceChange.Disabled
                or InputDeviceChange.Removed or InputDeviceChange.Disconnected)
            {
                deviceCancellationFrame = Time.frameCount;
                CancelCombatInput(change is not (InputDeviceChange.Removed or InputDeviceChange.Disconnected));
            }
        }

        private void CancelCombatInput(bool suppressHeld)
        {
            combatChanges.Clear();
            suppressedAttack = suppressHeld ? heldAttack ?? suppressedAttack : null;
            suppressedBlock = suppressHeld ? heldBlock ?? suppressedBlock : null;
            suppressedKick = suppressHeld ? heldKick ?? suppressedKick : null;
            heldAttack = null;
            heldBlock = null;
            heldKick = null;
            OnCombatInputCancelled?.Invoke();
        }

        private void OnDestroy()
        {
            if (runtimeActions != null)
                Destroy(runtimeActions);
        }
    }
}
