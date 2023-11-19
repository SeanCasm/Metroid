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
        [SerializeField] protected WeaponHint weaponHint;
        [SerializeField] protected int weaponTierToUnlock;
        [SerializeField] Color blueDoorColor, lockColor;
        [SerializeField] AudioSource audioSource;
        [SerializeField] Warp doorWarp;
        SpriteRenderer sRen;
        protected Animator _animator;
        public AudioClip clip;
        public AudioClip clip2;
        protected bool isOpenedFirstTime, lockedByGadora;
        private int id => transform.position.GetHashCode();
        private Color originalColor;
        private bool isClosing;
        private string tileSide
        {
            get
            {
                if (transform.parent.localScale.x == 1 && transform.parent.localRotation.z == 0)
                    return "Left";
                else if (transform.parent.localScale.x == -1 && transform.parent.localRotation.z == 0)
                    return "Right";
                else if (transform.parent.localRotation.z == -90)
                    return "Top";
                else if (transform.parent.localRotation.z == 90)
                    return "Bottom";
                return "";
            }
        }
        #region Unity Methods
        protected void Start()
        {
            lockedByGadora = transform.Find("Gadora") != null;
            sRen = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();
            originalColor = sRen.color;
            CheckIfIsHorizontal();
            CloseAtRoomChange();

            if (RuntimeData.instance.DoorExist(id))
            {
                weaponTierToUnlock = 0;
                sRen.color = blueDoorColor;
                isOpenedFirstTime = true;
                bossDoor = false;
                GameEvents.instance.DoorOpened(transform.position, tileSide);
            }
            if (bossDoor && !RuntimeData.instance.DoorExist(id))
                LockDoor();

        }
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (bossDoor)
                return;

            IPlayerWeapon pWeapon = collision?.GetComponent<IPlayerWeapon>();
            if (pWeapon != null)
            {
                if (pWeapon.weaponTier == weaponTierToUnlock)
                    OpenDoor();
                else if (pWeapon.weaponTier != weaponTierToUnlock && weaponHint != null && !isOpenedFirstTime)
                    ShowHint();
            }
        }
        #endregion
        private void CheckIfIsHorizontal()
        {
            if (transform.parent.localScale.x == 1 && transform.parent.localRotation.z == 0)
                doorWarp.IsHorizontal = true;
            else if (transform.parent.localScale.x == -1 && transform.parent.localRotation.z == 0)
                doorWarp.IsHorizontal = true;
            else if (transform.parent.localRotation.z == -90)
                doorWarp.IsHorizontal = false;
            else if (transform.parent.localRotation.z == 90)
                doorWarp.IsHorizontal = false;
        }
        protected void CloseAtRoomChange()
        {
            Vector2 playerPos = GameEssentials.current.playerController.TransformCenter;
            float playerDis = Vector2.Distance(playerPos, transform.position);
            if (playerDis < 1)
                Close();
        }
        protected void OpenDoor()
        {
            _animator.SetTrigger("Detect");
            SetNewDoor();
            GameEvents.instance.DoorOpened(transform.position, tileSide);
            isOpenedFirstTime = true;
        }
        protected void ShowHint()
        {
            weaponHint.ShowHintCanvas();
        }
        private void SetNewDoor()
        {
            if (!RuntimeData.instance.DoorExist(id))
            {
                RuntimeData.instance.AddDoor(id);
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
            audioSource.PlayOneShot(clip);
        }
        private void Close()
        {
            isClosing = true;
            closeEvent.Invoke();
            _animator.SetTrigger("Close");
            Invoke(nameof(PlayClosingAudioDelayed), .1f);
            Invoke(nameof(Closed), .5f);
        }
        void PlayClosingAudioDelayed()
        {
            audioSource.PlayOneShot(clip2);
        }
        void Closed()
        {
            isClosing = false;
        }
    }
}
