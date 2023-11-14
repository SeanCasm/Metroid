using System.Collections;
using PathCreation.Examples;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class BodyPart : MonoBehaviour
    {
        private PathFollower pathFollower;
        SpriteRenderer spriteRenderer;
        private void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            pathFollower = GetComponent<PathFollower>();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.name != "Target")
                return;
            pathFollower.Stop();

        }
        public void StartRage()
        {
            StartCoroutine(nameof(RageFade));
        }
        IEnumerator RageFade()
        {
            float timeElapsed = 0;
            float start = 0;
            float end = .6f;
            while (timeElapsed < 6)
            {
                float v = Mathf.Lerp(start, end, timeElapsed / .5f);
                spriteRenderer.material.SetFloat("_Fade", v);
                timeElapsed += Time.deltaTime;
                yield return null;
                (start, end) = (end, start);
            }
            spriteRenderer.material.SetFloat("_Fade", 0);
        }
    }
}
