using UnityEngine;
namespace MetroidDX.Enemies
{
    public class IceRay : Weapon, IFreezingEmitter
    {
        [SerializeField] GameObject freezedEffect;
        public void InstantiateSoundEffect()
        {
            if (freezedEffect != null)
                Instantiate(freezedEffect);
        }

        public bool TryFreeze(IFreezeable freeze)
        {
            bool isFreezed = freeze.FreezeMe(Damage);
            if (isFreezed)
                InstantiateSoundEffect();
            return isFreezed;
        }

        new private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                IFreezeable ifreezeable = other.gameObject.GetComponentInParent<IFreezeable>();
                if (ifreezeable != null)
                    TryFreeze(ifreezeable);
                BackToGun();
            }
            else if (other.CompareTag(Utilities.groundTag))
            {
                BackToGun();
            }
        }
    }
}
