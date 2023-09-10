using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MetroidDX.Game.Map;
using MetroidDX.Data;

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
        public event Action<Vector3, Action> OnDoorEnter;
        public event Action OnGameStart, OnDashPickedUp;
        public event Action<string> OnSuitPickUp;
        public event Action<int> OnAmmoItemAcquired;
        public event Action<Vector3, string> OnDoorOpened;
        public event Action<Vector3> OnItemPickUp;
        public event Action<int, int, int> OnUpdateAmmo;
        public event Action<int, int, int> OnUpdateHealth;
        public event Action<int, bool> OnUpdateAmmoSelection;
        public event Action<MiniMap> OnMapUpdate;
        public event Action<CurrentZone> OnRoomChange;
        public event Action<List<string>> OnMapTerminalStarted;
        public event Action OnMapTerminalCompleted;
        public Action<Vector2> OnMissileImpact;
        public Action<Vector2> OnCrumble;
        public event Action<bool> OnfluidRender;
        public void OnFluidRendered(bool s)
        {
            OnfluidRender?.Invoke(s);
        }
        public void DashPickedUp()
        {

            OnDashPickedUp?.Invoke();
        }
        public void DoorEnter(Vector3 target, Action callback)
        {

            OnDoorEnter?.Invoke(target, callback);
        }
        public void ItemPickUp(Vector3 pos)
        {

            OnItemPickUp?.Invoke(pos);
        }
        public void SuitPickUp(string suitName)
        {

            OnSuitPickUp?.Invoke(suitName);
        }
        public void DoorOpened(Vector3 pos, string tileSide)
        {
            OnDoorOpened?.Invoke(pos, tileSide);
        }
        public void MapTerminal(List<string> rooms)
        {
            if (OnMapTerminalStarted != null)
            {
                OnMapTerminalStarted(rooms);
                OnMapTerminalCompleted();
            }
        }
        public void RoomChange(CurrentZone room)
        {
            OnRoomChange?.Invoke(room);
        }

        public void AmmoItemAcquired(int id)
        {

            OnAmmoItemAcquired?.Invoke(id);
        }
        public void MapUpdate(MiniMap miniMap)
        {
            OnMapUpdate?.Invoke(miniMap);
        }
        public void UpdateAmmoSelection(int id, bool select)
        {
            OnUpdateAmmoSelection?.Invoke(id, select);
        }
        public void UpdateAmmo(int id, int amount, int maxAmmo)
        {
            OnUpdateAmmo?.Invoke(id, amount, maxAmmo);
        }
        public void UpdateHealth(int health, int rounds, int healthRound)
        {
            OnUpdateHealth?.Invoke(health, rounds, healthRound);
        }
        public void GameStart()
        {

            OnGameStart?.Invoke();

        }
    }
}