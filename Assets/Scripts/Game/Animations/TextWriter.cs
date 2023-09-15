
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace MetroidDX.Game.Animations
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    [RequireComponent(typeof(AudioSource))]
    public class TextWriter : MonoBehaviour
    {
        private TextMeshProUGUI textComponent;
        [TextArea(1, 12)]
        [SerializeField] string[] orderedText;
        [Tooltip("Amount of time to write a letter")]
        [SerializeField] float writingRate = .05f;
        [SerializeField] bool writeOnStart = true;
        [SerializeField] bool scaledTime;
        [SerializeField] TextMeshProUGUI nextTextMessage;
        [SerializeField] UnityEvent onWritingCompleted;
        private AudioSource audioSource;
        private bool selectPressed;
        private const float underscoreTime = .01f;
        private void Start()
        {
            textComponent = GetComponent<TextMeshProUGUI>();
            audioSource = GetComponent<AudioSource>();
            if (writeOnStart)
                if (!scaledTime)
                    StartCoroutine(nameof(Writer));
        }
        public void Continue()
        {
            selectPressed = true;
            nextTextMessage.gameObject.SetActive(false);
        }
        IEnumerator Writer()
        {
            int index = 0;
            int count = 0;
            while (count < orderedText.Length)
            {
                selectPressed = false;
                textComponent.text += "_";
                yield return new WaitForSecondsRealtime(underscoreTime);
                textComponent.text = textComponent.text.Remove(textComponent.text.Length - 1);
                textComponent.text += orderedText[count][index];
                if (audioSource.clip != null)
                    audioSource.Play();
                yield return new WaitForSecondsRealtime(writingRate - underscoreTime);
                index++;
                if (index == orderedText[count].Length)
                {
                    index = 0;
                    nextTextMessage.gameObject.SetActive(true);
                    yield return new WaitUntil(() => selectPressed);
                    textComponent.text = "";
                    count++;
                }
            }
            onWritingCompleted?.Invoke();
        }
    }
}