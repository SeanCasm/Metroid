using System;
using UnityEngine;
namespace MetroidDX.Player
{
    /// <summary>
    /// Handles with all player aim logic
    /// </summary>
    public class Aim
    {
        public AngleAim aimState { get; set; } = AngleAim.None;
        public bool isAiming => aimState != AngleAim.None;
        public int aimUpDown { get; private set; }
        public int angleAim { get; private set; }
        private Action CheckAimUp;
        public Aim(Action CheckAimUp)
        {
            this.CheckAimUp = CheckAimUp;
        }
        public void StopAim() => aimUpDown = 0;
        public void DoAimUp() => aimUpDown = 1;
        public void DoAimDown()
        {
            aimUpDown = -1;
            angleAim = 0;
        }
        public void AnimStates(Animator anim, int angleId, int upDownId)
        {
            anim.SetInteger(angleId, angleAim);
            anim.SetInteger(upDownId, aimUpDown);
        }
        public void ResetAim()
        {
            aimUpDown = angleAim = 0;
        }
        public void StopAimDown()
        {
            if (aimUpDown < 0)
                aimUpDown = 0;
        }
        public void StopAimUp()
        {
            if (aimUpDown > 0)
                aimUpDown = 0;
        }
        public void HorizontalCanceled()
        {
            if (angleAim > 0) AngleAimUp();
            else if (angleAim < 0) AngleAimDown();
        }
        public void CancelAim()
        {
            if (aimState == AngleAim.None && aimUpDown > 0)
                aimUpDown = 0;
        }
        public void AimUpWhenIdle(bool isMoving)
        {
            if (!isMoving && angleAim == 0)
                DoAimUp();
        }
        private void AngleAimUp()
        {
            if (aimState != AngleAim.Down)
                DoAngleAimUp();
            else
            {
                aimState = AngleAim.Both;
                angleAim = 0;
                DoAimUp();
                CheckAimUp();
            }
        }
        public void AngleAimDown()
        {
            if (aimState != AngleAim.Up)
                DoAngleAimDown();
            else
            {
                aimState = AngleAim.Both;
                angleAim = 0;
                DoAimUp();
                CheckAimUp();
            }
        }
        public void AngleAimDownCanceled()
        {
            switch (aimState)
            {
                case AngleAim.Both:
                    aimState = AngleAim.Up;
                    angleAim = 1;
                    break;
                case AngleAim.Down:
                    aimState = AngleAim.None;
                    angleAim = 0;
                    break;
            }
        }
        public void AngleAimUpCanceled()
        {
            switch (aimState)
            {
                case AngleAim.Both:
                    aimState = AngleAim.Down;
                    angleAim = -1;
                    break;
                case AngleAim.Up:
                    aimState = AngleAim.None;
                    angleAim = 0;
                    break;
            }
            aimUpDown = 0;
        }
        public void DoAngleAimDown()
        {
            aimUpDown = 0;

            if (aimState == AngleAim.Up)
            {
                aimUpDown = 1;
                angleAim = 0;
                aimState = AngleAim.Both;
            }
            else
            {
                aimState = AngleAim.Down;
                angleAim = -1;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns>if is angle aiming up or not</returns>
        public bool DoAngleAimUp()
        {
            aimUpDown = 0;

            if (aimState == AngleAim.Down)
            {
                DoAimUp();
                angleAim = 0;
                aimState = AngleAim.Both;
                return false;
            }
            else
            {
                angleAim = 1;
                aimState = AngleAim.Up;
                return true;
            }
        }

    }
}