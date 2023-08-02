using System.Collections;
using System.Collections.Generic;
using MetroidDX.Audio;
using MetroidDX.Events;
using MetroidDX.Game.UI.Animations;
using UnityEngine;
namespace MetroidDX.Player
{
    public class Death : MonoBehaviour
    {
        public static Death current;
        [SerializeField] PlayerInventory playerInventory;
        [SerializeField] Animator deathCanvas;
        [SerializeField] MetroidDX.Game.Scenes.GameScene gameScene;
        private Animator animator;
        private void Start()
        {
            current = this;
            animator = GetComponent<Animator>();
        }
        private void OnEnable()
        {
            PlayerEvents.current.onPlayerDeathStart += StartAnimation;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onPlayerDeathStart -= StartAnimation;
        }
        private void StartAnimation()
        {
            GlobalMusic.current.DeathMusic();
            gameObject.GetChild(0).SetActive(true);
            Vector3 parentPos = GameEssentials.current.playerController.transformCenter;
            transform.SetParent(null);
            FadeAnimationWorld.instance.StartFadeDeath();
            transform.position = parentPos;
            animator.SetTrigger("Start");
            deathCanvas.SetTrigger("Start");
        }

        private void AnimationFinished() => gameScene.LoadRetryScene();
    }
}