using System.Collections;
using System.Collections.Generic;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Game.UI;
using MetroidDX.GameInput;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Interactable
{

    public class SaveStation : MonoBehaviour
    {
        [SerializeField] Transform spawn;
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
                    isAvailable = false;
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
            HandCannonInput.instance.Disable();
            MessageHandler.instance.SetMessage("Game has been saved", showInfoInput: false);
            RuntimeData.instance.Position = (Vector2)spawn.position;
            SaveSystem.SavePlayerSlot(
                GameEssentials.current.playerInventory,
                GameEssentials.current.playerHealth,
                GameEssentials.current.gameMapData,
                GameEssentials.current.handCannon
            );
            yield return new WaitWhile(() => audioSource.isPlaying);
            anim.SetTrigger("End");
        }
        #region Private methods

        #endregion
    }
}