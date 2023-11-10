using PathCreation.Examples;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class BodyPart : MonoBehaviour
    {
        private PathFollower pathFollower;
        private void Start()
        {
            pathFollower = GetComponent<PathFollower>();
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.name != "Target")
                return;
            pathFollower.Stop();

        }
    }
}
