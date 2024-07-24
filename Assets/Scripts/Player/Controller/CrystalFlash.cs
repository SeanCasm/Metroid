using System.Collections;
using MetroidDX.Events;
using UnityEngine;
using MetroidDX.GameInput;
using UnityEngine.Events;

namespace MetroidDX.Player
{
    public class CrystalFlash : MonoBehaviour
    {
        [SerializeField] HandCannon handCannon;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] GroundChecker groundChecker;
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

            StartCoroutine(nameof(Wait));
        }
        private IEnumerator Wait()
        {
            float time = 1.5f;
            bool downPressed = true;
            while (time > 0)
            {
                downPressed = PlayerEvents.current.Downflash();
                // print(downPressed);
                yield return null;
                if (!downPressed)
                    break;

                time -= Time.deltaTime;
            }
            if (downPressed)
                StartCrystalFlash();

        }
        private void StartCrystalFlash()
        {
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();
            playerController.Status = Status.CrystalFlash;
            playerHealth.Invulnerable = true;
            crystalFlashStart?.Invoke();
            playerAnimator.SetBool(crystal, true);
        }
        private void Animation_StartCrystalFlashLoop()
        {
            StartCoroutine(nameof(Flash));
        }
        private IEnumerator Flash()
        {
            while (!playerHealth.stats.HasMaxHealth())
            {
                playerHealth.Add(1);
                yield return new WaitForSeconds(.01f);
            }
            float m = 1, sm = 1, sb = 1;
            while (m > 0)
            {
                handCannon.TakeMissilesFromCrystalFlash();
                m--;
                yield return new WaitForSeconds(.01f);
            }
            while (sm > 0)
            {
                handCannon.TakeSuperMissilesFromCrystalFlash();
                sm--;
                yield return new WaitForSeconds(.01f);
            }
            while (sb > 0)
            {
                handCannon.TakePowerBombsFromCrystalFlash();
                sb--;
                yield return new WaitForSeconds(.01f);
            }
            yield return new WaitForSeconds(1f);

            playerController.AfterCrystalFlash();
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            crystalFlashEnd?.Invoke();
            playerHealth.Invulnerable = false;
            playerAnimator.SetBool(crystal, false);
        }
    }
}