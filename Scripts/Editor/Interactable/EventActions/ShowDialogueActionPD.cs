using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace TUFF.TUFFEditor
{
    [CustomPropertyDrawer(typeof(ShowDialogueAction))]
    public class ShowDialogueActionPD : EventActionPD
    {
        SerializedProperty dialogueProp;
        public override void InspectorGUIContent()
        {
            if (dialogueProp == null)
            {
                dialogueProp = targetProperty.FindPropertyRelative( nameof(ShowDialogueAction.dialogue) );
                // Expand this prop when loaded for the first time
                if (dialogueProp != null) dialogueProp.isExpanded = true;
            }
            EditorGUILayout.PropertyField(dialogueProp);
        }
        public override void SummaryGUI(Rect position)
        {
            EditorGUI.LabelField(position, GetSummaryText());
        }
        private string GetSummaryText()
        {
            var action = targetObject as ShowDialogueAction;
            Dialogue dialogue = action.dialogue;
            if (dialogue == null) return "Empty Dialogue";
            if (dialogue.sentences == null) return "Empty Dialogue";
            if (dialogue.sentences.Length <= 0) return "Empty Dialogue";
            string origin = "";
            string iconName = "";
            string sentence = "";
            if (dialogue.textboxType == TextboxType.Fixed) origin = $"Fixed ({(dialogue.fixedTextboxPosition)}):";
            else if (dialogue.originType == FieldOriginType.FromScene)
            {
                origin = $"({dialogue.sentences.Length}){(dialogue.origin ? dialogue.origin.name : "Origin not assigned") }";
            }
            else origin = $"({dialogue.sentences.Length}){ dialogue.persistentOrigin }";

            if (dialogue.speakerIcon) iconName = $" [{dialogue.speakerIcon.name}]";
            if (dialogue.sentences[0].sentenceTextType == SentenceTextType.Localized)
            {
                LISAUtility.CheckLocaleIsNotNull();
                sentence = LISAUtility.GetLocalizedDialogueText(dialogue.sentences[0].key);
            }
            else sentence = dialogue.sentences[0].text;
            return $"{origin}{iconName}: { TUFFTextParser.ParseText(sentence) }";
        }
    }
}
