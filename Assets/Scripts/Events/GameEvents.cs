using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MetroidDX.Game.Scenario;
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
        public event Action onPlayerDeathStart, onPlayerDeathFinish;
        public event Action onGameStart;
        public event Action<int> onAmmoItemAcquired;
        public event Action<int, int> onUpdateAmmo;
        public event Action<int, int, int> onUpdateHealth;

        public event Action<int, bool> onUpdateAmmoSelection;
        public event Action<MiniMap> onMapUpdate;
        public event Func<int, bool, bool> onCheckExistence;
        public Func<float> StartTransition;
        public Action<Vector2> OnMissileImpact;
        public Action<Vector2> OnCrumble;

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
        public void UpdateAmmo(int id, int amount)
        {
            if (onUpdateAmmo != null)
            {
                onUpdateAmmo(id, amount);
            }
        }
        public void UpdateHealth(int health, int rounds, int healthRound)
        {
            if (onUpdateHealth != null)
            {
                onUpdateHealth(health, rounds, healthRound);
            }
        }
        public void GameStart()
        {
            if (onGameStart != null)
            {
                onGameStart();
            }
        }

        public void PlayerDeathStart()
        {
            if (onPlayerDeathStart != null)
            {
                onPlayerDeathStart();
            }
        }
        public void PlayerDeathFinish()
        {
            if (onPlayerDeathFinish != null)
            {
                onPlayerDeathFinish();
            }
        }
    }
}