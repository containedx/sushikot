using Sushikot.Interaction;
using Sushikot.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sushikot.Player
{
    /// <summary>
    /// Ordering mode: shows the order menu window and frees the mouse cursor for it.
    /// While ordering the player cannot look around, stand up or interact; Exit or the window's X closes it.
    /// </summary>
    [RequireComponent(typeof(PlayerMovement))]
    [RequireComponent(typeof(PlayerSeating))]
    [RequireComponent(typeof(PlayerInteractor))]
    public class PlayerOrdering : MonoBehaviour
    {
        [SerializeField] private RetroWindow orderWindow;

        private PlayerMovement movement;
        private PlayerSeating seating;
        private PlayerInteractor interactor;
        private InputAction exitAction;

        public bool IsOrdering { get; private set; }

        private void Awake()
        {
            movement = GetComponent<PlayerMovement>();
            seating = GetComponent<PlayerSeating>();
            interactor = GetComponent<PlayerInteractor>();
            exitAction = InputSystem.actions.FindAction("Player/Exit", throwIfNotFound: true);

            orderWindow.CloseRequested += Close;
        }

        private void OnDestroy()
        {
            if (orderWindow != null) orderWindow.CloseRequested -= Close;
        }

        // LateUpdate, not Update: by now PlayerSeating has already skipped this frame's Exit press,
        // so closing the menu with Exit does not also stand the player up.
        private void LateUpdate()
        {
            if (IsOrdering && exitAction.WasPressedThisFrame())
                Close();
        }

        public void Open()
        {
            if (IsOrdering) return;

            SetOrdering(true);
            orderWindow.Show();
        }

        public void Close()
        {
            if (!IsOrdering) return;

            orderWindow.Hide();
            SetOrdering(false);
        }

        private void SetOrdering(bool ordering)
        {
            IsOrdering = ordering;
            movement.enabled = !ordering;   // disabling it also unlocks and shows the cursor
            seating.enabled = !ordering;
            interactor.enabled = !ordering;
        }
    }
}
