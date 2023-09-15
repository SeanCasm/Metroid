using MetroidDX.Game.UI;
using UnityEngine;
namespace MetroidDX.Game.Map
{
    public class ScenarioInfo : MonoBehaviour
    {
        public string scenarioName;
        [SerializeField] string prefabAddress;
        public string PrefabPath => prefabAddress;
        void OnEnable()
        {
            MessageHandler.instance.SetMessage(scenarioName, 5f, null, false);
        }
    }
}
