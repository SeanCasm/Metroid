using System.Collections;
using MetroidDX.Data;
using MetroidDX.Game.Map;
using MetroidDX.Game.UI;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{

    public class SaveStation : MonoBehaviour
    {
        [SerializeField] Transform spawn;
        [SerializeField] AudioClip saveClip, loopClip;
        private AudioSource audioSource;
        private Animator anim;
        private string sectorName;
        private bool isAvailable = true;
        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
            anim = GetComponent<Animator>();
            if (RuntimeData.recentlyLoadedGame)
                isAvailable = false;

            sectorName = transform.parent.name;
            if (sectorName.EndsWith("(Clone)"))
                sectorName = sectorName.Split("(")[0];
        }

        void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Player") && isAvailable)
            {
                PlayerController p = col.GetComponentInParent<PlayerController>();
                if (!p.IsMorphballed)
                {
                    Time.timeScale = 0;
                    isAvailable = false;
                    audioSource.loop = false;
                    audioSource.clip = saveClip;
                    p.OnSave(spawn.position, audioSource.clip.length);
                    StartCoroutine(OnSaveStation(p));
                }
            }
        }
        private void OnDestroy()
        {
            RuntimeData.recentlyLoadedGame = false;
        }
        private IEnumerator OnSaveStation(PlayerController p)
        {
            anim.SetTrigger("Start");
            if (audioSource.clip != null)
                audioSource.Play();
            Pause.current.Disable();
            RuntimeData.instance.Position = (Vector2)spawn.position;
            SaveSystem.SavePlayerSlot(
                p.GetComponent<PlayerInventory>(),
                p.GetComponent<PlayerHealth>(),
                FindObjectOfType<GameMapData>(),
                p.GetComponent<HandCannon>()
            );
            yield return new WaitWhile(() => audioSource.isPlaying);
            audioSource.clip = loopClip;
            audioSource.loop = true;
            audioSource.Play();
            anim.SetTrigger("End");
        }
        #region Private methods
        void Animation_Completed()
        {
            MessageHandler.instance.SetMessage("Game has been saved", null, showInfoInput: false);
        }
        #endregion
    }
}