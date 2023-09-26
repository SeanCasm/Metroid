using UnityEngine;

namespace MetroidDX.Game.UI
{
    public class MenuHandler : MonoBehaviour
    {
        public static MenuHandler current;
        public NavigationMenu NavigationMenu { get; set; } = NavigationMenu.None;
        private AudioSource audioSource;
        private void Awake()
        {
            current = this;
            audioSource = GetComponent<AudioSource>();
        }
        public void PlayBackAudio()
        {
            audioSource.Play();
        }

    }
    public enum NavigationMenu
    {
        None, Main, Pause, Options, Audio, Video, KeyBinding, SlotsPanel, InSlot, ChooseDifficult
    }
}
