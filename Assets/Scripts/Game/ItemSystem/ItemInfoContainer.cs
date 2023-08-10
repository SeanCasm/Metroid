using System.Collections.Generic;
using System.Linq;
using MetroidDX.Game.UI;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace MetroidDX.Game
{
    public class ItemInfoContainer : MonoBehaviour
    {
        [SerializeField] NotesMenu notesMenu;
        private List<ItemInfo> items;
        public Dictionary<int, ItemUI> itemsMap { get; private set; } = new();


        private void Awake()
        {
            Addressables.LoadAssetsAsync<ItemInfo>("ItemInfo", null).Completed += ItemInfoLoadComplete;
        }
        private void ItemInfoLoadComplete(AsyncOperationHandle<IList<ItemInfo>> obj)
        {
            items = obj.Result.ToList();
            itemsMap = notesMenu.InitDefaultPanel(items, itemsMap);
            notesMenu.UpdatePanel(0);
        }

    }
    public struct ItemUI
    {
        public GameObject refObject { get; private set; }
        public Button button { get; private set; }
        public ItemInfo itemInfo { get; private set; }
        public Image icon { get; private set; }
        public TextMeshProUGUI panelItemName { get; private set; }
        public ItemUI(GameObject refO, ItemInfo itemInfo)
        {
            this.refObject = refO;
            this.itemInfo = itemInfo;
            this.refObject.SetActive(true);
            button = this.refObject.GetComponent<Button>();
            icon = this.refObject.GetChild(0).GetComponent<Image>();
            panelItemName = this.refObject.GetComponentInChildren<TextMeshProUGUI>();
        }
        public void HideName() => this.panelItemName.text = "?????";
        public void ShowIcon() => this.icon.sprite = this.itemInfo.icon;
        public void ShowName() => this.panelItemName.text = this.itemInfo.itemName;
    }
}