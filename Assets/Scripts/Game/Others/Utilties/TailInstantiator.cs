using System.Collections;
using UnityEngine;

namespace MetroidDX.Enemies.AI
{
    public class TailInstantiator : MonoBehaviour
    {
        [SerializeField] int tailLenght = 4;
        [SerializeField] float rate = .05f, lifeTime;
        [SerializeField] SpriteRenderer spriteRenderer;
        Queue tailDisabled = new();
        Queue tailEnabled = new();
        float elapsedTime = 0;
        int index = 0;
        private void Start()
        {
            Init();
        }
        private void Update()
        {
            if (elapsedTime >= rate)
            {
                EnableTail();
                elapsedTime = 0;
            }
            LifeTimeHandler();
            elapsedTime += Time.deltaTime;
        }
        void EnableTail()
        {
            var tail = tailDisabled.Dequeue() as TailElement;
            if (!tail.isActiveAndEnabled)
            {
                tail.transform.position = transform.position;
                tail.gameObject.SetActive(true);
                tailEnabled.Enqueue(tail);
                index++;
            }
            if (index == tailLenght)
            { index = 0; }
        }
        void Init()
        {
            for (int i = 0; i < tailLenght; i++)
            {
                var obj = new GameObject("tail" + i);
                var renderer = obj.AddComponent<SpriteRenderer>();
                var tailElement = obj.AddComponent<TailElement>();
                tailElement.lifeTime = lifeTime;
                renderer.sortingLayerName = spriteRenderer.sortingLayerName;
                renderer.color = spriteRenderer.color;
                renderer.sortingOrder = spriteRenderer.sortingOrder;
                renderer.sprite = spriteRenderer.sprite;
                obj.SetActive(false);
                tailDisabled.Enqueue(tailElement);
            }
        }
        void LifeTimeHandler()
        {
            if (tailEnabled.Count > 0)
                for (int i = 0; i < tailEnabled.Count; i++)
                {
                    var tail = tailEnabled.Dequeue() as TailElement;
                    tail.Disable();
                }
        }
        private void OnDestroy()
        {
            for (int i = 0; i < tailDisabled.Count; i++)
            {
                var tail = tailDisabled.Dequeue() as TailElement;
                Destroy(tail.gameObject);
            }
            for (int i = 0; i < tailEnabled.Count; i++)
            {
                var tail = tailEnabled.Dequeue() as TailElement;
                Destroy(tail.gameObject);
            }
        }
    }
}