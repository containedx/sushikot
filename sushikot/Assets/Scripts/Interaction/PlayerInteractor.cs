using Sushikot.UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Sushikot.Interaction
{
    /// <summary>
    /// Finds the interactable the player is looking at, shows its prompt
    /// and uses it when the Interact key is pressed.
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Transform viewPoint;
        [SerializeField, Min(0f)] private float reach = 2.5f;
        [SerializeField] private HintLabel promptLabel;

        private InputAction interactAction;
        private string interactKey;

        private void Awake()
        {
            interactAction = InputSystem.actions.FindAction("Player/Interact", throwIfNotFound: true);
            interactKey = interactAction.GetBindingDisplayString().ToUpperInvariant();
        }

        private void OnDisable()
        {
            promptLabel.Hide();
        }

        private void Update()
        {
            IInteractable target = FindTarget();

            if (target == null)
            {
                promptLabel.Hide();
                return;
            }

            promptLabel.Show($"[{interactKey}] {target.Prompt}");

            if (interactAction.WasPressedThisFrame())
                target.Interact(gameObject);
        }

        private IInteractable FindTarget()
        {
            bool hit = Physics.Raycast(viewPoint.position, viewPoint.forward, out RaycastHit hitInfo,
                reach, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);

            if (!hit) return null;

            IInteractable target = hitInfo.collider.GetComponentInParent<IInteractable>();
            return target != null && target.CanInteract(gameObject) ? target : null;
        }
    }
}
