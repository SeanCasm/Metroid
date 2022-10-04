using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using MetroidDX.Data;
using MetroidDX.Events;

namespace MetroidDX.Game.Interactable
{
    public class Sensor : MonoBehaviour
    {
        public bool bossDoor;
        [SerializeField] UnityEvent openEvent, closeEvent;
        [SerializeField] WeaponHint weaponHint;
        [SerializeField] int weaponTierToUnlock;
        [SerializeField] int id;
        [SerializeField] Color blueDoorColor, lockColor;
        [SerializeField] AudioSource audioClip;
        SpriteRenderer sRen;
        private Animator _animator;
        public AudioClip clip;
        public AudioClip clip2;
        private bool isOpenedFirstTime;
        private Color originalColor;
        #region Unity Methods
        private void OnEnable()
        {
            GameEvents.instance.onBossDead += EnableDoor;
        }
        private void OnDisable()
        {
            GameEvents.instance.onBossDead -= EnableDoor;
        }
        private void Awake()
        {
            sRen = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();
            originalColor = sRen.color;
            if (GameSessionData.instance.DoorExist(id))
            {
                weaponTierToUnlock = 0;
                sRen.color = blueDoorColor;
                isOpenedFirstTime = true;
                bossDoor = false;
            }
            if (bossDoor && !GameSessionData.instance.DoorExist(id))
                LockDoor();

        }
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (!bossDoor)
            {

                IPlayerWeapon pWeapon = collision?.GetComponent<IPlayerWeapon>();
                if (pWeapon != null && pWeapon.weaponTier == weaponTierToUnlock)
                {
                    _animator.SetTrigger("Detect");
                    SetNewDoor();
                    GameEvents.instance.DoorOpened(transform.position);
                    isOpenedFirstTime = true;
                }
                else if (pWeapon != null && pWeapon.weaponTier != weaponTierToUnlock && weaponHint != null && !isOpenedFirstTime)
                {
                    weaponHint.ShowHintCanvas();
                }
            }
        }
        #endregion
        private void SetNewDoor()
        {
            if (!GameSessionData.instance.DoorExist(id))
            {
                GameSessionData.instance.AddDoor(id);
                weaponTierToUnlock = 0;
            }
        }
        public void SetNewDoorColor()
        {
            sRen.color = blueDoorColor;
        }
        public void LockDoor()
        {
            _animator.enabled = false;
            sRen.color = lockColor;
            bossDoor = true;
        }
        public void EnableDoor()
        {
            sRen.color = originalColor;
            _animator.enabled = true;
            bossDoor = false;
        }
        public void Open()
        {
            openEvent.Invoke();
            audioClip.PlayOneShot(clip, PlayerPrefs.GetFloat("SE volume"));
        }
        public void Close()
        {
            closeEvent.Invoke();
            _animator.SetTrigger("Close");
            audioClip.PlayOneShot(clip2, PlayerPrefs.GetFloat("SE volume"));
        }
    }
}
