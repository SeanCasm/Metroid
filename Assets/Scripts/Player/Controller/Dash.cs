namespace MetroidDX.Player.Habilities
{
    public class Dash : Jump
    {
        protected override void OnCooldownStart()
        {
            jumpController.IsDashLocked = true;
        }
        protected override void OnCooldownCompleted()
        {
            jumpController.IsDashLocked = false;
        }
    }
}