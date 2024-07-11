using System.Collections;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{
    public class MorphPipeline : MonoBehaviour
    {
        [SerializeField] Vector2 expelDirection = Vector2.up;
        [SerializeField] Transform target, entrance;
        [SerializeField] AnimationCurve animationCurve;
        const float expelTime = .3f;
        const float attractTime = .2f;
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
            float elapsedTime = 0;
            Vector2 playerPosition = player.TransformCenter;
            while (elapsedTime < attractTime)
            {
                Vector2 position = Vector2.Lerp(playerPosition, (Vector2)entrance.position, animationCurve.Evaluate(elapsedTime / attractTime));
                player.SetTransformPosition(position, false);
                yield return null;
                elapsedTime += Time.deltaTime;
            }
            elapsedTime = 0;
            yield return new WaitForSeconds(1);
            player.SetTransformPosition(target.position);
            while (elapsedTime < expelTime)
            {
                Vector2 position = Vector2.Lerp(target.position, (Vector2)target.position + (expelDirection * .16f), animationCurve.Evaluate(elapsedTime / expelTime));
                player.SetTransformPosition(position);
                yield return null;
                elapsedTime += Time.deltaTime;
            }
            health.Invulnerable = false;
            player.OnMorphPipelineOut();
        }
    }
}