using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Lava : Fluid
    {
        [SerializeField] float damageRate;
        [SerializeField] int damage;
        IBurnable burnable;
        protected new void OnEnable()
        {
            PlayerEvents.current.OnVariaSelected += PlayerUsingVaria;
        }
        new void OnTriggerEnter2D(Collider2D col)
        {
            base.OnTriggerEnter2D(col);
            if (col.CompareTag(Utilities.playerTag))
            {
                burnable ??= col.GetComponentInParent<IBurnable>();
                Burn burn = new(gameObject.GetInstanceID(), BurnType.Lava);
                bool affected = burnable.TakeByBurn(damage, damageRate, burn);
            }
            else if (col.CompareTag(Utilities.enemyTag))
            {
            }
        }
        new void OnTriggerExit2D(Collider2D col)
        {
            base.OnTriggerExit2D(col);
            if (col.CompareTag(Utilities.playerTag))
            {
                burnable.StopBurn(gameObject.GetInstanceID());
            }
        }
        private void PlayerUsingVaria(bool isUsing)
        {
            if (playerInside)
                if (isUsing)
                    burnable.StopBurn(gameObject.GetInstanceID());
                else
                {
                    Burn burn = new(gameObject.GetInstanceID(), BurnType.Lava);
                    burnable.TakeByBurn(damage, damageRate, burn);
                }
        }
    }
}