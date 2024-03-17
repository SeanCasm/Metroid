using UnityEngine;
using UnityEngine.Events;
using MetroidDX.Data;
using MetroidDX.Events;
using MetroidDX.Player;

namespace MetroidDX.Game.Interactable
{
    public class Sensor : MonoBehaviour
    {
        public bool bossDoor;
        [SerializeField] UnityEvent openEvent, closeEvent;
        [SerializeField] protected WeaponHint weaponHint;
        [SerializeField] RectTransform hintCanvasRect;
        [SerializeField] protected int weaponTierToUnlock;
        [SerializeField] Color blueDoorColor, lockColor;
        [SerializeField] AudioSource audioSource;
        SpriteRenderer sRen;
        protected Animator _animator;
        public AudioClip clip, clip2;
        protected bool isAlreadyOpened, isLockedByGadora;
        private int Id => transform.position.GetHashCode();
        private Color originalColor;

        private string tileSide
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
        #region Unity Methods
        protected void Start()
        {
            isLockedByGadora = transform.Find("Gadora") != null;
            sRen = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>();
            originalColor = sRen.color;
            CloseAtRoomChange();

            if (RuntimeData.instance.DoorExist(Id))
            {
                weaponTierToUnlock = 0;
                sRen.color = blueDoorColor;
                isAlreadyOpened = true;
                bossDoor = false;
                GameEvents.instance.DoorOpened(transform.position, tileSide);
            }
            if (bossDoor && !RuntimeData.instance.DoorExist(Id))
                LockDoor();

            ConfigHintCanvas();
        }
        void OnTriggerEnter2D(Collider2D collision)
        {
            if (bossDoor)
                return;

            bool hasPlayerWeapon = collision.TryGetComponent(out IPlayerWeapon pWeapon);
            if (hasPlayerWeapon)
            {
                if (pWeapon.weaponTier == weaponTierToUnlock)
                    OpenDoor();
                else if (pWeapon.weaponTier != weaponTierToUnlock && weaponHint != null && !isAlreadyOpened)
                    ShowHint();
            }
        }
        #endregion
        private void ConfigHintCanvas()
        {
            if (weaponHint == null)
                return;

            if (tileSide == "Right")
            {
                Vector2 anchoredPosition = hintCanvasRect.anchoredPosition;
                hintCanvasRect.anchoredPosition = new(anchoredPosition.x, anchoredPosition.y * -1);
                hintCanvasRect.Rotate(Vector3.forward * 180);
            }
        }
        protected void CloseAtRoomChange()
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            Vector2 playerPos = player.GetComponent<PlayerController>().TransformCenter;
            float playerDis = Vector2.Distance(playerPos, transform.position);
            if (playerDis < 1)
            {
                Close();
            }
        }
        protected void OpenDoor()
        {
            _animator.SetTrigger("Detect");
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
            if (!RuntimeData.instance.DoorExist(Id))
            {
                RuntimeData.instance.AddDoor(Id);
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
        }
    }
}
