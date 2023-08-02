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
            if (col.CompareTag("Player") || col.CompareTag("Enemy"))
                ApplySlow(col);
        }
        protected void OnTriggerExit2D(Collider2D col)
        {
            if (col.CompareTag("Player") || col.CompareTag("Enemy"))
                RevokeSlow(col);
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
