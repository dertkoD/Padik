using System;
using System.Collections.Generic;
using Padik.Energy;
using Padik.Player;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Padik.Interaction
{
    public sealed class DialoguePanel : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader gameplayInput;
        [SerializeField] private PlayerEnergy energy;
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private TMP_Text speakerLabel;
        [SerializeField] private TMP_Text lineLabel;
        [SerializeField] private RectTransform answersRoot;
        [SerializeField] private DialogueAnswerButton answerPrefab;
        [SerializeField] private EventSystem eventSystem;
        [SerializeField] private ScrollRect answerScroll;

        private readonly List<DialogueAnswerButton> buttons = new();
        private readonly List<DialogueDefinition.Answer> answers = new();

        private DialogueDefinition dialogue;
        private string speakerOverride;
        private Action onCombatSelected;
        private Action onOpenDoorSelected;
        private int selectedAnswer;
        private int handledFrame = -1;
        private bool gameplayInputWasEnabled;
        private bool cursorWasVisible;
        private CursorLockMode previousCursorLock;
        
        public bool IsOpen => dialogue != null;
        public event Action OnClosed;

        private void Awake()
        {
            panelRoot.SetActive(false);
        }

        private void OnEnable() => energy.OnEnergyDepleted += CloseOnDefeat;

        private void OnDisable()
        {
            energy.OnEnergyDepleted -= CloseOnDefeat;
            Close();
        }

        public bool Open(DialogueDefinition definition, string speakerName = null, Action combatSelected = null,
            Action openDoorSelected = null)
        {
            if (handledFrame == Time.frameCount || IsOpen || energy.IsDepleted || definition == null || definition.GetLine(0) == null)
                return false;

            dialogue = definition;
            speakerOverride = speakerName;
            onCombatSelected = combatSelected;
            onOpenDoorSelected = openDoorSelected;
            handledFrame = Time.frameCount;
            
            gameplayInputWasEnabled = gameplayInput.enabled;
            cursorWasVisible = Cursor.visible;
            previousCursorLock = Cursor.lockState;
            
            gameplayInput.enabled = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            
            panelRoot.SetActive(true);
            ShowLine(0);
            return true;
        }

        private void Update()
        {
            if (!IsOpen || handledFrame == Time.frameCount)
                return;
            
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.escapeKey.wasPressedThisFrame)
                {
                    Close();
                    return;
                }

                int numberedCount = Mathf.Min(buttons.Count, 9);
                for (int i = 0; i < numberedCount; i++)
                {
                    Key digit = (Key)((int)Key.Digit1 + i);
                    Key numpad = (Key)((int)Key.Numpad1 + i);

                    if (keyboard[digit].wasPressedThisFrame ||
                        keyboard[numpad].wasPressedThisFrame)
                    {
                        Choose(i);
                        return;
                    }
                }

                if (keyboard.fKey.wasPressedThisFrame)
                {
                    Choose(selectedAnswer);
                    return;
                }
            }
            
            var mouse = Mouse.current;
            float wheel = mouse != null ? mouse.scroll.ReadValue().y : 0f;
            if (wheel != 0f && buttons.Count > 1)
            {
                int step = wheel > 0f ? -1 : 1;
                Select((selectedAnswer + step + buttons.Count) % buttons.Count);
            }
        }

        private void ShowLine(int index)
        {
            var line = dialogue.GetLine(index);
            if (line == null)
            {
                Close();
                return;
            }

            ClearAnswers();
            speakerLabel.text = string.IsNullOrEmpty(speakerOverride) ? line.speaker : speakerOverride;
            lineLabel.text = line.text;

            if (line.answers == null || line.answers.Length == 0)
            {
                AddAnswer("Close");
            }
            else
            {
                foreach (var answer in line.answers)
                {
                    if (answer != null)
                        AddAnswer(answer.text, answer);
                }
                
                if (buttons.Count == 0)
                    AddAnswer("Close");
            }
            
            LayoutRebuilder.ForceRebuildLayoutImmediate(answersRoot);
            Select(0);
        }

        private void AddAnswer(string text, DialogueDefinition.Answer answer = null)
        {
            int index = buttons.Count;
            var row = Instantiate(answerPrefab, answersRoot);
            row.Bind(index < 9 ? $"{index + 1}. {text}" : text, () => Choose(index));
            
            buttons.Add(row);
            answers.Add(answer);
            row.gameObject.SetActive(true);
        }

        private void Select(int index)
        {
            selectedAnswer = index;
            eventSystem.SetSelectedGameObject(buttons[index].gameObject);

            if (answerScroll != null)
            {
                answerScroll.verticalNormalizedPosition = buttons.Count > 1
                    ? 1f - (float)index / (buttons.Count - 1)
                    : 1f;
            }
        }

        private void Choose(int index)
        {
            if (!IsOpen || handledFrame == Time.frameCount ||
                index < 0 || index >= answers.Count)
                return;

            handledFrame = Time.frameCount;
            DialogueDefinition.Answer answer = answers[index];
            if (answer != null && answer.startsCombat && onCombatSelected != null)
            {
                Action startCombat = onCombatSelected;
                Close();
                startCombat();
                return;
            }

            if (answer != null && answer.opensDoor && onOpenDoorSelected != null)
            {
                Action openDoor = onOpenDoorSelected;
                Close();
                openDoor();
                return;
            }

            ShowLine(answer?.nextLine ?? -1);
        }

        private void ClearAnswers()
        {
            eventSystem.SetSelectedGameObject(null);

            foreach (var row in buttons)
            {
                row.gameObject.SetActive(false);
                Destroy(row.gameObject);
            }
            
            buttons.Clear();
            answers.Clear();
        }

        private void CloseOnDefeat() => Close();

        private void Close()
        {
            if (!IsOpen)
                return;
            
            handledFrame = Time.frameCount;
            dialogue = null;
            speakerOverride = null;
            onCombatSelected = null;
            onOpenDoorSelected = null;
            ClearAnswers();
            panelRoot.SetActive(false);
            
            Cursor.lockState = previousCursorLock;
            Cursor.visible = cursorWasVisible;
            if (!energy.IsDepleted)
                gameplayInput.enabled = gameplayInputWasEnabled;
            OnClosed?.Invoke();
        }
        
            
        
    }
}