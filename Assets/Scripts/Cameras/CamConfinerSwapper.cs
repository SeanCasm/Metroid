using UnityEngine;
public class CamConfinerSwapper : MonoBehaviour
{
    [SerializeField] Collider2D newConfiner;
    private void OnEnable()
    {
        CurrentCamera.current.CamScenarioConfiner(newConfiner);
        CurrentCamera.current.SetCinemachineDefaultTarget();
    }
}
