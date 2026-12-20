using Sushikot.Player;
using UnityEngine;

namespace Sushikot.Interaction.Interactables
{
    /// <summary>The table's order tablet: opens the order menu, but only for a seated player.</summary>
    public class OrderTabletInteractable : MonoBehaviour, IInteractable
    {
        public string Prompt => "ORDER";

        public bool CanInteract(GameObject interactor) =>
            interactor.TryGetComponent(out PlayerSeating seating) && seating.IsSeated
            && interactor.TryGetComponent(out PlayerOrdering _);

        public void Interact(GameObject interactor)
        {
            if (interactor.TryGetComponent(out PlayerOrdering ordering))
                ordering.Open();
        }
    }
}
