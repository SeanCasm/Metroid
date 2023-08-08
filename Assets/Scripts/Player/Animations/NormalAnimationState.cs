using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NormalAnimationState : StateMachineBehaviour
{
    [SerializeField] AudioClip audio;
    private AudioSource audioSource;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);
        if (!audioSource)
            audioSource = animator.GetComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.clip = audio;
        audioSource.Play();
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        audioSource.Stop();
    }
}
