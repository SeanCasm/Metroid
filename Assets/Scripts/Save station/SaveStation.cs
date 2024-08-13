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
        [SerializeField] AudioSource loadingAudioSource;
        private AudioSource audioSource;
        private Animator anim;
        private string sectorName;
        private bool isAvailable = true;
        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
            anim = GetComponent<Animator>();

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
                    isAvailable = false;
                    if (RuntimeData.recentlyLoadedGame)
                    {
                        anim.Play("Save", 0, 0);
                        StartCoroutine(OnSaveStationLoading(p));
                    }
                    else
                    {
                        audioSource.loop = false;
                        audioSource.clip = saveClip;
                        Time.timeScale = 0;
                        p.OnSave(spawn.position);
                        StartCoroutine(OnSaveStation(p));
                    }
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

            FindObjectOfType<Pause>().Disable();
            RuntimeData.instance.Position = (Vector2)p.transform.position;
            SaveSystem.SavePlayerSlot(
                p.GetComponent<PlayerInventory>(),
                p.GetComponent<PlayerHealth>(),
                FindObjectOfType<GameMapData>(),
                p.GetComponent<HandCannon>()
            );
            yield return new WaitWhile(() => audioSource.isPlaying);
            p.StopSaveAnimation();
            audioSource.clip = loopClip;
            audioSource.loop = true;
            audioSource.Play();
            anim.Play("End", 0, 0);
            anim.ResetTrigger("Start");
        }
        private IEnumerator OnSaveStationLoading(PlayerController p)
        {
            audioSource.Stop();
            anim.SetTrigger("Start");
            if (loadingAudioSource.clip != null)
                loadingAudioSource.Play();

            yield return new WaitWhile(() => loadingAudioSource.isPlaying);
            audioSource.Play();
            p.StopSaveAnimation();
            anim.Play("End", 0, 0);
            anim.ResetTrigger("Start");
        }
        #region Private methods
        void Animation_Completed()
        {
            if (RuntimeData.recentlyLoadedGame)
                return;

            MessageHandler.instance.SetMessage("Game has been saved", null, showInfoInput: false);
        }
        #endregion
    }
}