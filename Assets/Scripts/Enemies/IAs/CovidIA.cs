using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemy.IA
{
    public class CovidIA : EnemyBase
    {
        [SerializeField] Collider2D detector;
        [SerializeField] GameObject target;
        private float currentSpeed;
        private Vector3 playerPos;
        bool moving, detected, hide;
        // Start is called before the first frame update
        new void Awake()
        {
            currentSpeed = speed;
            base.Awake();
        }
        private new void OnEnable()
        {
            base.OnEnable();
            pDetect.OnDetection += PlayerDetected;
        }
        private void OnDisable()
        {
            pDetect.OnDetection -= PlayerDetected;
        }
        private void PlayerDetected()
        {
            playerPos = pDetect.GetPlayerTransformCenter();
            detected = moving = true;
            detector.enabled = false;
        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Suelo") && moving)
            {
                speed = 0f;
                hide = true;
                Invoke("Hide", 1.5f);
                moving = false;
            }
        }
        private void FixedUpdate()
        {
            if (moving)
                transform.position = Vector2.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
            else if (hide)
                rigid.velocity = new Vector2(0, -.1f);
        }
        private void Hide()
        {
            Destroy(gameObject, 1);
        }
        private void LateUpdate()
        {
            anim.SetBool("EnemyDetected", detected);
        }
    }
}
