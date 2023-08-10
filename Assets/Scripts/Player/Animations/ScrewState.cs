using MetroidDX.Player;
using UnityEngine;
using UnityEngine.Events;

public class ScrewState : StateMachineBehaviour
{
    private PlayerPowerState powerState;
    private UnityEvent<bool> onScrew;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);

        if (powerState == null)
            powerState = animator.GetComponentInParent<PlayerPowerState>();
        powerState.currentPower = PowerState.ScrewAttack;

        if (onScrew == null)
            onScrew = animator.GetComponentInParent<JumpController>().onScrew;
        onScrew?.Invoke(true);
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo animatorStateInfo, int layerIndex)
    {
        if (onScrew != null)
            onScrew?.Invoke(false);
    }
}