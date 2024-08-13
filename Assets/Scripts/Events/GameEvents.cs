using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MetroidDX.Game.Map;
using MetroidDX.Data;
using MetroidDX.Player;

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
                Destroy(instance.gameObject);
                instance = this;
                DontDestroyOnLoad(this);
            }
        }
        public event Action<Vector3, Action, bool> OnDoorEnter;
        public event Action<string> OnSuitPickUp;
        public event Action<Vector3, string> OnDoorOpened;
        public event Action OnItemPickUp;
        public event Action<bool> OnShinespark;
        public event Action<string, int, int> OnUpdateAmmo;
        public event Action<int, HealthStats> OnUpdateHealth;
        public event Action<string, bool> OnUpdateAmmoSelection;
        public event Action<MiniMap> OnMapUpdate;
        public event Action<CurrentZone> OnRoomChange;
        public event Action<string> OnMapTerminalStarted;
        public event Action OnMapTerminalCompleted;
        public event Action OnCameraSlideCompleted;
        public event Action<Vector2> OnMissileImpact;
        public event Action<Vector2> OnCrumble;
        public event Action<float> OverheatIndicatorUpdate;

        public void CameraSlideCompleted()
        {
            OnCameraSlideCompleted?.Invoke();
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
        public void OverheatUpdate(float amount)
        {
            OverheatIndicatorUpdate?.Invoke(amount);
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
        public void MapUpdate(MiniMap miniMap)
        {
            OnMapUpdate?.Invoke(miniMap);
        }
        public void UpdateAmmoSelection(string ammunitionName, bool select)
        {
            OnUpdateAmmoSelection?.Invoke(ammunitionName, select);
        }
        public void UpdateAmmo(string ammunitionName, int amount, int maxAmmo)
        {
            OnUpdateAmmo?.Invoke(ammunitionName, amount, maxAmmo);
        }
        public void UpdateHealth(int health, HealthStats playerHealthStats)
        {
            OnUpdateHealth?.Invoke(health, playerHealthStats);
        }
        public void Shinespark(bool enabled)
        {
            OnShinespark?.Invoke(enabled);
        }
    }
}