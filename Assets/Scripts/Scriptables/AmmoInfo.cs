using UnityEngine;

namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new AmmoInfo", menuName = "ScriptableObjects/Items/Ammo")]
    public class AmmoInfo : ItemInfo
    {
        [Header("Beam item information")]
        public GameObject prefab;
    }
}