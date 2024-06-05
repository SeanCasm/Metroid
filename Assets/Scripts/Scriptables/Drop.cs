using UnityEngine;
namespace MetroidDX.Scriptables
{

    [CreateAssetMenu(fileName = "new Drop", menuName = "ScriptableObjects/Items/Drop")]
    public class Drop : ScriptableObject
    {
        public GameObject item;
        public string codeItemName = "super_missile_for_example";
        public bool isAmmo = true;
    }
}