using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class PlayerDetector : MonoBehaviour
    {
        [SerializeField] float checkerRatio, timeout;
        [SerializeField] bool avoidGround;
        public bool Pause { get; set; }
        public bool IsDetected { get; set; }
        public GameObject Player { get; set; }
        public PlayerHealth Health { get; private set; }
        public PlayerController Controller { get; private set; }
        public ISelectableWeapon SelectableWeapon { get; private set; }
        public float Timeout { get => timeout; }
        int layerMask = 0;
        public Vector3 GetPlayerTransformCenter()
        {
            return Controller.TransformCenter;
        }
        public event System.Action OnDetection, OnOut;
        private void Start()
        {
            Controller = GameEssentials.current.playerController;
            if (avoidGround)
            {
                layerMask = 1 << LayerMask.NameToLayer("Player");
            }
            else
            {
                layerMask = (1 << LayerMask.NameToLayer("Ground")) | (1 << LayerMask.NameToLayer("Player"));
            }
        }
        private void Update()
        {
            if (!Pause && Controller != null)
            {
                if (Vector2.Distance(Controller.TransformCenter, transform.position) <= checkerRatio)
                {
                    Vector3 playerDirection = PlayerDirection(transform.position);
                    Vector3 currentPosition = transform.position;
                    var hit = Physics2D.Raycast(currentPosition, playerDirection, checkerRatio, layerMask);
                    if (hit.collider != null)
                    {
                        IsDetected = CheckForPlayerHit(hit);
                    }
                    else
                        IsDetected = false;

                    if (IsDetected)
                    {
                        if (Player == null)
                        {
                            GetPlayerComponents(hit.collider);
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
                else
                {
                    if (Player != null)
                        OnPlayerOut();
                    IsDetected = false;
                }
            }
        }
        public Vector3 PlayerDirection(Vector3 originPoint)
        {
            return (Controller.TransformCenter - originPoint).normalized;
        }
        bool CheckForPlayerHit(RaycastHit2D hit)
        {
            bool isPlayer = hit.collider.gameObject.layer == LayerMask.NameToLayer(Utilities.playerTag);
            return isPlayer;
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