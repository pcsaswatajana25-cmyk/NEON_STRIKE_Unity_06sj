using UnityEngine;
using NeonStrike.Data;

namespace NeonStrike.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float gamepadLookSensitivity = 140f;
        [SerializeField] private float mouseSensitivity = 2.2f;
        private CharacterController controller;
        private Vector3 verticalVelocity;
        private Vector3 dashDirection;
        private float dashTimer;
        private float dashCooldownTimer;
        private float yaw;

        public float Sensitivity
        {
            get => mouseSensitivity;
            set => mouseSensitivity = Mathf.Clamp(value, 0.2f, 8f);
        }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
            yaw = transform.eulerAngles.y;
        }

        private void Update()
        {
            if (Time.timeScale == 0f) return;
            ReadLook();
            ReadMovement();
        }

        private void ReadLook()
        {
            float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
            // Mouse look is enabled by default. Configure a RightStickX axis in the legacy Input Manager
            // and uncomment the next line for your controller layout.
            float lookX = mouseX;
            yaw += lookX;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void ReadMovement()
        {
            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");
            Vector3 forward = cameraTransform ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform ? cameraTransform.right : transform.right;
            forward.y = 0f; right.y = 0f;
            forward.Normalize(); right.Normalize();
            Vector3 move = Vector3.ClampMagnitude(forward * z + right * x, 1f);

            dashCooldownTimer -= Time.deltaTime;
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.JoystickButton1))
            {
                if (dashCooldownTimer <= 0f && move.sqrMagnitude > 0.05f)
                {
                    dashDirection = move.normalized;
                    dashTimer = config ? config.dashDuration : 0.18f;
                    dashCooldownTimer = config ? config.dashCooldown : 1.1f;
                }
            }

            if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
            if (controller.isGrounded && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.JoystickButton0)))
            {
                float height = config ? config.jumpHeight : 1.7f;
                float gravity = config ? config.gravity : 22f;
                verticalVelocity.y = Mathf.Sqrt(height * 2f * gravity);
            }

            float speed = config ? config.moveSpeed : 7f;
            if (Input.GetKey(KeyCode.LeftControl)) speed *= config ? config.sprintMultiplier : 1.35f;
            Vector3 horizontal = move * speed;
            if (dashTimer > 0f)
            {
                dashTimer -= Time.deltaTime;
                horizontal = dashDirection * (config ? config.dashSpeed : 16f);
            }

            verticalVelocity.y -= (config ? config.gravity : 22f) * Time.deltaTime;
            controller.Move((horizontal + verticalVelocity) * Time.deltaTime);
        }
    }
}
