using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Game.UI;
using MetroidDX.Game.UI.Animations;
using MetroidDX.GameInput;
using MetroidDX.Scriptables;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Player
{
    public class Death : MonoBehaviour
    {
        public static Death current;
        [SerializeField] float startAnimationTime = 3f;
        [SerializeField] SkinSwapper skinSwappper;
        [SerializeField] MetroidDX.Game.Scenes.GameScene gameScene;
        [SerializeField] UnityEvent deathStart, deathEnd;
        private int deathS = Animator.StringToHash("Death_start");
        private int deathE = Animator.StringToHash("Death_end");
        private Animator anim;
        private Suit currentSuitClone;
        private SpriteRenderer spriteRenderer;

        private void Start()
        {
            current = this;
            spriteRenderer = GetComponent<SpriteRenderer>();
            anim = GetComponent<Animator>();
        }
        private void OnEnable()
        {
            PlayerEvents.current.OnPlayerDeathStart += StartAnimation;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnPlayerDeathStart -= StartAnimation;
        }
        void LateUpdate()
        {
            if (currentSuitClone != null)
            {
                int index = int.Parse(spriteRenderer.sprite.name);
                spriteRenderer.sprite = currentSuitClone.deathSprites[index];
            }
        }
        private void StartAnimation()
        {
            currentSuitClone = Instantiate(skinSwappper.CurrentSuit);
            PlayerControllerInput.instance.Disable();
            Pause.current.Disable();
            HandCannonInput.instance.Disable();

            GameObject parent = transform.parent.gameObject;
            Vector3 newPos = parent.transform.position;
            transform.SetParent(null);
            transform.localPosition = newPos;
            Destroy(parent);


            deathStart?.Invoke();
            FadeAnimationWorld.instance.StartFadeIn();
            anim.Rebind();
            anim.speed = 1;
            anim.updateMode = AnimatorUpdateMode.UnscaledTime;
            anim.Play(deathS, 0, 0);
            Time.timeScale = 0;
            StartCoroutine(nameof(StartDeathEndAnimation));
        }
        IEnumerator StartDeathEndAnimation()
        {
            yield return new WaitForSecondsRealtime(startAnimationTime);
            anim.Play(deathE);
        }
        private void Animation_Finished()
        {
            StartCoroutine(nameof(WaitForClipToStop));
        }
        private IEnumerator WaitForClipToStop()
        {
            var audio = GetComponent<AudioSource>();
            yield return new WaitUntil(() => !audio.isPlaying);
            deathEnd?.Invoke();
            gameScene.LoadRetryScene();
        }
    }
}