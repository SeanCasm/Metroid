using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
namespace MetroidDX.Enemies
{
    /// <summary>
    /// Kraid big claw projectil
    /// </summary>
    public class BigClaw : Weapon
    {
        [SerializeField] GameObject explosion;
        [SerializeField] GameObject damageCol, ground;
        public event Action OnDisable;
        private SpriteRenderer spriteRenderer;
        private float curSpeed;
        new void Start()
        {
            base.Start();
            curSpeed = speed;
            spriteRenderer = GetComponent<SpriteRenderer>();
            transform.localScale = new Vector3(-direction.x, 1, 0);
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
                damageCol.SetActive(false);
                ground.SetActive(true);
                StartCoroutine(nameof(StartToDissapear));
            }
        }
        IEnumerator StartToDissapear()
        {
            yield return new WaitForSeconds(3);
            StartCoroutine(nameof(FadeSprite));
            yield return new WaitForSeconds(6);
            StopCoroutine(nameof(FadeSprite));
            ground.SetActive(false);
            Instantiate(explosion, transform.position, Quaternion.identity, null);
            rigid.bodyType = RigidbodyType2D.Kinematic;
            damageCol.SetActive(true);
            speed = curSpeed;
            OnDisable?.Invoke();
        }
        IEnumerator FadeSprite()
        {
            while (gameObject.activeSelf)
            {
                for (float i = 1; i >= .5f; i -= Time.deltaTime)
                {
                    spriteRenderer.color = new Color(1, 1, 1, i);
                    yield return null;
                }
                for (float i = .5f; i <= 1; i += Time.deltaTime)
                {
                    spriteRenderer.color = new Color(1, 1, 1, i);
                    yield return null;
                }
            }
        }
    }
}