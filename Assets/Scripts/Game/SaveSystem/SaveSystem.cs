
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using MetroidDX.Player.Inventory;
using MetroidDX.Player.Health;
using MetroidDX.Player.Gun;
using MetroidDX.Game.Map;
using System;

namespace MetroidDX.Data
{
    public static class SaveSystem
    {
        public static void SavePlayerSlot(PlayerInventory inventory, PlayerHealth health,
            GameMapData map, HandCannon gun)
        {
            string slotPath = GetSlotPath(RuntimeData.instance.currentSlot);
            BinaryFormatter formatter = new BinaryFormatter();
            string path = documentPath + slotPath;
            FileStream stream = new FileStream(path, FileMode.Create);
            PersistentData data = new PersistentData(inventory, health, map, gun);
            formatter.Serialize(stream, data);
            stream.Close();
        }
        private static string documentPath => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        private static string GetSlotPath(int slotIndex) => $"/player.xd{slotIndex}";
        public static bool FileExists(int slotIndex)
        {
            string path = documentPath + GetSlotPath(slotIndex);
            return File.Exists(path) ? true : false;
        }
        public static PersistentData LoadPlayerSlot(int slotIndex)
        {
            string path = Path.Combine(documentPath, GetSlotPath(slotIndex));

            if (File.Exists(path))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }
                FileStream stream = new FileStream(path, FileMode.Open);
                PersistentData data = formatter.Deserialize(stream) as PersistentData;
                stream.Close();
                return data;
            }
            else
            {
                return null;
            }
        }
        public static void ErasePlayerSlot(int slotIndex)
        {
            System.IO.File.Delete(documentPath + GetSlotPath(slotIndex));
        }
    }
}
