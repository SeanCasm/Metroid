using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class SkirtTail : MonoBehaviour
    {
        public Vector3 Position => transform.position;
        public bool RotationApplied { get; set; } = false;
        SpriteRenderer spriteRenderer;
        public void Initialize()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            transform.SetParent(null);
        }
        public void UpdatePositionAndRotation(Vector2 newPosition, float rotation)
        {
            if (!RotationApplied)
                transform.rotation = Quaternion.Euler(0, 0, rotation);
            Vector2 pivotedPosition = (Vector3)newPosition - transform.right * spriteRenderer.bounds.extents.x;
            transform.position = pivotedPosition;
        }

        public void DestroySelf()
        {
            Destroy(gameObject);
        }
    }
}
