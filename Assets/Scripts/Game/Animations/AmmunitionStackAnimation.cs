using UnityEngine;

namespace MetroidDX.Game.Animations
{
    public class AmmunitionStackAnimation : MonoBehaviour
    {
        [SerializeField] Animator regularStackAnimator, morphStackAnimation;
        bool isRegularStackSelected, initialized;
        private void Start()
        {
            SetDefaultStack();
            initialized = true;
        }
        private void OnEnable()
        {
            if (initialized)
                if (isRegularStackSelected)
                    SetDefaultStack();
                else
                {
                    regularStackAnimator.Play("Switch", 0, 1);
                    morphStackAnimation.Play("Switch_enter", 0, 1);
                }
        }
        void SetDefaultStack()
        {
            isRegularStackSelected = true;
            regularStackAnimator.Play("Switch_enter", 0, 1);
            morphStackAnimation.Play("Switch", 0, 1);
        }
        public void SwitchFromRegularStack()
        {
            isRegularStackSelected = false;
            regularStackAnimator.SetTrigger("Switch");
            morphStackAnimation.SetTrigger("Switch_enter");
        }
        public void SwitchFromMorphStack()
        {
            isRegularStackSelected = true;
            regularStackAnimator.SetTrigger("Switch_enter");
            morphStackAnimation.SetTrigger("Switch");
        }
    }
}