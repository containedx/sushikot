using UnityEngine;
using UnityEngine.InputSystem;

namespace Sushikot.Player
{
    /// <summary>
    /// First-person player movement: walks with a CharacterController (WASD / left stick)
    /// and looks around with the mouse (right stick). Input comes from the project-wide
    /// Input Actions (Assets/InputSystem_Actions, map "Player").
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        /// <summary>Small downward push while grounded so isGrounded stays reliable on slopes and steps.</summary>
        private const float GroundedVerticalVelocity = -2f;

        [Header("Walking")]
        [SerializeField, Min(0f)] private float moveSpeed = 3f;
        [SerializeField] private float gravity = -9.81f;

        [Header("Looking")]
        [SerializeField] private Transform cameraPivot;
        [Tooltip("Degrees per pixel of mouse movement.")]
        [SerializeField, Min(0f)] private float lookSensitivity = 0.1f;
        [SerializeField, Range(0f, 89f)] private float maxPitch = 80f;

        private CharacterController controller;
        private InputAction moveAction;
        private InputAction lookAction;
        private float verticalVelocity;
        private float pitch;

        /// <summary>When false the player can only look around (e.g. while seated).</summary>
        public bool CanWalk { get; set; } = true;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            moveAction = InputSystem.actions.FindAction("Player/Move", throwIfNotFound: true);
            lookAction = InputSystem.actions.FindAction("Player/Look", throwIfNotFound: true);
        }

        private void OnEnable()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            Look();
            if (CanWalk) Walk();
        }

        private void Look()
        {
            Vector2 look = lookAction.ReadValue<Vector2>() * lookSensitivity;

            transform.Rotate(0f, look.x, 0f);

            pitch = Mathf.Clamp(pitch - look.y, -maxPitch, maxPitch);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }

        private void Walk()
        {
            Vector2 move = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
            Vector3 horizontal = (transform.right * move.x + transform.forward * move.y) * moveSpeed;

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = GroundedVerticalVelocity;
            else
                verticalVelocity += gravity * Time.deltaTime;

            controller.Move((horizontal + Vector3.up * verticalVelocity) * Time.deltaTime);
        }
    }
}
