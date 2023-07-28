using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class PlayerDetector : MonoBehaviour
    {
        public Collider2D detector;
        public bool detected { get; set; }
        public GameObject player { get; set; }
        public PlayerHealth playerHealth { get; private set; }
        private PlayerController playerController;
        public Vector3 GetPlayerTransformCenter()
        {
            return playerController.transformCenter;
        }
        public event System.Action OnDetection, OnOut;
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                detected = true;
                if (!playerHealth)
                    playerHealth = col.GetComponentInParent<PlayerHealth>();
                if (!player)
                    player = col.GetComponentInParent<PlayerController>().gameObject;
                if (!playerController)
                    playerController = col.GetComponentInParent<PlayerController>();
                OnDetection?.Invoke();
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                OnOut?.Invoke();
                detected = false;
            }
        }
    }
}
