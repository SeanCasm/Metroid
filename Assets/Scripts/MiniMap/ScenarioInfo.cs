using MetroidDX.Game.UI;
using UnityEngine;
namespace MetroidDX.Game.Map
{
    public class ScenarioInfo : MonoBehaviour
    {
        [SerializeField] AreaName areaName = AreaName.Monktus;
        [SerializeField] string prefabAddress;
        public string AreaNameString => areaName.ToString();
        public string PrefabPath => prefabAddress;
        void OnEnable()
        {
            MessageHandler.instance.SetMessage(AreaNameString, null, showInfoInput: false);
        }
    }
}
