using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    public class MorphPipeline : MonoBehaviour
    {
        [SerializeField] float speed;
        [Tooltip("Pipeline waypoints to move player through the pipeline, must be in order.")]
        [SerializeField] Transform[] pipelineWaypoints;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                var player = other.GetComponentInParent<PlayerController>();
                var health = other.GetComponentInParent<PlayerHealth>();
                if (!player.IsMorphballed)
                    return;
                SetupPlayer(player, health);
                StartCoroutine(MovePlayer(player, health));
            }
        }
        void SetupPlayer(PlayerController player, PlayerHealth health)
        {
            player.OnMorphPipelineIn();
            health.Invulnerable = true;
        }

        IEnumerator MovePlayer(PlayerController player, PlayerHealth health)
        {
            int waypointIndex = 0;
            Transform playerTransform = player.transform;
            Vector2 currentWayPoint = pipelineWaypoints[waypointIndex].position;
            while (true)
            {
                //To avoid unexpected behaviour if player got damaged before enter the pipeline
                health.Invulnerable = true;

                Vector2 newPosition = Vector2.MoveTowards(playerTransform.position, currentWayPoint, speed * Time.deltaTime);
                player.SetTransformPosition(newPosition, false);
                yield return null;
                if (Vector2.Distance(playerTransform.position, currentWayPoint) <= .01f)
                {
                    waypointIndex++;

                    if (waypointIndex == pipelineWaypoints.Length)
                        break;

                    currentWayPoint = pipelineWaypoints[waypointIndex].position;
                }
            }
            health.Invulnerable = false;
            player.OnMorphPipelineOut();
        }
    }
}