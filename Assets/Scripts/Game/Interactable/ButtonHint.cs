using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    public class ButtonHint : MonoBehaviour
    {
        [SerializeField] GameObject canvas;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                canvas.SetActive(true);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                canvas.SetActive(false);
            }
        }
    }
}