using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using MetroidDX.Scriptables;
using MetroidDX.Player;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;
using MetroidDX.GameInput;


namespace MetroidDX.Game.UI
{
    public class NotesMenu : MonoBehaviour
    {
        [SerializeField] ItemManager itemManager;
        [SerializeField] AudioSource audioSource;
        [SerializeField] TextMeshProUGUI itemNameField;
        [SerializeField] TextMeshProUGUI categoryField;
        [SerializeField] TextMeshProUGUI itemDescriptionField;
        [SerializeField] ItemSelectable sampleItemSelectableOnScene;
        [SerializeField] Transform itemListContainer;
        [SerializeField] Animator leftArrow, rightArrow;
        [SerializeField] BaseGameInput baseGameInput;
        private ItemInfo.Group currentCategory;
        private Dictionary<ItemInfo.Group, List<ItemSelectable>> currentGroupedItems = new();
        private InputActionMap notesActions;
        public void EnableInputs()
        {
            notesActions = baseGameInput.GetActionMap("Notes");
            notesActions.FindAction("Navigation").started += OnNavigation;
        }
        public void DisableInputs()
        {
            notesActions.FindAction("Navigation").started -= OnNavigation;
            notesActions.Disable();
        }
        private void Init()
        {
            PopulateItemListPage();
            currentCategory = currentGroupedItems.Keys.ToList()[0];
            sampleItemSelectableOnScene.gameObject.SetActive(false);
        }

        private void PopulateItemListPage()
        {
            foreach (ItemInfo.Group category in System.Enum.GetValues(typeof(ItemInfo.Group)))
            {
                List<ItemStatusOnInventory> items = itemManager.GetItemsByCategory(category);

                if (items.Count > 0)
                {
                    foreach (ItemStatusOnInventory item in items)
                    {
                        CreateButton(item);
                    }
                }
            }
        }
        void UpdateButton(ItemStatusOnInventory item)
        {
            ItemInfo scriptableReference = item.scriptableObjectRef;
            var itemInstantiated = currentGroupedItems[scriptableReference.Category].FirstOrDefault(v => v.CodeItemName == scriptableReference.CodeItemName);
            if (itemInstantiated != null)
            {
                itemInstantiated.Init(item, itemNameField, itemDescriptionField);
                itemInstantiated.GetComponent<Button>().interactable = itemInstantiated.Collected;
            }
        }
        void CreateButton(ItemStatusOnInventory item)
        {
            ItemInfo scriptableReference = item.scriptableObjectRef;

            var category = scriptableReference.Category;
            if (!currentGroupedItems.ContainsKey(category))
                currentGroupedItems.Add(category, new List<ItemSelectable>());

            ItemSelectable newItem = Instantiate(sampleItemSelectableOnScene, transform.position, Quaternion.identity, itemListContainer);
            newItem.gameObject.SetActive(true);
            newItem.Init(item, itemNameField, itemDescriptionField);
            newItem.GetComponent<Button>().interactable = newItem.Collected;

            currentGroupedItems[category].Add(newItem);

            newItem.gameObject.SetActive(true);
        }
        private void ShowItemListCategory(ItemInfo.Group itemCategory)
        {
            if (currentGroupedItems.ContainsKey(itemCategory))
            {
                currentGroupedItems[itemCategory].ForEach(v => v.gameObject.SetActive(true));
                var differentItemGroups = currentGroupedItems.Keys
                                                .Where(k => k != itemCategory)
                                                .ToList();
                differentItemGroups.ForEach(v => currentGroupedItems[v]
                                .ForEach(l => l.gameObject.SetActive(false)));
            }
        }
        public void ShowItem(ItemInfo itemInfo)
        {
            currentCategory = itemInfo.Category;
            ItemSelectable item = GetItemSelectable(itemInfo);
            ShowContent();
            UpdateEventSystemtSelectedGameObject(item.gameObject);
        }
        public void UpdatePanel(int dir)
        {
            currentCategory = UpdateCategory(currentCategory, dir);
            ItemSelectable currentItem = GetFirstInteractable(currentCategory);
            ShowContent();

            if (currentItem != null)
                UpdateEventSystemtSelectedGameObject(currentItem.gameObject);
        }
        void UpdateEventSystemtSelectedGameObject(GameObject selected)
        {
            if (selected != null)
                StartCoroutine(DelayedUpdate(selected));
        }
        IEnumerator DelayedUpdate(GameObject selected)
        {
            yield return new WaitForSecondsRealtime(.1f);
            EventSystem.current.SetSelectedGameObject(selected);
        }
        void ShowContent()
        {
            categoryField.text = currentCategory.ToString();
            ShowItemListCategory(currentCategory);
        }
        public void AddItem(ItemStatusOnInventory item)
        {
            if (currentGroupedItems.Count == 0)
                Init();

            UpdateButton(item);
        }
        private ItemSelectable GetItemSelectable(ItemInfo item)
        {
            return currentGroupedItems[item.Category].FirstOrDefault(v => v.CodeItemName == item.CodeItemName);
        }
        private ItemSelectable GetFirstInteractable(ItemInfo.Group itemCategory)
        {
            return currentGroupedItems[itemCategory].FirstOrDefault(v => v.Collected);
        }
        private ItemInfo.Group UpdateCategory(ItemInfo.Group itemCategory, int amount)
        {
            int currentCategoryIndex = currentGroupedItems.ToList().FindIndex(k => k.Key == itemCategory);
            currentCategoryIndex += amount;
            int totalKeys = currentGroupedItems.Keys.Count;
            if (currentCategoryIndex >= totalKeys)
                currentCategoryIndex = 0;
            else if (currentCategoryIndex < 0)
                currentCategoryIndex = totalKeys - 1;

            return currentGroupedItems.Keys.ToArray()[currentCategoryIndex];
        }
        public void OnNavigation(InputAction.CallbackContext context)
        {
            if (context.started)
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
        }
    }
}
