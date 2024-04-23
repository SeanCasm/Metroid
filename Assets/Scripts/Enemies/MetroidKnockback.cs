using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies
{
    public class MetroidKnockback : MonoBehaviour
    {
        [SerializeField] UnityEvent<int> knockout;
        private void OnTriggerEnter2D(Collider2D other)
        {
            bool canReject = other.TryGetComponent(out IEnemyStunner stunner);
            if (canReject)
            {
                int knockBackTime = stunner.Stun();
                knockout?.Invoke(knockBackTime);
            }

        }
    }
}
