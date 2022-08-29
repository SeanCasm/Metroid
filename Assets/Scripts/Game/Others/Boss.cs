using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Game.Interactable;
using UnityEngine;

namespace MetroidDX.Enemy
{
    public class Boss : MonoBehaviour
    {
        [SerializeField] protected byte iD;
        public List<Sensor> roomDoors = new List<Sensor>();
        protected bool quarterReached, halfReached, lowReached;
        public int ID { get => iD; }
        protected void Start()
        {
            quarterReached = halfReached = lowReached = false;
        }
        public void OnDeath()
        {
            GameSessionData gameDataContainer = GameSessionData.instance;
            foreach (Sensor element in roomDoors)
            {
                element.EnableDoor();
                gameDataContainer.AddDoor(element.ID);
            }
            gameDataContainer.AddBoss(iD);
        }
    }
}
