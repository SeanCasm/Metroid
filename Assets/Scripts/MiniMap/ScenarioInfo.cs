using MetroidDX.Game.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;
namespace MetroidDX.Game.Map
{
    public class ScenarioInfo : MonoBehaviour
    {
        public string zoneName;
        [SerializeField] string prefabAddress;
        public string PrefabPath => prefabAddress;
        void OnEnable()
        {
            MessageHandler.instance.SetMessage(zoneName, 5f, null, false);
        }
    }
}
