using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class StepBlock : CrumbleBlock
    {
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
                anim.SetBool("Hide", true);
        }
        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
                Invoke(nameof(ResetState), 2f);
        }

        private void ResetState() => anim.SetBool("Hide", false);
    }
}