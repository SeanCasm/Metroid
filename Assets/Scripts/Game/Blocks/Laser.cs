using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Laser : MonoBehaviour, IInteractable
    {
        [SerializeField] float resizeTime;
        [SerializeField] float idleTime = 3, activeTime = 3;
        [SerializeField] ParticleSystem particles;
        [SerializeField] bool permaActive;
        [Tooltip("Loopable pattern list")]
        [SerializeField] List<Position> pattern = new();
        [SerializeField] BoxCollider2D box;
        [SerializeField] LayerMask groundLayer;
        Position laserPosition;
        private ParticleSystem.EmissionModule emissionModule;
        private Queue<Position> patternQueue = new();
        private bool isEnabled = true;
        public bool IsFiring { get; private set; }
        float width = .16f;
        const float height = .08f;
        float duration = .5f;
        float particlesInEmission;
        Transform Parent => transform.parent;
        public Vector3 CurrentPos => transform.position;
        private void Start()
        {
            emissionModule = particles.emission;
            particlesInEmission = emissionModule.rateOverTime.constant;
            if (pattern.Count > 0)
            {
                pattern.ForEach(item => patternQueue.Enqueue(item));
                laserPosition = pattern[0];
            }

            if (!permaActive)
                StartCoroutine(nameof(SwapPosition));
        }
        void Update()
        {
            CalculateLaserDistance();
        }
        private IEnumerator SwapPosition()
        {
            UpdateQueue();

            yield return new WaitForSeconds(idleTime);
            while (isEnabled)
            {
                StartCoroutine(nameof(Enable));
                yield return new WaitUntil(() => IsFiring);
                yield return new WaitForSeconds(activeTime);
                StartCoroutine(nameof(Disable));
                UpdateQueue();
                yield return new WaitUntil(() => !IsFiring);
                yield return new WaitForSeconds(idleTime);
            }
        }
        IEnumerator Enable()
        {
            float elapsedTime = 0;
            while (elapsedTime <= duration)
            {
                emissionModule.rateOverTime = Mathf.Lerp(0, particlesInEmission, elapsedTime / duration);
                yield return null;
                elapsedTime += Time.deltaTime;
            }
            IsFiring = true;
            box.enabled = true;
            emissionModule.rateOverTime = particlesInEmission;
        }
        IEnumerator Disable()
        {
            float elapsedTime = 0;
            while (elapsedTime <= duration)
            {
                emissionModule.rateOverTime = Mathf.Lerp(particlesInEmission, 0, elapsedTime / duration);
                yield return null;
                elapsedTime += Time.deltaTime;
            }
            IsFiring = false;
            box.enabled = false;
            emissionModule.rateOverTime = 0;
        }
        private void DrawLaser(Vector2 point)
        {
            float distance = Vector2.Distance(CurrentPos, point);
#if UNITY_EDITOR
            Debug.DrawRay(CurrentPos, transform.right * distance, Color.green, 1f);
#endif
            width = distance;
            box.size = new Vector2(width, height / 2);
            box.transform.localPosition = new Vector3(width / 2, 0);
        }
        public void CalculateLaserDistance()
        {
            var hit = Physics2D.Raycast(CurrentPos + .01f * transform.right.normalized, transform.right.normalized, 3f, groundLayer);
            if (hit.collider != null)
                DrawLaser(hit.point);
        }
        public void Rotate(float z)
        {
            transform.eulerAngles = new(0, 0, z);
        }
        private void UpdateQueue()
        {
            laserPosition = patternQueue.Dequeue();
            SetPosition();
            patternQueue.Enqueue(laserPosition);
        }
        private void SetPosition()
        {
            switch (laserPosition)
            {
                case Position.Top:
                    Parent.eulerAngles = new Vector3(0, 0, 90);
                    break;
                case Position.Right:
                    Parent.eulerAngles = Vector3.zero;
                    break;
                case Position.Down:
                    Parent.eulerAngles = new Vector3(0, 0, -90);
                    break;
                case Position.Left:
                    Parent.eulerAngles = new Vector3(0, 0, 180);
                    break;
            }
        }
        public void Activate()
        {
            StartCoroutine(nameof(Enable));
        }
        public void Interrupt()
        {
            if (gameObject.activeSelf && Parent.gameObject.activeSelf)
                StartCoroutine(nameof(Disable));
        }
        public void UpdateStatus()
        {
            isEnabled = !isEnabled;
            if (isEnabled)
                Start();
            else
            {
                Interrupt();
            }
        }
        public enum Position
        {
            Top, Right, Down, Left
        }
    }
}