using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Laser : MonoBehaviour, IInteractable
    {
        [SerializeField] float activeTime = 3;
        [SerializeField] bool permaActive;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] BoxCollider2D box;
        [SerializeField] BurnEffect burnEffect;
        [SerializeField] float slowApplied = .5f;

        [Tooltip("Loopable pattern list")]
        [SerializeField] List<Position> pattern = new();
        [SerializeField] LayerMask groundLayer;
        Position laserPosition;
        private bool isEnabled = true, isLocked, isRotating;
        float elapsedActivatedTime = 0;
        int patternIndex = 0;
        SlowData slowData;
        Coroutine burnCoroutine;
        ISlowable playerSlow;
        public Vector3 CurrentPos => transform.position;
        private void Start()
        {
            slowData = new(SlowType.Enemy, slowApplied);

            if (pattern.Count > 0)
            {
                InitPosition(pattern[0]);
                laserPosition = pattern[0];
            }
        }
        void Update()
        {
            if (!isLocked)
            {
                CalculateLaserDistance();
                if (!permaActive && !isRotating && isEnabled)
                {
                    elapsedActivatedTime += Time.deltaTime;
                    if (elapsedActivatedTime > activeTime)
                    {
                        elapsedActivatedTime = 0;
                        isEnabled = false;
                    }
                }
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                playerSlow = other.GetComponentInParent<ISlowable>();
                var health = other.GetComponentInParent<PlayerHealth>();
                ApplyBurnEffect(burnEffect, health);
                playerSlow?.ApplySlow(slowData);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                playerSlow?.RevokeSlow(slowData);
                RemoveBurnEffect(burnEffect);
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
            box.size = new(distance, .08f);
            spriteRenderer.size = new(distance, .16f);
            Vector2 position = new(distance / 2, 0);
            spriteRenderer.transform.localPosition = position;
            box.transform.localPosition = position;
        }
        private void CalculateLaserDistance()
        {
            var hit = Physics2D.Raycast(CurrentPos + .01f * transform.right, transform.right, 3f, groundLayer);
            if (hit.collider != null)
                DrawLaser(hit.point);
        }
        void Animation_StartRotation()
        {
            elapsedActivatedTime = 0;
            isRotating = true;
            UpdateQueue();
        }
        void Animation_Enable()
        {
            isEnabled = true;
            animator.SetBool("Enabled", true);
            isRotating = false;
        }
        private void UpdateQueue()
        {
            patternIndex++;
            if (patternIndex == pattern.Count)
                patternIndex = 0;

            laserPosition = pattern[patternIndex];
            SetPosition(laserPosition);
        }
        private void SetPosition(Position laserPosition)
        {
            switch (laserPosition)
            {
                case Position.Top:
                    StartCoroutine(SmoothRotation(90));
                    break;
                case Position.Right:
                    StartCoroutine(SmoothRotation(0));
                    break;
                case Position.Down:
                    StartCoroutine(SmoothRotation(-90));
                    break;
                case Position.Left:
                    StartCoroutine(SmoothRotation(180));
                    break;
            }
        }
        private void InitPosition(Position laserPosition)
        {
            switch (laserPosition)
            {
                case Position.Top:
                    transform.eulerAngles = Vector3.forward * 90;
                    break;
                case Position.Right:
                    transform.eulerAngles = Vector2.zero;
                    break;
                case Position.Down:
                    transform.eulerAngles = Vector3.forward * -90;
                    break;
                case Position.Left:
                    transform.eulerAngles = Vector3.forward * 180;
                    break;
            }
        }
        IEnumerator SmoothRotation(float rotationTarget)
        {
            float elapsedTime = 0;
            float currentAngle = transform.eulerAngles.z;
            while (elapsedTime < .25f)
            {
                this.elapsedActivatedTime = 0;
                float newAngle = Mathf.Lerp(currentAngle, rotationTarget, elapsedTime / .25f);
                transform.eulerAngles = Vector3.forward * newAngle;
                yield return null;
                elapsedTime += Time.deltaTime;
            }
            transform.eulerAngles = Vector3.forward * rotationTarget;
            isRotating = false;
            animator.SetTrigger("Cooldown");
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