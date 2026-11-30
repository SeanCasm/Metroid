using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MetroidDX.Game.UI
{
    /// <summary>
    /// Application.Quit() does nothing in a browser, so on WebGL every button wired to a quit
    /// method (Quit.QuitGame, Pause.QuitGame, Retry.Quit) is hidden when a scene loads.
    /// Explicit navigation of the neighbouring buttons is re-linked so gamepad/keyboard
    /// navigation skips the hidden button instead of getting stuck.
    /// </summary>
    public static class WebGLQuitButtonHider
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Init()
        {
            SceneManager.sceneLoaded += (_, _) => HideQuitButtons();
        }
#endif

        public static void HideQuitButtons()
        {
            Selectable[] selectables = Object.FindObjectsByType<Selectable>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            List<Selectable> hidden = new();

            foreach (Selectable selectable in selectables)
            {
                if (selectable is Button button && button.gameObject.activeSelf && IsQuitButton(button))
                    hidden.Add(button);
            }
            if (hidden.Count == 0) return;

            foreach (Selectable quit in hidden)
            {
                Relink(quit, selectables);
                quit.gameObject.SetActive(false);
            }
            FixSelection(hidden);
        }

        private static bool IsQuitButton(Button button)
        {
            Button.ButtonClickedEvent onClick = button.onClick;
            for (int i = 0; i < onClick.GetPersistentEventCount(); i++)
            {
                string method = onClick.GetPersistentMethodName(i);
                if (method != "QuitGame" && method != "Quit") continue;

                Object target = onClick.GetPersistentTarget(i);
                if (target == null || target is global::Quit || target is Pause || target is Retry)
                    return true;
            }
            return false;
        }

        /// <summary>Makes every explicit link that pointed at <paramref name="quit"/> point past it.</summary>
        private static void Relink(Selectable quit, Selectable[] selectables)
        {
            Navigation quitNav = quit.navigation;
            foreach (Selectable other in selectables)
            {
                if (other == quit) continue;
                Navigation nav = other.navigation;
                if (nav.mode != Navigation.Mode.Explicit) continue;

                bool changed = false;
                if (nav.selectOnUp == quit) { nav.selectOnUp = Skip(quitNav.selectOnUp, other); changed = true; }
                if (nav.selectOnDown == quit) { nav.selectOnDown = Skip(quitNav.selectOnDown, other); changed = true; }
                if (nav.selectOnLeft == quit) { nav.selectOnLeft = Skip(quitNav.selectOnLeft, other); changed = true; }
                if (nav.selectOnRight == quit) { nav.selectOnRight = Skip(quitNav.selectOnRight, other); changed = true; }
                if (changed) other.navigation = nav;
            }
        }

        private static Selectable Skip(Selectable next, Selectable self) => next == self ? null : next;

        private static void FixSelection(List<Selectable> hidden)
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null) return;

            foreach (Selectable quit in hidden)
            {
                GameObject replacement = FindReplacement(quit);
                if (eventSystem.firstSelectedGameObject == quit.gameObject)
                    eventSystem.firstSelectedGameObject = replacement;
                if (eventSystem.currentSelectedGameObject == quit.gameObject)
                    eventSystem.SetSelectedGameObject(replacement);
            }
        }

        private static GameObject FindReplacement(Selectable quit)
        {
            Navigation nav = quit.navigation;
            Selectable candidate = nav.selectOnUp ? nav.selectOnUp : nav.selectOnDown;
            if (candidate) return candidate.gameObject;

            Transform parent = quit.transform.parent;
            if (parent == null) return null;
            Selectable sibling = parent.GetComponentInChildren<Selectable>(false);
            return sibling ? sibling.gameObject : null;
        }
    }
}
