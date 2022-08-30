using MetroidDX.GameInput;
using UnityEngine;
using UnityEngine.InputSystem;
using static Metroid;

namespace MetroidDX.Player
{
    /// <summary>
    /// Useful to contain player input actions.
    /// </summary>
    public class PlayerControllerBehaviour : MonoBehaviour, IPlayerActions
    {
        private JumpController jumpController;
        private PlayerStatusBehaviour pStatus;
        private PlayerController playerController;
        public Rigidbody2D rb { get; private set; }
        private void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            jumpController = ControllerConnector.current.jumpController;
            pStatus = ControllerConnector.current.playerStatusBehaviour;
            playerController = ControllerConnector.current.playerController;
        }
        private void OnEnable()
        {
            PlayerControllerInput.instance.EnableAndSetCallbacks(this);
        }
        public void OnAD(InputAction.CallbackContext context)
        {
            if (context.started) playerController.MoveHorStarted(context);
            else if (context.canceled) playerController.MoveHorCanceled(context);
        }

        public void OnWS(InputAction.CallbackContext context)
        {
            if (context.started) playerController.MoveVerStarted(context);
            else playerController.MoveVerCanceled(context);
        }

        public void OnMorphball(InputAction.CallbackContext context)
        {
            if (context.started)
                playerController.QuickMorphball(context);
        }

        public void OnRun(InputAction.CallbackContext context)
        {
            if (context.started) playerController.Run(context);
            else if (context.canceled) playerController.RunCanceled(context);
        }
        public void OnAimup(InputAction.CallbackContext context)
        {
            if (context.started) playerController.AngleAimUp(context);
            else if (context.canceled) playerController.AngleAimUpCanceled(context);
        }

        public void OnAimdown(InputAction.CallbackContext context)
        {
            if (context.started) playerController.AngleAimDown(context);
            else if (context.canceled) playerController.AngleAimDownCanceled(context);
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.started) jumpController.Jump(context);
            else if (context.canceled) jumpController.JumpCanceled(context);
        }


        // public void CheckGroundOverHead()
        // {
        //     playerController.groundOverHead = Physics2D.Raycast(
        //         transform.position + new Vector3(0, playerController.spriteCenter),
        //         Vector2.up,
        //         playerController.spriteCenter,
        //         groundLayer
        //     )
        //     ?
        //     true
        //     :
        //     false;
        // }
        
    }
}