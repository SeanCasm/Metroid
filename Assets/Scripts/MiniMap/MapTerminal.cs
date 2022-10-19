using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using MetroidDX.Player.Gun;
using MetroidDX.Player;
using MetroidDX.GameInput;
using MetroidDX.Events;
using MetroidDX.Data;
using MetroidDX.Game.UI.Animations;
using MetroidDX.Game.UI;

namespace MetroidDX.Game.Scenario
{
    /// <summary>
    /// Class attached to map revealer GameObjects in scene.
    /// </summary>
    public class MapTerminal : MonoBehaviour
    {
        [SerializeField] GameObject arm, armLeft;
        [SerializeField] Animator light;
        [Tooltip("Rooms to be discovered when player use this terminal")]
        [SerializeField] string[] rooms;
        private int id;
        private bool active = true;
        private Animator animator;
        private PlayerController pContr;
        private void Awake()
        {
            animator = GetComponent<Animator>();
            bool registered = GameSessionData.instance.MapTerminalIsUsed(id);
            if (registered)
            {
                active = false;
                TurnOff();
                return;
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<HandCannon>() && active)
            {
                pContr = other.GetComponentInParent<PlayerController>();
                Player.GroundChecker groundChecker = other.GetComponentInParent<Player.GroundChecker>();
                Player.JumpController jumpC = other.GetComponentInParent<Player.JumpController>();
                if (groundChecker.isGrounded && pContr.groundState == GroundState.Stand)
                {
                    if (other.transform.position.x > transform.position.x) arm.SetActive(true);
                    else armLeft.SetActive(true);
                    pContr.ResetState();
                    PlayerControllerInput.instance.Disable();
                    GameMenuInput.instance.Disable();
                    PauseInput.instance.Disable();
                    HandCannonInput.instance.Disable();
                    UpdateMap();
                }
            }
        }
        private void UpdateMap()
        {
            animator.SetTrigger("Detected");
            light.SetTrigger("Activated");
        }
        /// <summary>
        /// Called in animation event.
        /// </summary>
        public void Completed()
        {
            MessageHandler.instance.SetMessage("Map update completed", 1f);
            GameSessionData.instance.AddMapTerminal(id);
            Invoke("TransitionToMinimap", 1f);
        }

        private void TransitionToMinimap()
        {
            FadeAnimationCanvas.instance.StartFadeIn(
                () =>
                {
                    GameEvents.instance.MapTerminal(rooms);
                    Time.timeScale = 0;
                    FadeAnimationCanvas.instance.StartFadeOut();
                    TurnOff();
                }
            );
        }
        private void TurnOff()
        {
            light.gameObject.SetActive(false);
            animator.enabled = false;
            active = false;
        }
    }
}