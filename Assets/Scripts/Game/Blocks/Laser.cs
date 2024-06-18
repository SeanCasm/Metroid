using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Laser : MonoBehaviour, IInteractable
    {
        [SerializeField] float resizeTime;
        [SerializeField] float idleTime = 3, activeTime = 3;
        [SerializeField] ParticleSystem particles;
        [SerializeField] bool permaActive;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] BurnEffect burnEffect;
        [SerializeField] float slowApplied = .5f;

        [Tooltip("Loopable pattern list")]
        [SerializeField] List<Position> pattern = new();
        [SerializeField] LayerMask groundLayer;
        Position laserPosition;
        private Queue<Position> patternQueue = new();
        private bool isEnabled = true, isLocked;
        bool isPlayerInside;
        float elapsedTime = 0;
        Transform Parent => transform.parent;
        SlowData slowData;
        Coroutine burnCoroutine;
        ISlowable playerSlow;
        public Vector3 CurrentPos => transform.position;
        private void Start()
        {
            slowData = new(SlowType.Enemy, slowApplied);

            if (pattern.Count > 0)
            {
                pattern.ForEach(item => patternQueue.Enqueue(item));
                laserPosition = pattern[0];
            }
        }
        void Update()
        {
            if (!isLocked)
            {
                CalculateLaserDistance();
                if (isEnabled)
                    CheckPlayerPosition();

                if (!permaActive)
                {
                    elapsedTime += Time.deltaTime;
                    if (elapsedTime > activeTime && isEnabled)
                    {
                        elapsedTime = 0;
                        isEnabled = false;
                    }
                    else if (elapsedTime > idleTime && !isEnabled)
                    {
                        elapsedTime = 0;
                        isEnabled = true;
                        UpdateQueue();
                    }
                }
            }
        }
        private void LateUpdate()
        {
            animator.SetBool("Enabled", isEnabled && !isLocked);
        }
        private void DrawLaser(Vector2 point)
        {
            float distance = Vector2.Distance(CurrentPos, point);
#if UNITY_EDITOR
            Debug.DrawRay(CurrentPos, transform.right * distance, Color.green, 1f);
#endif
            spriteRenderer.size = new(distance, .16f);
            spriteRenderer.transform.localPosition = new Vector3(distance / 2, 0);
        }
        private void CalculateLaserDistance()
        {
            var hit = Physics2D.Raycast(CurrentPos + .01f * transform.right, transform.right, 3f, groundLayer);
            if (hit.collider != null)
                DrawLaser(hit.point);
        }
        private void UpdateQueue()
        {
            laserPosition = patternQueue.Dequeue();
            SetPosition(laserPosition);
            patternQueue.Enqueue(laserPosition);
        }
        private void SetPosition(Position laserPosition)
        {
            switch (laserPosition)
            {
                case Position.Top:
                    Parent.eulerAngles = new Vector3(0, 0, 90);
                    break;
                case Position.Right:
                    Parent.eulerAngles = Vector3.zero;
                    break;
                case Position.Down:
                    Parent.eulerAngles = new Vector3(0, 0, -90);
                    break;
                case Position.Left:
                    Parent.eulerAngles = new Vector3(0, 0, 180);
                    break;
            }
        }
        void CheckPlayerPosition()
        {
            PlayerController player = GameEssentials.current.playerController;
            bool isPlayerClose = spriteRenderer.bounds.Contains(player.TransformCenter);

            if (!isPlayerInside && isPlayerClose)
            {
                playerSlow = player.GetComponent<ISlowable>();
                var health = player.GetComponent<PlayerHealth>();
                ApplyBurnEffect(burnEffect, health);
                playerSlow?.ApplySlow(slowData);
                isPlayerInside = true;
            }
            else if (!isPlayerClose && isPlayerInside)
            {
                isPlayerInside = false;
                playerSlow?.RevokeSlow(slowData);
                RemoveBurnEffect(burnEffect);
            }
        }
        public void ApplyBurnEffect(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            bool isEffectApplied = playerHealth.TryApplyBurnEffect(burnEffect.type);
            if (isEffectApplied)
                burnCoroutine = StartCoroutine(BurnPlayer(burnEffect, playerHealth));
        }

        public void RemoveBurnEffect(BurnEffect burnEffect)
        {
            StopCoroutine(burnCoroutine);
        }

        public IEnumerator BurnPlayer(BurnEffect burnEffect, PlayerHealth playerHealth)
        {
            float elapsed = 0;
            while (elapsed < burnEffect.duration)
            {
                playerHealth.Burn(burnEffect.damagePerTick);
                yield return new WaitForSeconds(burnEffect.damageRate);
                elapsed += burnEffect.damageRate;
            }
        }
        public void Activate()
        {
            isLocked = false;
        }
        public void Interrupt()
        {
            isLocked = true;
        }
        public void UpdateStatus()
        {
            isEnabled = !isEnabled;
            if (isEnabled)
                Activate();
            else
            {
                Interrupt();
            }
        }
        public enum Position
        {
            Top, Right, Down, Left
        }
    }
}