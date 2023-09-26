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
                playerController.interactions -= WaitForInteraction;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerController = other.GetComponentInParent<PlayerController>();
                playerController.interactions += WaitForInteraction;
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerController.interactions -= WaitForInteraction;
            }
        }

        private void WaitForInteraction()
        {
            interact?.Invoke();
        }

    }
}