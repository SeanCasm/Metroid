using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Android.UI
{
    /// <summary>
    /// Useful when playing on Android and try to press the HUD elements
    /// </summary>
    public class SelectorFromHUD : MonoBehaviour
    {
        public void TryEquipAmmo(int id)
        {
            PlayerScriptsRefs.current.handCannon.SelectAmmoFromAndroid(id);
        }
        public void EnableMinimap()
        {
            References.instance.gameMenu.EnableMinimap();
        }

    }
}
