using MetroidDX.Data;
using UnityEngine;

namespace MetroidDX.Game.Scenario
{
    public class SequenceCrumbleBlock : MonoBehaviour
    {
        Animator anim;
        private void Awake()
        {
            anim = GetComponent<Animator>();
            if (RuntimeData.instance.IsInteractableObjectUsed(transform.position.GetHashCode()))
            {
                Destroy(gameObject);
            }
        }
        public void DestroyBlock()
        {
            anim.SetBool("Destroy", true);
        }
        private void DeactivatingBlock()
        {
            Destroy(gameObject);
        }
    }
}