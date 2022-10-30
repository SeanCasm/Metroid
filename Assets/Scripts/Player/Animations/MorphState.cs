using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class MorphState : StateMachineBehaviour
{
    [SerializeField] AudioClip morph;
    private PlayerController playerController;
    private AudioSource audioSource;
    private MetroidDX.Player.GroundChecker groundChecker;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);

        if (audioSource == null)
            audioSource = animator.GetComponent<AudioSource>();

        if (playerController == null)
            playerController = animator.GetComponentInParent<PlayerController>();

        if (groundChecker == null)
            groundChecker = animator.GetComponentInParent<MetroidDX.Player.GroundChecker>();


        audioSource.loop = false;
        audioSource.clip = morph;
        audioSource.Play();

        CheckAnimSpeed(animator);
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        CheckAnimSpeed(animator);
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerController.morphballSlow = 1;
    }
    private void CheckAnimSpeed(Animator animator)
    {
        if (!playerController.isMoving && groundChecker.isGrounded)
        {
            playerController.morphballSlow = 0;
        }
        else if (!groundChecker.isGrounded || (playerController.isMoving && groundChecker.isGrounded))
        {
            playerController.morphballSlow = 1;
        }
    }
}
