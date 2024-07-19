using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class CrumbleBlock : MonoBehaviour
    {
        #region Properties
        [SerializeField] protected WeaponType weaponThatBreak;
        [SerializeField] protected Animator anim;
        #endregion
        #region Unity methods
        #endregion
        public virtual void Break(WeaponType weapon, System.Action<Vector2> onCollide, Vector2 impactPoint)
        {
            if (weaponThatBreak == weapon)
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
        public virtual void Break()
        {
            anim.SetTrigger("Destroy");
        }
        #region Private methods

        private void DeactivatingBlock()
        {
            GameEvents.instance.Crumble(transform.position);
            TryGetComponent(out AudioSource audio);
            if (audio)
                audio.Play();
        }
        #endregion
    }
}