using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Enemies.AI
{
    public class IcePirateIA : PirateIA
    {
        bool playerIsFreezed, waitAfterFreeze;
        private new void Awake()
        {
            base.Awake();
        }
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
            if (Time.timeScale > 0 && pDetect.IsDetected)
            {
                if (!playerIsFreezed && !waitAfterFreeze)
                {
                    CurrentSpeed = 0;
                    waitAfterFreeze = true;
                    UpdateCheck();
                }
                else if (!playerIsFreezed && waitAfterFreeze)
                {
                    CurrentSpeed = speed;
                    waitAfterFreeze = false;
                }
            }
        }
        void ListenForPlayerFreeze(bool isFreezed)
        {
            playerIsFreezed = isFreezed;
        }
        private new void FixedUpdate()
        {
            base.FixedUpdate();
        }
        private new void LateUpdate()
        {
            Anim.SetBool("Idle", playerIsFreezed && waitAfterFreeze);
            if (!waitAfterFreeze)
                base.LateUpdate();
        }
    }
}
