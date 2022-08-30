using MetroidDX.GameInput;
using MetroidDX.Player;
using MetroidDX.Player.Gun;
using MetroidDX.Player.Health;
using MetroidDX.Player.Inventory;
using UnityEngine;
/// <summary>
/// Useful to refer to a player script component from anywhere.
/// </summary>
public class PlayerScriptsRefs : MonoBehaviour
{
    public PlayerController playerController;
    public HandCannon handCannon;
    public PlayerInventory playerInventory;
    public PlayerHealth playerHealth;
    public SkinSwapper skinSwapper;
    public PlayerStatusBehaviour pStatus;
    public static PlayerScriptsRefs current;
    private void Awake()
    {
        current = this;
    }
    public Status GetPlayerStatus() => pStatus.status;
    public void OnSaveStation(Vector2 position)
    {
        playerController.ResetState();
        playerController.SetAnimation(14, true);
        PlayerControllerInput.instance.Disable();
        playerController.SetTransformCenter(position);
        playerController.SetConstraints(RigidbodyConstraints2D.FreezeAll);
    }
}