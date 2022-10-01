using UnityEngine;

namespace MetroidDX.Build
{
    /// <summary>
    /// Destroy an android component for PC build
    /// </summary>
    public class DestroyAndroid : MonoBehaviour
    {
        private void Start()
        {
#if UNITY_STANDALONE
            Destroy(gameObject);
#endif
        }
    }
}