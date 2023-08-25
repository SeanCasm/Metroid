using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class Unmorph : StateMachineBehaviour
{
    PlayerController playerController;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playerController == null)
            playerController = animator.GetComponentInParent<PlayerController>();

    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.normalizedTime >= .9f)
        {
            if (playerController.IsMoving)
            {
                playerController.GroundState = GroundState.Stand;
                animator.SetTrigger("DoStand");
            }
            else
                playerController.GroundState = GroundState.Crouched;
        }

    }
}
