using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class EvirIA : Evir
    {
        public override void Animation_Shoot()
        {
            bulletsPool.ActiveNextPoolObject();
        }
    }
}
