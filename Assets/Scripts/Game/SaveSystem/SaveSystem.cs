
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using MetroidDX.Player.Health;
using MetroidDX.Player;
using MetroidDX.Game.Map;
using System;

namespace MetroidDX.Data
{
    public static class SaveSystem
    {
        public static void SavePlayerSlot(PlayerInventory inventory, PlayerHealth health,
            GameMapData map, HandCannon gun)
        {
            string slotPath = GetSlotPath(RuntimeData.instance.CurrentSlot);
            BinaryFormatter formatter = new BinaryFormatter();
            if (!Directory.Exists(metroidFolder))
            {
                Directory.CreateDirectory(metroidFolder);
                Debug.Log(metroidFolder);
            }
            string savePath = Path.Combine(metroidFolder, slotPath);
            Debug.Log(savePath);
            FileStream stream = new FileStream(savePath, FileMode.Create);
            PersistentData data = new PersistentData(inventory, health, map, gun);
            formatter.Serialize(stream, data);
            stream.Close();
        }
        private static string documentPath => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        private static string metroidFolder => Path.Combine(documentPath, Application.companyName, Application.productName);
        private static string GetSlotPath(int slotIndex) => $"save.mdx{slotIndex}";
        public static bool FileExists(int slotIndex)
        {
            string path = Path.Combine(metroidFolder, GetSlotPath(slotIndex));
            return File.Exists(path);
        }
        public static PersistentData LoadPlayerSlot(int slotIndex)
        {
            string slotPath = Path.Combine(metroidFolder, GetSlotPath(slotIndex));
            if (File.Exists(slotPath))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                FileStream stream = new FileStream(slotPath, FileMode.Open);
                PersistentData data = formatter.Deserialize(stream) as PersistentData;
                stream.Close();
                Debug.Log(slotPath);
                return data;
            }
            else
            {
                return null;
            }
        }
        public static void ErasePlayerSlot(int slotIndex)
        {
            System.IO.File.Delete(Path.Combine(metroidFolder, GetSlotPath(slotIndex)));
        }
    }
}
