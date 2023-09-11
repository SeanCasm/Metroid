using System.Collections;
using MetroidDX.Enemies;
using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] protected float speed;
    [SerializeField] float rotationRate = .1f;
    [SerializeField] float idleTime = 3;
    [SerializeField] AudioClip attack;
    [SerializeField] Color color;
    SpriteRenderer spriteRenderer;
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.material.SetColor("_Color", color);
        StartCoroutine(nameof(Rotate));
    }
    private IEnumerator Rotate()
    {
        while (true)
        {
            spriteRenderer.material.SetFloat("_Fade", 1f);
            yield return new WaitForSeconds(rotationRate);
            spriteRenderer.material.SetFloat("_Fade", .1f);
            transform.eulerAngles = new Vector3(0, 0, transform.eulerAngles.z + 1);
        }
    }

    public enum MovementBehaviour
    {
        FullClockOriented, HalfClockOriented,
    }
}
