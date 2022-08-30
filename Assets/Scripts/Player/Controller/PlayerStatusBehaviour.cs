using MetroidDX.Player.Gun;
using UnityEngine;
using System;
namespace MetroidDX.Player
{
    public class PlayerStatusBehaviour : MonoBehaviour
    {
        private JumpController jumpController;
        private HandCannon handCannon;
        private void Start()
        {
            jumpController = ControllerConnector.current.jumpController;
            handCannon = ControllerConnector.current.handCannon;
        }
        public Status status { get; private set; } = Status.Normal;
        private GroundState groundState = GroundState.Stand;
        public void DoGroundState(Action onStand, Action onCrouch, Action onMorph)
        {
            switch (groundState)
            {
                case GroundState.Stand:
                    onStand();
                    break;
                case GroundState.Crouched:
                    onCrouch();
                    break;
                case GroundState.Morphball:
                    onMorph();
                    break;
            }
        }
        public void Morph(Action onMorph)
        {
            onMorph();
            jumpController.SetOnSpin(false);
        }
        public void Crouch()
        {
            handCannon.OnStand?.Invoke();
        }
        public void Stand()
        {
            handCannon.OnStand?.Invoke();
        }
        public bool isStand => groundState == GroundState.Stand;
        public bool isCrouched => groundState == GroundState.Crouched;
        public bool isMorphball => groundState == GroundState.Morphball;
        public bool isDamaged => status == Status.Damaged;
        public bool isNormal => status == Status.Normal;
        public bool isPowered => status == Status.Powered;
        public void Powered() => status = Status.Powered;
        public void Damaged() => status = Status.Damaged;
        public void Normal() => status = Status.Normal;
    }
    public enum Status
    {
        Normal = 0, Powered = 1, Damaged = 2
    }
    public enum GroundState
    {
        Crouched, Morphball, Stand
    }
}