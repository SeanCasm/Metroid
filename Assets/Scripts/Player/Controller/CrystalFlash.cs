using System.Collections;
using MetroidDX.Events;
using UnityEngine;
using MetroidDX.Player.Health;
using MetroidDX.GameInput;

namespace MetroidDX.Player
{
    public class CrystalFlash : MonoBehaviour
    {
        [SerializeField] Gun.HandCannon handCannon;
        [SerializeField] PlayerHealth playerHealth;
        [SerializeField] GroundChecker groundChecker;
        [SerializeField] PlayerController playerController;
        private Rigidbody2D rb;
        private Vector2 curPosition;
        private void Start()
        {
            rb = GetComponentInParent<Rigidbody2D>();
        }
        private void OnEnable()
        {
            PlayerEvents.current.onCrystalFlash += StartFlashing;
        }
        private void OnDisable()
        {
            PlayerEvents.current.onCrystalFlash -= StartFlashing;
        }
        private void StartFlashing()
        {
            if (groundChecker.groundOverHead)
                curPosition = transform.parent.position;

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
                StartCoroutine(nameof(Flash));
        }
        private IEnumerator Flash()
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            PlayerControllerInput.instance.Disable();
            HandCannonInput.instance.Disable();

            transform.GetChild(0).gameObject.SetActive(true);
            Vector2 pos = transform.parent.position;
            transform.parent.position = new Vector3(pos.x, pos.y + .48f);
            playerHealth.invulnerable = true;
            yield return new WaitForSeconds(1f);
            while (playerHealth.healthDiff != 0)
            {
                playerHealth.Add(1);
                yield return new WaitForSeconds(.01f);
            }
            float m = 15, sm = 10, sb = 3;
            while (m > 0)
            {
                handCannon.TakeFromCrystalFlash(0);
                m--;
                yield return new WaitForSeconds(.01f);
            }
            while (sm > 0)
            {
                handCannon.TakeFromCrystalFlash(1);
                sm--;
                yield return new WaitForSeconds(.01f);
            }
            while (sb > 0)
            {
                handCannon.TakeFromCrystalFlash(2);
                sb--;
                yield return new WaitForSeconds(.01f);
            }
            yield return new WaitForSeconds(1f);

            if (curPosition != Vector2.zero)
                playerController.SetTransformCenter(curPosition);
            else
                playerController.AfterCrystalFlash();

            curPosition = Vector2.zero;
            PlayerControllerInput.instance.Enable();
            HandCannonInput.instance.Enable();
            rb.bodyType = RigidbodyType2D.Dynamic;
            playerHealth.invulnerable = false;
            transform.GetChild(0).gameObject.SetActive(false);
        }
    }
}