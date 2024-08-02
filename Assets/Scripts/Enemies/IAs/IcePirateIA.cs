using MetroidDX.Events;
namespace MetroidDX.Enemies.AI
{
    public class IcePirateIA : PirateIA
    {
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

        void ListenForPlayerFreeze(bool isFreezed)
        {
            if (isFreezed)
            {
                isCooldownActivated = true;
                isAttacking = false;
                CurrentSpeed = 0;
            }
            else
            {
                Invoke(nameof(StartAttack), 2);
            }
        }
        private new void LateUpdate()
        {
            Anim.SetBool("Attack", isAttacking && !isChangingDirection && !isCooldownActivated);
            Anim.SetBool("Idle", (!pDetect.IsDetected && !isAttacking && !IsMoving && !isChangingDirection) || isCooldownActivated);
            Anim.SetBool("Flip", isChangingDirection);
        }
        void StartAttack()
        {
            isCooldownActivated = false;
            if (pDetect.IsDetected)
            {
                base.Attack();
            }
            else
            {
                isAttacking = false;
                CurrentSpeed = speed;
            }
        }
    }
}
