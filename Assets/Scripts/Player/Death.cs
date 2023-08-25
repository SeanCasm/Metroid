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
        [SerializeField] SkinSwapper skinSwapper;
        [SerializeField] Animator deathCanvas;
        [SerializeField] MetroidDX.Game.Scenes.GameScene gameScene;
        [SerializeField] Sprite[] varia, gravity, alpha;
        private Animator animator;
        private SpriteRenderer spriteRenderer;
        private void Start()
        {
            current = this;
            spriteRenderer = GetComponent<SpriteRenderer>();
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

            StartCoroutine(nameof(FrameAnimation));
            GlobalMusic.current.DeathMusic();
            gameObject.GetChild(0).SetActive(true);
            Vector3 parentPos = GameEssentials.current.playerController.TransformCenter;
            transform.SetParent(null);
            FadeAnimationWorld.instance.StartFadeDeath();
            transform.position = parentPos;
            animator.SetTrigger("Start");
            deathCanvas.SetTrigger("Start");
        }
        private IEnumerator FrameAnimation()
        {
            Sprite[] sprite = null;
            if (skinSwapper.isUsingVaria)
                sprite = varia;
            if (skinSwapper.isUsingGravity)
                sprite = gravity;
            if (skinSwapper.isUsingAlpha)
                sprite = alpha;

            if (sprite != null)
            {
                while (true)
                {
                    int index = int.Parse(spriteRenderer.sprite.name);
                    spriteRenderer.sprite = sprite[index];
                    yield return new WaitForEndOfFrame();
                }
            }
        }

        private void AnimationFinished() => gameScene.LoadRetryScene();
    }
}