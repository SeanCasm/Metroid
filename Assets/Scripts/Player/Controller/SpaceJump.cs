namespace MetroidDX.Player.Habilities
{
    public class SpaceJump : JumpCooldown
    {
        protected override void OnCountUpdate()
        {
            if (count > 0)
                jumpController.IsSpaceLocked = false;
        }
        protected override void OnMinimumCount()
        {
            jumpController.IsSpaceLocked = true;
        }
    }
}