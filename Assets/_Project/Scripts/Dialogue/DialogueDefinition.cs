using System;
using UnityEngine;

namespace Padik.Interaction
{
    [CreateAssetMenu(menuName = "Padik/Dialogue", fileName = "NewDialogue")]
    public sealed class DialogueDefinition : ScriptableObject
    {
        [Serializable]
        public sealed class Answer
        {
            public string text;

            public int nextLine = -1;

            [Tooltip("Ends the conversation and starts combat when the speaker can become hostile.")]
            public bool startsCombat;

            [Tooltip("Closes the dialogue and open the door.")]
            public bool opensDoor;
        }

        [Serializable]
        public sealed class Line
        {
            public string speaker;
            
            [TextArea(2, 5)]
            public string text;
            
            public Answer[] answers = Array.Empty<Answer>();
        }
        
        [SerializeField] private Line[] lines =  Array.Empty<Line>();

        public Line GetLine(int index)
        {
            return index >= 0 && index < lines.Length ? lines[index] : null;
        }
    }
}
