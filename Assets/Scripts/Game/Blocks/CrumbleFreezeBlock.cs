using System.Collections;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class CrumbleFreezeBlock : CrumbleBlock, IFreezeable
    {
        [SerializeField] Material iceMaterial;
        public bool unFreezing { get; set; }
        public bool IsFreezed { get; set; }

        public override void Break(WeaponType weapon, System.Action<Vector2> onCollide, Vector2 impactPoint)
        {
            if (weaponThatBreak == weapon && IsFreezed)
            {
                anim.SetTrigger("Destroy");
                onCollide?.Invoke(impactPoint);
            }
            else
            {
                anim.SetBool("Show", true);
                onCollide?.Invoke(impactPoint);
            }
        }

        public bool FreezeMe(int damage)
        {
            IsFreezed = true;
            if (transform.GetChild(0).TryGetComponent<SpriteRenderer>(out var childSpriteRenderer))
            {
                childSpriteRenderer.material = iceMaterial;
            }
            if (TryGetComponent<SpriteRenderer>(out var mainSpriteRenderer))
            {
                mainSpriteRenderer.material = iceMaterial;
            }
            return IsFreezed;
        }

        public IEnumerator FreezeVisualFeedBack()
        {
            throw new System.NotImplementedException();
        }

        public void Unfreeze()
        {
            throw new System.NotImplementedException();
        }
    }
}