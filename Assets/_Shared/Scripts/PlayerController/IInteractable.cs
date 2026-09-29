using UnityEngine;

namespace Afterlife.Interaction
{
    /// <summary>
    /// Contract for any object the player can interact with.
    /// </summary>
    public interface IInteractable
    {
        string InteractionPrompt { get; }

        void Interact(GameObject interactor);
    }
}
