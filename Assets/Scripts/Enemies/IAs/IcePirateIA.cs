using MetroidDX.Events;
namespace MetroidDX.Enemies.AI
{
    public class IcePirateIA : PirateIA
    {
        bool waitAfterFreeze;
        private new void OnEnable()
        {
            base.OnEnable();
            PlayerEvents.current.OnFreezed += ListenForPlayerFreeze;
        }
        private new void OnDisable()
        {
            base.OnDisable();
            PlayerEvents.current.OnFreezed -= ListenForPlayerFreeze;
        }
        private new void Update()
        {
            if (!waitAfterFreeze)
                base.Update();
        }
        void ListenForPlayerFreeze(bool isFreezed)
        {
            if (isFreezed && IsVisible)
            {
                waitAfterFreeze = true;
                isAttacking = false;
                CurrentSpeed = 0;
            }
            else if (!isFreezed)
            {
                Invoke(nameof(StartAttack), 2);
            }
        }
        private new void LateUpdate()
        {
            Anim.SetBool("Attack", isAttacking && !isChangingDirection && !waitAfterFreeze);
            Anim.SetBool("Idle", (!pDetect.IsDetected && !isAttacking && !IsMoving && !isChangingDirection) || isCooldownActivated || waitAfterFreeze);
            Anim.SetBool("Flip", isChangingDirection && !waitAfterFreeze);
        }
        void StartAttack()
        {
            if (pDetect.IsDetected)
            {
                waitAfterFreeze = false;
            }
            else
            {
                isAttacking = false;
            }
        }
    }
}
