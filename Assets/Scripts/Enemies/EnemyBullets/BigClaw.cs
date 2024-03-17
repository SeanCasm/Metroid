using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies
{
    /// <summary>
    /// Kraid big claw projectil
    /// </summary>
    public class BigClaw : Weapon
    {
        [SerializeField] UnityEvent onGroundCollision;
        private SpriteRenderer spriteRenderer;
        new void Start()
        {
            base.Start();
            spriteRenderer = GetComponent<SpriteRenderer>();
            direction = Vector2.left;
        }
        private new void FixedUpdate()
        {
            base.FixedUpdate();
        }
        new void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Suelo"))
            {
                base.speed = 0;
                onGroundCollision?.Invoke();
                StartCoroutine(nameof(StartToDissapear));
            }
        }
        IEnumerator StartToDissapear()
        {
            float width = spriteRenderer.sprite.bounds.size.x;
            Vector2 initial = transform.position;
            Vector2 target = new(initial.x - width, initial.y);
            float time = 4;
            float elapsedTime = 0;
            while (elapsedTime <= time)
            {
                transform.position = Vector3.Lerp(initial, target, elapsedTime / time);
                yield return new WaitForEndOfFrame();
                elapsedTime += Time.deltaTime;
            }
            Destroy(gameObject);
        }
    }
}