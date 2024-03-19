using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class EnemyDeathRegister : MonoBehaviour
    {
        [Tooltip("Item to drop when this enemy dies")]
        [SerializeField] GameObject item;
        private int id;
        private void OnEnable()
        {
            id = transform.parent.position.GetHashCode();
            if (RuntimeData.instance.HasEnemy(id))
                Destroy(transform.parent.gameObject);
        }
        public void OnDeathDestroyed()
        {
            RuntimeData.instance?.AddEnemy(id);
            if (item != null)
            {
                Vector3 point = new(transform.position.x, transform.position.y - .16f);
                Instantiate(item, point, Quaternion.identity, null);
            }
        }
    }
}
