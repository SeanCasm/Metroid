using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Lava : Fluid
    {
        [SerializeField] float damageRate;
        [SerializeField] int damage;
        IBurnable burnable;
        new void OnTriggerEnter2D(Collider2D col)
        {
            base.OnTriggerEnter2D(col);
            if (col.CompareTag("Player"))
            {
                print("XDDD");
                burnable ??= col.GetComponentInParent<IBurnable>();
                bool affected = burnable.TakeByBurn(damage, damageRate, burnType: BurnType.Lava);
            }
            else if (col.CompareTag("Enemy"))
            {
            }
        }
        new void OnTriggerExit2D(Collider2D col)
        {
            base.OnTriggerExit2D(col);
            if (col.CompareTag("Player"))
            {
                burnable.StopBurn();
            }
        }
    }
}