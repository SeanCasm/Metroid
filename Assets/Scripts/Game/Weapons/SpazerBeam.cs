using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Player.Weapon
{
    public class SpazerBeam : Beam
    {
        [SerializeField] SpazerBeam childSpazerBeam;
        private new void OnEnable()
        {
            base.OnEnable();
            if (transform.childCount == 1)
                InstantiateChilds();
        }
        private void InstantiateChilds()
        {
            var c1 = Instantiate(childSpazerBeam.gameObject, transform.position + transform.up * .1f, transform.rotation, null);
            var c2 = Instantiate(childSpazerBeam.gameObject, transform.position + transform.up * -.1f, transform.rotation, null);
            c2.transform.eulerAngles = transform.eulerAngles;
            c1.SetActive(true);
            c2.SetActive(true);
            c1.GetComponent<Weapon>().direction = transform.right;
            c2.GetComponent<Weapon>().direction = transform.right;
        }
    }
}