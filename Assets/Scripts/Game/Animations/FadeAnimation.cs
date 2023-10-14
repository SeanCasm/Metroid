using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MetroidDX.Game.UI.Animations
{
    public class FadeAnimation : MonoBehaviour
    {
        protected Image blackScreen;
        public bool IsFadeOutCompleted { get; set; }
        protected void Awake()
        {
            blackScreen = GetComponent<Image>();
        }
        public void StartFadeOut()
        {
            blackScreen.enabled = true;
            blackScreen.color = new Color(0, 0, 0, 1);
            StartCoroutine(FadeImage(true));
        }
        public void StartFadeOut(Action startCallback)
        {
            blackScreen.enabled = true;
            blackScreen.color = new Color(0, 0, 0, 1);
            StartCoroutine(FadeImage(true, startCallback));
        }
        public void StartFadeDeath()
        {
            blackScreen.enabled = true;
            StartCoroutine(FadeImage(false, 3f));
        }
        public void StartFadeIn()
        {
            blackScreen.enabled = true;
            StartCoroutine(FadeImage(false));
        }
        public void StartFadeIn(Action startCallback)
        {
            blackScreen.enabled = true;
            StartCoroutine(FadeImage(false, startCallback));
        }
        protected IEnumerator FadeImage(bool fadeAway, float sc = 1f)
        {
            IsFadeOutCompleted = false;
            // fade from opaque to transparent
            if (fadeAway)
            {
                // loop over sc seconds backwards
                for (float i = sc; i >= 0; i -= Time.unscaledDeltaTime)
                {
                    // set color with i as alpha
                    blackScreen.color = new Color(0, 0, 0, i);
                    yield return null;
                }
                blackScreen.color = new Color(0, 0, 0, 0);
                IsFadeOutCompleted = true;

            }
            // fade from transparent to opaque
            else
            {
                // loop over sc seconds
                for (float i = 0; i <= sc; i += Time.unscaledDeltaTime)
                {
                    // set color with i as alpha
                    blackScreen.color = new Color(0, 0, 0, i);
                    yield return null;
                }
                blackScreen.color = new Color(0, 0, 0, 1);
            }
        }
        protected IEnumerator FadeImage(bool fadeAway, Action callback)
        {
            IsFadeOutCompleted = false;
            // fade from opaque to transparent
            if (fadeAway)
            {
                // loop over 1 second backwards
                for (float i = 1; i >= 0; i -= Time.unscaledDeltaTime)
                {
                    // set color with i as alpha
                    blackScreen.color = new Color(0, 0, 0, i);
                    yield return null;
                }
                blackScreen.color = new Color(0, 0, 0, 0);
                IsFadeOutCompleted = true;
            }
            // fade from transparent to opaque
            else
            {
                // loop over 1 second
                for (float i = 0; i <= 1; i += Time.unscaledDeltaTime)
                {
                    // set color with i as alpha
                    blackScreen.color = new Color(0, 0, 0, i);
                    yield return null;
                }
                blackScreen.color = new Color(0, 0, 0, 1);
            }
            callback();
        }
    }
}