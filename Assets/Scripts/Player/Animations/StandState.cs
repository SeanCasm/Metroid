using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class StandState : StateMachineBehaviour
{
    [SerializeField] GroundState newGroundState;
    PlayerController playerController;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playerController == null)
            playerController = animator.gameObject.GetComponentInParent<PlayerController>();
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerController.GroundState = newGroundState;
        playerController.MoveOnCrouchAnimation();
    }
}
