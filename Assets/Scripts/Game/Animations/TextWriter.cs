
using System.Collections;
using System.Drawing.Text;
using MetroidDX.Game.UI;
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
        [Range(0, 10)]
        [SerializeField] bool scaledTime;
        [SerializeField] InputTextUpdater nextTextMessage;
        [SerializeField] UnityEvent onWritingCompleted;
        private AudioSource audioSource;
        private TextState textState = TextState.Writing;
        private const float underscoreTime = .01f;
        private void Start()
        {
            textComponent = GetComponent<TextMeshProUGUI>();
            audioSource = GetComponent<AudioSource>();
            nextTextMessage.UpdateCustomMessageForSelect("Skip");
            if (writeOnStart)
                if (!scaledTime)
                    StartCoroutine(nameof(Writer));
        }
        public void Continue()
        {
            if (textState == TextState.Writing)
                SkipTextWriter();
            else if (textState == TextState.Stopped)
                NextText();
        }
        private void SkipTextWriter()
        {
            textState = TextState.Stopped;
        }
        private void NextText()
        {
            textState = TextState.Writing;
        }
        IEnumerator Writer()
        {
            int index = 0;
            int count = 0;
            if (audioSource.clip != null)
                audioSource.Play();
            while (count < orderedText.Length)
            {
                textComponent.text += "_";
                yield return new WaitForSecondsRealtime(underscoreTime);
                textComponent.text = textComponent.text.Remove(textComponent.text.Length - 1);
                textComponent.text += orderedText[count][index];

                yield return new WaitForSecondsRealtime(writingRate - underscoreTime);
                index++;
                switch (textState)
                {
                    case TextState.Stopped:
                        audioSource.Stop();
                        textComponent.text = orderedText[count];
                        BeforeNextText();
                        yield return new WaitUntil(() => textState == TextState.Writing);
                        AfterNextText();
                        break;
                    case TextState.Writing:
                        if (!audioSource.isPlaying)
                            audioSource.Play();
                        if (index == orderedText[count].Length)
                        {
                            BeforeNextText();
                            audioSource.Stop();
                            yield return new WaitUntil(() => textState == TextState.Writing);
                            AfterNextText();
                        }
                        break;
                }
                void BeforeNextText()
                {
                    index = 0;
                    textState = TextState.Stopped;
                }
                void AfterNextText()
                {
                    textState = TextState.Writing;
                    textComponent.text = "";
                    count++;
                }
            }
            onWritingCompleted?.Invoke();
        }
        private enum TextState
        {
            Writing, Stopped
        }
    }
}