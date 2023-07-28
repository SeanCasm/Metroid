using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class SporePlant : MonoBehaviour
    {
        private Pool pool;
        private Animator anim;
        private PlayerDetector pDetect;
        void Awake()
        {
            pDetect = GetComponentInChildren<PlayerDetector>();
            anim = GetComponent<Animator>();
            pool = GetComponent<Pool>();
            pDetect.OnDetection += Open;
            pDetect.OnOut += Close;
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
            while (pDetect.detected)
            {
                anim.SetTrigger("Open");
                yield return new WaitForSeconds(3.5f);
            }
        }
        private void Close() => StopAllCoroutines();
        private void Attack() => pool.ActiveNextPoolObject();
    }
}