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
        protected SkinSwapper pSkin;
        protected PlayerHealth playerH;
        private BoxCollider2D box;
        private void Start()
        {
            box = GetComponent<BoxCollider2D>();
        }
        protected void OnEnable()
        {
            PlayerEvents.current.onGravity += ApplySlow;
        }
        protected void OnDisable()
        {
            PlayerEvents.current.onGravity -= ApplySlow;
            UnslowPlayer();
        }
        private void ApplySlow(bool usingGravity)
        {
            if (!usingGravity)
            {
                box.enabled = false;
                box.enabled = true;
            }
        }
        protected void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
                SlowPlayer(col);
        }
        protected void UnslowPlayer()
        {
            PlayerEvents.current.Slow(false);
        }
        protected void SlowPlayer(Collider2D col)
        {
            pSkin = col.GetComponentInParent<SkinSwapper>();

            if (!pSkin.usingGravity)
                PlayerEvents.current.Slow(true);
        }
        protected void OnTriggerExit2D(Collider2D col)
        {
            if (col.CompareTag("Player"))
                UnslowPlayer();
        }
    }
}
