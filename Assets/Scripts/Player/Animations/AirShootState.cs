using MetroidDX.Player;
using UnityEngine;
public class AirShootState : StateMachineBehaviour
{
    private JumpController jumpController;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);
        if (!jumpController)
            jumpController = animator.GetComponentInParent<JumpController>();
        jumpController.IsAirShooting = true;
    }
}