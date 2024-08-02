using MetroidDX.Game;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Data
{
    /// <summary>
    /// Attached in the "Game" scene
    /// </summary>
    public class PlayerDataLoader : MonoBehaviour
    {
        [SerializeField] MetroidDX.Game.Map.GameMapData gameMapData;
        [SerializeField] PlayerInventory playerInventory;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] HandCannon handCannon;
        [SerializeField] TaskMenu taskMenu;
        [SerializeField] TimeCounter timeCounter;
        [SerializeField] ScenarioInstantiator scenarioInstantiator;
        private void Start()
        {
            var data = CreateDataLoaderCollection();
            RuntimeData.instance.LoadDataForCurrentSession(data);
        }
        IDataLoader[] CreateDataLoaderCollection()
            => new IDataLoader[] { scenarioInstantiator, timeCounter, gameMapData, playerInventory, playerHealth, handCannon, taskMenu };
    }
}