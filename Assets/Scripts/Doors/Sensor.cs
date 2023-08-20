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
        AudioSource audioSource;
        SpriteRenderer sRen;
        protected Animator _animator;
        public AudioClip clip;
        public AudioClip clip2;
        protected bool isOpenedFirstTime, lockedByGadora;
        private int id => transform.position.GetHashCode();
        private Color originalColor;
        private string tileSide
        {
            get
            {
                if (transform.parent.localScale.x == 1 && transform.parent.localRotation.z == 0)
                    return "l";
                else if (transform.parent.localScale.x == -1 && transform.parent.localRotation.z == 0)
                    return "r";
                else if (transform.parent.localRotation.z == -90)
                    return "t";
                else if (transform.parent.localRotation.z == 90)
                    return "b";
                return "";
            }
        }
        #region Unity Methods
        protected void Start()
        {
            lockedByGadora = transform.Find("Gadora") != null;
            sRen = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();
            audioSource = GetComponent<AudioSource>();
            originalColor = sRen.color;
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
            float distance = Vector2.Distance(collision.ClosestPoint(transform.position), transform.position);
            if (distance <= .1f && pWeapon != null)
            {
                if (pWeapon.weaponTier == weaponTierToUnlock)
                    Open();
                else if (pWeapon.weaponTier != weaponTierToUnlock && weaponHint != null && !isOpenedFirstTime)
                    ShowHint();
            }
            else if (collision.CompareTag("Player") && isOpenedFirstTime)
                Open();
        }
        #endregion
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
            audioSource.PlayOneShot(clip, PlayerPrefs.GetFloat("SE volume"));
        }
        public void Close()
        {
            closeEvent.Invoke();
            _animator.SetTrigger("Close");
            audioSource.PlayOneShot(clip2, PlayerPrefs.GetFloat("SE volume"));
        }
    }
}
