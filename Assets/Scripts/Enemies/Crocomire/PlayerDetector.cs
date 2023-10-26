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
        public bool Detected { get; set; }
        public GameObject Player { get; set; }
        public PlayerHealth Health { get; private set; }
        public PlayerController Controller { get; private set; }
        public Vector3 GetPlayerTransformCenter()
        {
            return Controller.TransformCenter;
        }
        public event System.Action OnDetection, OnOut;
        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                Detected = true;
                if (!Health)
                    Health = col.GetComponentInParent<PlayerHealth>();
                if (!Player)
                    Player = col.GetComponentInParent<PlayerController>().gameObject;
                if (!Controller)
                    Controller = col.GetComponentInParent<PlayerController>();
                OnDetection?.Invoke();
            }
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                OnOut?.Invoke();
                Detected = false;
            }
        }
    }
}
