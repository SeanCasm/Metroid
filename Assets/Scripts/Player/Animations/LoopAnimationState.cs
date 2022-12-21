using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopAnimationState : StateMachineBehaviour
{
    [SerializeField] protected AudioClip audioStart, audioLoop;
    protected AudioSource audioSource;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (audioSource == null)
            audioSource = animator.GetComponent<AudioSource>();

        audioSource.loop = false;
        audioSource.clip = audioStart;
        audioSource.Play();
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (audioSource.clip.name != audioLoop.name && !audioSource.isPlaying)
        {
            audioSource.loop = true;
            audioSource.clip = audioLoop;
        }

        if (!audioSource.isPlaying)
            audioSource.Play();
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        audioSource.Stop();
    }
}
