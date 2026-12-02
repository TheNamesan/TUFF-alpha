using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;

namespace TUFF
{
    [System.Serializable]
    public class CameraRotate
    {
        [Tooltip("Time to reach the target in seconds.")]
        public float timeDuration = 0.5f;
        [Tooltip("Target rotation in degrees.")]
        public float targetRotation;
        [Tooltip("Easing movement to use.")]
        public Ease easeType = Ease.Linear;
        [Tooltip("Rotation mode to use.\nFast: Never rotates beyond 360.\nFastBeyond360: Rotates beyond 360.\nWorld/LocalAxisAdd: Add target rotation to the current rotation.")]
        public RotateMode rotateMode = RotateMode.Fast;
        [Tooltip("Unity Event to call when the rotation ends.")]
        public UnityEvent onRotationEnd = new();

        public static void InvokeRotation(CameraRotate cameraMove, CameraFollow target)
        {
            if (target) target.RotateCamera(cameraMove);
        }
    }
}

