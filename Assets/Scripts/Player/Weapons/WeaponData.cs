using MetroidDX.Scriptables;
using UnityEngine;

namespace MetroidDX.Player.Weapon
{
    [System.Serializable]
    public struct WeaponData
    {
        public float Speed, Lifetime;
        public int Damage;
        public GameObject RejectPrefab;
        public GameObject ImpactPrefab;
        public GameObject StartSound;
        public ImpactConfig ImpactConfig;

        public WeaponData(float speed, float lifetime, int damage, GameObject impactPrefab, GameObject startSound, ImpactConfig impactConfig, GameObject rejectPrefab)
        {
            Speed = speed;
            Lifetime = lifetime;
            Damage = damage;
            ImpactPrefab = impactPrefab;
            StartSound = startSound;
            ImpactConfig = impactConfig;
            RejectPrefab = rejectPrefab;
        }
    }
}