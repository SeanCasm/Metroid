using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player.Gun;
using UnityEngine;
namespace MetroidDX.Player
{
    public class AnimatorHandler : MonoBehaviour
    {
        [SerializeField] SpriteRenderer playerGun;
        [SerializeField] PlayerController playerController;
        [SerializeField] MetroidDX.Player.GroundChecker groundChecker;
        [SerializeField] HandCannon gun;
        public MetroidDX.Player.GroundChecker GroundChecker { get => groundChecker; }
        public PlayerController PlayerController { get => playerController; }
        public void CheckAmmoSelected(bool disable)
        {
            if (gun.GunMissileAmmoSelected)
            {
                playerGun.enabled = disable ? false : true;
            }
        }
    }
}
