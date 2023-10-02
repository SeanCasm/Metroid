using System;
using UnityEngine;
namespace MetroidDX.Player
{
    /// <summary>
    /// Handles player aim logic
    /// </summary>
    public class Aim
    {
        public AngleAim AngleAimState { get; set; } = AngleAim.None;
        public bool IsAiming => AngleAimState != AngleAim.None || aimUpDown != 0;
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
            if (AngleAimState == AngleAim.None && aimUpDown > 0)
                aimUpDown = 0;
        }
        public void AimUpWhenIdle(bool isMoving)
        {
            if (!isMoving && angleAim == 0)
                DoAimUp();
        }
        private void AngleAimUp()
        {
            if (AngleAimState != AngleAim.Down)
                DoAngleAimUp();
            else
            {
                AngleAimState = AngleAim.Both;
                angleAim = 0;
                DoAimUp();
                CheckAimUp();
            }
        }
        public void AngleAimDown()
        {
            if (AngleAimState != AngleAim.Up)
                DoAngleAimDown();
            else
            {
                AngleAimState = AngleAim.Both;
                angleAim = 0;
                DoAimUp();
                CheckAimUp();
            }
        }
        public void AngleAimDownCanceled()
        {
            switch (AngleAimState)
            {
                case AngleAim.Both:
                    AngleAimState = AngleAim.Up;
                    angleAim = 1;
                    break;
                case AngleAim.Down:
                    AngleAimState = AngleAim.None;
                    angleAim = 0;
                    break;
            }
        }
        public void AngleAimUpCanceled()
        {
            switch (AngleAimState)
            {
                case AngleAim.Both:
                    AngleAimState = AngleAim.Down;
                    angleAim = -1;
                    break;
                case AngleAim.Up:
                    AngleAimState = AngleAim.None;
                    angleAim = 0;
                    break;
            }
            aimUpDown = 0;
        }
        public void DoAngleAimDown()
        {
            aimUpDown = 0;

            if (AngleAimState == AngleAim.Up)
            {
                aimUpDown = 1;
                angleAim = 0;
                AngleAimState = AngleAim.Both;
            }
            else
            {
                AngleAimState = AngleAim.Down;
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

            if (AngleAimState == AngleAim.Down)
            {
                DoAimUp();
                angleAim = 0;
                AngleAimState = AngleAim.Both;
                return false;
            }
            else
            {
                angleAim = 1;
                AngleAimState = AngleAim.Up;
                return true;
            }
        }

    }
}