using System.Collections;
using UnityEngine;
using Cinemachine;
using MetroidDX.GameInput;

public class CurrentCamera : MonoBehaviour
{
    public static CurrentCamera current;
    [SerializeField] CinemachineConfiner2D CMConfiner;
    [SerializeField] Transform player;
    public CinemachineVirtualCamera virtualCam;
    private CinemachineBrain cinemachineBrain;
    float aux;
    CinemachineFramingTransposer framingTransposer;
    private Collider2D scenarioConfiner, hideConfiner;

    private void Awake()
    {
        cinemachineBrain = GetComponent<CinemachineBrain>();
        current = this;
    }
    public void SetPosition2CenterOfPlayer()
    {
        CinemachineComponentBase componentBase = virtualCam.GetCinemachineComponent(CinemachineCore.Stage.Body);
        if (componentBase is CinemachineFramingTransposer)
        {
            framingTransposer = componentBase as CinemachineFramingTransposer;
            aux = framingTransposer.m_DeadZoneHeight;
            framingTransposer.m_DeadZoneHeight = 0;
            StartCoroutine(nameof(SetDeadZoneHeight));
        }
    }
    IEnumerator SetDeadZoneHeight()
    {
        yield return new WaitForEndOfFrame();
        framingTransposer.m_DeadZoneHeight = aux;
    }
    public void CamSlideStarted()
    {
        cinemachineBrain.enabled = false;
    }
    public void CamSlideCompleted()
    {
        cinemachineBrain.enabled = true;
    }
    public void CamScenarioConfiner(Collider2D confiner)
    {
        scenarioConfiner = confiner;
        CMConfiner.m_BoundingShape2D = scenarioConfiner;
    }
    public void BossRoomTarget(Transform newTarget)
    {
        virtualCam.m_Follow = newTarget;
        StartCoroutine(SmoothChangeFieldOfView(26, 2f));
    }
    private IEnumerator SmoothChangeFieldOfView(float targetSize, float duration)
    {
        float startSize = virtualCam.m_Lens.FieldOfView;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            virtualCam.m_Lens.FieldOfView = Mathf.Lerp(startSize, targetSize, elapsedTime / duration);

            yield return null;
        }

        virtualCam.m_Lens.FieldOfView = targetSize;
    }
    public void PlayerTarget()
    {
        virtualCam.m_Follow = player;
        StartCoroutine(SmoothChangeFieldOfView(13.7f, 2f));
    }
    public void CamHideConfiner(Collider2D confiner)
    {
        hideConfiner = confiner;
        CMConfiner.m_BoundingShape2D = hideConfiner;
    }
    public void PlayerDeathConfiner()
    {
        CMConfiner.m_BoundingShape2D = null;
    }
    public void SetDefaultConfiner()
    {
        CMConfiner.m_BoundingShape2D = scenarioConfiner;
        hideConfiner = null;
    }
    public void SetCinemachineTarget(Transform target) => virtualCam.Follow = target;
    public void SetCinemachineDefaultTarget() => virtualCam.Follow = player;
}