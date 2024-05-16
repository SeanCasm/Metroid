using UnityEngine;

public class ToggleOnOff : MonoBehaviour
{
    [SerializeField] RectTransform selectedRect;
    public bool isOn { get; set; } = true;
    public void ToggleValue(bool newValue)
    {
        isOn = newValue;
        if (isOn)
        {
            selectedRect.anchoredPosition = Vector2.zero;
        }
        else
        {
            selectedRect.anchoredPosition = new Vector2(175, 0);
        }
    }
}