using MetroidDX.Player;
using UnityEngine;
using MetroidDX.Game.UI;
using UnityEngine.Events;

namespace MetroidDX.Game.Scenario
{
    public class Station : MonoBehaviour
    {
        [SerializeField] protected AudioSource audioSource;
        [SerializeField] Sprite icon;
        [SerializeField] AudioClip refillStart, refillLoop, refillEnd;
        [SerializeField] protected GameObject armRight, armLeft;
        [SerializeField] protected Transform groundPivotR, groundPivotL;
        [SerializeField] protected UnityEvent onActivated;
        protected Player.GroundChecker groundChecker;
        protected PlayerController pCont;
        protected Animator animator;
        InputHandler inputHandler;
        protected void Awake()
        {
            animator = GetComponent<Animator>();
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                if (groundChecker == null)
                    groundChecker = other.GetComponentInParent<Player.GroundChecker>();

                if (pCont == null)
                    pCont = other.GetComponentInParent<PlayerController>();

                if (!groundChecker.IsGrounded || !pCont.IsStanUp)
                    return;
                inputHandler = pCont.GetComponent<InputHandler>();
                DisableInputs(inputHandler);
                bool playerOnRight = other.transform.position.x > transform.position.x;
                bool playerOnLeft = other.transform.position.x < transform.position.x;
                float playerYPosition = pCont.transform.position.y;
                if (playerOnRight && pCont.LeftLook)
                {
                    armRight.SetActive(true);
                    pCont.SetPosition(new Vector3(groundPivotR.position.x, playerYPosition));
                }
                else if (playerOnLeft && !pCont.LeftLook)
                {
                    armLeft.SetActive(true);
                    pCont.SetPosition(new Vector3(groundPivotL.position.x, playerYPosition));
                }

                pCont.ResetState();
            }
        }
        protected void Completed(string msg)
        {
            PlayRefillEnd();
            EnableInputs();
            animator.SetBool("Activate", false);
            MessageHandler.instance.SetMessage($"{msg}", icon, 2f, false);
        }
        protected void EnableAnimation()
        {
            animator.SetBool("Activate", true);
            PlayRefillStart();
        }
        protected virtual void Animation_InitCharge()
        {
            PlayRefillLoop();
        }
        protected bool IsPreparedToInteract
            => groundChecker.IsGrounded && pCont.GroundState == GroundState.Stand;
        private void PlayRefillLoop()
        {
            audioSource.Stop();
            audioSource.loop = true;
            audioSource.clip = refillLoop;
            audioSource.Play();
        }
        private void PlayRefillStart()
        {
            audioSource.loop = false;
            audioSource.clip = refillStart;
            audioSource.Play();
        }
        protected void PlayRefillEnd()
        {
            audioSource.Stop();
            audioSource.loop = false;
            audioSource.clip = refillEnd;
            audioSource.Play();
        }
        private void DisableInputs(InputHandler inputHandler)
        {
            inputHandler.EnableAll(false);
        }

        protected void EnableInputs()
        {
            inputHandler.EnableAll(true);
        }
    }
}