using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.UI;
using MetroidDX.Events;

public class CurrentCamera : MonoBehaviour
{
    public static CurrentCamera current;
    [SerializeField] CinemachineConfiner2D CMConfiner;
    public CinemachineVirtualCamera virtualCam;
    private CinemachineBrain cinemachineBrain;
    float aux;
    CinemachineFramingTransposer framingTransposer;
    private Collider2D scenarioConfiner, hideConfiner;
    private Transform playerFollow;
    private void OnEnable()
    {
        PlayerEvents.current.onPlayerDeathStart += PlayerDeathCamera;
    }
    private void OnDisable()
    {
        PlayerEvents.current.onPlayerDeathStart -= PlayerDeathCamera;
    }
    private void Awake()
    {
        cinemachineBrain = GetComponent<CinemachineBrain>();
        current = this;
    }
    private void PlayerDeathCamera()
    {
        // CamScenarioConfiner(null);
        virtualCam.Follow = null;
    }
    public void SetPosition2CenterOfPlayer()
    {
        CinemachineComponentBase componentBase = virtualCam.GetCinemachineComponent(CinemachineCore.Stage.Body);
        if (componentBase is CinemachineFramingTransposer)
        {
            framingTransposer = componentBase as CinemachineFramingTransposer;
            aux = framingTransposer.m_DeadZoneHeight;
            framingTransposer.m_DeadZoneHeight = 0;
            StartCoroutine("SetDeadZoneHeight");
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
}