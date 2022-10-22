using MetroidDX.GameInput;
using UnityEngine;
using static Metroid;

public class MapInput : MonoBehaviour
{
    public static MapInput instance;
    private void Awake()
    {
        instance = this;
    }
    public void SetCallbacks(IMapActions callbacks)
    {
        BaseGameInput.current.inputClass.Map.SetCallbacks(callbacks);
        BaseGameInput.current.inputClass.Map.Disable();
    }
    public void Disable()
    {
        BaseGameInput.current.inputClass.Map.Disable();
    }
    public void Enable()
    {
        BaseGameInput.current.inputClass.Map.Enable();
    }
}