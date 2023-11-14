using MetroidDX.Player;
using UnityEngine;

public class ToCrouch : StateMachineBehaviour
{
    PlayerController playerController;
    bool stateExit;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        stateExit = false;
        if (playerController == null)
            playerController = animator.GetComponentInParent<PlayerController>();

    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stateInfo.normalizedTime >= .9f && !stateExit)
        {
            stateExit = true;
            playerController.SetNextGroundState();
        }

    }
}