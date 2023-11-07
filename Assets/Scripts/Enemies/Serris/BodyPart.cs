using UnityEngine;
using UnityEngine.Events;
namespace MetroidDX.Enemies
{
    public class BodyPart : MonoBehaviour
    {
        [SerializeField] UnityEvent OnFreeze;
        private void OnTriggerEnter2D(Collider2D other)
        {
        }
    }
}
