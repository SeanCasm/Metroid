using System.Collections;
using System.Collections.Generic;
using MetroidDX.Audio;
using MetroidDX.Data;
using MetroidDX.Game.Interactable;
using UnityEngine;

namespace MetroidDX.Enemy
{
    public class Boss : MonoBehaviour
    {
        public List<Sensor> roomDoors = new List<Sensor>();
        protected bool quarterReached, halfReached, lowReached;
        public int id;
        protected void Start()
        {
            quarterReached = halfReached = lowReached = false;
        }
        private void OnEnable()
        {
            foreach (Sensor door in roomDoors)
                door.LockDoor();
        }
        public void OnDeath()
        {
            GameObject.FindObjectOfType<PlayTrack>().PlayNormalTrack();
            GameSessionData.instance.AddBoss(id);
            foreach (Sensor door in roomDoors)
                door.EnableDoor();
        }
    }
}
