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
        [SerializeField] ItemInfoContainer itemInfoContainer;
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
        private List<List<ItemUI>> itemPages = new List<List<ItemUI>>();
        private InputActionMap notesActions;
        private GameObject currentItem;
        private int currentPage = 0;
        private void OnEnable()
        {
            notesActions = BaseGameInput.current.GetActionMap("Notes");
            notesActions.FindAction("Navigation").started += OnNavigation;

            notesActions.Enable();
            if (!currentItem)
                FirstSelect();
        }
        private void OnDisable()
        {
            notesActions.FindAction("Navigation").started -= OnNavigation;
            notesActions.Disable();
            currentItem = null;
        }

        public Dictionary<int, ItemUI> InitDefaultPanel(List<ItemInfo> items, Dictionary<int, ItemUI> itemsMap)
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
            var query = panelList.GroupBy(item => item.itemInfo.category);
            List<ItemUI> queryList = new();
            foreach (var i in query)
            {
                foreach (var j in i)
                {
                    j.refObject.transform.SetParent(content.transform);
                    itemsMap.Add(j.itemInfo.id, j);
                    queryList.Add(j);
                }
            }

            for (int i = 0; i < pages; i++)
            {
                int startIndex = itemsCapacity * i;
                int endIndex = Mathf.Min(startIndex + itemsCapacity, queryList.Count);
                itemPages.Add(queryList.GetRange(startIndex, endIndex - startIndex));
            }
            itemPages.ForEach(page =>
            {
                page.ForEach(item => item.refObject.SetActive(false));
            });
            return itemsMap;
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
        private void FirstSelect()
        {
            ItemUI item = GetFirstInteractable();
            GameObject first = item.refObject;
            EventSystem.current.SetSelectedGameObject(first);
            itemName.text = item.itemInfo.itemName;
            itemDescriptionPanel.text = item.itemInfo.description;
        }
        private void FirstSelect(ItemUI selected)
        {
            EventSystem.current.SetSelectedGameObject(selected.refObject);
            itemName.text = selected.itemInfo.itemName;
            itemDescriptionPanel.text = selected.itemInfo.description;

        }

        public void AddItem(ItemInfo item)
        {
            ItemUI panelItem = itemInfoContainer.itemsMap[item.id];
            itemPages[currentPage].ForEach(i => i.refObject.SetActive(false));
            int page = GetPageByItem(item.id);
            currentPage = page;
            itemPages[page].ForEach(i => i.refObject.SetActive(true));
            panelItem.button.interactable = true;
            panelItem.ShowIcon();
            panelItem.panelItemName.text = item.itemName;

            currentItem = panelItem.refObject;
            FirstSelect(panelItem);
        }
        public void AddItem(int id)
        {
            ItemUI panelItem = itemInfoContainer.itemsMap[id];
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
