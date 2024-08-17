using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class ScrewState : StateMachineBehaviour
{
    private PlayerPowerState powerState;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);
        if (!powerState)
            powerState = animator.GetComponentInParent<PlayerPowerState>();
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateExit(animator, stateInfo, layerIndex);
        powerState.GetOutScrewAttack();
    }
}
