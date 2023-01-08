using MetroidDX.GameInput;
using MetroidDX.Player;
using UnityEngine;
using MetroidDX.Events;
using MetroidDX.Game.UI;

namespace MetroidDX.Game.Scenario
{
    public class Station : MonoBehaviour
    {
        [SerializeField] protected GameObject armRight, armLeft;
        [SerializeField] protected Transform groundPivotR, groundPivotL;
        protected Player.GroundChecker groundChecker;
        protected PlayerController pCont;
        protected Animator animator;

        protected void Awake()
        {
            animator = GetComponent<Animator>();
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                pCont = other.GetComponentInParent<PlayerController>();
                if (!groundChecker.isGrounded || pCont.groundState != GroundState.Stand)
                    return;

                DisableInputs();
                bool playerOnRight = other.transform.position.x > transform.position.x;
                bool playerOnLeft = other.transform.position.x < transform.position.x;
                float playerYPosition = pCont.transform.position.y;
                if (playerOnRight && pCont.leftLook)
                {
                    armRight.SetActive(true);
                    pCont.SetTransformCenter(new Vector3(groundPivotR.position.x, playerYPosition));
                }
                else if (playerOnLeft && !pCont.leftLook)
                {
                    armLeft.SetActive(true);
                    pCont.SetTransformCenter(new Vector3(groundPivotL.position.x, playerYPosition));
                }

                pCont.ResetState();
            }
        }
        private void DisableInputs()
        {
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            Pause.current.Disable();
        }
        protected void DisableArms()
        {
            armLeft.SetActive(false);
            armRight.SetActive(false);
        }
        protected void EnableInputs()
        {
            PlayerControllerInput.instance.Enable();
            Pause.current.Enable();
            HandCannonInput.instance.Enable();
        }
    }
}