using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class ScrewBlock : CrumbleBlock
    {
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Power")) anim.SetTrigger("Destroy");
            else base.CheckCollisionTag(other.tag);
        }
    }
}
