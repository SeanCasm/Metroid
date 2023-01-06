using System;
using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.InputSystem;
namespace MetroidDX.GameInput
{

    public class PlayerControllerInput : MonoBehaviour
    {
        public static PlayerControllerInput instance;
        InputActionMap playerActions;
        PlayerController playerController;
        private Dictionary<byte, Action> canceledUnscaledActions = new Dictionary<byte, Action>();
        private void Awake()
        {
            instance = this;
            playerActions = BaseGameInput.current.GetActionMap("Player");
        }
        private void OnDisable()
        {
            playerActions.FindAction("Horizontal").started -= playerController.OnHorizontalStart;
            playerActions.FindAction("Horizontal").canceled -= playerController.OnHorizontalCancel;
            playerActions.FindAction("Vertical").started -= playerController.OnVerticalStart;
            playerActions.FindAction("Vertical").canceled -= playerController.OnVerticalCancel;
            playerActions.FindAction("Morphball").started -= playerController.OnMorphball;
            playerActions.FindAction("Run").started -= playerController.OnRun;
            playerActions.FindAction("Jump").started -= playerController.OnJumpStart;
            playerActions.FindAction("Jump").canceled -= playerController.OnJumpCancel;
            playerActions.FindAction("AngleAimUp").started -= playerController.OnAngleAimUpStart;
            playerActions.FindAction("AngleAimUp").canceled -= playerController.OnAngleAimUpCancel;
            playerActions.FindAction("AngleAimDown").started -= playerController.OnAngleAimDownStart;
            playerActions.FindAction("AngleAimDown").canceled -= playerController.OnAngleAimDownCancel;
            playerActions.FindAction("MoonWalk").started -= playerController.OnMoonWalkStart;
            playerActions.FindAction("MoonWalk").canceled -= playerController.OnMoonWalkCancel;
        }
        public void AddToUnscaledActions(byte id, Action action)
        {
            canceledUnscaledActions[id] = action;
        }
        public void InvokeUnscaledActions()
        {
            foreach (KeyValuePair<byte, Action> e in canceledUnscaledActions)
                e.Value.Invoke();

            canceledUnscaledActions.Clear();
        }
        public void EnableAndSetCallbacks(PlayerController playerController)
        {
            this.playerController = playerController;
            playerActions.FindAction("Horizontal").started += playerController.OnHorizontalStart;
            playerActions.FindAction("Horizontal").canceled += playerController.OnHorizontalCancel;
            playerActions.FindAction("Vertical").started += playerController.OnVerticalStart;
            playerActions.FindAction("Vertical").canceled += playerController.OnVerticalCancel;
            playerActions.FindAction("Morphball").started += playerController.OnMorphball;
            playerActions.FindAction("Run").started += playerController.OnRun;
            playerActions.FindAction("Jump").started += playerController.OnJumpStart;
            playerActions.FindAction("Jump").canceled += playerController.OnJumpCancel;
            playerActions.FindAction("AngleAimUp").started += playerController.OnAngleAimUpStart;
            playerActions.FindAction("AngleAimUp").canceled += playerController.OnAngleAimUpCancel;
            playerActions.FindAction("AngleAimDown").started += playerController.OnAngleAimDownStart;
            playerActions.FindAction("AngleAimDown").canceled += playerController.OnAngleAimDownCancel;
            playerActions.FindAction("MoonWalk").started += playerController.OnMoonWalkStart;
            playerActions.FindAction("MoonWalk").canceled += playerController.OnMoonWalkCancel;
            playerActions.Enable();
        }
        public void Enable()
        {
            playerActions.Enable();
        }
        public void SetActiveJump(bool enabled)
        {
            if (enabled) playerActions.FindAction("Jump").Enable();
            else playerActions.FindAction("Jump").Disable();
        }
        public void SetActiveHorizontal(bool enabled)
        {
            if (enabled) playerActions.FindAction("Horizontal").Enable();
            else playerActions.FindAction("Horizontal").Disable();
        }
        public void Disable()
        {
            playerActions.Disable();
        }
    }
}
