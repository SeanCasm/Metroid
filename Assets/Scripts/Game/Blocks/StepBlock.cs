using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class StepBlock : CrumbleBlock
    {
        new void Awake()
        {
            base.Awake();
        }
        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player") && collision.transform.position.y > transform.position.y)
                anim.SetBool("Hide", true);
        }
        private void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
                Invoke("ResetState", 2f);
        }

        private void ResetState() => anim.SetBool("Hide", false);
    }
}