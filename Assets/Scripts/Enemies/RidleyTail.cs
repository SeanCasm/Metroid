
using UnityEngine;

namespace MetroidDX.Game.Interactable
{
    public class RidleyTail : DamagePlayer
    {
        int currentDamage;
        float currentStun;
        private void Start()
        {
            currentDamage = damage;
            currentStun = stunProb;
        }
        public void OnAttack(bool attack)
        {
            if (attack)
            {
                damage *= 2;
                stunProb = .12f;
            }
            else
            {
                damage = currentDamage;
                stunProb = currentStun;
            }
        }
        protected override void OnTriggerEnter2D(Collider2D collision)
        {
            base.OnTriggerEnter2D(collision);
        }
    }
}
