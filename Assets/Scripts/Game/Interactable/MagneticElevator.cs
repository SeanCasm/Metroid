using System.Collections;
using System.Linq;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    [RequireComponent(typeof(AudioSource))]
    public class MagneticElevator : MonoBehaviour
    {
        [SerializeField] Rigidbody2D rigid;
        [SerializeField] AudioSource audioSource;
        [SerializeField] Transform spawnTop, spawnBottom;
        float elevatorTargetPosition;
        PlayerController playerController;
        bool IsEnabled = true;
        Transform initialParent;
        private void Start()
        {
            playerController = FindObjectOfType<PlayerController>();
            initialParent = transform.parent.parent;
            ConfigElevator();
        }
        void ConfigElevator()
        {
            float topDistance = Vector2.Distance(playerController.transform.position, spawnTop.position);
            if (topDistance <= 1.65f)
            {
                elevatorTargetPosition = spawnBottom.position.y;
                transform.parent.position = spawnTop.position;
            }
            else
            {
                elevatorTargetPosition = spawnTop.position.y;
                transform.parent.position = spawnBottom.position;
            }
        }
        public void StartTravel()
        {
            StartCoroutine(nameof(Travel));
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (playerController.GroundState != GroundState.Save && IsEnabled)
                {
                    IsEnabled = false;
                    var audioComponents = other.transform.parent.GetComponentsInChildren<AudioSource>();
                    foreach (var item in audioComponents)
                        item.Stop();

                    audioSource.Play();
                    StartTravel();
                }
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (!IsEnabled)
                    IsEnabled = true;
            }
        }
        private void OnTargetReached()
        {
            playerController.ResetState();
            playerController.ElevatorExit();
            rigid.velocity = Vector2.zero;
            rigid.bodyType = RigidbodyType2D.Static;
            audioSource.Stop();
        }
        IEnumerator Travel()
        {
            rigid.bodyType = RigidbodyType2D.Dynamic;
            playerController.OnElevator(transform.parent.position);
            transform.parent.SetParent(playerController.transform, true);
            Vector2 currentPos = playerController.transform.position;
            float elapsedTime = 0;
            while (elapsedTime <= 4)
            {
                float y = Mathf.Lerp(currentPos.y, elevatorTargetPosition, elapsedTime / 4);
                Vector2 position = new(transform.parent.position.x, y);
                playerController.SetTransformPosition(position);
                yield return null;
                elapsedTime += Time.deltaTime;
            }
            transform.parent.SetParent(initialParent, true);
            transform.parent.position = new(transform.parent.position.x, elevatorTargetPosition);
            playerController.SetTransformPosition(transform.parent.position);
            ConfigElevator();
            OnTargetReached();
        }
    }
}