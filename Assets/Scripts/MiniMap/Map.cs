using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Cinemachine;
using static Metroid;
using MetroidDX.Game.UI;
using MetroidDX.GameInput;
using MetroidDX.Events;

public class Map : MonoBehaviour, IMapActions
{
    [SerializeField] GameMenu gameMenu;
    [SerializeField] GameObject minimapRender;
    [SerializeField] float limitX, limitY;
    [SerializeField] float movementSpeed, inMapOrthoSize;
    [SerializeField] UnityEvent back, enable;
    [SerializeField] GameObject upArrow, rightArrow, downArrow, leftArrow;
    [Header("Cameras")]
    [SerializeField] CinemachineVirtualCamera mapVCAM;
    [SerializeField] Camera mapMainCam;
    private float defaultOrthoSize;
    private RenderTexture mainCamRenderTex;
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
        mapMainCam.targetTexture = null;
        defaultOrthoSize = mapVCAM.m_Lens.OrthographicSize;
        mapVCAM.m_Lens.OrthographicSize = inMapOrthoSize;
        gameMenu.currentMenu = CurrentMenu.Map;
        minimapRender.SetActive(false);
        PlayerControllerInput.instance.Disable();
        PauseInput.instance.Disable();
        GameMenuInput.instance.Disable();
        MapInput.instance.EnableAndSetCallbacks(this);
    }
    public void Button_Disable()
    {
        mapMainCam.targetTexture = mainCamRenderTex;
        mapVCAM.transform.localPosition = Vector3.zero;
        mapVCAM.m_Lens.OrthographicSize = defaultOrthoSize;
        rightArrow.SetActive(true);
        upArrow.SetActive(true);
        downArrow.SetActive(true);
        leftArrow.SetActive(true);
        gameMenu.EnableInputFromMap();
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
            mapVCAM.transform.localPosition = new Vector3(
                Mathf.Clamp(mapVCAM.transform.localPosition.x + (movementSpeed * x), -limitX, limitX),
                mapVCAM.transform.localPosition.y,
                0f
            );
            if (mapVCAM.transform.localPosition.x >= limitX) rightArrow.SetActive(false);
            else rightArrow.SetActive(true);

            if (mapVCAM.transform.localPosition.x <= -limitX) leftArrow.SetActive(false);
            else leftArrow.SetActive(true);
            yield return null;
        }
    }
    IEnumerator MoveWS(float y)
    {
        while (y != 0)
        {
            mapVCAM.transform.localPosition = new Vector3(
                mapVCAM.transform.localPosition.x,
                Mathf.Clamp(mapVCAM.transform.localPosition.y + (movementSpeed * y), -limitY, limitY),
                0f
            );
            if (mapVCAM.transform.localPosition.y >= limitY) upArrow.SetActive(false);
            else upArrow.SetActive(true);

            if (mapVCAM.transform.localPosition.y <= -limitY) downArrow.SetActive(false);
            else downArrow.SetActive(true);
            yield return null;
        }
    }
}