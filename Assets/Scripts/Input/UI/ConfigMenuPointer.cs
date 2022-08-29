using UnityEngine;
using UnityEngine.EventSystems;
/// <summary>
/// Configurates a EventTrigger to handle with the menu pointer
/// </summary>
public class ConfigMenuPointer : MonoBehaviour
{
    [SerializeField] bool pointerAtLeft = true;
    [SerializeField] MenuPointer menuPointerFromMenu;
    private void Start()
    {
        EventTrigger eventTrigger = gameObject.AddComponent<EventTrigger>();
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.Select | EventTriggerType.PointerEnter;
        entry.callback.AddListener(
            (BaseEventData f) =>
            {
                if (pointerAtLeft)
                    menuPointerFromMenu.SetPointerPosition(GetComponent<RectTransform>());
                else
                    menuPointerFromMenu.SetPositionItemMenuRight(GetComponent<RectTransform>());
            }
        );
        eventTrigger.triggers.Add(entry);
    }
}