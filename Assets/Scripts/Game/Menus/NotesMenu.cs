using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System.IO;
using System.Linq;
using UnityEngine;

namespace MetroidDX.Game.UI
{
    public class NotesMenu : MonoBehaviour
    {
        [SerializeField] List<ItemInfo> items;
        [Header("Fields for description panel")]
        [SerializeField] TextMeshProUGUI itemName;
        [SerializeField] TextMeshProUGUI itemDescriptionPanel;
        [Header("Fields for list panel")]
        [SerializeField] GameObject scrollContent;
        [SerializeField] GameObject sampleButton;
        private Dictionary<int, string> itemsDictionary = new Dictionary<int, string>();
        private Dictionary<int, ListItem> itemPanelList = new Dictionary<int, ListItem>();
        private struct ListItem
        {
            public GameObject refObject { get; private set; }
            public ItemInfo itemInfo { get; private set; }
            public ListItem(GameObject refO, ItemInfo itemInfo)
            {
                this.refObject = refO;
                this.itemInfo = itemInfo;
                this.refObject.SetActive(true);
            }
            public void TryEnable()
            {
                this.refObject.SetActive(this.itemInfo.collected);
            }

        }
        private void Start()
        {
            string relativePath = "Helpers/ItemMap.txt";
            string fullPath = Path.Combine(Application.dataPath, relativePath);

            if (File.Exists(fullPath))
            {
                StreamReader reader = new StreamReader(fullPath);

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] keyValuePair = line.Split(":");
                    itemsDictionary.Add(int.Parse(keyValuePair[0]), keyValuePair[1]);
                }
                reader.Close();
            }

            items.ForEach(i =>
            {
                GameObject newItem = Instantiate(sampleButton, Vector3.zero, Quaternion.identity, scrollContent.transform);
                var text = newItem.GetComponentInChildren<TextMeshProUGUI>();
                if (i.collected)
                {
                    newItem.GetComponentInChildren<Image>().sprite = i.icon;
                    text.text = i.itemName;
                }
                else
                {
                    text.text = "?????";
                }
                itemPanelList.Add(i.id, new ListItem(newItem, i));
            });
            sampleButton.SetActive(false);
            // itemPanelList.OrderBy(i => i.Value.itemInfo.collected);
        }
        private void OnEnable()
        {

        }
        public void LoadItem(int id)
        {
        }
        private void OnItemSelect()
        {
            itemName.text = "";
            itemDescriptionPanel.text = "";
        }
    }

}
