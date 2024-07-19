using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class SporePlant : MonoBehaviour
    {
        private Pool pool;
        private Animator anim;
        private PlayerDetector pDetect;
        [SerializeField] bool permaActive;
        [SerializeField] AudioSource audioSource;
        void Awake()
        {
            pDetect = GetComponentInChildren<PlayerDetector>();
            anim = GetComponent<Animator>();
            pool = GetComponent<Pool>();
            if (permaActive)
                Open();
            else
            {
                pDetect.OnDetection += Open;
                pDetect.OnOut += Close;
            }
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= Open;
            pDetect.OnOut -= Close;
        }
        private void Open()
        {
            StartCoroutine(nameof(OpenRepeatly));
        }
        private IEnumerator OpenRepeatly()
        {
            while (pDetect.IsDetected)
            {
                anim.SetTrigger("Open");
                audioSource.Play();
                yield return new WaitForSeconds(3.5f);
            }
        }
        public void Accelerate(bool accelerate)
        {
            anim.speed = accelerate ? 2 : 1;
        }
        private void Close() => StopAllCoroutines();
        private void Attack() => pool.EnableNextPoolObject();
    }
}