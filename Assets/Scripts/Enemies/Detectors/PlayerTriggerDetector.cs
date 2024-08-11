using UnityEngine;

namespace MetroidDX.Enemies
{
    public class PlayerTriggerDetector : Detector
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                IsDetected = true;
                base.PlayerDetectedTrigger(other);
                gameObject.SetActive(false);
            }
        }
    }
}