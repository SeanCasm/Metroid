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
    public void EnableAndSetCallbacks(IMapActions callbacks)
    {
        BaseGameInput.inputClass.Map.SetCallbacks(callbacks);
        BaseGameInput.inputClass.Map.Enable();
    }
    public void Disable()
    {
        BaseGameInput.inputClass.Map.Disable();
    }
    public void Enable()
    {
        BaseGameInput.inputClass.Map.Enable();
    }
}