using UnityEngine;
using UnityEngine.Events;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Player;

namespace MetroidDX.Game.Interactable
{
    public class Sensor : MonoBehaviour, IVisibleObject
    {
        public bool bossDoor;
        [SerializeField] UnityEvent openEvent, closeEvent;
        [SerializeField] protected WeaponHint weaponHint;
        [SerializeField] protected int weaponTierToUnlock;
        [SerializeField] Color blueDoorColor, lockColor;
        [SerializeField] AudioSource audioSource;
        [SerializeField] protected Animator animator;
        [SerializeField] SpriteRenderer sRen;
        public AudioClip clip, clip2;
        protected bool isAlreadyOpened;
        protected int Id => transform.position.GetHashCode();
        private Color originalColor;

        protected string tileSide
        {
            get
            {
                float zRotation = transform.parent.eulerAngles.z;
                if (zRotation == 0)
                    return "Left";
                else if (zRotation == 180)
                    return "Right";
                else if (zRotation == -90)
                    return "Top";
                else if (zRotation == 90)
                    return "Bottom";
                return "";
            }
        }

        public bool IsVisible { get; set; }
        #region Unity Methods
        private void Awake()
        {
            originalColor = sRen.color;
        }
        void Start()
        {
            CloseAtRoomChange();

            if (RuntimeData.instance.HasElementDestroyed(Id))
            {
                weaponTierToUnlock = 0;
                sRen.color = blueDoorColor;
                isAlreadyOpened = true;
                bossDoor = false;
                GameEvents.instance.DoorOpened(transform.position, tileSide);
            }
            if (bossDoor && !RuntimeData.instance.HasElementDestroyed(Id))
                LockDoor();

        }
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (bossDoor)
                return;

            bool hasPlayerWeapon = collision.gameObject.TryGetComponent(out IPlayerWeapon pWeapon);
            if (hasPlayerWeapon)
            {
                if (pWeapon.weaponTier == weaponTierToUnlock)
                    OpenDoor();
                else if (pWeapon.weaponTier != weaponTierToUnlock && weaponHint != null && !isAlreadyOpened)
                    ShowHint();
            }
        }
        #endregion
        protected void CloseAtRoomChange()
        {
            var player = FindObjectOfType<PlayerController>();
            Vector2 playerPos = player.TransformCenter;
            float playerDis = Vector2.Distance(playerPos, transform.position);
            if (playerDis < .3f)
            {
                Close();
            }
        }
        protected void OpenDoor()
        {
            animator.SetTrigger("Detect");
            SetNewDoor();
            GameEvents.instance.DoorOpened(transform.position, tileSide);
            isAlreadyOpened = true;
        }
        protected void ShowHint()
        {
            weaponHint.ShowHintCanvas();
        }
        private void SetNewDoor()
        {
            if (!RuntimeData.instance.HasElementDestroyed(Id))
            {
                RuntimeData.instance.AddElementDestroyed(Id);
                weaponTierToUnlock = 0;
            }
        }
        public void SetNewDoorColor()
        {
            // sRen.color = blueDoorColor;
        }
        public void LockDoor()
        {
            animator.enabled = false;
            sRen.color = lockColor;
            bossDoor = true;
        }
        public void EnableDoor()
        {
            sRen.color = originalColor;
            print(originalColor);
            animator.enabled = true;
            bossDoor = false;
        }
        public void Open()
        {
            openEvent.Invoke();
            if (IsVisible)
                audioSource.PlayOneShot(clip);
        }
        void UnlockDoorAtOpenning()
        {
            sRen.color = blueDoorColor;
        }
        private void Close()
        {
            closeEvent.Invoke();
            animator.SetTrigger("Close");
            Invoke(nameof(PlayClosingAudioDelayed), .1f);
            Invoke(nameof(Closed), .5f);
        }
        void PlayClosingAudioDelayed()
        {
            if (IsVisible)
                audioSource.PlayOneShot(clip2);
        }
        void Closed()
        {
        }
        private void OnDestroy()
        {
            if (weaponHint)
                Destroy(weaponHint.gameObject);
        }
        private void OnBecameVisible()
        {
            IsVisible = true;
        }
        private void OnBecameInvisible()
        {
            IsVisible = false;
        }
    }
}
