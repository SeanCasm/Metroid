using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class PlayerDetector : MonoBehaviour
    {
        [SerializeField] float checkerRatio, timeout;
        [SerializeField] LayerMask groundLayer, playerLayer;
        public bool Pause { get; set; }
        public bool IsDetected { get; set; }
        public float CheckRatio => checkerRatio;
        public GameObject Player { get; set; }
        public PlayerHealth Health { get; private set; }
        public PlayerController Controller { get; private set; }
        public ISelectableWeapon SelectableWeapon { get; private set; }
        public float Timeout { get => timeout; }
        public LayerMask PlayerLayerMask => playerLayer;
        public Vector3 GetPlayerTransformCenter()
        {
            return Controller.TransformCenter;
        }
        public event System.Action OnDetection, OnOut;
        private void Start()
        {
            Controller = GameEssentials.current.playerController;
        }
        private void Update()
        {
            if (!Pause)
            {
                Vector3 playerDirection = PlayerDirection(transform.position);
                float playerDistance = 0;
                float groundDistance = 0;
                Vector3 currentPosition = transform.position;
                var groundHit = Physics2D.Raycast(currentPosition, playerDirection, checkerRatio, groundLayer);
                var playerHit = Physics2D.Raycast(currentPosition, playerDirection, checkerRatio, playerLayer);

                if (playerHit.collider)
                    playerDistance = Vector2.Distance(playerHit.point, currentPosition);
                if (groundHit.collider)
                    groundDistance = Vector2.Distance(groundHit.point, currentPosition);

                if (groundHit.collider != null && playerHit.collider != null && playerDistance < groundDistance)
                    IsDetected = true;
                else if (groundHit.collider == null && playerHit.collider != null)
                    IsDetected = true;
                else
                    IsDetected = false;

                if (IsDetected)
                {
                    if (Player == null)
                    {
                        GetPlayerComponents(playerHit.collider);
                        OnDetection?.Invoke();
                    }
                    Debug.DrawRay(currentPosition, playerDirection * checkerRatio, Color.green);
                }
                else
                {
                    Debug.DrawRay(currentPosition, playerDirection * checkerRatio, Color.red);

                    if (Player != null)
                        OnPlayerOut();
                }
            }
        }
        public Vector3 PlayerDirection(Vector3 originPoint)
        {
            return (Controller.TransformCenter - originPoint).normalized;
        }
        void GetPlayerComponents(Collider2D playerBox)
        {
            Player = Controller.gameObject;
            SelectableWeapon = playerBox.GetComponentInParent<ISelectableWeapon>();
            Health = playerBox.GetComponentInParent<PlayerHealth>();
        }
        void OnPlayerOut()
        {
            OnOut?.Invoke();
            SelectableWeapon = null;
            Health = null;
            Player = null;
        }
    }
}