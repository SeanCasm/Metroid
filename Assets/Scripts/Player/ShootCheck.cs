using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Player
{
    public class ShootCheck : MonoBehaviour
    {
        [SerializeField] HandCannon handCannon;
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Suelo") || other.CompareTag("Crumble"))
                handCannon.BlockedShootpoint = true;
        }
        void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Suelo") || other.CompareTag("Crumble"))
                handCannon.BlockedShootpoint = false;
        }
    }
}

