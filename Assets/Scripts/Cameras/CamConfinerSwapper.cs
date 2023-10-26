using UnityEngine;
public class CamConfinerSwapper : MonoBehaviour
{
    [SerializeField] Collider2D newConfiner;
    [SerializeField] LockType lockCameraType = LockType.None;
    private void OnEnable()
    {
        CurrentCamera.current.CamScenarioConfiner(newConfiner);
        CurrentCamera.current.SetCinemachineDefaultTarget();
        switch (lockCameraType)
        {
            case LockType.Horizontal:
                break;
            case LockType.Vertical:
                break;

        }
    }
    public enum LockType
    {
        Horizontal, Vertical, None
    }
}
