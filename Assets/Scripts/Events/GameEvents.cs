using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MetroidDX.Game.Map;

namespace MetroidDX.Events
{
    public class GameEvents : MonoBehaviour
    {
        public static GameEvents instance;
        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(this);
            }
            else
            {
                Destroy(this);
            }
        }
        public event Action<Vector3, Action> onDoorEnter;
        public event Action onGameStart;
        public event Action onGravityPickUp, onDashPickedUp;
        public event Action<int> onAmmoItemAcquired;
        public event Action<Vector3, string> onDoorOpened;
        public event Action<Vector3> onItemPickUp;
        public event Action<int, int, int, int> onUpdateAmmo;
        public event Action<int, int, int, int> onUpdateHealth;
        public event Action<int, bool> onUpdateAmmoSelection;
        public event Action<MiniMap> onMapUpdate;
        public event Func<int, bool, bool> onCheckExistence;
        public event Action<string> onRoomChange;
        public event Action<List<string>> onMapTerminalStarted;
        public event Action onMapTerminalCompleted;
        public Action<Vector2> OnMissileImpact;
        public Action<Vector2> OnCrumble;
        public event Action<bool> fluidRender;
        public void OnFluidRendered(bool s)
        {
            if (fluidRender != null)
                fluidRender(s);
        }
        public void DashPickedUp()
        {
            if (onDashPickedUp != null)
                onDashPickedUp();
        }
        public void DoorEnter(Vector3 target, Action callback)
        {
            if (onDoorEnter != null)
                onDoorEnter(target, callback);
        }
        public void ItemPickUp(Vector3 pos)
        {
            if (onItemPickUp != null)
                onItemPickUp(pos);
        }
        public void GravityPickUp()
        {
            if (onGravityPickUp != null)
                onGravityPickUp();
        }
        public void DoorOpened(Vector3 pos, string tileSide)
        {
            if (onDoorOpened != null)
                onDoorOpened(pos, tileSide);
        }
        public void MapTerminal(List<string> rooms)
        {
            if (onMapTerminalStarted != null)
            {
                onMapTerminalStarted(rooms);
                onMapTerminalCompleted();
            }
        }
        public void RoomChange(string roomName)
        {
            if (onRoomChange != null)
            {
                onRoomChange(roomName);
            }
        }

        public bool CheckExistence(int id, bool isReserve)
        {
            if (onCheckExistence != null)
            {
                return onCheckExistence(id, isReserve);
            }
            return false;
        }
        public void AmmoItemAcquired(int id)
        {
            if (onAmmoItemAcquired != null)
            {
                onAmmoItemAcquired(id);
            }
        }
        public void MapUpdate(MiniMap miniMap)
        {
            if (onMapUpdate != null)
            {
                onMapUpdate(miniMap);
            }
        }
        public void UpdateAmmoSelection(int id, bool select)
        {
            if (onUpdateAmmoSelection != null)
            {
                onUpdateAmmoSelection(id, select);
            }
        }
        public void UpdateAmmo(int id, int amount, int maxAmmo, int newAmmo)
        {
            if (onUpdateAmmo != null)
            {
                onUpdateAmmo(id, amount, maxAmmo, newAmmo);
            }
        }
        public void UpdateHealth(int health, int rounds, int healthRound, int add)
        {
            if (onUpdateHealth != null)
            {
                onUpdateHealth(health, rounds, healthRound, add);
            }
        }
        public void GameStart()
        {
            if (onGameStart != null)
            {
                onGameStart();
            }
        }
    }
}