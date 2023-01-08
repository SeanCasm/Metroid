using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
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
        [SerializeField] List<string> keys = new List<string>() { };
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
                groundChecker = other.GetComponentInParent<Player.GroundChecker>();

                base.OnTriggerEnter2D(other);

                if (groundChecker.isGrounded && pCont.groundState == GroundState.Stand)
                    UpdateMap();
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
                    GameEvents.instance.MapTerminal(keys);
                    Time.timeScale = 0;
                    FadeAnimationCanvas.instance.StartFadeOut();

                    PlayerControllerInput.instance.Disable();
                    Pause.current.Disable();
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