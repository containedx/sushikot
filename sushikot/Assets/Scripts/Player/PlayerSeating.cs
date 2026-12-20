using Sushikot.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sushikot.Player
{
    /// <summary>
    /// Sits the player down on a seat (only looking around is possible there)
    /// and stands them back up where they were when the Exit key is pressed.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerMovement))]
    public class PlayerSeating : MonoBehaviour
    {
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private HintLabel exitHint;

        private CharacterController controller;
        private PlayerMovement movement;
        private InputAction exitAction;
        private string exitKey;
        private Vector3 standPosition;

        public bool IsSeated { get; private set; }

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            movement = GetComponent<PlayerMovement>();
            exitAction = InputSystem.actions.FindAction("Player/Exit", throwIfNotFound: true);
            exitKey = exitAction.GetBindingDisplayString().ToUpperInvariant();
        }

        // Disabled while another mode (e.g. ordering) takes over: no standing up, no hint.
        private void OnEnable() => RefreshExitHint();
        private void OnDisable() => RefreshExitHint();

        private void Update()
        {
            if (IsSeated && exitAction.WasPressedThisFrame())
                StandUp();
        }

        /// <param name="sitPoint">Where the seated player's eyes are and which way they face.</param>
        public void Sit(Transform sitPoint)
        {
            if (IsSeated) return;

            standPosition = transform.position;
            SetSeated(true);

            Vector3 rootPosition = sitPoint.position - Vector3.up * cameraPivot.localPosition.y;
            Quaternion facing = Quaternion.Euler(0f, sitPoint.eulerAngles.y, 0f);
            transform.SetPositionAndRotation(rootPosition, facing);
        }

        private void StandUp()
        {
            transform.position = standPosition;
            SetSeated(false);
        }

        private void SetSeated(bool seated)
        {
            IsSeated = seated;
            controller.enabled = !seated;   // so the controller does not fight the teleport
            movement.CanWalk = !seated;
            RefreshExitHint();
        }

        private void RefreshExitHint()
        {
            if (exitHint == null) return;

            if (IsSeated && enabled) exitHint.Show($"[{exitKey}] STAND UP");
            else exitHint.Hide();
        }
    }
}
