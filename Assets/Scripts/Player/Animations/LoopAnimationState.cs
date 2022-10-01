using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopAnimationState : StateMachineBehaviour
{
    [SerializeField] AudioClip audioStart, audioLoop;
    private AudioSource audioSource;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        audioSource = animator.GetComponent<AudioSource>();
        audioSource.clip = audioStart;
        audioSource.Play();
        audioSource.loop = true;
        audioSource.clip = audioLoop;
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!audioSource.isPlaying)
            audioSource.Play();
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        audioSource.Stop();
    }
}
