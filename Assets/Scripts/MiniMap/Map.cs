using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Cinemachine;
using static Metroid;
using MetroidDX.Game.UI;
using MetroidDX.GameInput;
using MetroidDX.Events;
using UnityEngine.UI;

public class Map : MonoBehaviour, IMapActions
{
    [SerializeField] GameMenu gameMenu;
    [SerializeField] GameObject minimapRender;
    [SerializeField] float limitX, limitY;
    [SerializeField] float movementSpeed, newOrthoSize;
    [SerializeField] UnityEvent back, enable;
    [SerializeField] GameObject upArrow, rightArrow, downArrow, leftArrow;
    [Header("Cameras")]
    [SerializeField] CinemachineVirtualCamera mapVCAM;
    [SerializeField] Camera mapMainCam;
    [SerializeField] RawImage fullscreenMap;
    private float defaultOrthoSize;
    private Transform pointer;
    private RenderTexture mainCamRenderTex, expandedTexture;
    private Vector2 initialPosition;
    private Transform trParent => mapVCAM.transform.parent;
    private void Start()
    {
        expandedTexture = new RenderTexture(Screen.width, Screen.height, 24);
        fullscreenMap.texture = expandedTexture;
    }
    private void OnEnable()
    {
        GameEvents.instance.onMapTerminalCompleted += Button_Enable;
    }
    private void OnDisable()
    {
        GameEvents.instance.onMapTerminalCompleted -= Button_Enable;
    }
    public void Button_Enable()
    {
        MessageHandler.instance.HideMessage();
        enable?.Invoke();
        mainCamRenderTex = mapMainCam.targetTexture;
        mapMainCam.targetTexture = expandedTexture;
        defaultOrthoSize = mapVCAM.m_Lens.FieldOfView;
        mapVCAM.m_Lens.FieldOfView = newOrthoSize;
        pointer = mapVCAM.Follow;
        initialPosition = pointer.position;
        mapVCAM.Follow = null;
        mapVCAM.transform.position = Vector3.back*10;
        trParent.position = pointer.position;
        gameMenu.currentMenu = CurrentMenu.Map;
        minimapRender.SetActive(false);
        PlayerControllerInput.instance.Disable();
        PauseInput.instance.Disable();
        GameMenuInput.instance.Disable();
        MapInput.instance.EnableAndSetCallbacks(this);
    }
    public void Button_Disable()
    {
        mapVCAM.Follow = pointer;
        mapMainCam.targetTexture = mainCamRenderTex;
        mapVCAM.m_Lens.FieldOfView = defaultOrthoSize;
        rightArrow.SetActive(true);
        upArrow.SetActive(true);
        downArrow.SetActive(true);
        leftArrow.SetActive(true);
        gameMenu.EnableInputFromMap();
        trParent.position = Vector3.zero;
        gameMenu.currentMenu = CurrentMenu.Selection;
        minimapRender.SetActive(true);
        back?.Invoke();
        GameMenuInput.instance.Enable();
        MapInput.instance.Disable();
    }
    public void OnWS(InputAction.CallbackContext context)
    {
        float dir = context.ReadValue<float>();
        if (context.started)
        {
            StartCoroutine("MoveWS", dir);
        }
        else if (context.canceled)
        {
            StopCoroutine("MoveWS");
        }
    }

    public void OnAD(InputAction.CallbackContext context)
    {
        float dir = context.ReadValue<float>();
        if (context.started)
        {
            StartCoroutine("MoveAD", dir);
        }
        else if (context.canceled)
        {
            StopCoroutine("MoveAD");
        }
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.started)
        {

        }
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            Button_Disable();
        }
    }
    IEnumerator MoveAD(float x)
    {
        while (x != 0)
        {
            trParent.position = new Vector3(
                Mathf.Clamp(trParent.position.x + (movementSpeed * x), initialPosition.x - limitX, initialPosition.x + limitX),
                trParent.position.y,
                0f
            );
            if (trParent.position.x >= initialPosition.x + limitX) rightArrow.SetActive(false);
            else rightArrow.SetActive(true);

            if (trParent.position.x <= initialPosition.x - limitX) leftArrow.SetActive(false);
            else leftArrow.SetActive(true);
            yield return new WaitForSecondsRealtime(.1f);
        }
    }
    IEnumerator MoveWS(float y)
    {
        while (y != 0)
        {
            trParent.position = new Vector3(
                trParent.position.x,
                Mathf.Clamp(trParent.position.y + (movementSpeed * y), initialPosition.y - limitY, initialPosition.y + limitY),
                0f
            );
            if (trParent.position.y >= initialPosition.y + limitY) upArrow.SetActive(false);
            else upArrow.SetActive(true);

            if (trParent.position.y <= initialPosition.y - limitY) downArrow.SetActive(false);
            else downArrow.SetActive(true);
            yield return new WaitForSecondsRealtime(.1f);
        }
    }
}