namespace MetroidDX.Player.Habilities
{
    public class SpaceJump : Jump
    {
        protected override void OnCooldownCompleted()
        {
            jumpController.IsSpaceLocked = false;
        }
        protected override void OnCooldownStart()
        {
            jumpController.IsSpaceLocked = true;
        }
    }
}