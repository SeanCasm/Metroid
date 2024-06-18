using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class PoolChangesListener : MonoBehaviour
    {
        private bool poolRemoved;
        void OnEnable()
        {
            Pool.OnPoolChanged += PoolChanged;
        }
        void OnDisable()
        {
            Pool.OnPoolChanged -= PoolChanged;
            if (poolRemoved)
                Destroy(gameObject);
        }
        private void PoolChanged()
        {
            poolRemoved = true;
        }
    }
}