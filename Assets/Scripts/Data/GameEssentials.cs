using UnityEngine;
using MetroidDX.Player;
using System.Collections.Generic;

public class GameEssentials : MonoBehaviour
{
    public static GameEssentials current;
    public MetroidDX.Game.Map.GameMapData gameMapData;
    public PlayerInventory playerInventory;
    public PlayerController playerController;
    public PlayerHealth playerHealth;
    public HandCannon handCannon;
    public List<IDataLoader> ComponentsForDataLoad { get; private set; } = new();
    private void Awake()
    {
        if (current == null)
        {
            current = this;
        }
        ComponentsForDataLoad.Add(handCannon);
        ComponentsForDataLoad.Add(playerHealth);
        ComponentsForDataLoad.Add(playerInventory);
        ComponentsForDataLoad.Add(gameMapData);
    }
}