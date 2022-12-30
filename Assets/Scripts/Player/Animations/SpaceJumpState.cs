using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class SpaceJumpState : StateMachineBehaviour
{
    private JumpController jumpController;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);
        if (!jumpController)
            jumpController = animator.GetComponentInParent<JumpController>();
        jumpController.SetSpaceFromAnimatorState(true);
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateExit(animator, stateInfo, layerIndex);
        jumpController.SetSpaceFromAnimatorState(false);
    }
}
