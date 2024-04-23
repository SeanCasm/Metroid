using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class SpeedBlock : CrumbleBlock
    {
        [SerializeField] Collider2D collider2D;
        bool isWaitingForShinesparkCollision;
        private void OnEnable()
        {
            GameEvents.instance.OnShinespark += WaitForCollision;
        }
        private void OnDisable()
        {
            GameEvents.instance.OnShinespark -= WaitForCollision;
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            base.CheckCollisionTag(other.gameObject.tag);
            if (other.gameObject.CompareTag(Utilities.playerTag) && isWaitingForShinesparkCollision)
                DestroyAfterCollision();
        }
        void WaitForCollision(bool wait)
        {
            isWaitingForShinesparkCollision = wait;
            if (wait)
            {
                collider2D.isTrigger = true;
                gameObject.layer = LayerMask.NameToLayer("Default");
                gameObject.tag = "Untagged";
            }
            else
            {
                collider2D.isTrigger = false;
                gameObject.layer = LayerMask.NameToLayer("Ground");
                gameObject.tag = "Crumble";
            }
        }
        public void DestroyAfterCollision()
        {
            anim.SetTrigger("Destroy");
        }
    }
}
