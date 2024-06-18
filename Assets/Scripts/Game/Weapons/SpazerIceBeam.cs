using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class SpazerIceBeam : IceBeam
    {
        [SerializeField] SpazerIceBeam childSpazerBeam;
        private new void OnEnable()
        {
            base.OnEnable();
            if (transform.childCount > 0)
                InstantiateChilds();
        }
        private void InstantiateChilds()
        {
            var c1 = Instantiate(childSpazerBeam.gameObject, transform.position + transform.up * .1f, transform.rotation, null);
            var c2 = Instantiate(childSpazerBeam.gameObject, transform.position + transform.up * -.1f, transform.rotation, null);
            c1.SetActive(true);
            c2.SetActive(true);
            c1.GetComponent<Weapon>().Direction = transform.right;
            c2.GetComponent<Weapon>().Direction = transform.right;
        }
    }
}