using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Laser : MonoBehaviour
    {
        [SerializeField] float resizeTime;
        [SerializeField] float idleTime = 3, blindSpeed = .025f;
        [SerializeField] ParticleSystem particleSystem;
        [SerializeField] bool permaActive;
        [Tooltip("Loopable pattern list")]
        [SerializeField] List<Position> pattern = new();
        [SerializeField] Transform target;
        [SerializeField] BoxCollider2D box;
        Position laserPosition;
        Color color;
        SpriteRenderer spriteRenderer;
        AudioSource audioSource;
        private int initialRotation;
        private Queue<Position> patternQueue = new();
        private float SizeY => spriteRenderer.size.y;
        float width = .16f;
        const float height = .08f;
        private void Start()
        {
            initialRotation = Mathf.CeilToInt(transform.eulerAngles.z);
            audioSource = GetComponent<AudioSource>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            spriteRenderer.material.SetColor("_Color", color);
            float distance = Vector2.Distance(transform.position, target.position);
            width *= distance / width;
            spriteRenderer.size = new Vector2(width, height);
            box.size = new Vector2(width, height / 2);
            box.transform.localPosition = new Vector3(width / 2, 0);
            pattern.ForEach(item => patternQueue.Enqueue(item));
            laserPosition = pattern[0];
            if (!permaActive)
                StartCoroutine(nameof(SwapPosition));
            StartCoroutine(nameof(SpriteBlinding));
        }
        private IEnumerator SpriteBlinding()
        {
            while (true)
            {
                if (SizeY > 0)
                {
                    spriteRenderer.color = new Color(1, 1, 1, 1);
                    yield return new WaitForSeconds(blindSpeed);
                    spriteRenderer.color = new Color(1, 1, 1, .2f);
                }
                yield return new WaitForSeconds(blindSpeed);
            }
        }
        private IEnumerator SwapPosition()
        {
            float speed = SizeY / resizeTime;
            float dissolveSpeed = 1 / resizeTime;
            float rateOverTime = particleSystem.emission.rateOverTime.constant;
            float particles = rateOverTime / resizeTime;
            UpdateQueue();
            yield return new WaitForSeconds(idleTime);
            while (true)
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
                ClampParticlesEmission(rateOverTime);
                spriteRenderer.size = new Vector2(width, height);
                yield return new WaitForSeconds(idleTime);
            }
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
            patternQueue.Enqueue(laserPosition);
        }
        private void SetPosition()
        {
            switch (laserPosition)
            {
                case Position.Top:
                    transform.eulerAngles = new Vector3(0, 0, 90);
                    target.localPosition = Vector2.up * spriteRenderer.size.x;
                    break;
                case Position.Right:
                    transform.eulerAngles = Vector3.zero;
                    target.localPosition = Vector2.right * spriteRenderer.size.x;
                    break;
                case Position.Down:
                    transform.eulerAngles = new Vector3(0, 0, -90);
                    target.localPosition = Vector2.down * spriteRenderer.size.x;
                    break;
                case Position.Left:
                    transform.eulerAngles = new Vector3(0, 0, 180);
                    target.localPosition = Vector2.left * spriteRenderer.size.x;
                    break;
            }
        }

        public enum Position
        {
            Top, Right, Down, Left
        }
    }
}