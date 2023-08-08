using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "new ItemInfo", menuName = "ScriptableObjects/Items/Info")]
public class ItemInfo : ScriptableObject
{
    public Sprite icon;
    [Multiline(5)]
    public string description = "Sample description here...";
    public string itemName = "Name here";
    public bool collected = false;
    public int id;
    public Category category;

    public enum Category
    {
        Suit, Beam, Weapon, Hability, Reserve
    }
}
