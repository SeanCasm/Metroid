using System.Collections;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Player
{
    public class HealthPassive : MonoBehaviour
    {
        [Tooltip("Amount of health to restore every 2 seconds")]
        [SerializeField] int amount;
        private bool increasingHealth;
        private PlayerHealth playerHealth;
        private void Start()
        {
            playerHealth = GetComponent<PlayerHealth>();
        }
        public void StartIncreaseHealth(bool start)
        {
            increasingHealth = start;
            if (increasingHealth)
                StartCoroutine(nameof(AddHealth));
            else
                StopCoroutine(nameof(AddHealth));
        }
        public IEnumerator AddHealth()
        {
            while (increasingHealth)
            {
                playerHealth.Add(amount);
                yield return new WaitForSeconds(2);
            }
        }
    }
}