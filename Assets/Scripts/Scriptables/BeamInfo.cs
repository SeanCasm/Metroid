using UnityEngine;

namespace MetroidDX.Scriptables
{
    [CreateAssetMenu(fileName = "new BeamInfo", menuName = "ScriptableObjects/Items/Beam")]
    public class BeamInfo : AmmoInfo
    {
        public GameObject chargedPrefab;
    }
}