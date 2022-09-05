using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
/// <summary>
/// Select a button attached to a gameobject to be the first selected and handles the menu pointer
/// </summary>
public class EventSystemFirstSelected : MonoBehaviour
{
    [SerializeField] bool pointerForLeft = true;
    private void OnEnable()
    {
        Invoke("SetFirst", .1f);
    }
    public void SetFirst()
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
        if (pointerForLeft)
            MenuPointer.current.SetPointerPosition(gameObject.GetComponent<RectTransform>());
        else
            MenuPointer.current.SetPositionItemMenuRight(gameObject.GetComponent<RectTransform>());
    }
}