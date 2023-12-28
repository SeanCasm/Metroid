using MetroidDX.Player;
using UnityEngine;

public class AnimationExit : StateMachineBehaviour
{
    PlayerController playerController;
    bool stateExit = false;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playerController == null)
            playerController = animator.gameObject.GetComponentInParent<PlayerController>();
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (playerController && stateInfo.normalizedTime >= .85f && !stateExit)
        {
            playerController.SetNextStateAfterTransition();
            stateExit = true;
        }
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        stateExit = false;
    }
}