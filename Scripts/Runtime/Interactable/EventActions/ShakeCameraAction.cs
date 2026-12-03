using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TUFF
{
    [System.Serializable]
    public class ShakeCameraAction : EventAction
    {
        [Tooltip("Reference to the camera to shake.")]
        public CameraFollow targetCamera;
        public CameraShake cameraShake = new CameraShake();
        public bool waitForCompletion = false;
        public ShakeCameraAction()
        {
            eventName = "Shake Camera";
            eventColor = EventGUIColors.screenEffects;
        }
        public override void Invoke()
        {
            if (cameraShake == null) EndEvent();
            if (targetCamera == null) EndEvent();

            if (waitForCompletion)
            {
                AddWaitForCompletionEvent();
            }

            CameraShake.InvokeShake(cameraShake, targetCamera);
            if (!waitForCompletion) EndEvent();
        }
        protected void AddWaitForCompletionEvent()
        {
            UnityAction action = null;
            action = () =>
            {
                EndEvent();
                cameraShake.onShakeEnd.RemoveListener(action);
            };
            cameraShake.onShakeEnd.AddListener(action);
        }
    }
}

