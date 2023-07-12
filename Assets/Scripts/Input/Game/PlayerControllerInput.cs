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
        PlayerRunning playerRunning;
        JumpController jumpController;
        InputActionMap playerActions;
        PlayerController playerController;
        private Dictionary<byte, Action> canceledUnscaledActions = new Dictionary<byte, Action>();
        private void Awake()
        {
            instance = this;
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            playerRunning = player.GetComponent<PlayerRunning>();
            playerController = player.GetComponent<PlayerController>();
            jumpController = player.GetComponent<JumpController>();
            playerActions = BaseGameInput.current.GetActionMap("Player");
        }
        private void OnEnable()
        {
            playerActions.FindAction("Horizontal").started += playerController.OnHorizontalStart;
            playerActions.FindAction("Horizontal").canceled += playerController.OnHorizontalCancel;
            playerActions.FindAction("Vertical").started += playerController.OnVerticalStart;
            playerActions.FindAction("Vertical").canceled += playerController.OnVerticalCancel;
            playerActions.FindAction("Morphball").started += playerController.OnMorphball;
            playerActions.FindAction("Run").started += playerRunning.OnRun;
            playerActions.FindAction("Jump").started += jumpController.OnJumpStart;
            playerActions.FindAction("Jump").canceled += jumpController.OnJumpCancel;
            playerActions.FindAction("AngleAimUp").started += playerController.OnAngleAimUpStart;
            playerActions.FindAction("AngleAimUp").canceled += playerController.OnAngleAimUpCancel;
            playerActions.FindAction("AngleAimDown").started += playerController.OnAngleAimDownStart;
            playerActions.FindAction("AngleAimDown").canceled += playerController.OnAngleAimDownCancel;
            playerActions.FindAction("MoonWalk").started += playerController.OnMoonWalkStart;
            playerActions.FindAction("MoonWalk").canceled += playerController.OnMoonWalkCancel;
            playerActions.Enable();
        }
        private void OnDisable()
        {
            playerActions.FindAction("Horizontal").started -= playerController.OnHorizontalStart;
            playerActions.FindAction("Horizontal").canceled -= playerController.OnHorizontalCancel;
            playerActions.FindAction("Vertical").started -= playerController.OnVerticalStart;
            playerActions.FindAction("Vertical").canceled -= playerController.OnVerticalCancel;
            playerActions.FindAction("Morphball").started -= playerController.OnMorphball;
            playerActions.FindAction("Run").started -= playerRunning.OnRun;
            playerActions.FindAction("Jump").started -= jumpController.OnJumpStart;
            playerActions.FindAction("Jump").canceled -= jumpController.OnJumpCancel;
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
