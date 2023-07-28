using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.InputSystem;
using MetroidDX.GameInput;

namespace MetroidDX.Player
{
    public class LookAroundController : MonoBehaviour
    {
        [SerializeField] CinemachineVirtualCamera virtualCam;
        [SerializeField] Vector2 MaxTrackedOffsetTarget = new Vector2(.85f, .65f);
        [SerializeField] Vector2 MinTrackedOffsetTarget = new Vector2(-.85f, -.65f);
        [SerializeField] float speed = 15;
        private PlayerController playerController;
        private CameraState cameraState = CameraState.Idle;
        private Vector3 direction, initialOffset;
        private CinemachineFramingTransposer cameraTransposer;
        private bool canMoveCamera;
        private void Start()
        {
            playerController = GetComponent<PlayerController>();
            cameraTransposer = virtualCam.GetCinemachineComponent<CinemachineFramingTransposer>();
            initialOffset = cameraTransposer.m_TrackedObjectOffset;
        }
        public void OnStartLookPerformed(InputAction.CallbackContext context)
        {
            if (!playerController.isMoving)
            {
                PlayerControllerInput.instance.DisableMovementOnLookAround();
                canMoveCamera = true;
            }
        }
        public void OnStartLookCanceled(InputAction.CallbackContext context)
        {
            if (!canMoveCamera)
                return;
            canMoveCamera = false;
            PlayerControllerInput.instance.EnableMovementOnLookAround();
            direction = Vector2.zero;
            cameraState = CameraState.Idle;
            StopCoroutine(nameof(MoveCamera));
            StartCoroutine(nameof(ResetOffset));
        }
        public void OnLookAroundStarted(InputAction.CallbackContext context)
        {
            if (!canMoveCamera)
                return;
            direction = context.ReadValue<Vector2>();
            if (direction.x < 0) playerController.OnLeft(true);
            else if (direction.x > 0) playerController.OnLeft(false);
            cameraState = CameraState.Moving;
            StartCoroutine(nameof(MoveCamera));
        }
        public void OnLookAroundCanceled(InputAction.CallbackContext context)
        {
            if (!canMoveCamera)
                return;

            direction = context.ReadValue<Vector2>();
            if (direction == Vector3.zero)
            {
                StopCoroutine(nameof(MoveCamera));
                cameraState = CameraState.Idle;
            }
        }
        private IEnumerator ResetOffset()
        {
            while (initialOffset != cameraTransposer.m_TrackedObjectOffset)
            {
                cameraTransposer.m_TrackedObjectOffset =
                Vector2.MoveTowards(
                    cameraTransposer.m_TrackedObjectOffset
                    , initialOffset
                    , speed * Time.deltaTime
                );
                yield return new WaitForEndOfFrame();
            }
        }
        private IEnumerator MoveCamera()
        {
            while (cameraState == CameraState.Moving)
            {
                yield return new WaitForEndOfFrame();
                cameraTransposer.m_TrackedObjectOffset += direction * speed * Time.deltaTime;
                cameraTransposer.m_TrackedObjectOffset =
                new Vector3(
                    Mathf.Clamp(
                        cameraTransposer.m_TrackedObjectOffset.x
                        , MinTrackedOffsetTarget.x
                        , MaxTrackedOffsetTarget.x
                    ),
                    Mathf.Clamp(
                        cameraTransposer.m_TrackedObjectOffset.y
                        , MinTrackedOffsetTarget.y
                        , MaxTrackedOffsetTarget.y
                    )
                );
            }
        }
        private enum CameraState
        {
            Moving, Idle
        }
    }
}
