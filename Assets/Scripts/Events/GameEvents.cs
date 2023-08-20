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
        public event Action onGameStart, onDashPickedUp;
        public event Action<string> onSuitPickUp;
        public event Action<int> onAmmoItemAcquired;
        public event Action<Vector3, string> onDoorOpened;
        public event Action<Vector3> onItemPickUp;
        public event Action<int, int, int> onUpdateAmmo;
        public event Action<int, int, int> onUpdateHealth;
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

            fluidRender?.Invoke(s);
        }
        public void DashPickedUp()
        {

            onDashPickedUp?.Invoke();
        }
        public void DoorEnter(Vector3 target, Action callback)
        {

            onDoorEnter?.Invoke(target, callback);
        }
        public void ItemPickUp(Vector3 pos)
        {

            onItemPickUp?.Invoke(pos);
        }
        public void SuitPickUp(string suitName)
        {

            onSuitPickUp?.Invoke(suitName);
        }
        public void DoorOpened(Vector3 pos, string tileSide)
        {
            onDoorOpened?.Invoke(pos, tileSide);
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
            onRoomChange?.Invoke(roomName);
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

            onAmmoItemAcquired?.Invoke(id);

        }
        public void MapUpdate(MiniMap miniMap)
        {
            onMapUpdate?.Invoke(miniMap);
        }
        public void UpdateAmmoSelection(int id, bool select)
        {
            onUpdateAmmoSelection?.Invoke(id, select);
        }
        public void UpdateAmmo(int id, int amount, int maxAmmo)
        {
            onUpdateAmmo?.Invoke(id, amount, maxAmmo);
        }
        public void UpdateHealth(int health, int rounds, int healthRound)
        {
            onUpdateHealth?.Invoke(health, rounds, healthRound);
        }
        public void GameStart()
        {

            onGameStart?.Invoke();

        }
    }
}