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
    public void CenterCameraBetweenPoints(Vector3 pointA, float waitTime = 2f)
    {
        PlayerControllerInput.instance.Disable();
        StartCoroutine(StartCenterCameraBetweenPoints(pointA, waitTime));
    }
    IEnumerator StartCenterCameraBetweenPoints(Vector3 target, float waitTime)
    {
        float elapsedTime = 0;
        Transform player = virtualCam.Follow;
        virtualCam.Follow = null;
        Vector3 initialPosition = transform.position;
        while (elapsedTime <= .5f)
        {
            virtualCam.transform.position = Vector3.Lerp(initialPosition, target, elapsedTime / .5f);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        yield return new WaitForSeconds(waitTime);
        elapsedTime = 0;
        while (elapsedTime <= .25f)
        {
            Vector3 newTarget = player.position + Vector3.forward * -10;
            virtualCam.transform.position = Vector3.Lerp(target, newTarget, elapsedTime / .25f);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        virtualCam.Follow = player;
        PlayerControllerInput.instance.Enable();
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