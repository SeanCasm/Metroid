using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class AfterHit : StateMachineBehaviour
{
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateExit(animator, stateInfo, layerIndex);
        PlayerController p = animator.GetComponentInParent<PlayerController>();
        p.RestoreValuesAfterHit();
    }
}
