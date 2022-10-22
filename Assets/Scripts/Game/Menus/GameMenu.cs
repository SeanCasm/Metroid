using System.Collections.Generic;
using MetroidDX.Audio;
using MetroidDX.GameInput;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Metroid;
namespace MetroidDX.Game.UI
{
    public class GameMenu : MonoBehaviour, IGameMenuActions
    {
        [SerializeField] UnityEvent onPause, onPauseExit;
        [SerializeField] UnityEvent minimapPress, inventoryPress;
        [SerializeField] UnityEvent backFromMenu, backFromItemMenu;
        [SerializeField] ButtonUtilities buttonEssentials;
        public CurrentMenu currentMenu { get; set; } = CurrentMenu.None;
        private void OnEnable()
        {
            GameMenuInput.instance.SetCallbacks(this);
        }
        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                switch (currentMenu)
                {
                    case CurrentMenu.Selection:
                        backFromMenu?.Invoke();
                        GameMenuInput.instance.SetCancelAndAD(false);
                        Time.timeScale = 1;
                        currentMenu = CurrentMenu.None;
                        onPauseExit?.Invoke();
                        PlayerControllerInput.instance.Enable();
                        HandCannonInput.instance.Enable();
                        PauseInput.instance.Enable();
                        break;
                    case CurrentMenu.Item:
                        backFromItemMenu?.Invoke();
                        GameMenuInput.instance.SetAD(true);
                        currentMenu = CurrentMenu.Selection;
                        break;
                }
            }
        }
        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                switch (currentMenu)
                {
                    case CurrentMenu.None:
                        OpenSelection();
                        break;
                    case CurrentMenu.Selection:
                        Resume();
                        break;
                }
            }
        }
        private void OpenSelection()
        {
            GameMenuInput.instance.SetCancelAndAD(true);
            currentMenu = CurrentMenu.Selection;
            onPause?.Invoke();
            Time.timeScale = 0;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            PauseInput.instance.Disable();
            currentMenu = CurrentMenu.Selection;
            GlobalMusic.current.HalfVolume();
        }
        private void Resume()
        {
            GameMenuInput.instance.SetCancelAndAD(false);
            onPauseExit?.Invoke();
            Time.timeScale = 1;
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            PauseInput.instance.Enable();
            currentMenu = CurrentMenu.None;
            GlobalMusic.current.RestoreVolume();
        }
        public void OnAD(InputAction.CallbackContext context)
        {
            float dir = context.ReadValue<float>();
            if (context.started)
            {
                if (currentMenu == CurrentMenu.Selection)
                {
                    if (dir > 0)
                    {
                        EnableMinimap();
                    }
                    else if (dir < 0)
                    {
                        EnableInventory();
                    }
                }
            }
        }
        public void FirstSelectItem()
        {
            foreach (KeyValuePair<int, ButtonItem> e in buttonEssentials.buttons)
            {
                if (e.Value.gameObject.activeSelf)
                {
                    Button firstItem = e.Value.GetComponent<Button>();
                    firstItem.Select();
                    EventSystem.current.SetSelectedGameObject(firstItem.gameObject);
                    break;
                }
            }

        }
        public void EnableInputFromMap()
        {
            GameMenuInput.instance.Enable();
            currentMenu = CurrentMenu.Selection;
        }

        public void EnableMinimap()
        {
            minimapPress?.Invoke();
            GameMenuInput.instance.Disable();
            currentMenu = CurrentMenu.Map;
        }
        /// <summary>
        /// Called in android button press
        /// </summary>
        public void EnableInventory()
        {
            inventoryPress?.Invoke();
            GameMenuInput.instance.SetAD(false);
            currentMenu = CurrentMenu.Item;
            FirstSelectItem();
        }
    }
    public enum CurrentMenu
    {
        Selection, Item, Map, None
    }
}