using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Water : Fluid
    {
        new void OnTriggerEnter2D(Collider2D col)
        {
            base.OnTriggerEnter2D(col);
        }
        new void OnTriggerExit2D(Collider2D col)
        {
            base.OnTriggerExit2D(col);
        }
    }
}
