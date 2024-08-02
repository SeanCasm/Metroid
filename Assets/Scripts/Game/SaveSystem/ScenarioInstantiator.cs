using MetroidDX.Events;
using MetroidDX.Game.Map;
using MetroidDX.Game.Scenes;
using MetroidDX.Scriptables;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
namespace MetroidDX.Data
{
    public class ScenarioInstantiator : MonoBehaviour, IDataLoader
    {
        [SerializeField] GameScene gameScene;
        public GameObject CurrentScenario { get; private set; }
        private const string firstRoomPath = "Assets/Prefabs/Scenarios/T5 rooms/mountain_1.prefab";
        public void LoadDefaultData(BaseData baseData)
        {
            LoadScenarioFromSaveFile(firstRoomPath);
        }
        public void LoadFromSaveFileData(PersistentData data)
        {
            LoadScenarioFromSaveFile(data.actualRoom);
        }
        public void LoadScenario(AssetReference nextzone)
        {
            nextzone.InstantiateAsync().Completed += OnRoomLoadCompleted;
        }
        void LoadScenarioFromSaveFile(string roomPath)
        {
            Addressables.InstantiateAsync(roomPath).Completed += OnRoomLoadCompletedFromSaveFile;
        }
        public void OnRoomLoadCompleted(AsyncOperationHandle<GameObject> obj)
        {
            ScenarioInfo scn = obj.Result.GetComponent<ScenarioInfo>();
            string prefabPath = scn.PrefabPath;
            var scenario = new CurrentZone(prefabPath, scn.AreaNameString);

            GameEvents.instance.RoomChange(scenario);
            RuntimeData.instance.Scenario = scenario;

            if (CurrentScenario != null)
                Destroy(CurrentScenario);

            CurrentScenario = obj.Result;
        }
        public void OnRoomLoadCompletedFromSaveFile(AsyncOperationHandle<GameObject> obj)
        {
            ScenarioInfo scn = obj.Result.GetComponent<ScenarioInfo>();
            string prefabPath = scn.PrefabPath;
            var scenario = new CurrentZone(prefabPath, scn.AreaNameString);

            GameEvents.instance.RoomChange(scenario);
            RuntimeData.instance.Scenario = scenario;

            CurrentScenario = obj.Result;
            gameScene.OnRoomLoadCompleted();
        }
    }
}