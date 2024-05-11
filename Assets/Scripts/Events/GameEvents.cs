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
        public event Action<Vector3, Action, bool> OnDoorEnter;
        public event Action OnDashPickedUp;
        public event Action<string> OnSuitPickUp;
        public event Action<int> OnAmmoItemAcquired;
        public event Action<Vector3, string> OnDoorOpened;
        public event Action OnItemPickUp;
        public event Action<bool> OnShinespark;
        public event Action<int, int, int> OnUpdateAmmo;
        public event Action<int, int, int> OnUpdateHealth;
        public event Action<int, bool> OnUpdateAmmoSelection;
        public event Action<MiniMap> OnMapUpdate;
        public event Action<CurrentZone> OnRoomChange;
        public event Action<string> OnMapTerminalStarted;
        public event Action OnMapTerminalCompleted;
        public event Action OnCameraSlideCompleted;
        public event Action<Vector2> OnMissileImpact;
        public event Action<Vector2> OnCrumble;
        public void CameraSlideCompleted()
        {
            OnCameraSlideCompleted?.Invoke();
        }
        public void DashPickedUp()
        {
            OnDashPickedUp?.Invoke();
        }
        public void MissileImpact(Vector2 position)
        {
            OnMissileImpact?.Invoke(position);
        }
        public void Crumble(Vector2 position)
        {
            OnCrumble?.Invoke(position);
        }
        public void DoorEnter(Vector3 target, Action callback, bool isHorizontal)
        {
            OnDoorEnter?.Invoke(target, callback, isHorizontal);
        }
        public void ItemPickUp()
        {
            OnItemPickUp?.Invoke();
        }
        public void SuitPickUp(string suitName)
        {

            OnSuitPickUp?.Invoke(suitName);
        }
        public void DoorOpened(Vector3 pos, string tileSide)
        {
            OnDoorOpened?.Invoke(pos, tileSide);
        }
        public void MapTerminal(string label)
        {
            if (OnMapTerminalStarted != null)
            {
                OnMapTerminalStarted(label);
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
        public void Shinespark(bool enabled)
        {
            OnShinespark?.Invoke(enabled);
        }
    }
}