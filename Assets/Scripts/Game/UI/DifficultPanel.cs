using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    public class DifficultPanel : MonoBehaviour
    {
        [SerializeField] BaseData defaultKit, expertKit;
        [SerializeField] MetroidDX.Game.Scenes.MainScene mainScene;
        public int slotIndex { get; set; }
        private void OnEnable()
        {
            RuntimeData.instance.NavigationMenu = NavigationMenu.ChooseDifficult;
        }
        public void ChooseDefault()
        {
            RuntimeData.instance.CurrentSlot = slotIndex;
            mainScene.LoadIntroNewGame();
            RuntimeData.instance.NavigationMenu = NavigationMenu.None;
            RuntimeData.instance.choosedData = defaultKit;
        }
        public void ChooseExpert()
        {
            RuntimeData.instance.CurrentSlot = slotIndex;
            mainScene.LoadIntroNewGame();
            RuntimeData.instance.NavigationMenu = NavigationMenu.None;
            RuntimeData.instance.choosedData = expertKit;
        }
    }
}
