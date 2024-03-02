using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Cinemachine;
using MetroidDX.Game.UI;
using MetroidDX.Events;
using UnityEngine.UI;
using MetroidDX.GameInput;
using TMPro;
using MetroidDX.Data;
using UnityEngine.Tilemaps;
using MetroidDX.Game.Map;

public class Map : MonoBehaviour
{
    [SerializeField] Pause pause;
    [SerializeField] GameObject minimapRender;
    [SerializeField] float movementSpeed, newOrthoSize = 29;
    [SerializeField] UnityEvent back, enable;
    [SerializeField] GameObject upArrow, rightArrow, downArrow, leftArrow;
    [SerializeField] TextMeshProUGUI zoneNameField;
    [SerializeField] Tilemap mapTilemap;
    [SerializeField] Transform[] tilemaps;
    [SerializeField] GameMapData gameMapData;
    [Header("Cameras")]
    [SerializeField] CinemachineVirtualCamera mapVCAM;
    [SerializeField] Camera mapMainCam;
    [SerializeField] RawImage fullscreenMap;
    private float defaultOrthoSize;
    private Transform pointer;
    private RenderTexture mainCamRenderTex, expandedTexture;
    private Transform trParent => mapVCAM.transform.parent;
    private AudioSource audioSource;
    private InputActionMap am;
    private Vector3 cameraWorldBoundsMax, cameraWorldBoundsMin;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        expandedTexture = new RenderTexture(Screen.width, Screen.height, 24);
        fullscreenMap.texture = expandedTexture;
    }
    private void OnEnable()
    {
        GameEvents.instance.OnMapTerminalCompleted += Button_Enable;
        am = BaseGameInput.current.GetActionMap("Map");
        am.FindAction("AD").started += OnADStarted;
        am.FindAction("AD").canceled += OnADCanceled;
        am.FindAction("WS").started += OnWSStarted;
        am.FindAction("WS").canceled += OnWSCanceled;
        am.FindAction("Submit").started += OnSubmit;
        am.FindAction("Cancel").started += OnCancel;
    }
    private void OnDisable()
    {
        GameEvents.instance.OnMapTerminalCompleted -= Button_Enable;
        am.FindAction("AD").started -= OnADStarted;
        am.FindAction("AD").canceled -= OnADCanceled;
        am.FindAction("WS").started -= OnWSStarted;
        am.FindAction("WS").canceled -= OnWSCanceled;
        am.FindAction("Submit").started -= OnSubmit;
        am.FindAction("Cancel").started -= OnCancel;
    }
    void SetCameraBounds()
    {
        Bounds mapBounds = mapTilemap.localBounds;
        cameraWorldBoundsMax = mapTilemap.transform.TransformPoint(mapBounds.max);
        cameraWorldBoundsMin = mapTilemap.transform.TransformPoint(mapBounds.min);
    }
    public void Button_Enable()
    {
        foreach (var item in tilemaps)
            item.localScale = Vector2.one * 2;

        enable?.Invoke();
        SetCameraBounds();
        zoneNameField.text = RuntimeData.instance.Scenario.zoneName;
        mainCamRenderTex = mapMainCam.targetTexture;
        mapMainCam.targetTexture = expandedTexture;
        defaultOrthoSize = mapVCAM.m_Lens.OrthographicSize;
        mapVCAM.m_Lens.OrthographicSize = newOrthoSize;
        pointer = mapVCAM.Follow;
        gameMapData.ConfigPlayerIconOnMapMenu();
        mapVCAM.Follow = null;
        mapVCAM.transform.position = Vector3.back * 10;
        trParent.position = pointer.position;
        pause.currentMenu = CurrentMenu.Map;
        pause.pauseType = PauseType.Menu;
        minimapRender.SetActive(false);
        am.Enable();
    }
    public void Button_Disable()
    {
        foreach (var item in tilemaps)
            item.localScale = new(3.2f, 2.4f);
        StopAllCoroutines();
        gameMapData.ConfigPlayerIconOnMapMenuOut();
        mapVCAM.Follow = pointer;
        mapMainCam.targetTexture = mainCamRenderTex;
        mapVCAM.m_Lens.OrthographicSize = defaultOrthoSize;
        rightArrow.SetActive(true);
        upArrow.SetActive(true);
        downArrow.SetActive(true);
        leftArrow.SetActive(true);
        pause.EnableInputFromMap();
        trParent.position = Vector3.zero;
        minimapRender.SetActive(true);
        back?.Invoke();
        am.Disable();
    }
    public void OnWSStarted(InputAction.CallbackContext context)
    {
        float dir = context.ReadValue<float>();
        if (context.started)
            StartCoroutine(nameof(MoveWS), dir);
    }
    public void OnWSCanceled(InputAction.CallbackContext context)
    {
        float dir = context.ReadValue<float>();
        if (context.canceled)
            StopCoroutine(nameof(MoveWS));
    }

    public void OnADStarted(InputAction.CallbackContext context)
    {
        float dir = context.ReadValue<float>();
        if (context.started)
            StartCoroutine(nameof(MoveAD), dir);
    }
    public void OnADCanceled(InputAction.CallbackContext context)
    {
        float dir = context.ReadValue<float>();
        if (context.canceled)
            StopCoroutine(nameof(MoveAD));
    }

    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            StopAllCoroutines();
            trParent.position = pointer.position;
        }
    }

    public void OnCancel(InputAction.CallbackContext context)
    {
        if (context.started)
            Button_Disable();
    }
    private void PlayClip()
    {
        if (!audioSource.isPlaying)
            audioSource.Play();
    }
    IEnumerator MoveAD(float x)
    {
        while (x != 0)
        {
            PlayClip();
            float xMaxLimit = cameraWorldBoundsMax.x;
            float xMinLimit = cameraWorldBoundsMin.x;
            trParent.position = new Vector3(
                Mathf.Clamp(trParent.position.x + (movementSpeed * x), xMinLimit, xMaxLimit),
                trParent.position.y,
                0f
            );
            if (trParent.position.x >= xMaxLimit) rightArrow.SetActive(false);
            else rightArrow.SetActive(true);

            if (trParent.position.x <= xMinLimit) leftArrow.SetActive(false);
            else leftArrow.SetActive(true);
            yield return new WaitForEndOfFrame();
        }
    }
    IEnumerator MoveWS(float y)
    {
        while (y != 0)
        {
            PlayClip();
            float yMaxLimit = cameraWorldBoundsMax.y;
            float yMinLimit = cameraWorldBoundsMin.y;
            trParent.position = new Vector3(
                trParent.position.x,
                Mathf.Clamp(trParent.position.y + (movementSpeed * y), yMinLimit, yMaxLimit),
                0f
            );
            if (trParent.position.y >= yMaxLimit) upArrow.SetActive(false);
            else upArrow.SetActive(true);

            if (trParent.position.y <= yMinLimit) downArrow.SetActive(false);
            else downArrow.SetActive(true);
            yield return new WaitForEndOfFrame();
        }
    }
}