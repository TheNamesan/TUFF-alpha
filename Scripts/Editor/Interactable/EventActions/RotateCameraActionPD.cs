using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace TUFF.TUFFEditor
{
    [CustomPropertyDrawer(typeof(RotateCameraAction))]
    public class RotateCameraActionPD : EventActionPD
    {
        public override void InspectorGUIContent()
        {
            EditorGUILayout.BeginHorizontal();
            var targetCamera = targetProperty.FindPropertyRelative(nameof(RotateCameraAction.targetCamera));
            EditorGUILayout.PropertyField(targetCamera);
            if (GUILayout.Button(new GUIContent("Assign Main Camera"), GUILayout.MaxWidth(200)))
            {
                Camera camera = Camera.main;
                if (camera != null)
                {
                    if (camera.TryGetComponent<CameraFollow>(out var follow))
                    {
                        targetCamera.objectReferenceValue = follow;
                    }
                    else Debug.LogWarning($"Main Camera ({camera}) does not contain Camera Follow component!");
                }
                else Debug.LogWarning("No Main Camera found!");
            }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.PropertyField(targetProperty.FindPropertyRelative(nameof(RotateCameraAction.cameraRotate)));
            EditorGUILayout.PropertyField(targetProperty.FindPropertyRelative(nameof(RotateCameraAction.waitForCompletion)));
        }

        public override void SummaryGUI(Rect position)
        {
            EditorGUI.LabelField(position, GetSummaryText());
        }

        private string GetSummaryText()
        {
            var action = targetObject as RotateCameraAction;
            if (action.targetCamera == null) return "No target set";
            CameraRotate cameraRotate = action.cameraRotate;
            if (cameraRotate == null) return "No Camera Move set";
            float duration = cameraRotate.timeDuration;

            return $"Rotate {action.targetCamera.gameObject.name} in {duration} second{(duration == 1 ? "" : "s")}. " +
                $"Mode: {cameraRotate.rotateMode}.";
        }
    }

}
