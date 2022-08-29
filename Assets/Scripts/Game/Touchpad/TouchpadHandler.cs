using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
public class TouchpadHandler : MonoBehaviour
{
    [SerializeField] GameObject actionButtons, virtualGamepad, dpad;
    [SerializeField] Image[] suitButtons;
    [SerializeField] Sprite[] powerSuitSpriteButtons, gravitySuitSpriteButtons;
    /// <summary>
    /// Called in some UnityEvents from pause.
    /// </summary>
    /// <param name="enable"></param>
    public void SetActionButtons(bool enable)
    {
        actionButtons.SetActive(enable);
    }
    public void SetVirtualGamepad(bool enable)
    {
        virtualGamepad.SetActive(enable);
    }
    public void SetDPAD(bool enable)
    {
        dpad.SetActive(enable);
    }
    public void SwapSpriteSuits(string suit)
    {
        suit = suit.ToLower();
        switch (suit)
        {
            case "gravity":
                for (int i = 0; i < suitButtons.Length; i++)
                {
                    suitButtons[i].sprite = gravitySuitSpriteButtons[i];
                }
                break;
            case "power":
                for (int i = 0; i < suitButtons.Length; i++)
                {
                    suitButtons[i].sprite = powerSuitSpriteButtons[i];
                }
                break;
        }
    }
}
