using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Data
{
    public class GameSessionData : MonoBehaviour
    {
        public static GameSessionData instance;
        public List<int> bosess { get; private set; } = new List<int>();
        public List<int> mapTerminals { get; private set; } = new List<int>();
        public List<int> doors { get; private set; } = new List<int>();
        public List<int> gadora { get; private set; } = new List<int>();

        private void Awake()
        {
            instance = this;
        }
        public void AddGadora(int id)
        {
            gadora.Add(id);
        }
        public void AddBoss(int id)
        {
            bosess.Add(id);
        }
        public void AddDoor(int id)
        {
            doors.Add(id);
        }
        public bool MapTerminalIsUsed(int id) => mapTerminals.Contains(id);
        public bool GadoraExist(int id)
        {
            return gadora.Contains(id);
        }
        public bool DoorExist(int id)
        {
            return doors.Contains(id);
        }
        public bool CheckBossExistence(int id)
        {
            return bosess.Contains(id);
        }
        public void InitDoorsList(List<int> newList)
        {
            doors = newList;
        }
        public void InitGadoraList(List<int> newList)
        {
            gadora = newList;
        }
        public void InitBossList(List<int> newList)
        {
            bosess = newList;
        }

        public void InitMapTerminalsList(List<int> newList)
        {
            mapTerminals = newList;
        }
        public void AddMapTerminal(int id)
        {
            mapTerminals.Add(id);
        }
    }
}
