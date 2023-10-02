using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using Unity.Burst;
using Unity.Services.Analytics.Platform;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(AudioSource))]
    public class MagneticElevator : MonoBehaviour
    {
        [Tooltip("Positive means upwards and Negative means downwards")]
        [SerializeField] float speed = 1f;
        [SerializeField] Rigidbody2D rigidbody2D;
        [SerializeField] AudioSource audioSource;
        private bool activated, isMoving;
        private void Start()
        {
            audioSource.loop = true;
        }
        public void StartTravel()
        {
            activated = !activated;
            isMoving = true;
            StartCoroutine(nameof(Travel));
        }
        private void OnCollisionEnter2D(Collision2D other)
        {
            if (other.collider.CompareTag("Suelo"))
            {
                isMoving = false;
                var player = GameEssentials.current.playerController;
                player.ResetState();
                player.transform.SetParent(null);
                player.ElevatorExit();
                rigidbody2D.velocity = Vector2.zero;
            }
        }
        IEnumerator Travel()
        {
            audioSource.Play();
            RuntimeData.instance.UpdateInteractableObject(transform.position.GetHashCode(), activated);
            rigidbody2D.bodyType = RigidbodyType2D.Dynamic;
            var player = GameEssentials.current.playerController;
            player.OnElevator(transform.position + Vector3.up * .08f);
            player.transform.SetParent(transform);
            while (isMoving)
            {
                rigidbody2D.velocity = new(0, speed * Time.deltaTime);
                yield return null;
            }
        }
    }
}