using UnityEngine;
using MetroidDX.GameInput;
using MetroidDX.Events;
using MetroidDX.Data;
using MetroidDX.Game.UI.Animations;
using MetroidDX.Game.UI;
using System.Collections;

namespace MetroidDX.Game.Scenario
{
    public class MapStation : Station
    {
        [SerializeField] string label = "terminal_1";
        private int id => transform.position.GetHashCode();
        private bool active = true;
        private new void Awake()
        {
            base.Awake();
            bool registered = RuntimeData.instance.MapTerminalIsUsed(id);
            if (registered)
                Disable();
        }
        private void Disable()
        {
            active = false;
            animator.SetBool("Activate", false);
            onActivated?.Invoke();
        }
        private new void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player") && active)
            {
                base.OnTriggerEnter2D(other);

                if (IsPreparedToInteract)
                {
                    base.EnableAnimation();
                    Invoke(nameof(Completed), 2.5f);
                }
            }
        }
        private void Animation_DisableAnimator()
        {
            animator.enabled = false;
            Disable();
        }
        public void Completed()
        {
            base.Completed("Map update completed");
            RuntimeData.instance.AddMapTerminal(id);
            Invoke(nameof(TransitionToMinimap), 1.5f);
        }
        protected override IEnumerator WaitForRefillEndCompleted()
        {
            PlayRefillEnd();
            yield return new WaitUntil(() => !audioSource.isPlaying);
            animator.SetBool("Activate", false);
        }
        private void TransitionToMinimap()
        {
            FadeAnimationCanvas.instance.StartFadeIn(
                () =>
                {
                    GameEvents.instance.MapTerminal(label);
                    Time.timeScale = 0;
                    FadeAnimationCanvas.instance.StartFadeOut();

                    PlayerControllerInput.instance.Disable();
                    Pause.current.Disable();
                    HandCannonInput.instance.Disable();
                }
            );
        }
    }
}