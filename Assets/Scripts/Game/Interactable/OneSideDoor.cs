using System;
using System.Collections;
using MetroidDX.Data;
using UnityEngine;
using UnityEngine.Rendering.Universal;
namespace MetroidDX.Game.Interactable
{
    [RequireComponent(typeof(AudioSource))]
    public class OneSideDoor : MonoBehaviour, IInteractable
    {
        [SerializeField] AudioSource audioSource;
        [SerializeField] Transform target;
        [SerializeField] Light2D doorLight;
        Rigidbody2D rigid;
        private bool activated;
        private int Id => transform.position.GetHashCode();
        private void Start()
        {
            rigid = GetComponent<Rigidbody2D>();
            rigid.bodyType = RigidbodyType2D.Static;
            if (RuntimeData.instance.IsInteractableObjectUsed(Id))
            {
                activated = true;
                doorLight.color = Color.green;
                transform.position = target.position;
            }
        }
        public void UpdateStatus()
        {
            if (!activated)
            {
                activated = true;
                doorLight.color = Color.green;
                audioSource.Play();
                RuntimeData.instance.UpdateInteractableObject(Id, activated);

                StartCoroutine(nameof(MoveBridge));
            }
        }

        IEnumerator MoveBridge()
        {
            float timeElapsed = 0;
            rigid.bodyType = RigidbodyType2D.Dynamic;
            while (timeElapsed < 2)
            {
                Vector3 s = Vector3.Lerp(transform.position, target.position, timeElapsed / 2);
                rigid.MovePosition(s);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
            transform.position = target.position;
        }
    }
}
