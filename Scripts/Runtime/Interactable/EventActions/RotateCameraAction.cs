using UnityEngine;
using UnityEngine.Events;

namespace TUFF
{
    [System.Serializable]
    public class RotateCameraAction : EventAction
    {
        [Tooltip("Reference to the camera to rotate.")]
        public CameraFollow targetCamera;
        public CameraRotate cameraRotate = new CameraRotate();
        public bool waitForCompletion = true;

        public RotateCameraAction()
        {
            eventName = "Rotate Camera";
            eventColor = EventGUIColors.screenEffects;
        }

        public override void Invoke()
        {
            if (cameraRotate == null) EndEvent();
            if (targetCamera == null) EndEvent();

            if (waitForCompletion)
            {
                AddWaitForCompletionEvent();
            }

            CameraRotate.InvokeRotation(cameraRotate, targetCamera);
            if (!waitForCompletion) EndEvent();
        }
        protected void AddWaitForCompletionEvent()
        {
            UnityAction action = null;
            action = () =>
            {
                EndEvent();
                cameraRotate.onRotationEnd.RemoveListener(action);
            };
            cameraRotate.onRotationEnd.AddListener(action);
        }
    }

}
