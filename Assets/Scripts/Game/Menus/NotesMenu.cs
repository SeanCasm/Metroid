using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;

namespace MetroidDX.Game.UI
{
    public class NotesMenu : MonoBehaviour
    {
        [SerializeField] AudioSource audioSource;
        [SerializeField] List<ItemInfo> items;
        [Header("Fields for description panel")]
        [SerializeField] TextMeshProUGUI itemName;
        [SerializeField] TextMeshProUGUI itemDescriptionPanel;
        [Header("Fields for list panel")]
        [SerializeField] GameObject sampleButton;
        [SerializeField] GameObject content;
        [SerializeField] Animator leftArrow, rightArrow;
        [Header("Panel layout")]
        [SerializeField] int itemsCapacity = 12;
        [SerializeField] int pages = 2;
        private Dictionary<int, ItemUI> itemPanelList = new Dictionary<int, ItemUI>();
        private List<List<ItemUI>> itemPages = new List<List<ItemUI>>();
        InputActionMap notesActions;
        private int currentPage = 0;


        private struct ItemUI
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

        private void Start()
        {
            if (itemPanelList.Count == 0)
            {
                InitDefaultPanel();
                UpdatePanel(0);
            }
        }
        private void OnEnable()
        {
            notesActions = BaseGameInput.current.GetActionMap("Notes");
            notesActions.FindAction("Navigation").started += OnNavigation;

            notesActions.Enable();
            if (itemPanelList.Count != 0)
                FirstSelect();

        }
        private void OnDisable()
        {
            notesActions.FindAction("Navigation").started -= OnNavigation;
            notesActions.Disable();
        }
        private void InitDefaultPanel()
        {
            List<ItemUI> panelList = new List<ItemUI>();
            items.ForEach(i =>
            {
                GameObject newItem = Instantiate(sampleButton, Vector3.zero, Quaternion.identity, content.transform);
                ItemUI itemUI = new ItemUI(newItem, i);

                var eventTrigger = newItem.GetComponent<EventTrigger>();
                EventTrigger.Entry entry = new EventTrigger.Entry();
                entry.eventID = EventTriggerType.Select;
                entry.callback.AddListener(
                    data =>
                    {
                        itemName.text = i.itemName;
                        itemDescriptionPanel.text = i.description;
                    }
                );
                eventTrigger.triggers.Add(entry);
                panelList.Add(itemUI);

                if (i.collected)
                {
                    itemUI.ShowIcon();
                    itemUI.ShowName();
                }
                else
                {
                    itemUI.HideName();
                    itemUI.button.interactable = false;
                }
            });
            content.transform.DetachChildren();
            sampleButton.SetActive(false);
            IEnumerable<ItemUI> query = panelList.OrderBy(item => item.itemInfo.listOrder);
            foreach (var i in query)
                i.refObject.transform.SetParent(content.transform);
            itemPanelList = query.ToDictionary(x => x.itemInfo.id, x => x);
            for (int i = 0; i < pages; i++)
            {
                List<ItemUI> queryList = query.ToList();
                int startIndex = itemsCapacity * i;
                int endIndex = Mathf.Min(startIndex + itemsCapacity, queryList.Count);
                itemPages.Add(queryList.GetRange(startIndex, endIndex - startIndex));

            }
            itemPages.ForEach(page =>
            {
                page.ForEach(item => item.refObject.SetActive(false));
            });
        }
        private void OnNavigation(InputAction.CallbackContext context)
        {
            Vector2 dir = context.ReadValue<Vector2>();
            audioSource.Play();
            if (dir.x > 0)
            {
                UpdatePanel(1);
                rightArrow.SetTrigger("Start");
            }
            else if (dir.x < 0)
            {
                UpdatePanel(-1);
                leftArrow.SetTrigger("Start");
            }
        }

        public void UpdatePanel(int dir)
        {
            int newPage = 0;
            if (currentPage + dir < 0)
                newPage = pages - 1;
            else if (currentPage + dir > pages - 1)
                newPage = 0;
            else
                newPage = currentPage + dir;
            if (newPage != currentPage)
                itemPages[currentPage].ForEach(i => i.refObject.SetActive(false));
            currentPage = newPage;
            itemPages[currentPage].ForEach(i => i.refObject.SetActive(true));
            Button b = itemPages[currentPage].FirstOrDefault(i => i.button.interactable).button;
            if (b)
                EventSystem.current.SetSelectedGameObject(b.gameObject);
        }

        private ItemUI GetFirstInteractable()
        {
            ItemUI itemUI = itemPages[currentPage].FirstOrDefault(i => i.button.interactable);
            return itemUI;
        }
        private void FirstSelect(GameObject selected = null)
        {
            ItemUI item = GetFirstInteractable();
            GameObject first = item.refObject;
            if (!selected)
            {
                EventSystem.current.SetSelectedGameObject(first);
                itemName.text = item.itemInfo.itemName;
                itemDescriptionPanel.text = item.itemInfo.description;
            }
            else
            {
                EventSystem.current.SetSelectedGameObject(selected);
                itemName.text = item.itemInfo.itemName;
                itemDescriptionPanel.text = item.itemInfo.description;
            }
        }


        public void AddItem(ItemInfo item)
        {
            Start();
            ItemUI panelItem = itemPanelList[item.id];
            itemPages[currentPage].ForEach(i => i.refObject.SetActive(false));
            int page = GetPageByItem(item.id);
            currentPage = page;
            itemPages[page].ForEach(i => i.refObject.SetActive(true));
            panelItem.button.interactable = true;
            panelItem.ShowIcon();
            panelItem.panelItemName.text = item.itemName;
            FirstSelect();
        }
        public void AddItem(int id)
        {
            Start();
            ItemUI panelItem = itemPanelList[id];
            panelItem.button.interactable = true;
            panelItem.ShowIcon();
            panelItem.ShowName();
        }
        private int GetPageByItem(int id)
        {
            for (int i = 0; i < itemPages.Count; i++)
            {
                ItemUI item = itemPages[i].FirstOrDefault(item => item.itemInfo.id == id);
                if (item.button != null)
                    return i;
            }
            return 0;
        }

        private void OnItemSelect()
        {
            itemName.text = "";
            itemDescriptionPanel.text = "";
        }
    }
}
