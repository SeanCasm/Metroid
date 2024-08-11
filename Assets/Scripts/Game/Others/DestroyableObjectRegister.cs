using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class DestroyableObjectRegister : MonoBehaviour
    {
        private int id;
        private void OnEnable()
        {
            id = transform.position.GetHashCode();
            if (RuntimeData.instance.HasElementDestroyed(id))
                Destroy(gameObject);
        }
        public void OnDeathDestroyed()
        {
            RuntimeData.instance.AddElementDestroyed(id);
        }
    }
}
