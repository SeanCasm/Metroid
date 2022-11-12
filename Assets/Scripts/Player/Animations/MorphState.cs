using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class MorphState : StateMachineBehaviour
{
    [SerializeField] AudioClip morph;
    private AudioSource audioSource;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);

        if (audioSource == null)
            audioSource = animator.GetComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.clip = morph;
        audioSource.Play();

    }
}
