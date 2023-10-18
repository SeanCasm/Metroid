using System.Collections;
using MetroidDX.Player;
using MetroidDX.Player.Health;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(AudioSource))]
    public class SpikeGrass : MonoBehaviour
    {
        [SerializeField] int damage;
        [SerializeField] float rate;
        BoxCollider2D box;
        PlayerHealth playerH;
        AudioSource audioSource;
        SpriteRenderer spriteRenderer;
        JumpController jumpController;
        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
            box = GetComponent<BoxCollider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();

            box.size = new(spriteRenderer.size.x, box.size.y);
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (!playerH)
                    playerH = other.GetComponentInParent<PlayerHealth>();
                if (!jumpController)
                    jumpController = other.GetComponentInParent<JumpController>();
                jumpController.CanJump = false;
                StartCoroutine(nameof(StartDamage));
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                playerH = null;
                audioSource.Stop();
                jumpController.CanJump = true;
                StopAllCoroutines();
            }
        }
        private IEnumerator StartDamage()
        {
            while (true)
            {
                playerH.TakeByDrain(damage);
                audioSource.Play();
                yield return new WaitForSeconds(rate);
            }
        }
    }
}