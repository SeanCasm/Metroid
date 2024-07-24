using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    [RequireComponent(typeof(AudioSource))]
    public class Turret : MonoBehaviour
    {
        [SerializeField] Transform shooter;
        [SerializeField] PlayerDetector playerDetector;
        Animator animator;
        AudioSource audioSource;
        Pool pool;
        void Start()
        {
            animator = GetComponent<Animator>();
            pool = GetComponent<Pool>();
            audioSource = GetComponent<AudioSource>();
        }
        private void OnEnable()
        {
            playerDetector.OnDetection += OnPlayerDetected;
            playerDetector.OnOut += OnPlayerOut;
        }
        private void OnDisable()
        {
            playerDetector.OnDetection -= OnPlayerDetected;
            playerDetector.OnOut -= OnPlayerOut;
        }
        void OnPlayerDetected()
        {
            StartCoroutine(FollowPlayer());
        }
        void OnPlayerOut()
        {
            StopAllCoroutines();
        }
        IEnumerator FollowPlayer()
        {
            float elapsedTime = 0;
            while (playerDetector.IsDetected)
            {
                Vector2 direction = playerDetector.PlayerDirection(transform.position);
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.forward);
                shooter.rotation = Quaternion.Slerp(shooter.rotation, rotation, 0.44f);
                yield return new WaitForSeconds(0.1f);
                elapsedTime += .1f;
                if (elapsedTime >= 2)
                {
                    animator.speed = 1;
                    Shoot(direction);
                    elapsedTime = 0;
                }
                else
                if (elapsedTime >= 1)
                {
                    animator.speed = 4;
                }
            }
        }
        private void Shoot(Vector2 direction)
        {
            audioSource.Play();
            pool.EnableNextPoolObject(direction);
        }
    }
}
