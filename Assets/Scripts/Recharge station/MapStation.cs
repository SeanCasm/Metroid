using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
    public class MapStation : Station
    {
        [SerializeField] Animator light;
        [Tooltip("Rooms to be discovered when player use this terminal")]
        [SerializeField] string[] rooms;
        private int id => transform.position.GetHashCode();
        private bool active = true;
        private new void Awake()
        {
            base.Awake();
            bool registered = GameSessionData.instance.MapTerminalIsUsed(id);

            if (registered)
            {
                active = false;
                TurnOff();
                return;
            }
        }
        private new void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && active)
            {
                if (!groundChecker)
                    groundChecker = other.GetComponentInParent<Player.GroundChecker>();
                if (!pCont)
                    pCont = other.GetComponentInParent<PlayerController>();


                if (groundChecker.isGrounded && pCont.groundState == GroundState.Stand)
                {
                    base.OnTriggerEnter2D(other);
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
                    
                    PlayerControllerInput.instance.Disable();
                    GameMenuInput.instance.Disable();
                    PauseInput.instance.Disable();
                    HandCannonInput.instance.Disable();
                    TurnOff();
                }
            );
        }
        private void TurnOff()
        {
            base.DisableArms();
            light.gameObject.SetActive(false);
            animator.enabled = false;
            active = false;
        }
    }
}