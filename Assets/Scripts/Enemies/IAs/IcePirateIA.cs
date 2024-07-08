using MetroidDX.Events;
using UnityEngine;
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

            if (waitAfterFreeze)
            {
                base.isAttacking = false;
                CurrentSpeed = 0;
            }
        }
        void ListenForPlayerFreeze(bool isFreezed)
        {
            if (!isFreezed)
                Invoke(nameof(StartAttack), 3);
            else
            {
                pDetect.Pause = true;
                waitAfterFreeze = true;
            }
        }
        private new void LateUpdate()
        {
            Anim.SetBool("Idle", waitAfterFreeze);
            if (!waitAfterFreeze)
                base.LateUpdate();
            else
                Anim.SetBool("Attack", isAttacking && !waitAfterFreeze);
        }
        void StartAttack()
        {
            pDetect.Pause = false;
            waitAfterFreeze = false;
        }
    }
}
