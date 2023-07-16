using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MetroidDX.Player;
using MetroidDX.Player.Gun;
using MetroidDX.Data;

public class GameEssentials : MonoBehaviour
{
    public static GameEssentials current;
    public MetroidDX.Game.Map.GameMapData gameMapData;
    public MetroidDX.Player.Inventory.PlayerInventory playerInventory;
    public PlayerController playerController;
    public MetroidDX.Player.Health.PlayerHealth playerHealth;
    public HandCannon handCannon;
    private void Awake()
    {
        if (current == null)
        {
            current = this;
        }
    }
}