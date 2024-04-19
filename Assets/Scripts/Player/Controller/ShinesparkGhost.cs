using System.Collections.Generic;
using MetroidDX.Enemies;
using MetroidDX.Game.Scenario;
using UnityEngine;
namespace MetroidDX.Player
{
    public class ShinesparkGhost : MonoBehaviour
    {
        private Vector2 perp;
        [SerializeField] SpriteRenderer spriteRenderer;
        public void Initialize(Vector2 perp, Sprite sprite)
        {
            this.perp = perp;
            this.spriteRenderer.sprite = sprite;
            Destroy(gameObject, 3);
        }
        private void Update()
        {
            transform.Translate(3 * Time.deltaTime * perp, Space.World);
        }
        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.enemyTag))
            {
                EnemyHealth enemy = other.gameObject.GetComponent<EnemyHealth>();
                if (!enemy.inv.shinespark)
                    enemy.Take(999);
            }
            else if (other.CompareTag("Crumble"))
            {
                other.TryGetComponent(out SpeedBlock speedBlock);

                if (speedBlock != null)
                    speedBlock.DestroyAfterCollision();
            }
        }
        private void OnBecameInvisible()
        {
            Destroy(gameObject);
        }
    }
}