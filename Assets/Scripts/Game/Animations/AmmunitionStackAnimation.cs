using UnityEngine;

namespace MetroidDX.Game.Animations
{
    public class AmmunitionStackAnimation : MonoBehaviour
    {
        [SerializeField] Animator regularStackAnimator, morphStackAnimation;
        private void OnEnable()
        {
            SetDefaultStack();
        }
        void SetDefaultStack()
        {
            regularStackAnimator.Play("Switch_enter", 0, 1);
            morphStackAnimation.Play("Switch", 0, 1);
        }
        public void SwitchFromRegularStack()
        {
            regularStackAnimator.SetTrigger("Switch");
            morphStackAnimation.SetTrigger("Switch_enter");
        }
        public void SwitchFromMorphStack()
        {
            regularStackAnimator.SetTrigger("Switch_enter");
            morphStackAnimation.SetTrigger("Switch");
        }
    }
}