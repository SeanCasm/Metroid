using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class ExplosionImpulse : MonoBehaviour
    {
        private bool impulsing;
        private void OnEnable()
        {
            impulsing = false;
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && !impulsing)
            {
                JumpController jc = other.GetComponentInParent<JumpController>();
                jc.JumpByBomb();
                impulsing = true;
            }
        }
    }
}
