using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new Drop", menuName = "ScriptableObjects/Items/Drop")]
public class Drop : ScriptableObject
{
    public GameObject item;
    public string itemName = "Lorem";
    public bool isAmmo = true;
}
