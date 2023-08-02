using UnityEngine;

public class SpinState : LoopAnimationState
{
    [SerializeField] AudioClip spinSlowered;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);
        CheckAudio(animator);
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateUpdate(animator, stateInfo, layerIndex);
        CheckAudio(animator);
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateExit(animator, stateInfo, layerIndex);
    }
    private void CheckAudio(Animator animator)
    {
        // Debug.Log(audioSource.clip.name != spinSlowered.name);}
        float speed = animator.GetFloat("AnimSpeed");
        if (speed < 1 && audioSource.pitch == 1)
            audioSource.pitch = speed;
        else if (speed == 1 && audioSource.pitch != 1)
            audioSource.pitch = speed;
    }
}