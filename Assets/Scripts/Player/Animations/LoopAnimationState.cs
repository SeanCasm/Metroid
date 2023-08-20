using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoopAnimationState : StateMachineBehaviour
{
    [SerializeField] protected AudioClip audioStart, audioLoop;
    protected AudioSource audioSource;
    private bool waitingAudio = true;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (audioSource == null)
            audioSource = animator.GetComponent<AudioSource>();

        if (!audioSource.isPlaying)
        {
            PlayAudio();
            waitingAudio = false;
        }
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (waitingAudio)
        {
            PlayAudio();
            waitingAudio = false;
        }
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
    private void PlayAudio()
    {
        audioSource.loop = false;
        audioSource.clip = audioStart;
        audioSource.Play();
    }
}
