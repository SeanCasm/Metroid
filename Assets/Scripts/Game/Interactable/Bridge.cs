using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    [RequireComponent(typeof(AudioSource))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bridge : MonoBehaviour
    {
        [SerializeField] AudioSource audioSource;
        [SerializeField] Rigidbody2D rigidbody2D;
        [SerializeField] Transform startPoint, endPoint;
        [SerializeField] float time;
        private bool activated, isMoving;
        public void Move()
        {
            if (!isMoving)
            {
                activated = !activated;
                audioSource.Play();
                RuntimeData.instance.UpdateInteractableObject(transform.position.GetHashCode(), activated);

                StartCoroutine(nameof(MoveBridge));

                isMoving = true;
            }
        }
        IEnumerator MoveBridge()
        {
            float t = 0;
            float distance = Vector2.Distance(startPoint.position, endPoint.position);
            float speed = distance / time;
            Vector2 target = activated ? new Vector2(transform.position.x - distance, endPoint.position.y)
                                        : new Vector2(transform.position.x + distance, startPoint.position.y);
            while (t < time)
            {
                Vector2 pos = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
                transform.position = pos;
                t += Time.deltaTime;
                yield return null;
            }
            isMoving = false;
        }
    }
}
