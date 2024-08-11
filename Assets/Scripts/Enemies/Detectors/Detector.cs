using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Enemies
{
    public class Detector : MonoBehaviour
    {

        public bool Pause { get; set; }
        public bool IsDetected { get; set; }
        public GameObject Player { get; set; }
        public PlayerHealth Health { get; private set; }
        public PlayerController Controller { get; private set; }
        public Vector2 GetPlayerDirection()
        {
            return (GetPlayerTransformCenter() - transform.position).normalized;
        }
        public Vector3 GetPlayerTransformCenter()
        {
            return Controller.TransformCenter;
        }
        public event System.Action OnDetection, OnOut;
        protected int layerMask = 0;
        protected void Start()
        {
            Controller = FindObjectOfType<PlayerController>();
        }
        public Vector3 PlayerDirection(Vector3 originPoint)
        {
            return (Controller.TransformCenter - originPoint).normalized;
        }
        protected bool CheckForPlayerHit(RaycastHit2D hit)
        {
            bool isPlayer = hit.collider.gameObject.layer == LayerMask.NameToLayer(Utilities.playerTag);
            return isPlayer;
        }
        protected void PlayerDetectedTrigger(Collider2D collider)
        {
            if (Player == null)
            {
                GetPlayerComponents(collider);
                OnDetection?.Invoke();
            }
        }

        protected void GetPlayerComponents(Collider2D playerBox)
        {
            Player = Controller.gameObject;
            Health = playerBox.GetComponentInParent<PlayerHealth>();
        }
        protected bool IsPlayerNearToDetectionArea(float checkerRatio)
        {
            return Vector2.Distance(Controller.TransformCenter, transform.position) <= checkerRatio;
        }
        protected void OnPlayerOut()
        {
            OnOut?.Invoke();
            Health = null;
            Player = null;
        }
    }
}