using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Player.Weapon
{
    public class Spazer : MonoBehaviour
    {
        [SerializeField] GameObject[] spazerChilds;
        private void OnEnable()
        {
            InitSpazerChild();
        }
        private void InitSpazerChild()
        {
            foreach (var child in spazerChilds)
            {
                child.transform.SetParent(transform);
                child.SetActive(true);
            }
        }
    }
}

