using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Game.Interactable
{
    public class InteractableButton : MonoBehaviour
    {
        [SerializeField] UnityEvent interact;
        private PlayerController playerController;
        private void OnDisable()
        {
            if (playerController != null)
                playerController.Interactions -= WaitForInteraction;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerController = other.GetComponentInParent<PlayerController>();
                playerController.Interactions += WaitForInteraction;
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerController.Interactions -= WaitForInteraction;
            }
        }

        private void WaitForInteraction()
        {
            interact?.Invoke();
            GetComponent<AudioSource>().Play();
        }

    }
}