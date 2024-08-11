using UnityEngine;
using UnityEngine.Events;

public class ChangeVirtualCameraFollow : MonoBehaviour
{
    [SerializeField] UnityEvent stopFollow, startFollow;
    public void StopFollow()
    {
        stopFollow?.Invoke();
    }
    public void StartFollow()
    {
        startFollow?.Invoke();
    }
}
