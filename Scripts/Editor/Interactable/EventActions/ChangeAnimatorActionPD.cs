using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace TUFF.TUFFEditor
{
    [CustomPropertyDrawer(typeof(ChangeAnimatorAction))]
    public class ChangeAnimatorActionPD : EventActionPD
    {
        public override void InspectorGUIContent()
        {
            var originType = targetProperty.FindPropertyRelative(nameof(ChangeAnimatorAction.originType));
            var persistentOrigin = targetProperty.FindPropertyRelative(nameof(ChangeAnimatorAction.persistentOrigin));
            var animator = targetProperty.FindPropertyRelative(nameof(ChangeAnimatorAction.targetAnimator));

            EditorGUILayout.PropertyField(originType);
            if ((FieldOriginType)originType.enumValueIndex == FieldOriginType.FromScene)
            {
                EditorGUILayout.PropertyField(animator);
            }
            else if ((FieldOriginType)originType.enumValueIndex == FieldOriginType.FromPersistentInstance)
            {
                EditorGUILayout.PropertyField(persistentOrigin);
            }

            if (animator.objectReferenceValue != null ||
                ((FieldOriginType)originType.enumValueIndex == FieldOriginType.FromPersistentInstance && (PersistentType)persistentOrigin.enumValueIndex != PersistentType.None))
            {
                var keepController = targetProperty.FindPropertyRelative(nameof(ChangeAnimatorAction.keepController));
                EditorGUILayout.PropertyField(keepController);
                if (!keepController.boolValue) EditorGUILayout.PropertyField(targetProperty.FindPropertyRelative(nameof(ChangeAnimatorAction.controller)));
            }
        }
        public override void SummaryGUI(Rect position)
        {
            EditorGUI.LabelField(position, GetSummaryText());
        }
        private string GetSummaryText()
        {
            var action = targetObject as ChangeAnimatorAction;
            if (action.targetAnimator == null && action.originType == FieldOriginType.FromScene) return "No Animator set";
            string animator =
                (action.originType == FieldOriginType.FromScene ? action.targetAnimator.gameObject.name : action.persistentOrigin.ToString());
            string controller = (action.keepController ? "Keep Controller" : $"Set {animator} Animator to {action.controller}");

            return $"{controller}";
        }
    }
}
