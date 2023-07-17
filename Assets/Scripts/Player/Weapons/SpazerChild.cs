using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class SpazerChild : Projectil
    {
        [SerializeField] float yOffset;
        private new void OnEnable()
        {
            this.parent = transform.parent;
            base.OnEnable();
            transform.SetParent(null);
        }
        protected override void BackToGun()
        {
            transform.SetParent(parent);
            transform.eulerAngles = parent.eulerAngles;
            transform.localPosition = new Vector3(0, yOffset);
            collided = true;
            rejected = false;
        }

    }

}