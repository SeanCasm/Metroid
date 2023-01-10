using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace MetroidDX.Audio
{
    public class PlayTrack : MonoBehaviour
    {
        [SerializeField] AudioClip track, bossTrack;
        [SerializeField] int bossId = -1;
        private void Start()
        {
            if (bossId == -1 || Data.GameSessionData.instance.HasBoss(bossId))
                GlobalMusic.current.Play(track);
            else
                GlobalMusic.current.Play(bossTrack);
        }
        public void PlayNormalTrack()
        {
            GlobalMusic.current.Play(track);
        }
    }
}
