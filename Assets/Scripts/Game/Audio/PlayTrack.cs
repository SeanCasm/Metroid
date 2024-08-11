using MetroidDX.Enemies;
using UnityEngine;
namespace MetroidDX.Audio
{
    public class PlayTrack : MonoBehaviour
    {
        [SerializeField] AudioClip track;
        private void Start()
        {
            var bossComponent = FindObjectOfType<Boss>();
            if (bossComponent != null)
            {
                int id = bossComponent.id;
                if (Data.RuntimeData.instance.HasElementDestroyed(id))
                    PlayNormalTrack();
                else
                    GameplayMusic.current.PlayBossTrack();
            }
            else
            {
                PlayNormalTrack();
            }
        }
        public void PlayNormalTrack()
        {
            GameplayMusic.current.Play(track);
        }
    }
}
