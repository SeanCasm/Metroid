using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class SpeedBlock : CrumbleBlock
    {
        new void Awake()
        {
            base.Awake();
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Speed")) anim.SetTrigger("Destroy");
            else base.CheckCollisionTag(other.tag);
        }
    }
}
