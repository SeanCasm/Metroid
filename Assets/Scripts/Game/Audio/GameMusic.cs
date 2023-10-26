using UnityEngine;

namespace MetroidDX.Audio
{
    [RequireComponent(typeof(AudioSource))]
    public class GameMusic : MonoBehaviour
    {
        [SerializeField] protected AudioSource audioSource;
        public void Stop()
        {
            if (audioSource.clip != null)
                audioSource.Stop();
        }
    }
}