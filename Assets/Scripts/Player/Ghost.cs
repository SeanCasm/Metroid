using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ghost : MonoBehaviour
{
    [SerializeField] SpriteRenderer sRen;
    public float lifeTime { get; set; }
    public Queue<GameObject> tail = new();
    private Transform parent;
    public void Init(float lifeTime, Queue<GameObject> tail, Transform pos)
    {
        this.lifeTime = lifeTime;
        this.tail = tail;
        this.parent = pos;
        gameObject.SetActive(false);
    }
    public void Enable()
    {
        gameObject.SetActive(true);
        StartCoroutine(nameof(BackToQueue));
    }
    private IEnumerator BackToQueue()
    {
        transform.position = parent.position;
        yield return new WaitForSeconds(lifeTime);
        tail.Enqueue(gameObject);
        transform.position = parent.position;
        gameObject.SetActive(false);
    }
    public void SetSprite(Sprite sprite, bool flipX)
    {
        sRen.sprite = sprite;
        sRen.flipX = flipX;
    }
}
