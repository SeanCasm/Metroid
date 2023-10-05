using System.Collections;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Enemies
{
    [RequireComponent(typeof(AudioSource))]
    public class CacatarPoison : MonoBehaviour
    {
        [Header("Damage settings")]
        [SerializeField] float rate = 1.25f;
        [SerializeField] int poison = 2, rounds = 4;
        [SerializeField] AudioSource audioSource;
        public void OnPlayerCollision(Collider2D coll)
        {
            transform.SetParent(null);
            PlayerHealth playerHealth = coll.GetComponentInParent<PlayerHealth>();
            StartCoroutine(nameof(StartConstantDamage), playerHealth);
        }
        private IEnumerator StartConstantDamage(PlayerHealth playerHealth)
        {
            int counter = 0;
            while (counter < rounds)
            {
                yield return new WaitForSeconds(rate);
                if (!audioSource.isPlaying)
                    audioSource.Play();
                playerHealth.TakeByDrain(poison);
                counter++;
            }
            Destroy(gameObject);
        }

    }
}
