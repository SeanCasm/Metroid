using System.Collections;
using MetroidDX.Data;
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
            if (!RuntimeData.instance.HasElementDestroyed(id))
            {
                StartRoar();
                StartCoroutine(InstantiateHoleClaw());
            }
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
                StartRoar();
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
        public override void OnDeath()
        {
            StopAllCoroutines();
            var animators = GetComponentsInChildren<Animator>();
            foreach (var item in animators)
                item.enabled = false;

            head.enabled = true;
            if (audioPlayer.isPlaying)
                audioPlayer.Stop();

            StartRoar();
            base.OnDeath();
        }
        void StopRoar()
        {
            onRoar = false;
        }
        void StartRoar()
        {
            head.SetTrigger("Damaged");
            CancelInvoke();
            Invoke(nameof(Roar), 0.8f);
            Invoke(nameof(StopRoar), 2.74f);
        }
        private void Roar()
        {
            audioPlayer.clip = roarClip;
            audioPlayer.Play();
        }
    }
}