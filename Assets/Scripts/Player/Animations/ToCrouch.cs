using MetroidDX.Player;
using UnityEngine;

public class ToCrouch : StateMachineBehaviour
{
    PlayerController playerController;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playerController == null)
            playerController = animator.GetComponentInParent<PlayerController>();

    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.normalizedTime >= .5f)
        {
            playerController.SetNextGroundState();
        }

    }
}