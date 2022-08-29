using UnityEngine;

namespace MetroidDX.Build
{
    /// <summary>
    /// Destroy every android component for PC build
    /// </summary>
    public class DestroyComponent : MonoBehaviour
    {
        private void Start()
        {
#if UNITY_STANDALONE
            Destroy(gameObject);
#endif
        }
    }
}