using UnityEngine;
namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new Charge config", menuName = "ScriptableObjects/Effects/Charge")]
    public class ChargeConfig : ScriptableObject
    {
        public float scale = 1;
        public Material material;
    }
}