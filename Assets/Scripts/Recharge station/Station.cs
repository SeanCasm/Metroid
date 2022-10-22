using MetroidDX.GameInput;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Station : MonoBehaviour
    {
        [SerializeField] protected GameObject armRight, armLeft;
        protected Player.GroundChecker groundChecker;
        protected PlayerController pCont;
        protected Animator animator;

        protected void Awake()
        {
            animator = GetComponent<Animator>();
        }

        protected void OnTriggerEnter2D(Collider2D other)
        {
            bool playerOnRight = other.transform.position.x > transform.position.x;
            bool playerOnLeft = other.transform.position.x < transform.position.x;

            if (playerOnRight && pCont.leftLook) armRight.SetActive(true);
            else if (playerOnLeft && !pCont.leftLook) armLeft.SetActive(true);

            pCont.OnStation();
            DisableInputs();
        }
        private void DisableInputs()
        {
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            GameMenuInput.instance.Disable();
            PauseInput.instance.Disable();
        }
        protected void DisableArms()
        {
            armLeft.SetActive(false);
            armRight.SetActive(false);
        }
        protected void EnableInputs()
        {
            PlayerControllerInput.instance.Enable();
            GameMenuInput.instance.Enable();
            PauseInput.instance.Enable();
            HandCannonInput.instance.Enable();
        }
    }
}