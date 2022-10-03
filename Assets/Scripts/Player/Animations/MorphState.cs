using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class MorphState : StateMachineBehaviour
{
    [SerializeField] AudioClip morph;
    [SerializeField] float bounciness;
    private PlayerController playerController;
    private AudioSource audioSource;
    private MetroidDX.Player.GroundChecker groundChecker;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);
        audioSource = animator.GetComponent<AudioSource>();
        audioSource.loop = false;
        audioSource.clip = morph;
        audioSource.Play();
        playerController = animator.GetComponentInParent<PlayerController>();
        groundChecker = animator.GetComponentInParent<MetroidDX.Player.GroundChecker>();
        animator.GetComponentInParent<Rigidbody2D>().sharedMaterial.bounciness = bounciness;
        CheckAnimSpeed(animator);
    }
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        CheckAnimSpeed(animator);
    }
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.GetComponentInParent<Rigidbody2D>().sharedMaterial.bounciness = 0;
        playerController.morphballSlow = 1;
    }
    private void CheckAnimSpeed(Animator animator)
    {
        if (playerController.xInput == 0 && groundChecker.isGrounded)
        {
            playerController.morphballSlow = 0;
        }
        else if (!groundChecker.isGrounded || (playerController.xInput != 0 && groundChecker.isGrounded))
        {
            playerController.morphballSlow = 1;
        }
    }
}
