using System.Collections;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class RipperAI : EnemyBase<PlayerDetector>
    {
        [SerializeField] float wallAware = 0.5f;
        [SerializeField] LayerMask groundLayer;
        SpriteRenderer spriteRenderer;
        bool isRotating;
        protected void Start()
        {
            CurrentSpeed = speed;
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        protected void Update()
        {
            Vector3 rayOrigin = transform.position + transform.right * spriteRenderer.bounds.extents.x;
            var rayHit = Physics2D.Raycast(rayOrigin, transform.right, wallAware, groundLayer);
            if (rayHit.collider != null && !isRotating)
                Flip();
        }
        protected void FixedUpdate()
        {
            base.SetVelocity(transform.right * CurrentSpeed);
        }
        void Flip()
        {
            StartCoroutine(SmoothSpeedUpdate());
            isRotating = true;
        }
        IEnumerator SmoothSpeedUpdate()
        {
            float timeElapsed = 0;
            while (timeElapsed < .25f)
            {
                timeElapsed += Time.deltaTime;
                CurrentSpeed = Mathf.Lerp(CurrentSpeed, 0, timeElapsed / .5f);
                yield return null;
            }
            transform.Rotate(new(0, 180, 0));
            isRotating = false;

            timeElapsed = 0;
            while (timeElapsed < .25f)
            {
                timeElapsed += Time.deltaTime;
                CurrentSpeed = Mathf.Lerp(CurrentSpeed, speed, timeElapsed / .5f);
                yield return null;
            }
        }
    }
}
