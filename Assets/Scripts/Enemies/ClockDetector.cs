using UnityEngine;
using System.Collections;

namespace MetroidDX.Enemies
{
    public class ClockDetector : PlayerDetector
    {
        [SerializeField] float rotationRate;
        public State state = State.Rotate;
        private void Start()
        {
            StartCoroutine(nameof(Rotate));
        }
        private IEnumerator Rotate()
        {
            while (true)
            {
                yield return new WaitForSeconds(rotationRate);
                transform.eulerAngles = new Vector3(0, 0, transform.eulerAngles.z + 1);
            }
        }
        public enum State
        {
            Rotate, Follow
        }
    }
}