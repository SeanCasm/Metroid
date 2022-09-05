using UnityEngine;
using UnityEngine.EventSystems;
/// <summary>
/// Configurates a EventTrigger to handle with the menu pointer in button gameobject child.
/// You need to attach this class to a gameobject button or slider.
/// </summary>
public class ConfigMenuPointer : MonoBehaviour
{
    [SerializeField] bool pointerAtLeft = true;
    [SerializeField] float distance = 60;
    RectTransform buttonParent;
    private void Start()
    {
        buttonParent = GetComponent<RectTransform>();
        EventTrigger eventTrigger = gameObject.AddComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        EventTrigger.Entry entryPointer = new EventTrigger.Entry();
        entryPointer.eventID = EventTriggerType.PointerEnter;
        entryPointer.callback.AddListener(
            (BaseEventData f) =>
            {
                if (pointerAtLeft)
                    MenuPointer.current.SetPointerPosition(buttonParent);
                else
                    MenuPointer.current.SetPositionItemMenuRight(buttonParent);
            }
        );
        entry.eventID = EventTriggerType.Select;
        entry.callback.AddListener(
            (BaseEventData f) =>
            {
                if (pointerAtLeft)
                    MenuPointer.current.SetPointerPosition(buttonParent);
                else
                    MenuPointer.current.SetPositionItemMenuRight(buttonParent);
            }
        );
        eventTrigger.triggers.Add(entry);
        eventTrigger.triggers.Add(entryPointer);
    }

}