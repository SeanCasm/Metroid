using System.Collections;
using System.Collections.Generic;
using MetroidDX.Audio;
using MetroidDX.Data;
using MetroidDX.Game.Interactable;
using UnityEngine;

namespace MetroidDX.Enemies
{
    public class Boss : MonoBehaviour
    {
        public List<Sensor> roomDoors = new();
        public int id;
        protected void Start()
        {
        }
        protected void OnEnable()
        {
            foreach (Sensor door in roomDoors)
                door.LockDoor();
        }
        public void OnDeath()
        {
            GameObject.FindObjectOfType<PlayTrack>().PlayNormalTrack();
            RuntimeData.instance.AddBoss(id);
            foreach (Sensor door in roomDoors)
                door.EnableDoor();
            StopAllCoroutines();
        }
    }
}
