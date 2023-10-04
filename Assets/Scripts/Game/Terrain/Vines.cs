using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    [RequireComponent(typeof(BoxCollider2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class Vines : MonoBehaviour
    {
        JumpController jumpController;
        BoxCollider2D box;
        SpriteRenderer spriteRenderer;
        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            box = GetComponent<BoxCollider2D>();
            box.size = new(box.size.x, spriteRenderer.size.y);
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (!jumpController)
                    jumpController = other.GetComponentInParent<JumpController>();
                jumpController.CanJump = false;
                jumpController.StopJump();
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                jumpController.CanJump = true;
            }
        }
    }
}
