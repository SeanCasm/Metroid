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
        private bool isAvailable = true, activated;
        private void Start()
        {
            audioSource = GetComponent<AudioSource>();
            anim = GetComponent<Animator>();
            if (RuntimeData.recentlyLoadedGame)
            {
                anim.SetTrigger("Start");
                anim.Play("Save", 0, 0);
                isAvailable = false;
                activated = true;
            }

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
                    activated = true;
                    isAvailable = false;
                    audioSource.loop = false;
                    audioSource.clip = saveClip;
                    p.OnSave(spawn.position, audioSource.clip.length);
                    StartCoroutine(OnSaveStation(p));
                }
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player") && activated)
            {
                anim.Play("End", 0, 0);
                anim.ResetTrigger("Start");
                activated = false;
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