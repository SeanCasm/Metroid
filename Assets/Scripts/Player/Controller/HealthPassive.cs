using System.Collections;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Player
{
    public class HealthPassive : MonoBehaviour
    {
        [Tooltip("Amount of health to restore over rate time")]
        [SerializeField] int amount;
        [SerializeField] int rate = 2;
        private bool increasingHealth;
        private PlayerHealth playerHealth;
        private void Start()
        {
            playerHealth = GetComponent<PlayerHealth>();
        }
        public void StartIncreaseHealth(bool start)
        {
            StopCoroutine(nameof(AddHealth));

            increasingHealth = start;
            if (increasingHealth)
                StartCoroutine(nameof(AddHealth));
            else
                StopCoroutine(nameof(AddHealth));
        }
        private IEnumerator AddHealth()
        {
            while (increasingHealth)
            {
                yield return new WaitForSeconds(rate);
                if (playerHealth.healthDiff != 0)
                    playerHealth.Add(amount);
            }
        }
    }
}