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
        [SerializeField] List<string> keys = new List<string>() { };
        private int id => transform.position.GetHashCode();
        private bool active = true;
        private new void Awake()
        {
            base.Awake();
            bool registered = RuntimeData.instance.MapTerminalIsUsed(id);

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

                if (groundChecker.isGrounded && pCont.GroundState == GroundState.Stand)
                {
                    base.EnableAnimation();
                    Invoke(nameof(Completed), 2.5f);
                }
            }
        }
        public void Completed()
        {
            base.Completed("Map update completed");
            RuntimeData.instance.AddMapTerminal(id);
            Invoke(nameof(TransitionToMinimap), 1.5f);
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
            animator.enabled = false;
            active = false;
        }
    }
}