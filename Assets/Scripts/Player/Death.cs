using System.Collections;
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
        [SerializeField] float startAnimationTime = 3f;
        [SerializeField] SkinSwapper skinSwappper;
        [SerializeField] MetroidDX.Game.Scenes.GameScene gameScene;
        [SerializeField] UnityEvent deathStart;
        [SerializeField] AudioClip deathClip;
        private void OnEnable()
        {
            PlayerEvents.current.OnPlayerDeathStart += StartAnimation;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnPlayerDeathStart -= StartAnimation;
        }
        private void StartAnimation()
        {
            PlayerControllerInput.instance.Disable();
            Pause.current.Disable();
            HandCannonInput.instance.Disable();

            GameObject parent = transform.parent.gameObject;
            Vector3 newPos = parent.transform.position;
            transform.SetParent(null);
            transform.localPosition = newPos;
            for (int i = 0; i < transform.childCount; i++)
                Destroy(transform.GetChild(i).gameObject);

            deathStart?.Invoke();
            FadeAnimationWorld.instance.StartFadeIn();
            SetupAudioSource();
            var currentAnimator = SetupAnimator();
            var (spriteRenderer, currentSuit) = SetupAnimation();
            StartCoroutine(StartDeathAnimation(currentAnimator));
            StartCoroutine(RunAnimation(spriteRenderer, currentSuit));
            Destroy(parent);
            Time.timeScale = 0;
        }
        void SetupAudioSource()
        {
            var source = GetComponent<AudioSource>();
            source.Stop();
            source.loop = false;
            source.clip = deathClip;

            source.Play();
        }
        (SpriteRenderer, Suit) SetupAnimation()
        {
            Suit currentSuitClone = Instantiate(skinSwappper.CurrentSuit);
            var renderer = GetComponent<SpriteRenderer>();
            return (renderer, currentSuitClone);
        }
        Animator SetupAnimator()
        {
            var currentAnimator = GetComponent<Animator>();
            currentAnimator.Rebind();
            currentAnimator.SetTrigger("Hitted");
            currentAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
            return currentAnimator;
        }
        IEnumerator RunAnimation(SpriteRenderer spriteRenderer, Suit currentSuit)
        {
            while (true)
            {
                int index = int.Parse(spriteRenderer.sprite.name);
                spriteRenderer.sprite = currentSuit.deathSprites[index];
                yield return null;
            }
        }
        IEnumerator StartDeathAnimation(Animator animator)
        {
            yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= .9f);
            animator.speed = 0;
            animator.Play("Death_start", 0, 0);
            animator.speed = 1;
            yield return new WaitForSecondsRealtime(startAnimationTime);
            animator.speed = 1;
            animator.Play("Death_end", 0, 0);
        }
        private void Animation_Finished()
        {
            StartCoroutine(nameof(WaitForClipToStop));
        }
        private IEnumerator WaitForClipToStop()
        {
            var audio = GetComponent<AudioSource>();
            yield return new WaitUntil(() => !audio.isPlaying);
            gameScene.LoadRetryScene();
        }
    }
}