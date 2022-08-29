using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using MetroidDX.Player.Health;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Inventory;
using MetroidDX.Game.Map;
using MetroidDX.Player;
using MetroidDX.Game.UI;

public class References : MonoBehaviour
{
    public static References instance;
    public PlayerHealth playerHealth;
    public PlayerController playerController;
    public HandCannon handCannon;
    public PlayerInventory playerInventory;
    public GameMapData gameMapData;
    public SkinSwapper skinSwapper;
    public Map mapReference;
    public GameMenu gameMenu;
    public Tilemap map;
    public Transform canvas;
    private void Awake()
    {
        instance = this;
    }
}
