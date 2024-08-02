using MetroidDX.Data;
using MetroidDX.Scriptables;
using UnityEngine;
namespace MetroidDX.Game.UI
{
    public class DifficultPanel : MonoBehaviour
    {
        [SerializeField] BaseData defaultKit, expertKit;
        [SerializeField] MetroidDX.Game.Scenes.MainScene mainScene;
        private void OnEnable()
        {
            MenuHandler.current.NavigationMenu = NavigationMenu.ChooseDifficult;
        }
        public void ChooseDefault()
        {
            mainScene.LoadIntroNewGame();
            MenuHandler.current.NavigationMenu = NavigationMenu.None;
            RuntimeData.instance.SelectedData = defaultKit;
        }
        public void ChooseExpert()
        {
            mainScene.LoadIntroNewGame();
            MenuHandler.current.NavigationMenu = NavigationMenu.None;
            RuntimeData.instance.SelectedData = expertKit;
        }
    }
}
