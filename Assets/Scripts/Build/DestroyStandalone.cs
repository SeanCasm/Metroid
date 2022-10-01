using UnityEngine;

namespace MetroidDX.Build
{
    /// <summary>
    /// Destroy a pc component for android build
    /// </summary>
    public class DestroyStandalone : MonoBehaviour
    {
        private void Start()
        {
#if UNITY_ANDROID
            Destroy(gameObject);
#endif
        }
    }
}