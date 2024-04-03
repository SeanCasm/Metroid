using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class IcePirateIA : PirateIA
    {
        bool waitAfterFreeze = false;
        private new void Awake()
        {
            base.Awake();
        }
        private new void Update()
        {
            if (!waitAfterFreeze)
                base.Update();
            if (Time.timeScale > 0 && pDetect.Health != null)
            {
                if (pDetect.Health.freezed && !waitAfterFreeze)
                {
                    currentSpeed = 0;
                    waitAfterFreeze = true;
                    UpdateCheck();
                }
                else if (!pDetect.Health.freezed && waitAfterFreeze)
                {
                    currentSpeed = speed;
                    waitAfterFreeze = false;
                }
            }
        }
        private new void FixedUpdate()
        {
            base.FixedUpdate();
        }
        private new void LateUpdate()
        {
            base.LateUpdate();
            anim.SetBool("Idle", waitAfterFreeze);
        }
    }
}
