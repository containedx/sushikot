using Sushikot.Player;
using UnityEngine;

namespace Sushikot.Interaction.Interactables
{
    /// <summary>
    /// A place to sit. This object's position is where the seated player's eyes are
    /// and its forward direction is where they face. The (trigger) collider is what the player aims at.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class SeatInteractable : MonoBehaviour, IInteractable
    {
        public string Prompt => "SIT";

        public bool CanInteract(GameObject interactor) =>
            interactor.TryGetComponent(out PlayerSeating seating) && !seating.IsSeated;

        public void Interact(GameObject interactor)
        {
            if (interactor.TryGetComponent(out PlayerSeating seating))
                seating.Sit(transform);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawSphere(transform.position, 0.05f);
            Gizmos.DrawLine(transform.position, transform.position + transform.forward * 0.3f);
        }
    }
}
