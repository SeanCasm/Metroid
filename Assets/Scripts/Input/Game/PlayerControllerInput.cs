using System;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;
using UnityEngine.InputSystem;
namespace MetroidDX.GameInput
{

    public class PlayerControllerInput : MonoBehaviour
    {
        public static PlayerControllerInput instance;
        JumpController jumpController;
        InputActionMap playerActions;
        PlayerController playerController;
        LookAroundController lookController;
        private Dictionary<byte, Action> canceledUnscaledActions = new();
        private void Awake()
        {
            instance = this;
            playerController = GameEssentials.current.playerController;
            jumpController = GameEssentials.current.playerController.GetComponent<JumpController>();
            lookController = playerController.GetComponent<LookAroundController>();
            playerActions = BaseGameInput.current.GetActionMap("Player");
        }
        private void OnEnable()
        {
            playerActions.FindAction("Horizontal").started += playerController.OnHorizontalStart;
            playerActions.FindAction("Horizontal").canceled += playerController.OnHorizontalCancel;
            playerActions.FindAction("Vertical").started += playerController.OnVerticalStart;
            playerActions.FindAction("Vertical").canceled += playerController.OnVerticalCancel;
            playerActions.FindAction("Morphball").started += playerController.OnMorphball;
            playerActions.FindAction("Run").started += playerController.OnRun;
            playerActions.FindAction("Run").canceled += playerController.OnRunCanceled;
            playerActions.FindAction("Jump").started += jumpController.OnJumpStart;
            playerActions.FindAction("Jump").canceled += jumpController.OnJumpCancel;
            playerActions.FindAction("AngleAimUp").performed += playerController.OnAngleAimUpStart;
            playerActions.FindAction("AngleAimUp").canceled += playerController.OnAngleAimUpCancel;
            playerActions.FindAction("AngleAimDown").performed += playerController.OnAngleAimDownStart;
            playerActions.FindAction("AngleAimDown").canceled += playerController.OnAngleAimDownCancel;
            playerActions.FindAction("MoonWalk").started += playerController.OnMoonWalkStart;
            playerActions.FindAction("MoonWalk").canceled += playerController.OnMoonWalkCancel;
            playerActions.FindAction("StartLook").performed += lookController.OnStartLookPerformed;
            playerActions.FindAction("StartLook").canceled += lookController.OnStartLookCanceled;
            playerActions.FindAction("LookAround").started += lookController.OnLookAroundStarted;
            playerActions.FindAction("LookAround").canceled += lookController.OnLookAroundCanceled;
            playerActions.Enable();
        }
        private void OnDisable()
        {
            playerActions.FindAction("Horizontal").started -= playerController.OnHorizontalStart;
            playerActions.FindAction("Horizontal").canceled -= playerController.OnHorizontalCancel;
            playerActions.FindAction("Vertical").started -= playerController.OnVerticalStart;
            playerActions.FindAction("Vertical").canceled -= playerController.OnVerticalCancel;
            playerActions.FindAction("Morphball").started -= playerController.OnMorphball;
            playerActions.FindAction("Run").started -= playerController.OnRun;
            playerActions.FindAction("Run").canceled -= playerController.OnRunCanceled;
            playerActions.FindAction("Jump").started -= jumpController.OnJumpStart;
            playerActions.FindAction("Jump").canceled -= jumpController.OnJumpCancel;
            playerActions.FindAction("AngleAimUp").started -= playerController.OnAngleAimUpStart;
            playerActions.FindAction("AngleAimUp").canceled -= playerController.OnAngleAimUpCancel;
            playerActions.FindAction("AngleAimDown").started -= playerController.OnAngleAimDownStart;
            playerActions.FindAction("AngleAimDown").canceled -= playerController.OnAngleAimDownCancel;
            playerActions.FindAction("MoonWalk").started -= playerController.OnMoonWalkStart;
            playerActions.FindAction("MoonWalk").canceled -= playerController.OnMoonWalkCancel;
            playerActions.FindAction("StartLook").performed -= lookController.OnStartLookPerformed;
            playerActions.FindAction("StartLook").canceled -= lookController.OnLookAroundCanceled;
            playerActions.FindAction("LookAround").started += lookController.OnLookAroundStarted;
            playerActions.FindAction("LookAround").canceled += lookController.OnLookAroundCanceled;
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
        public void DisableMovementOnLookAround()
        {
            playerActions.FindAction("Horizontal").Disable();
            playerActions.FindAction("Vertical").Disable();
        }
        public void EnableMovementOnLookAround()
        {
            playerActions.FindAction("Horizontal").Enable();
            playerActions.FindAction("Vertical").Enable();
        }
    }
}
