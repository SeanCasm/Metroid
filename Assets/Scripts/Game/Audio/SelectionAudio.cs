using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Audio
{
    public class SelectionAudio : MonoBehaviour
    {
        public static SelectionAudio current;
        [SerializeField] AudioSource audioSource;
        private void Start()
        {
            audioSource.ignoreListenerPause = true;
        }
    }
}
