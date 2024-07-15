using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class EvirIA : Evir
    {
        public override void Animation_Shoot()
        {
            Vector2 direction = pDetect.PlayerDirection(bulletsPool.ShootPoint[0].position);
            bulletsPool.EnableNextPoolObject(direction);
        }
    }
}
