using System.Collections;
using MetroidDX.Events;
using UnityEngine;
using MetroidDX.GameInput;
using UnityEngine.Events;

namespace MetroidDX.Player
{
    public class CrystalFlash : MonoBehaviour
    {
        [SerializeField] CapsuleCollider2D capsuleHitbox;
        [SerializeField] HandCannon handCannon;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] PlayerController playerController;
        [SerializeField] Animator playerAnimator;
        [SerializeField] UnityEvent crystalFlashStart;
        [SerializeField] UnityEvent crystalFlashEnd;
        private int crystal = Animator.StringToHash("Crystal");
        private void OnEnable()
        {
            PlayerEvents.current.OnCrystalFlash += TryStartCrystalFlash;
        }
        private void OnDisable()
        {
            PlayerEvents.current.OnCrystalFlash -= TryStartCrystalFlash;
        }
        private void TryStartCrystalFlash()
        {
            bool criticalHealth = PlayerEvents.current.HealthFlash();
            // print(criticalHealth);
            if (!criticalHealth)
                return;

            StartCoroutine(nameof(WaitConditions));
        }
        private IEnumerator WaitConditions()
        {
            float time = 1.5f;
            bool downPressed = true;
            GroundCheck groundCheck;
            groundCheck = new(capsuleHitbox, 0, 0, .24f);
            bool groundOverhead = false;
            while (time > 0)
            {
                groundOverhead = groundCheck.HasGroundOverHead();
                downPressed = PlayerEvents.current.Downflash();
                yield return null;
                time -= Time.deltaTime;
            }
            if (downPressed && !groundOverhead)
                StartCrystalFlash();

        }
        private void StartCrystalFlash()
        {
            HandCannonInput.instance.Disable();
            crystalFlashStart?.Invoke();
            playerController.OnCrystalFlash();
            playerHealth.Invulnerable = true;
            playerAnimator.SetBool(crystal, true);
        }
        private void Animation_StartCrystalFlashLoop()
        {
            StartCoroutine(nameof(Flash));
        }
        private IEnumerator Flash()
        {
            float elapsedTime = 0;
            while (!playerHealth.stats.HasMaxHealth())
            {
                playerHealth.Add(1);
                yield return new WaitForSeconds(.01f);
            }
            handCannon.TakeMissilesFromCrystalFlash();
            handCannon.TakeSuperMissilesFromCrystalFlash();
            int ammunition = handCannon.GetPowerBombs();
            while (elapsedTime < .5f)
            {
                ammunition = (int)Mathf.Lerp(ammunition, 0, elapsedTime / .5f);
                handCannon.SetNewPowerbombsAmount(ammunition);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            yield return new WaitForSeconds(1f);
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            playerController.AfterCrystalFlash();
            crystalFlashEnd?.Invoke();
            playerHealth.Invulnerable = false;
            playerAnimator.SetBool(crystal, false);
        }
    }
}