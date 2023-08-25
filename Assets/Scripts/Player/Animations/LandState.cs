using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class LandState : StateMachineBehaviour
{
    [SerializeField] GroundState exitState;
    PlayerController playerController;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playerController == null)
            playerController = animator.gameObject.GetComponentInParent<PlayerController>();
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.normalizedTime >= .95f)
        {
            playerController.GroundState = exitState;
        }
    }
}
