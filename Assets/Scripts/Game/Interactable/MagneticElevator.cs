using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    [RequireComponent(typeof(AudioSource))]
    public class MagneticElevator : MonoBehaviour
    {
        [Tooltip("Positive means upwards and Negative means downwards")]
        [SerializeField] float speed = 1f;
        [SerializeField] Rigidbody2D rigidbody2D;
        [SerializeField] AudioSource audioSource;
        [Tooltip("Elevator target position from another room")]
        [SerializeField]
        Vector3 elevatorTargetPosition;
        PlayerController playerController;

        private void Start()
        {
            playerController = FindObjectOfType<PlayerController>();
            if (playerController.GroundState == GroundState.Save)
                Destroy(transform.parent.gameObject);
            audioSource.loop = true;
        }
        public void StartTravel()
        {
            StartCoroutine(nameof(Travel));
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (playerController.GroundState != GroundState.Save)
                    StartTravel();
            }
        }
        private void OnTargetReached()
        {
            playerController.ResetState();
            playerController.ElevatorExit();
            rigidbody2D.velocity = Vector2.zero;
        }
        IEnumerator Travel()
        {
            audioSource.Play();
            rigidbody2D.bodyType = RigidbodyType2D.Kinematic;
            playerController.OnElevator(transform.position);
            transform.parent.SetParent(playerController.transform, true);
            while (true)
            {
                Vector3 pos = Vector3.MoveTowards(playerController.transform.position, elevatorTargetPosition, speed * Time.deltaTime);
                playerController.SetTransformCenter(pos);
                if (pos.y == elevatorTargetPosition.y)
                    break;
                yield return null;
            }
            playerController.StopAnimation();
            Destroy(transform.parent.gameObject);
        }
    }
}