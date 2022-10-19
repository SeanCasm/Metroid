using System.Collections;
using System.Collections.Generic;
using MetroidDX.Events;
using UnityEngine;
namespace MetroidDX.Audio
{
    public class PlayTrack : MonoBehaviour
    {
        [SerializeField] AudioClip track;
        private void Start()
        {
            GlobalMusic.current.Play(track);
        }
    }
}
