using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    [RequireComponent(typeof(AudioSource))]
    public class Turret : MonoBehaviour
    {
        [SerializeField] Transform shooter;
        Transform player;
        Animator animator;
        AudioSource audioSource;
        Vector2 direction;
        Pool pool;
        void Start()
        {
            animator = GetComponent<Animator>();
            pool = GetComponent<Pool>();
            audioSource = GetComponent<AudioSource>();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                player = other.transform;
                StartCoroutine(FollowPlayer());
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                player = null;
                StopAllCoroutines();
            }
        }
        IEnumerator FollowPlayer()
        {
            StartCoroutine(Attack());
            while (player != null)
            {
                direction = player.position - shooter.position;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
                shooter.rotation = Quaternion.Slerp(shooter.rotation, rotation, 0.44f);
                yield return new WaitForSeconds(0.1f);
            }
        }
        IEnumerator Attack()
        {
            while (player != null)
            {
                yield return new WaitForSeconds(1);
                animator.speed = 4;
                yield return new WaitForSeconds(1);
                animator.speed = 1;
                Shoot();
            }
            animator.speed = 1;
        }
        private void Shoot()
        {
            audioSource.Play();
            pool.EnableNextPoolObject().GetComponent<Weapon>().Direction = direction;
        }
    }
}
