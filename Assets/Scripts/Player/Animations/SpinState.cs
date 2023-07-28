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
        if (animator.GetFloat("AnimSpeed") < 1 && audioSource.clip.name != spinSlowered.name)
        {
            audioSource.clip = spinSlowered;
            audioSource.Play();
        }

        else if (animator.GetFloat("AnimSpeed") == 1 && audioSource.clip.name != audioLoop.name)
        {
            audioSource.clip = audioLoop;
            audioSource.Play();
        }
    }
}