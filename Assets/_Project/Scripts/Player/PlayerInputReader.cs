using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Padik.Player
{
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActions;

        private InputActionAsset runtimeActions;
        private InputActionMap gameplay;
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction interactAction;
        private readonly InputAction[] slotActions = new InputAction[8];
        private InputAction useItemAction;
        private InputAction attackAction;
        private InputAction blockAction;
        private InputControl heldAttack;
        private InputControl heldBlock;
        private InputControl suppressedAttack;
        private InputControl suppressedBlock;
        private bool combatInputFocused = true;
        private int deviceCancellationFrame = -1;

        public Vector2 Move => moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
        public Vector2 Look => lookAction != null ? lookAction.ReadValue<Vector2>() : Vector2.zero;
        public bool InteractPressedThisFrame =>
            interactAction != null && interactAction.enabled && interactAction.WasPressedThisFrame();
        public bool IsAttackHeld => combatInputFocused && attackAction.enabled
            && heldAttack is ButtonControl { isPressed: true };

        public event Action<int> OnInventorySlotPressed;
        public event Action OnUseItemPressed;
        public event Action<double> OnAttackPressed;
        public event Action<double> OnAttackReleased;
        public event Action<bool> OnBlockChanged;
        public event Action OnCombatInputCancelled;

        private void Awake()
        {
            runtimeActions = Instantiate(inputActions);
            gameplay = runtimeActions.FindActionMap("Gameplay", throwIfNotFound: true);
            moveAction = gameplay.FindAction("Move", throwIfNotFound: true);
            lookAction = gameplay.FindAction("Look", throwIfNotFound: true);
            interactAction = gameplay.FindAction("Interact", throwIfNotFound: true);
            for (int i = 0; i < slotActions.Length; i++)
                slotActions[i] = gameplay.FindAction($"SelectSlot{i + 1}", throwIfNotFound: true);
            useItemAction = gameplay.FindAction("UseItem", throwIfNotFound: true);
            attackAction = gameplay.FindAction("Attack", throwIfNotFound: true);
            blockAction = gameplay.FindAction("Block", throwIfNotFound: true);
        }

        private void OnEnable()
        {
            foreach (var action in slotActions)
                action.performed += SelectSlot;
            useItemAction.performed += UseItem;
            attackAction.performed += ReadAttack;
            blockAction.performed += ReadBlock;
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
            foreach (var action in slotActions)
                action.performed -= SelectSlot;
            useItemAction.performed -= UseItem;
            attackAction.performed -= ReadAttack;
            blockAction.performed -= ReadBlock;
        }

        private void SelectSlot(InputAction.CallbackContext context)
        {
            for (int i = 0; i < slotActions.Length; i++)
            {
                if (slotActions[i] != context.action)
                    continue;

                OnInventorySlotPressed?.Invoke(i);
                return;
            }
        }

        private void UseItem(InputAction.CallbackContext context) => OnUseItemPressed?.Invoke();

        // Pass-through bindings report both button values. Cancellation has its own path.
        private void ReadAttack(InputAction.CallbackContext context)
        {
            if (ReadCombatButton(context, ref heldAttack, ref suppressedAttack, out bool pressed))
            {
                if (pressed)
                    OnAttackPressed?.Invoke(context.time);
                else
                    OnAttackReleased?.Invoke(context.time);
            }
        }

        private void ReadBlock(InputAction.CallbackContext context)
        {
            if (ReadCombatButton(context, ref heldBlock, ref suppressedBlock, out bool pressed))
                OnBlockChanged?.Invoke(pressed);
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
                    (ReferenceEquals(changed, attackAction) || ReferenceEquals(changed, blockAction))))
                CancelCombatInput(false);
        }

        private void HandleDeviceChange(InputDevice device, InputDeviceChange change)
        {
            if (device != heldAttack?.device && device != heldBlock?.device
                && device != suppressedAttack?.device && device != suppressedBlock?.device)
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
            suppressedAttack = suppressHeld ? heldAttack ?? suppressedAttack : null;
            suppressedBlock = suppressHeld ? heldBlock ?? suppressedBlock : null;
            heldAttack = null;
            heldBlock = null;
            OnCombatInputCancelled?.Invoke();
        }

        private void OnDestroy()
        {
            if (runtimeActions != null)
                Destroy(runtimeActions);
        }
    }
}
