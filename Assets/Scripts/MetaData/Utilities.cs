using UnityEngine;
using System;
public static class Utilities
{
    public const int sectionHeight = 15, sectionWidth = 20;
    public const int maxEnergyTanks = 6;
    public const int energyTanksUISizeX = 15;
    public const string volumeMixerName = "SE volume";
    public const string musicMixerVolume = "MU volume";
    public const string playerTag = "Player";
    public const string groundTag = "Suelo";
    public const string crumbleTag = "Crumble";
    public const string enemyTag = "Enemy";
    public const string Monktus = "Monktus";
    public const string Nepture = "Nepture";
    public const string Caes = "Caes";
    public const string Caestida = "Caestida";
    public const string Atertida = "Atertida";
    public const string Timurestida = "Timurestida";

    #region Color
    public static Color Default(this Color color)
    {
        Color newColor = color;
        newColor.r = newColor.g = newColor.b = 1;
        return color = newColor;
    }
    public static Color SetColorRGB(this Color color, float value)
    {
        return new Color(value, value, value);
    }
    #endregion 
    #region GameObject
    /// <summary>
    /// Gets the parent gameobject.
    /// </summary>
    /// <param name="gameObject"></param>
    /// <returns></returns>
    public static GameObject GetParent(this GameObject gameObject)
    {
        return gameObject.transform.parent.gameObject;
    }
    /// <summary>
    /// Gets a child from gameobject by index.
    /// </summary>
    /// <param name="gameObject"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public static GameObject GetChild(this GameObject gameObject, int index)
    {
        if (gameObject.transform.GetChild(index) != null) return gameObject.transform.GetChild(index).gameObject;
        else throw new ArgumentException("This parameter doesn't have a child", nameof(gameObject));
    }

    #endregion
    /// <summary>
    /// Disable or enable all components in a gameobject, trought on array of components.
    /// </summary>
    /// <param name="behaviours">the array of behaviours to set.</param>
    /// <param name="value">true: enable behaviour,false: disable behaviour</param>
    public static void SetBehaviours(Behaviour[] behaviours, bool value)
    {
        foreach (Behaviour element in behaviours)
        {
            if (!(element is Collider2D)) element.enabled = value;
        }
    }
    public static Vector3 GetRandomPoint(this Bounds bounds)
    {
        Vector3 min = bounds.min;
        Vector3 max = bounds.max;
        float x = UnityEngine.Random.Range(min.x, max.x);
        float y = UnityEngine.Random.Range(min.y, max.y);

        return new(x, y);
    }
    public static int GetGroundLayerIndex()
    {
        return 1 << LayerMask.NameToLayer("Ground");
    }
}