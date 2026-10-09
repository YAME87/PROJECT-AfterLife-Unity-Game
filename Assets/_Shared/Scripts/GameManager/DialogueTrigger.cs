using Afterlife.Interaction;
using UnityEngine;

// Supports either a region trigger or the player's F interaction.
[RequireComponent(typeof(Collider))]
public sealed class DialogueTrigger : MonoBehaviour, IInteractable
{
    [SerializeField] private string dialogueId;
    [SerializeField] private bool triggerOnEnter = true;
    [SerializeField] private bool triggerOnInteract;
    [SerializeField] private bool triggerOnlyOnce = true;
    private bool accepted;
    public bool HasActivated => accepted;
    public string InteractionPrompt => "Listen";

    public void Configure(string id, bool onEnter, bool onInteract)
    {
        dialogueId = id;
        triggerOnEnter = onEnter;
        triggerOnInteract = onInteract;
    }

    public void Interact(GameObject interactor)
    {
        if (triggerOnInteract && interactor.GetComponentInParent<PlayerOxygenConsumption>() != null)
            TryPlay();
    }

    private void OnTriggerStay(Collider other)
    {
        if (triggerOnEnter && other.GetComponentInParent<PlayerOxygenConsumption>() != null)
            TryPlay();
    }

    private void TryPlay()
    {
        if (accepted && triggerOnlyOnce) return;
        GameFlowController flow = GameFlowController.Instance;
        if (flow != null && flow.PlayDialogue(dialogueId)) accepted = true;
    }
}
