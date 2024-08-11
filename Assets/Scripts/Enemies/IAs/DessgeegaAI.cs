namespace MetroidDX.Enemies.AI
{
    public class DessgeegaAI : Jumper
    {
        private new void Update()
        {
            base.Update();
            base.JumpHandler();
        }
    }
}