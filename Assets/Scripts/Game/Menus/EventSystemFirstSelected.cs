using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
/// <summary>
/// Select a button attached to a gameobject to be the first selected and handles the menu pointer
/// </summary>
public class EventSystemFirstSelected : MonoBehaviour
{
    [SerializeField] MenuPointer menuPointerFromMenu;
    [SerializeField] bool pointerForLeft = true;
    private void OnEnable()
    {
        Invoke("DelayFix", .1f);
    }
    private void DelayFix()
    {
        menuPointerFromMenu.gameObject.SetActive(true);

        EventSystem.current.SetSelectedGameObject(gameObject);
        if (pointerForLeft)
            menuPointerFromMenu.SetPointerPosition(GetComponent<RectTransform>());
        else
            menuPointerFromMenu.SetPositionItemMenuRight(GetComponent<RectTransform>());

    }
    public void SetFirst(GameObject firstSelect)
    {
        menuPointerFromMenu.gameObject.SetActive(true);

        EventSystem.current.SetSelectedGameObject(firstSelect);
        if (pointerForLeft)
            menuPointerFromMenu.SetPointerPosition(firstSelect.GetComponent<RectTransform>());
        else
            menuPointerFromMenu.SetPositionItemMenuRight(firstSelect.GetComponent<RectTransform>());
    }
}