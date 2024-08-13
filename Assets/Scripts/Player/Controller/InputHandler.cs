using MetroidDX.Game.UI;
using MetroidDX.GameInput;
using UnityEngine;

/// <summary>
/// Attached in player GameObject
/// </summary>
public class InputHandler : MonoBehaviour
{
    [SerializeField] PlayerControllerInput controllerInput;
    [SerializeField] Pause pauseInput;
    [SerializeField] HandCannonInput cannonInput;
    /// <summary>
    /// Enables or disabled pause, player controller and handcannon inputs
    /// </summary>
    public void EnableAll(bool enable)
    {
        if (enable)
        {
            controllerInput.Enable();
            pauseInput.Enable();
            cannonInput.Enable();
        }
        else
        {
            controllerInput.Disable();
            pauseInput.Disable();
            cannonInput.Disable();
        }
    }
    /// <summary>
    /// Enables player controller and handcannon inputs
    /// </summary>
    public void EnablePlayerInputs(bool enable)
    {
        if (enable)
        {
            controllerInput.Enable();
            cannonInput.Enable();
        }
        else
        {
            controllerInput.Disable();
            cannonInput.Disable();
        }
    }
    /// <summary>
    /// Enables pause menu inputs
    /// </summary>
    public void EnablePause(bool enable)
    {
        if (enable)
        {
            pauseInput.Enable();
        }
        else
        {
            pauseInput.Disable();
        }
    }
    /// <summary>
    /// Enables handcannon input
    /// </summary>
    public void EnableHandcannon(bool enable)
    {
        if (enable)
        {
            cannonInput.Enable();
        }
        else
        {
            cannonInput.Disable();
        }
    }
    /// <summary>
    /// Enables player input
    /// </summary>
    public void EnablePlayerControllerInput(bool enable)
    {
        if (enable)
        {
            controllerInput.Enable();
        }
        else
        {
            controllerInput.Disable();
        }
    }
}
