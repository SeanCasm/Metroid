
namespace MetroidDX.Game.Interactable
{
    public class RidleyTail : DamagePlayer
    {
        int currentDamage;
        float currentStun;
        private void Start()
        {
            currentDamage = damage;
        }
        public void OnAttack(bool attack)
        {
            if (attack)
            {
                damage *= 2;
                stunProb = .3f;
            }
            else
            {
                damage = currentDamage;
                stunProb = currentStun;
            }
        }
    }
}
