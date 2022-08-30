using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Game.UI.Animations;
using UnityEngine;
namespace MetroidDX.Player
{
    public class Death : MonoBehaviour
    {
        public static Death current;
        [SerializeField] Animator deathCanvas;
        private Animator animator;
        private void Start()
        {
            current = this;
            animator = GetComponent<Animator>();
        }
        private void OnEnable()
        {
            GameEvents.instance.onPlayerDeathStart += StartAnimation;
        }
        private void OnDisable()
        {
            GameEvents.instance.onPlayerDeathStart -= StartAnimation;
        }
        private void StartAnimation()
        {
            Vector3 parentPos = PlayerScriptsRefs.current.playerController.TransformCenter();
            transform.SetParent(null);
            FadeAnimationCanvas.instance.StartFadeIn();
            transform.position = parentPos;
            animator.SetTrigger("Start");
            deathCanvas.SetTrigger("Start");
        }

        private void AnimationFinished()
        {
            GameEvents.instance.PlayerDeathFinish();
        }
    }
}