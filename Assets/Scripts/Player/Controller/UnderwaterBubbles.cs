using UnityEngine;
namespace MetroidDX.Player
{
    public class UnderwaterBubbles : MonoBehaviour
    {
        [SerializeField] float particleLifeTime = 1.5f;
        [SerializeField] ParticleSystem bubbles;
        [SerializeField] AudioSource audioSource;
        private void Start()
        {
            bubbles.Stop();
            bubbles.transform.SetParent(null);
        }
        public void StartBreathe()
        {
            Invoke(nameof(Breathe), particleLifeTime);
            InvokeRepeating(nameof(PlayAudio), particleLifeTime, particleLifeTime);
        }
        void PlayAudio()
        {
            audioSource.Play();
        }
        void Breathe()
        {
            bubbles.Play();
        }
        public void StopBreathe()
        {
            CancelInvoke();
            audioSource.Stop();
            bubbles.Stop();
        }
    }
}