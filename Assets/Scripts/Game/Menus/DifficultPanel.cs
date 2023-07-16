using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    public class DifficultPanel : MonoBehaviour
    {
        [SerializeField] BaseData defaultKit, expertKit;
        public int slotIndex { get; set; }
        private void OnEnable()
        {
            RuntimeData.instance.navigationMenu = NavigationMenu.ChooseDifficult;
        }
        public void ChooseDefault()
        {
            SaveAndLoad.newGame = true;
            RuntimeData.instance.currentSlot = slotIndex;
            SceneHandler.current.LoadFromNewGame();
            RuntimeData.instance.navigationMenu = NavigationMenu.None;
            RuntimeData.instance.choosedData = defaultKit;
        }
        public void ChooseExpert()
        {
            SaveAndLoad.newGame = true;
            RuntimeData.instance.currentSlot = slotIndex;
            SceneHandler.current.LoadFromNewGame();
            RuntimeData.instance.navigationMenu = NavigationMenu.None;
            RuntimeData.instance.choosedData = expertKit;
        }
    }
}
