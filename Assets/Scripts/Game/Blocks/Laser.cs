using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Laser : MonoBehaviour, IInteractable
    {
        [SerializeField] float resizeTime;
        [SerializeField] float idleTime = 3, blindSpeed = .025f;
        [SerializeField] ParticleSystem particleSystem;
        [SerializeField] bool permaActive;
        [Tooltip("Loopable pattern list")]
        [SerializeField] List<Position> pattern = new();
        [SerializeField] BoxCollider2D box;
        [SerializeField] LayerMask groundLayer = 4;
        Position laserPosition;
        Color color;
        SpriteRenderer spriteRenderer;
        AudioSource audioSource;
        private Queue<Position> patternQueue = new();
        private bool isEnabled = true;
        private float SizeY => spriteRenderer.size.y;
        float width = .16f;
        const float height = .08f;
        Transform parent => transform.parent;
        private void Start()
        {
            audioSource ??= GetComponent<AudioSource>();
            spriteRenderer ??= GetComponent<SpriteRenderer>();
            spriteRenderer.material.SetColor("_Color", color);
            pattern.ForEach(item => patternQueue.Enqueue(item));
            laserPosition = pattern[0];

            if (!permaActive)
                StartCoroutine(nameof(SwapPosition));
            else
                CalculateLaserDistance();
        }

        private IEnumerator SwapPosition()
        {
            float speed = height / resizeTime;
            float dissolveSpeed = 1 / resizeTime;
            float rateOverTime = particleSystem.emission.rateOverTime.constant;
            float particles = rateOverTime / resizeTime;
            UpdateQueue();
            yield return new WaitForSeconds(idleTime);
            while (isEnabled)
            {

                float currentFade = spriteRenderer.material.GetFloat("_Fade");

                while (SizeY > 0)
                {
                    spriteRenderer.size = new Vector2(width, SizeY - speed * Time.deltaTime);
                    currentFade -= dissolveSpeed * Time.deltaTime;
                    spriteRenderer.material.SetFloat("_Fade", currentFade);
                    UpdateParticlesEmission(-particles);
                    yield return new WaitForEndOfFrame();
                }

                spriteRenderer.size = new Vector2(width, 0);
                box.enabled = false;
                ClampParticlesEmission(0);
                yield return new WaitForSeconds(idleTime);
                UpdateQueue();

                while (SizeY < height)
                {
                    spriteRenderer.size = new Vector2(width, SizeY + speed * Time.deltaTime);
                    currentFade += dissolveSpeed * Time.deltaTime;
                    spriteRenderer.material.SetFloat("_Fade", currentFade);
                    UpdateParticlesEmission(particles);
                    yield return new WaitForEndOfFrame();
                }
                spriteRenderer.size = new Vector2(width, height);
                box.enabled = true;
                ClampParticlesEmission(rateOverTime);
                yield return new WaitForSeconds(idleTime);
            }
        }
        private void CalculateLaserDistance()
        {
            var hit = Physics2D.Raycast(transform.position + .01f * transform.right.normalized, transform.right.normalized, 3f, groundLayer);
            float distance = Vector2.Distance(transform.position, hit.point);
#if UNITY_EDITOR
            Debug.DrawRay(transform.position, transform.right * distance, Color.green, 3f);
#endif
            width = distance;
            spriteRenderer.size = new Vector2(width, SizeY);
            box.size = new Vector2(width, height / 2);
            box.transform.localPosition = new Vector3(width / 2, 0);
        }
        private void UpdateParticlesEmission(float particles)
        {
            var emission = particleSystem.emission;
            float x = emission.rateOverTime.constant;
            emission.rateOverTime = x + particles * Time.deltaTime;
        }
        private void ClampParticlesEmission(float value)
        {
            var emission = particleSystem.emission;
            emission.rateOverTime = value;
        }
        private void UpdateQueue()
        {
            laserPosition = patternQueue.Dequeue();
            SetPosition();
            CalculateLaserDistance();
            patternQueue.Enqueue(laserPosition);
        }
        private void SetPosition()
        {
            switch (laserPosition)
            {
                case Position.Top:
                    parent.eulerAngles = new Vector3(0, 0, 90);
                    break;
                case Position.Right:
                    parent.eulerAngles = Vector3.zero;
                    break;
                case Position.Down:
                    parent.eulerAngles = new Vector3(0, 0, -90);
                    break;
                case Position.Left:
                    parent.eulerAngles = new Vector3(0, 0, 180);
                    break;
            }
        }
        public void UpdateStatus()
        {
            isEnabled = !isEnabled;
            if (isEnabled)
                Start();
        }
        public enum Position
        {
            Top, Right, Down, Left
        }
    }
}