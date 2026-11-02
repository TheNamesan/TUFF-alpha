using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TUFF
{
    [System.Serializable]
    public class ChangeAnimatorAction : EventAction
    {
        public FieldOriginType originType;
        public PersistentType persistentOrigin = PersistentType.AvatarController;

        [Tooltip("Reference to the Animator.")]
        public Animator targetAnimator;
        [Tooltip("If true, the Animator's controller will stay the same.")]
        public bool keepController = false;
        [Tooltip("Animator Controller to change to.")]
        public RuntimeAnimatorController controller;

        public ChangeAnimatorAction()
        {
            eventName = "Change Animator";
            eventColor = EventGUIColors.character;
        }
        private Animator GetAnimatorFromInstance()
        {
            var instance = LISAUtility.GetPersistentInstance(persistentOrigin);
            if (instance == null) { return null; }
            if (persistentOrigin == PersistentType.AvatarController)
            {
                var avatarController = instance as OverworldCharacterController;
                if (avatarController.animHandler)
                    return avatarController.animHandler.anim;
            }
            return null;
        }
        public override void Invoke()
        {
            Animator anim = targetAnimator;
            if (originType == FieldOriginType.FromPersistentInstance)
            {
                if (persistentOrigin != PersistentType.None)
                {
                    anim = GetAnimatorFromInstance();
                }
                else
                {
                    EndEvent();
                    return;
                }
            }
            if (anim != null)
            {
                if (!keepController) anim.runtimeAnimatorController = controller;
            }
            EndEvent();
        }
    }
}
