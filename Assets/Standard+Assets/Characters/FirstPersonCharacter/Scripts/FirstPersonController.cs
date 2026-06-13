using System;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;
using UnityStandardAssets.Utility;
using Random = UnityEngine.Random;

namespace UnityStandardAssets.Characters.FirstPerson
{
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(AudioSource))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private bool isWalking = true;
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float runSpeed = 9f;
        [SerializeField] [Range(0f, 1f)] private float runstepLengthen = 0.7f;
        [SerializeField] private float jumpSpeed = 5f;
        [SerializeField] private float stickToGroundForce = 5f;
        [SerializeField] private float gravityMultiplier = 2f;

        [Header("Look")]
        [SerializeField] private MouseLook mouseLook = new MouseLook();
        [SerializeField] private bool useFovKick = true;
        [SerializeField] private FOVKick fovKick = new FOVKick();
        [SerializeField] private bool useHeadBob = true;
        [SerializeField] private CurveControlledBob headBob = new CurveControlledBob();
        [SerializeField] private LerpControlledBob jumpBob = new LerpControlledBob();

        [Header("Footsteps")]
        [SerializeField] private float stepInterval = 5f;
        [SerializeField] private AudioClip[] footstepSounds;
        [SerializeField] private AudioClip jumpSound;
        [SerializeField] private AudioClip landSound;

        [Header("Cursor Lock")]
        [SerializeField] private bool lockCursorAtStart = true;
        [SerializeField] private KeyCode unlockKey = KeyCode.Escape;
        [SerializeField] private KeyCode relockMouseButton = KeyCode.Mouse0;

        private Camera playerCamera;
        private bool jumpQueued;
        private Vector2 moveInput;
        private Vector3 moveDirection = Vector3.zero;
        private CharacterController characterController;
        private CollisionFlags collisionFlags;
        private bool wasPreviouslyGrounded;
        private Vector3 originalCameraLocalPos;
        private float stepCycle;
        private float nextStepTime;
        private bool isJumping;
        private AudioSource audioSource;
        private bool isCursorLocked;

        private void Start()
        {
            characterController = GetComponent<CharacterController>();
            playerCamera = Camera.main;
            originalCameraLocalPos = playerCamera.transform.localPosition;

            fovKick.Setup(playerCamera);
            headBob.Setup(playerCamera, stepInterval);

            stepCycle = 0f;
            nextStepTime = stepCycle / 2f;
            isJumping = false;
            audioSource = GetComponent<AudioSource>();

            mouseLook.Init(transform, playerCamera.transform);

            // Safety net: build'de bazý projelerde MouseLook sahne/prefabta 0'a düþebiliyor.
            mouseLook.clampVerticalRotation = true;
            if (Mathf.Approximately(mouseLook.MinimumX, 0f) && Mathf.Approximately(mouseLook.MaximumX, 0f))
            {
                mouseLook.MinimumX = -85f;
                mouseLook.MaximumX = 85f;
            }
            if (mouseLook.YSensitivity <= 0f) mouseLook.YSensitivity = 2f;
            if (mouseLook.XSensitivity <= 0f) mouseLook.XSensitivity = 2f;

            if (lockCursorAtStart)
                LockCursor();
            else
                UnlockCursor();
        }

        private void Update()
        {
            // Cursor kilit yönetimi
            if (Input.GetKeyDown(unlockKey)) UnlockCursor();
            if (Input.GetKeyDown(relockMouseButton)) LockCursor();

            // Cursor kilitliyken bakýþ döndür
            if (isCursorLocked)
            {
                RotateView();
            }

            // Jump input
            if (!jumpQueued)
            {
                jumpQueued = CrossPlatformInputManager.GetButtonDown("Jump");
            }

            if (!wasPreviouslyGrounded && characterController.isGrounded)
            {
                StartCoroutine(jumpBob.DoBobCycle());
                PlayLandingSound();
                moveDirection.y = 0f;
                isJumping = false;
            }
            if (!characterController.isGrounded && !isJumping && wasPreviouslyGrounded)
            {
                moveDirection.y = 0f;
            }

            wasPreviouslyGrounded = characterController.isGrounded;
        }

        private void FixedUpdate()
        {
            float targetSpeed;
            ReadMovementInput(out targetSpeed);

            // Kamera forward/right yönünde hareket
            Vector3 desiredMove = transform.forward * moveInput.y + transform.right * moveInput.x;

            // Zemin normaline göre kaydýr
            RaycastHit groundHit;
            Physics.SphereCast(transform.position, characterController.radius, Vector3.down, out groundHit, characterController.height / 2f);
            desiredMove = Vector3.ProjectOnPlane(desiredMove, groundHit.normal).normalized;

            moveDirection.x = desiredMove.x * targetSpeed;
            moveDirection.z = desiredMove.z * targetSpeed;

            if (characterController.isGrounded)
            {
                moveDirection.y = -stickToGroundForce;
                if (jumpQueued)
                {
                    moveDirection.y = jumpSpeed;
                    PlayJumpSound();
                    jumpQueued = false;
                    isJumping = true;
                }
            }
            else
            {
                moveDirection += Physics.gravity * gravityMultiplier * Time.fixedDeltaTime;
            }

            collisionFlags = characterController.Move(moveDirection * Time.fixedDeltaTime);

            ProgressStepCycle(targetSpeed);
            UpdateHeadBob(targetSpeed);
        }

        private void PlayLandingSound()
        {
            if (landSound == null) return;
            audioSource.clip = landSound;
            audioSource.Play();
            nextStepTime = stepCycle + 0.5f;
        }

        private void PlayJumpSound()
        {
            if (jumpSound == null) return;
            audioSource.clip = jumpSound;
            audioSource.Play();
        }

        private void ProgressStepCycle(float speed)
        {
            if (characterController.velocity.sqrMagnitude > 0f && (moveInput.x != 0f || moveInput.y != 0f))
            {
                stepCycle += (characterController.velocity.magnitude + (speed * (isWalking ? 1f : runstepLengthen))) * Time.fixedDeltaTime;
            }

            if (stepCycle <= nextStepTime)
                return;

            nextStepTime = stepCycle + stepInterval;
            PlayFootstep();
        }

        private void PlayFootstep()
        {
            if (!characterController.isGrounded || footstepSounds == null || footstepSounds.Length == 0)
                return;

            int index = Random.Range(1, footstepSounds.Length);
            audioSource.clip = footstepSounds[index];
            audioSource.PlayOneShot(audioSource.clip);
            footstepSounds[index] = footstepSounds[0];
            footstepSounds[0] = audioSource.clip;
        }

        private void UpdateHeadBob(float speed)
        {
            if (!useHeadBob) return;

            Vector3 newCamPos;
            if (characterController.velocity.magnitude > 0f && characterController.isGrounded)
            {
                playerCamera.transform.localPosition =
                    headBob.DoHeadBob(characterController.velocity.magnitude + (speed * (isWalking ? 1f : runstepLengthen)));
                newCamPos = playerCamera.transform.localPosition;
                newCamPos.y = playerCamera.transform.localPosition.y - jumpBob.Offset();
            }
            else
            {
                newCamPos = playerCamera.transform.localPosition;
                newCamPos.y = originalCameraLocalPos.y - jumpBob.Offset();
            }
            playerCamera.transform.localPosition = newCamPos;
        }

        private void ReadMovementInput(out float speed)
        {
            float horizontal = CrossPlatformInputManager.GetAxis("Horizontal");
            float vertical = CrossPlatformInputManager.GetAxis("Vertical");

            bool wasWalking = isWalking;

#if !MOBILE_INPUT
            isWalking = !Input.GetKey(KeyCode.LeftShift);
#endif

            speed = isWalking ? walkSpeed : runSpeed;
            moveInput = new Vector2(horizontal, vertical);

            if (moveInput.sqrMagnitude > 1f)
                moveInput.Normalize();

            if (isWalking != wasWalking && useFovKick && characterController.velocity.sqrMagnitude > 0f)
            {
                StopAllCoroutines();
                StartCoroutine(!isWalking ? fovKick.FOVKickUp() : fovKick.FOVKickDown());
            }
        }

        private void RotateView()
        {
            mouseLook.LookRotation(transform, playerCamera.transform);
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            Rigidbody body = hit.collider.attachedRigidbody;
            if (collisionFlags == CollisionFlags.Below) return;
            if (body == null || body.isKinematic) return;
            body.AddForceAtPosition(characterController.velocity * 0.1f, hit.point, ForceMode.Impulse);
        }

        private void LockCursor()
        {
            isCursorLocked = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void UnlockCursor()
        {
            isCursorLocked = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && lockCursorAtStart)
            {
                LockCursor();
            }
        }
    }
}
