using UnityEngine;
namespace MetroidDX.Audio
{
    public class PlayTrack : MonoBehaviour
    {
        [SerializeField] AudioClip track, bossTrack;
        [SerializeField] int bossId = -1;
        private void Start()
        {
            if (bossId == -1 || Data.RuntimeData.instance.HasBoss(bossId))
                GameplayMusic.current.Play(track);
            else
                GameplayMusic.current.Play(bossTrack);
        }
        public void PlayNormalTrack()
        {
            GameplayMusic.current.Play(track);
        }
    }
}
