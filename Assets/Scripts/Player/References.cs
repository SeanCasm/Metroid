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
    public static References current;
    public PlayerInventory playerInventory;
    public PlayerController playerController;
    public HandCannon handCannon;
    public SkinSwapper skinSwapper;
    public PlayerHealth playerHealth;
    public GameMapData gameMapData;
    public Map mapReference;
    public GameMenu gameMenu;
    public Tilemap map;
    public Transform canvas;
    private void Awake()
    {
        current = this;
    }
}
