using System.Collections;
using MetroidDX.Audio;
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
        [SerializeField] SkinSwapper skinSwappper;
        [SerializeField] MetroidDX.Game.Scenes.GameScene gameScene;
        [SerializeField] UnityEvent deathStart;
        [SerializeField] AudioClip deathClip;
        bool isPlayingDeathAnimation;
        SpriteRenderer spriteRenderer;
        Suit currentSuit;
        bool leftLook, isDead;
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
            deathStart?.Invoke();

            PlayerControllerInput.instance.Disable();
            Pause.current.Disable();
            HandCannonInput.instance.Disable();

            GameObject parent = transform.parent.gameObject;
            Vector3 newPos = parent.transform.position;
            transform.SetParent(null);
            transform.localPosition = newPos;
            for (int i = 0; i < transform.childCount; i++)
                Destroy(transform.GetChild(i).gameObject);

            FadeAnimationWorld.instance.StartFadeIn();
            isDead = true;
            leftLook = parent.transform.eulerAngles.y != 0;
            SetupAudioSource();
            var currentAnimator = SetupAnimator();
            (spriteRenderer, currentSuit) = SetupAnimation();
            StartCoroutine(StartDeathAnimation(currentAnimator));
            Destroy(parent);
            Time.timeScale = 0;
        }
        void SetupAudioSource()
        {
            var audioSources = FindObjectsOfType<AudioSource>();
            foreach (var item in audioSources)
                item.Stop();

            var source = GetComponent<AudioSource>();
            GameplayMusic.current.Stop();
            source.loop = false;
            source.clip = deathClip;

            source.Play();
        }
        (SpriteRenderer, Suit) SetupAnimation()
        {
            Suit currentSuitClone = skinSwappper.CurrentSuit;
            var renderer = GetComponent<SpriteRenderer>();
            return (renderer, currentSuitClone);
        }
        Animator SetupAnimator()
        {
            var currentAnimator = GetComponent<Animator>();
            currentAnimator.Rebind();
            currentAnimator.SetBool("Hitted", true);
            currentAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
            return currentAnimator;
        }
        private void LateUpdate()
        {
            if (isDead)
                if (isPlayingDeathAnimation)
                {
                    int index = int.Parse(spriteRenderer.sprite.name);
                    spriteRenderer.sprite = currentSuit.suitRight[index];
                }
                else
                {
                    int index = int.Parse(spriteRenderer.sprite.name);
                    spriteRenderer.sprite = leftLook ? currentSuit.suitLeft[index] : currentSuit.suitRight[index];
                }
        }
        IEnumerator StartDeathAnimation(Animator animator)
        {
            yield return new WaitForSecondsRealtime(.1f);
            animator.SetBool("IsDead", true);
            yield return new WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= .9f);
            animator.SetBool("Hitted", false);
            isPlayingDeathAnimation = true;
            var audio = GetComponent<AudioSource>();
            yield return new WaitUntil(() => !audio.isPlaying);
            gameScene.LoadRetryScene();
        }
    }
}