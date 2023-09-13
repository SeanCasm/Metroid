using System.Collections.Generic;
using UnityEngine;

namespace MetroidDX.Player.Weapon
{
    public class SpazerBeam : Beam
    {
        [SerializeField] SpazerBeam childSpazerBeam;
        List<SpazerBeam> childs = new();
        private new void OnEnable()
        {
            base.OnEnable();
            if (transform.childCount > 0)
            {

                if (childs.Count == 0)
                    InstantiateOnce();
                else
                    RepositionateChilds();

                childs[0].gameObject.SetActive(true);
                childs[1].gameObject.SetActive(true);
            }
        }
        private void RepositionateChilds()
        {
            childs[0].transform.position = transform.position + transform.up * .1f;
            childs[1].transform.position = transform.position + transform.up * -.1f;
        }
        private void InstantiateOnce()
        {
            var c1 = Instantiate(childSpazerBeam.gameObject, transform.position + transform.up * .1f, Quaternion.identity, null);
            var c2 = Instantiate(childSpazerBeam.gameObject, transform.position + transform.up * -.1f, Quaternion.identity, null);
            childs.Add(c1.GetComponent<SpazerBeam>());
            childs.Add(c2.GetComponent<SpazerBeam>());
            childs[0].parent = transform;
            childs[1].parent = transform;
        }
    }
}