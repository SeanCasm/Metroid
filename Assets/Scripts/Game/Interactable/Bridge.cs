using System.Collections;
using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    [RequireComponent(typeof(AudioSource))]
    [RequireComponent(typeof(Rigidbody2D))]
    public class Bridge : MonoBehaviour, IInteractable
    {
        [SerializeField] AudioSource audioSource;
        [SerializeField] Rigidbody2D rigidbody2D;
        [SerializeField] Transform startPoint, endPoint;
        [SerializeField] float time;
        private bool activated, isMoving;
        private int Id => transform.position.GetHashCode();
        private float Distance => Vector2.Distance(startPoint.position, endPoint.position);
        private Vector2 Target => activated ? new Vector2(transform.position.x - Distance, endPoint.position.y)
                                        : new Vector2(transform.position.x + Distance, startPoint.position.y);
        private void Start()
        {
            if (RuntimeData.instance.IsInteractableObjectUsed(Id))
            {
                activated = true;
                transform.position = Target;
            }
        }
        public void UpdateStatus()
        {
            if (!isMoving)
            {
                activated = !activated;
                audioSource.Play();
                RuntimeData.instance.UpdateInteractableObject(Id, activated);

                StartCoroutine(nameof(MoveBridge));

                isMoving = true;
            }
        }

        IEnumerator MoveBridge()
        {
            float t = 0;
            float speed = Distance / time;
            while (t < time)
            {
                Vector2 pos = Vector2.MoveTowards(transform.position, Target, speed * Time.deltaTime);
                transform.position = pos;
                t += Time.deltaTime;
                yield return null;
            }
            isMoving = false;
        }
    }
}
