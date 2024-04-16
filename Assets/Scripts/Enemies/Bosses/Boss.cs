using System.Collections.Generic;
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
            if (RuntimeData.instance.HasBoss(id))
            {
                EnableDoors();
                Destroy(gameObject);
            }
            else
            {
                DisableDoors();
            }
        }
        void DisableDoors()
        {
            foreach (Sensor door in roomDoors)
                door.LockDoor();
        }
        void EnableDoors()
        {
            foreach (Sensor door in roomDoors)
                door.EnableDoor();
        }
        public virtual void OnDeath()
        {
            RuntimeData.instance.AddBoss(id);
            EnableDoors();
            StopAllCoroutines();
        }
    }
}
