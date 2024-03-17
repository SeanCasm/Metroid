using UnityEngine;
namespace MetroidDX.Enemies.IA
{
    public class EvirIA : Evir
    {
        public override void Animation_Shoot()
        {
            bulletsPool.ActiveNextPoolObject();
        }
    }
}
