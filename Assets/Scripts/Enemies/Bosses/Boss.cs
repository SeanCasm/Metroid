using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Game.Interactable;
using UnityEngine;

namespace MetroidDX.Enemies
{
    public class Boss : MonoBehaviour
    {
        [SerializeField] Collider2D roomConfiner;
        [SerializeField] bool changeCamera = true;
        public List<Sensor> roomDoors = new();
        public int id;
        protected void Start()
        {
            if (RuntimeData.instance.HasElementDestroyed(id))
            {
                EnableDoors();
                Destroy(gameObject);
            }
            else
            {
                DisableDoors();
                if (changeCamera)
                {
                    GameObject n = new("CAMERA_TARGET");
                    n.transform.position = roomConfiner.bounds.center;
                    CurrentCamera.current.BossRoomTarget(n.transform);
                }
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
            CurrentCamera.current.PlayerTarget();
            RuntimeData.instance.AddElementDestroyed(id);
            EnableDoors();
            StopAllCoroutines();
        }
    }
}
