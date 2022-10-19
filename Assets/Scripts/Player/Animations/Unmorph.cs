using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using MetroidDX.GameInput;
using UnityEngine;

public class Unmorph : StateMachineBehaviour
{
    PlayerController playerController;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playerController == null)
            playerController = animator.gameObject.GetComponentInParent<PlayerController>();

        PlayerControllerInput.instance.SetActiveJump(false);
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.normalizedTime >= .9f)
        {
            playerController.groundState = GroundState.Crouched;
            PlayerControllerInput.instance.SetActiveJump(true);
        }

    }
}
