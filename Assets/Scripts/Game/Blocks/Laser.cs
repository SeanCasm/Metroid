using System.Collections;
using System.Collections.Generic;
using MetroidDX.Player;
using UnityEngine;
namespace MetroidDX.Game.Scenario
{
    public class Laser : MonoBehaviour, IInteractable, IVisibleObject
    {
        [SerializeField] float activeTime = 3;
        [SerializeField] bool permaActive;
        [SerializeField] Animator animator;
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] BoxCollider2D box;
        [SerializeField] AudioSource audioSource;
        [SerializeField] BurnEffect burnEffect;
        [Tooltip("Loopable pattern list")]
        [SerializeField] List<Position> pattern = new();
        [SerializeField] LayerMask groundLayer;
        [SerializeField] SlowData slowData;
        [SerializeField] AudioClip chargeClip, laserActivatedClip;
        [SerializeField] Transform lightEffect, impactParticles;
        Position laserPosition;
        private bool isEnabled = true, isLocked, isRotating, isGroundLocated;
        float elapsedActivatedTime = 0, distanceAmount;
        int patternIndex = 0;
        Coroutine burnCoroutine;
        ISlowable[] playerSlowComponents;
        public Vector3 CurrentPos => transform.position;

        public bool IsVisible { get; set; }

        private void Start()
        {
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
                if (!isGroundLocated && isEnabled)
                    distanceAmount = DrawLaser();
                if (isGroundLocated)
                    UpdateLightEffectPosition(distanceAmount);

                if (!permaActive && !isRotating && isEnabled)
                {
                    elapsedActivatedTime += Time.deltaTime;
                    if (elapsedActivatedTime > activeTime)
                    {
                        distanceAmount = elapsedActivatedTime = 0;
                        isGroundLocated = isEnabled = false;
                        audioSource.Stop();
                    }
                }
            }
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                playerSlowComponents ??= other.GetComponentsInParent<ISlowable>();
                var health = other.GetComponentInParent<PlayerHealth>();
                ApplyBurnEffect(burnEffect, health);
                slowData.ApplySlow(playerSlowComponents);
            }
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag(Utilities.playerTag))
            {
                slowData.RevokeSlow(playerSlowComponents);
                RemoveBurnEffect(burnEffect);
            }
        }
        private void LateUpdate()
        {
            animator.SetBool("Enabled", isEnabled && !isLocked);
            animator.SetBool("IsLocked", isLocked);
        }
        void UpdateLightEffectPosition(float distanceAmount)
        {
            float x = lightEffect.localPosition.x + Time.deltaTime * 8;
            if (x >= distanceAmount)
                x = 0;
            lightEffect.localPosition = new(x, 0);
        }
        private float DrawLaser()
        {
            var hit = Physics2D.Raycast(CurrentPos + .01f * transform.right, transform.right, 10f, groundLayer);
            if (hit.collider == null)
                return 0;

            float distance = Vector2.Distance(CurrentPos, hit.point);
#if UNITY_EDITOR
            Debug.DrawRay(CurrentPos, transform.right * distance, Color.green, 1f);
#endif
            box.size = new(distance, .08f);
            spriteRenderer.size = new(distance, .16f);
            Vector2 position = new(distance / 2, 0);
            spriteRenderer.transform.localPosition = position;
            box.transform.localPosition = position;
            impactParticles.gameObject.SetActive(true);
            impactParticles.localPosition = new(distance, 0);
            isGroundLocated = true;
            return distance;
        }
        void Animation_StartRotation()
        {
            elapsedActivatedTime = 0;
            if (isLocked)
                return;
            if (pattern.Count == 1)
            {
                animator.SetTrigger("Cooldown");
                return;
            }
            isRotating = true;
            UpdateQueue();
        }
        void Animation_Enable()
        {
            isEnabled = true;
            if (!audioSource.isPlaying && IsVisible)
                audioSource.Play();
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
        void PlayChargeClip()
        {
            audioSource.loop = false;
            audioSource.clip = chargeClip;
            audioSource.Play();
        }
        void PlayLaserClip()
        {
            audioSource.loop = true;
            audioSource.clip = laserActivatedClip;
            audioSource.Play();
        }
        public void Interrupt()
        {
            isLocked = true;
            if (!isRotating)
                StopAllCoroutines();
            audioSource.Stop();
        }
        private void OnBecameVisible()
        {
            IsVisible = true;
            audioSource.mute = false;
            if (!audioSource.isPlaying && isEnabled && !isLocked)
            {
                audioSource.Play();
            }
        }
        private void OnBecameInvisible()
        {
            IsVisible = false;
            audioSource.mute = true;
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