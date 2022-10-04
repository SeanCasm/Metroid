using System.Collections.Generic;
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
            GameMenuInput.instance.EnableAndSetCallbacks(this);
        }
        public void OnCancel(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                switch (currentMenu)
                {
                    case CurrentMenu.Selection:
                        backFromMenu?.Invoke();
                        Time.timeScale = 1;
                        currentMenu = CurrentMenu.None;
                        onPauseExit?.Invoke();
                        PlayerControllerInput.instance.Enable();
                        HandCannonInput.instance.Enable();
                        PauseInput.instance.Enable();
                        break;
                    case CurrentMenu.Item:
                        backFromItemMenu?.Invoke();
                        currentMenu = CurrentMenu.Selection;
                        break;
                }
            }
        }

        public void OnClick(InputAction.CallbackContext context)
        {
        }
        public void OnSubmit(InputAction.CallbackContext context)
        {
        }
        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                switch (currentMenu)
                {
                    case CurrentMenu.None:
                        currentMenu = CurrentMenu.Selection;
                        onPause?.Invoke();
                        Time.timeScale = 0;
                        PlayerControllerInput.instance.Disable();
                        HandCannonInput.instance.Disable();
                        PauseInput.instance.Disable();
                        currentMenu = CurrentMenu.Selection;
                        break;
                    case CurrentMenu.Selection:
                        onPauseExit?.Invoke();
                        Time.timeScale = 1;
                        PlayerControllerInput.instance.Enable();
                        HandCannonInput.instance.Enable();
                        PauseInput.instance.Enable();
                        currentMenu = CurrentMenu.None;
                        break;
                }
            }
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
        }

        public void EnableMinimap()
        {
            minimapPress?.Invoke();
            currentMenu = CurrentMenu.Map;
        }
        /// <summary>
        /// Called in android button press
        /// </summary>
        public void EnableInventory()
        {
            inventoryPress?.Invoke();
            currentMenu = CurrentMenu.Item;
            FirstSelectItem();
        }
    }
    public enum CurrentMenu
    {
        Selection, Item, Map, None
    }
}