using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class BombBlock : CrumbleBlock
    {
        #region Unity methods
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(mainTag))
            {
                anim.SetTrigger("Destroy");
            }
            else
            {
                CheckCollisionTag(other.tag);
            }
        }
        #endregion
    }
}