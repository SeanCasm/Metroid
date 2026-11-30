
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using MetroidDX.Player;
using MetroidDX.Game.Map;
using System;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace MetroidDX.Data
{
    public static class SaveSystem
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        // Defined in Assets/Plugins/WebGL/SaveSystemSync.jslib.
        // Flushes the in-memory file system to the browser's IndexedDB so saves survive a page reload.
        [DllImport("__Internal")]
        private static extern void SyncSaveFiles();
#endif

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
            PersistentData data = new PersistentData(inventory, health, map, gun);
            using (FileStream stream = new FileStream(savePath, FileMode.Create))
            {
                formatter.Serialize(stream, data);
            }
            FlushToStorage();
        }

        /// <summary>
        /// On WebGL only <see cref="Application.persistentDataPath"/> is persisted (IndexedDB);
        /// any other folder lives in memory and is lost when the page is closed.
        /// Desktop keeps the original Documents folder so existing saves still load.
        /// </summary>
        private static string metroidFolder
        {
            get
            {
#if UNITY_WEBGL && !UNITY_EDITOR
                return Application.persistentDataPath;
#else
                string documentPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                return Path.Combine(documentPath, Application.companyName, Application.productName);
#endif
            }
        }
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
                using (FileStream stream = new FileStream(slotPath, FileMode.Open))
                {
                    return formatter.Deserialize(stream) as PersistentData;
                }
            }
            else
            {
                return null;
            }
        }
        public static void ErasePlayerSlot(int slotIndex)
        {
            string path = Path.Combine(metroidFolder, GetSlotPath(slotIndex));
            if (File.Exists(path))
            {
                File.Delete(path);
                FlushToStorage();
            }
        }

        private static void FlushToStorage()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            SyncSaveFiles();
#endif
        }
    }
}
