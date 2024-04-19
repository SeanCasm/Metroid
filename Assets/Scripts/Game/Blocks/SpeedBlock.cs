using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class SpeedBlock : CrumbleBlock
    {
        bool isWaitingForShinesparkCollision;
        new void Awake()
        {
            base.Awake();
        }
        private void OnEnable()
        {
            GameEvents.instance.OnShinespark += WaitForCollision;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnShinespark -= WaitForCollision;
        }
        void OnCollisionEnter2D(Collision2D other)
        {
            base.CheckCollisionTag(other.gameObject.tag);
            if (other.gameObject.CompareTag(Utilities.playerTag) && isWaitingForShinesparkCollision)
                DestroyAfterCollision();
        }
        void WaitForCollision(bool wait) => isWaitingForShinesparkCollision = wait;
        public void DestroyAfterCollision()
        {
            anim.SetTrigger("Destroy");
        }
    }
}
