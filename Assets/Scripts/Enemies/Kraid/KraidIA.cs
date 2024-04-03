using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class KraidIA : Boss
    {
        [SerializeField] Animator head;
        [SerializeField] AudioClip roarClip;
        [SerializeField] GameObject holeClaw;
        [SerializeField] Transform[] holesFromBottomToTop;
        private AudioSource audioPlayer;
        private bool onRoar;
        private int hitsCount = 0;
        void Awake()
        {
            audioPlayer = GetComponent<AudioSource>();
            if (roarClip != null) audioPlayer.clip = roarClip;
        }
        new void Start()
        {
            base.Start();
            StartCoroutine(InstantiateHoleClaw());
        }
        public void OnDamage()
        {
            if (!onRoar) OnHit();
        }
        void OnHit()
        {
            hitsCount++;
            if (hitsCount == 4) { hitsCount = 0; onRoar = true; }
            if (onRoar)
            {
                head.SetTrigger("Damaged");
                CancelInvoke();
                Invoke("Roar", 0.8f);
                Invoke("StopRoar", 2.74f);
            }
        }
        IEnumerator InstantiateHoleClaw()
        {
            yield return new WaitForSeconds(3);
            while (true)
            {
                for (int i = 0; i < holesFromBottomToTop.Length; i++)
                {
                    yield return new WaitForSeconds(2);
                    Instantiate(holeClaw, holesFromBottomToTop[i].position, Quaternion.identity, null);
                }
                yield return new WaitForSeconds(2);
            }
        }
        public void RoarOnDeath()
        {
            audioPlayer.Stop();
            head.SetTrigger("Damaged");
            CancelInvoke();
            audioPlayer.Play();
        }
        void StopRoar()
        {
            onRoar = false;
        }
        private void Roar()
        {
            audioPlayer.Play();
        }
    }
}