using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using MetroidDX.Player;
using MetroidDX.Player.Health;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class Fluid : MonoBehaviour
    {
        [SerializeField, Range(0, 1)] float slow;
        protected PlayerHealth playerH;
        protected SkinSwapper skinSwapper;
        protected void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                ApplySlow(col);
                if (skinSwapper == null)
                    skinSwapper = col.GetComponentInParent<SkinSwapper>();
                skinSwapper.OnGravitySelected += PlayerUsingGravity;
            }
            else if (col.CompareTag("Enemy"))
            {
                ApplySlow(col);
            }
        }
        protected void OnTriggerExit2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
            {
                RevokeSlow(col);
                skinSwapper.OnGravitySelected -= PlayerUsingGravity;
            }
            else if (col.CompareTag("Enemy"))
            {
                RevokeSlow(col);
            }
        }
        protected void OnDisable()
        {
            skinSwapper.OnGravitySelected -= PlayerUsingGravity;
        }
        private void PlayerUsingGravity(bool isUsing, Collider2D coll)
        {
            if (isUsing)
                RevokeSlow(coll);
            else
                ApplySlow(coll);
        }
        protected void RevokeSlow(Collider2D col)
        {
            col.GetComponentInParent<ISlowable>().RevokeSlow();
        }
        protected void ApplySlow(Collider2D col)
        {
            col.GetComponentInParent<ISlowable>().ApplySlow(slow);
        }
    }
}
