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

public class Map : MonoBehaviour
{
    [SerializeField] Pause pause;
    [SerializeField] float movementSpeed, newOrthoSize = 29;
    [SerializeField] float timeToResetCameraPosition = .25f;
    [SerializeField] UnityEvent back, enable;
    [SerializeField] Image upArrow, rightArrow, downArrow, leftArrow;
    [SerializeField] TextMeshProUGUI zoneNameField;
    [SerializeField] Tilemap mapTilemap;
    [SerializeField] Transform marker;
    [Header("Cameras")]
    [SerializeField] CinemachineVirtualCamera mapVCAM;
    [SerializeField] Camera mapMainCam;
    [SerializeField] RawImage fullscreenMap;
    private float defaultOrthoSize;
    private Transform pointer;
    private RenderTexture mainCamRenderTex, expandedTexture;
    private Transform virtualCamParent;
    private AudioSource audioSource;
    private InputActionMap am;
    private Vector3 cameraWorldBoundsMax, cameraWorldBoundsMin;
    bool isPlacingTheMarker, isMarkerPlacerFirstTime;
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        virtualCamParent = mapVCAM.transform.parent;

        expandedTexture = new RenderTexture(Screen.width, Screen.height, 24);
        fullscreenMap.texture = expandedTexture;
    }
    private void OnEnable()
    {
        GameEvents.instance.OnMapTerminalCompleted += Button_Enable;
        am = BaseGameInput.current.GetActionMap("Map");
        EnableActions();
    }
    private void OnDisable()
    {
        GameEvents.instance.OnMapTerminalCompleted -= Button_Enable;
        DisableActions();
        isPlacingTheMarker = false;
    }
    void DisableActions()
    {
        am.FindAction("AD").started -= OnADStarted;
        am.FindAction("AD").canceled -= OnADCanceled;
        am.FindAction("WS").started -= OnWSStarted;
        am.FindAction("WS").canceled -= OnWSCanceled;
        am.FindAction("Submit").started -= OnSubmit;
        am.FindAction("Marker").started -= OnMarkerStarted;
        am.FindAction("Marker").performed -= OnMarkerPerformed;
        am.FindAction("Cancel").started -= OnCancel;
    }
    void EnableActions()
    {
        am.FindAction("AD").started += OnADStarted;
        am.FindAction("AD").canceled += OnADCanceled;
        am.FindAction("WS").started += OnWSStarted;
        am.FindAction("WS").canceled += OnWSCanceled;
        am.FindAction("Submit").started += OnSubmit;
        am.FindAction("Marker").started += OnMarkerStarted;
        am.FindAction("Marker").performed += OnMarkerPerformed;
        am.FindAction("Cancel").started += OnCancel;
    }
    void ConfigParams()
    {
        mainCamRenderTex = mapMainCam.targetTexture;
        mapMainCam.targetTexture = expandedTexture;
        defaultOrthoSize = mapVCAM.m_Lens.OrthographicSize;
        mapVCAM.m_Lens.OrthographicSize = newOrthoSize;
    }
    void SetCameraBounds()
    {
        mapTilemap.CompressBounds();

        Bounds mapBounds = mapTilemap.localBounds;
        cameraWorldBoundsMax = mapTilemap.transform.TransformPoint(mapBounds.max);
        cameraWorldBoundsMin = mapTilemap.transform.TransformPoint(mapBounds.min);
    }
    public void Button_Enable()
    {
        enable?.Invoke();
        SetCameraBounds();
        ConfigParams();
        zoneNameField.text = RuntimeData.instance.Scenario.zoneName;
        pointer = mapVCAM.Follow;
        mapVCAM.Follow = null;
        mapVCAM.transform.position = Vector3.back * 10;
        virtualCamParent.position = pointer.position;
        pause.currentMenu = CurrentMenu.Map;
        pause.pauseType = PauseType.Menu;
        am.Enable();
    }
    public void Button_Disable()
    {
        StopAllCoroutines();
        isPlacingTheMarker = false;
        mapVCAM.Follow = pointer;
        mapMainCam.targetTexture = mainCamRenderTex;
        mapVCAM.m_Lens.OrthographicSize = defaultOrthoSize;
        pause.EnableInputFromMap();
        virtualCamParent.position = Vector3.zero;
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
    public void OnMarkerStarted(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (!isMarkerPlacerFirstTime)
            {
                marker.position = pointer.position;
                isMarkerPlacerFirstTime = true;
            }
            isPlacingTheMarker = !isPlacingTheMarker;
            marker.gameObject.SetActive(true);
        }
    }
    public void OnMarkerPerformed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            marker.gameObject.SetActive(false);
            isMarkerPlacerFirstTime = isPlacingTheMarker = false;
            marker.position = pointer.position;
        }
    }
    public void OnSubmit(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            StopAllCoroutines();
            StartCoroutine(MoveSmoothly(pointer.position));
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
    private void UpdateHorizontalArrows(float xMinLimit, float xMaxLimit)
    {
        if (virtualCamParent.position.x >= xMaxLimit) rightArrow.enabled = false;
        else rightArrow.enabled = true;

        if (virtualCamParent.position.x <= xMinLimit) leftArrow.enabled = false;
        else leftArrow.enabled = true;
    }
    private void UpdateVerticalArrows(float yMinLimit, float yMaxLimit)
    {
        if (virtualCamParent.position.y >= yMaxLimit) upArrow.enabled = false;
        else upArrow.enabled = true;

        if (virtualCamParent.position.y <= yMinLimit) downArrow.enabled = false;
        else downArrow.enabled = true;
    }
    IEnumerator MoveSmoothly(Vector3 target)
    {
        float elapsedTime = 0;
        while (elapsedTime < timeToResetCameraPosition)
        {
            virtualCamParent.position = Vector2.Lerp(virtualCamParent.position, target, elapsedTime / timeToResetCameraPosition);
            yield return new WaitForEndOfFrame();
            elapsedTime += Time.unscaledDeltaTime;
        }
        UpdateHorizontalArrows(cameraWorldBoundsMin.x, cameraWorldBoundsMax.x);
        UpdateVerticalArrows(cameraWorldBoundsMin.y, cameraWorldBoundsMax.y);
        virtualCamParent.position = target;
    }
    IEnumerator MoveAD(float x)
    {
        while (x != 0)
        {
            PlayClip();
            float xMinLimit = cameraWorldBoundsMin.x;
            float xMaxLimit = cameraWorldBoundsMax.x;
            if (isPlacingTheMarker)
            {
                marker.position += 2.5f * x * Vector3.right;
                marker.position = new Vector3(
                   Mathf.Clamp(marker.position.x, xMinLimit + 1.25f, xMaxLimit - 1.25f),
                   marker.position.y,
                   0f
                );
                yield return new WaitForSecondsRealtime(.15f);
            }
            else
            {

                virtualCamParent.position = new Vector3(
                    Mathf.Clamp(virtualCamParent.position.x + (movementSpeed * x), xMinLimit, xMaxLimit),
                    virtualCamParent.position.y,
                    0f
                );

                UpdateHorizontalArrows(xMinLimit, xMaxLimit);
                yield return new WaitForEndOfFrame();
            }

        }
    }
    IEnumerator MoveWS(float y)
    {
        while (y != 0)
        {
            PlayClip();
            float yMinLimit = cameraWorldBoundsMin.y;
            float yMaxLimit = cameraWorldBoundsMax.y;
            if (isPlacingTheMarker)
            {
                marker.position += 2.5f * y * Vector3.up;
                marker.position = new Vector3(
                   marker.position.x,
                   Mathf.Clamp(marker.position.y, yMinLimit + 1.25f, yMaxLimit - 1.25f),
                   0f
                );
                yield return new WaitForSecondsRealtime(.15f);
            }
            else
            {

                virtualCamParent.position = new Vector3(
                    virtualCamParent.position.x,
                    Mathf.Clamp(virtualCamParent.position.y + (movementSpeed * y), yMinLimit, yMaxLimit),
                    0f
                );
                UpdateVerticalArrows(yMinLimit, yMaxLimit);
                yield return new WaitForEndOfFrame();
            }

        }
    }
}