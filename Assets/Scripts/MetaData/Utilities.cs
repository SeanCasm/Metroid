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
    /// Gets the total childs count from gameObject.
    /// </summary>
    /// <param name="gameObject"></param>
    /// <returns></returns>
    public static int ChildCount(this GameObject gameObject)
    {
        if (gameObject.GetChild(0))
        {
            return gameObject.transform.childCount;
        }
        else return 0;
    }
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
    /// <summary>
    /// Gets all childs on gameObject.
    /// </summary>
    /// <param name="gameObject"></param>
    /// <returns></returns>
    public static GameObject[] GetChilds(this GameObject gameObject)
    {
        if (gameObject.transform.GetChild(0))
        {
            int totalChilds = gameObject.transform.childCount;
            GameObject[] temp = new GameObject[totalChilds];
            for (int i = 0; i < totalChilds; i++)
            {
                temp[i] = gameObject.GetChild(i);
            }
            return temp;
        }
        else throw new ArgumentException("This parameter doesn't have any child", nameof(gameObject));
    }
    /// <summary>
    /// Gets gameObject childs until specific amount.
    /// </summary>
    /// <param name="gameObject"></param>
    /// <param name="amount"></param>
    /// <returns></returns>
    public static GameObject[] GetChilds(this GameObject gameObject, int amount)
    {
        if (gameObject.transform.GetChild(0))
        {
            GameObject[] temp = new GameObject[amount];
            for (int i = 0; i < amount; i++)
            {
                temp[i] = gameObject.GetChild(i);
            }
            return temp;
        }
        else throw new ArgumentException("This parameter doesn't have any child", nameof(gameObject));
    }
    #endregion
    #region RigidBody
    public static Vector2 SetVelocity(this Rigidbody2D rigidbody, float xVelo, float yVelo)
    {
        return rigidbody.velocity = new Vector2(xVelo, yVelo);
    }
    public static Vector2 SetVelocity(this Rigidbody2D rigidbody, Vector2 vector)
    {
        return rigidbody.velocity = vector;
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
    public static Quaternion LookAtDirection(Vector2 target, Vector2 transform)
    {
        Vector2 direction = (target - transform).normalized;
        float rotationZ = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        return Quaternion.Euler(0, 0, rotationZ);
    }
    public static Vector3 GetRandomPoint(this Bounds bounds)
    {
        Vector3 min = bounds.min;
        Vector3 max = bounds.max;
        float x = UnityEngine.Random.Range(min.x, max.x);
        float y = UnityEngine.Random.Range(min.y, max.y);

        return new(x, y);
    }
    public static Vector3 ParabolicThrow(Transform throwPoint, Vector3 target, float maxTravelDistance, float maxAltitude, float timeTillHit)
    {
        float xdistance = target.x - throwPoint.position.x;
        xdistance = Mathf.Clamp(Mathf.Abs(xdistance), 0.02f, maxTravelDistance) * Mathf.Sign(xdistance);

        float ydistance = target.y - throwPoint.position.y;
        ydistance = Mathf.Clamp(ydistance, 0.02f, maxAltitude);
        float throwAngle;
        throwAngle = Mathf.Atan((ydistance + 4.905f * (timeTillHit * timeTillHit)) / xdistance);
        float totalVelo = xdistance / (Mathf.Cos(throwAngle) * timeTillHit);
        float xVelo, yVelo;
        xVelo = totalVelo * Mathf.Cos(throwAngle);
        yVelo = totalVelo * Mathf.Sin(throwAngle);
        return new Vector2(xVelo, yVelo);
    }
}