using UnityEngine;

namespace MetroidDX.Game.Weapon
{
    public class StaticWeapon : MonoBehaviour, IPooleable
    {
        [SerializeField] float lifefime = 3;
        [SerializeField] protected bool pooleable;
        public Transform Parent { get => parent; set => parent = value; }
        Transform parent;
        protected void OnEnable()
        {
            Invoke(nameof(BackToGun), lifefime);
        }
        protected void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                TryHitPlayer(other);
            }
        }
        protected void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                StopHittingPlayer(other);
            }
        }
        protected virtual void TryHitPlayer(Collider2D collision)
        {

        }
        protected virtual void StopHittingPlayer(Collider2D collision)
        {

        }

        public void SetPooleable(bool isPooleable)
        {
            pooleable = isPooleable;
        }
        protected virtual void BackToGun()
        {
            if (Parent == null || !pooleable)
            {
                Destroy(gameObject);
                return;
            }
            transform.position = Parent.position;
            transform.SetParent(Parent);
            gameObject.SetActive(false);
        }
    }
}