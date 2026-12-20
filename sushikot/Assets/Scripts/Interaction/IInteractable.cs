using UnityEngine;

namespace Sushikot.Interaction
{
    /// <summary>Something the player can look at and use with the Interact key.</summary>
    public interface IInteractable
    {
        /// <summary>Short action name shown on screen, e.g. "SIT".</summary>
        string Prompt { get; }

        void Interact(GameObject interactor);
    }
}
