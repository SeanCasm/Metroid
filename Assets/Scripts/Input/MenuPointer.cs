using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuPointer : MonoBehaviour
{
    public static MenuPointer current;
    [SerializeField] float distance;
    [SerializeField] RectTransform rect;
    private Image pointerImage;
    private Animator anim;
    private RectTransform firstParent;
    private void Start() {
        firstParent = GetComponentInParent<RectTransform>();
    }
    private void Awake()
    {
        current = this;
        anim = GetComponent<Animator>();
        pointerImage = GetComponent<Image>();
    }
    #region UI
    public void SetPointerPosition(RectTransform buttonRectr)
    {
        rect.anchorMax = new Vector2(0, .5f);
        rect.anchorMin = new Vector2(0, .5f);
        rect.localScale = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-distance, 0.5f);
    }
    public void SetPositionItemMenuRight(RectTransform buttonRectr)
    {
        rect.anchorMax = new Vector2(1, .5f);
        rect.anchorMin = new Vector2(1, .5f);
        rect.localScale = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(distance, 0.5f);
    }
    #endregion
}