using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class ScrewAnimation : StateMachineBehaviour
{
    private JumpController jumpController;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, animatorStateInfo, layerIndex);
        if (!jumpController)
            jumpController = animator.GetComponentInParent<JumpController>();
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);
        jumpController.onScrew.Invoke(false);
    }
}
