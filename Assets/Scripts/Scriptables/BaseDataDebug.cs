using System.Collections;
using System.Collections.Generic;
using System.IO;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Inventory;
using UnityEngine;
namespace MetroidDX.Data
{

    [CreateAssetMenu(fileName = "new BaseDataDebug", menuName = "ScriptableObjects/Player/BaseDataDebug")]
    public class BaseDataDebug : BaseData
    {
        public override void SetInventoryData(PlayerInventory inventory)
        {
            TextAsset textAsset = Resources.Load<TextAsset>("Data/MajorItemMap");
            if (textAsset)
            {
                StringReader reader = new StringReader(textAsset.text);
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] keyValuePair = line.Split(":");
                    int id = int.Parse(keyValuePair[0]);
                    inventory.AddItem(id, true);
                    inventory.buttonEssentials.SetButton(id, true);
                }
                reader.Close();
            }
        }

        public override void SetHandCannon(HandCannon gun)
        {
            base.SetHandCannon(gun);
        }
    }
    public class ItemData
    {
        public int id;
        public string name;
    }
    public class ItemMapData
    {
        public List<ItemData> items = new List<ItemData>();
    }
}
