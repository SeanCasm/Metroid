using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class EnemyDeathRegister : MonoBehaviour
    {
        [Tooltip("Item to drop when this enemy dies")]
        [SerializeField] GameObject item;
        [SerializeField] LayerMask groundLayer;
        private int Id => transform.position.GetHashCode();
        private void OnEnable()
        {
            if (RuntimeData.instance.HasEnemy(Id))
                Destroy(gameObject);
        }
        public void OnDeathDestroyed()
        {
            RuntimeData.instance?.AddEnemy(Id);
            if (item != null)
            {
                var hit = Physics2D.Raycast(transform.position, Vector2.down, 1f, groundLayer);
                Instantiate(item, hit.point, Quaternion.identity, null);
            }
        }
    }
}
