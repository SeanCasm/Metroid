using System.Collections;
using System.Collections.Generic;
using Unity.Burst;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(AudioSource))]
    public class MagneticElevator : MonoBehaviour
    {
        [SerializeField] bool upwards = true;
        [SerializeField] float speed = 1f;
        [SerializeField] Rigidbody2D rigidbody2D;
        [SerializeField] AudioSource audioSource;
        [SerializeField] Transform target;

        private Vector2 direction;
        private GameObject child;
        private void Start()
        {
            direction = upwards ? Vector2.up : Vector2.down;
            audioSource.loop = true;
            child = gameObject.GetChild(0);
            child.transform.SetParent(null);
        }
        public void StartTravel()
        {
            StartCoroutine(nameof(Travel));
        }
        private void OnDestroy()
        {
            Destroy(child);
        }
        IEnumerator Travel()
        {
            float time = 0;
            Vector2 targetPos = target.position;
            audioSource.Play();
            while (true)
            {
                Vector2 pos = Vector2.MoveTowards(rigidbody2D.position, targetPos, speed * Time.deltaTime);
                rigidbody2D.position = pos;
                time += Time.deltaTime;
                yield return null;
            }
        }
    }
}