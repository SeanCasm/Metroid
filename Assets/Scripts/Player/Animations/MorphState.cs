using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;

public class MorphState : StateMachineBehaviour
{
    [SerializeField] AudioClip morph;
    [SerializeField] float bounciness;
    private PlayerController playerController;
    private PhysicsMaterial2D material;
    private AudioSource audioSource;
    private MetroidDX.Player.GroundChecker groundChecker;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        base.OnStateEnter(animator, stateInfo, layerIndex);

        if (audioSource == null)
            audioSource = animator.GetComponent<AudioSource>();

        if (material == null)
            material = animator.GetComponentInParent<Rigidbody2D>().sharedMaterial;

        if (playerController == null)
            playerController = animator.GetComponentInParent<PlayerController>();

        if (groundChecker == null)
            groundChecker = animator.GetComponentInParent<MetroidDX.Player.GroundChecker>();


        material.bounciness = bounciness;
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
        animator.GetComponentInParent<Rigidbody2D>().sharedMaterial.bounciness = 0;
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
