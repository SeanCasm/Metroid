using MetroidDX.Game;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Enemies
{
    public class EnemyDestroyableHealth : Health<float>
    {
        [Header("Default invulnerabilities")]
        public InvulnerableFields inv;
        [SerializeField] protected UnityEvent onDeathRegister;


        public override void SetDide(float side)
        {
        }

        public override void Take(float damage)
        {
        }
    }
}