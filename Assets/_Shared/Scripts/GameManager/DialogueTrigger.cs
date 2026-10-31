using UnityEngine;

// Plays a dialogue when the player walks into this trigger region.
[RequireComponent(typeof(Collider))]
public sealed class DialogueTrigger : MonoBehaviour
{
    [SerializeField] private string dialogueId;
    [SerializeField] private bool triggerOnEnter = true;
    [SerializeField] private bool triggerOnlyOnce = true;
    private bool accepted;
    private string sceneKey;
    public bool HasActivated => accepted;

    private void Awake()
    {
        sceneKey = GameManager.GetSceneObjectKey(transform);
        accepted = triggerOnlyOnce && GameManager.IsObjectRemembered(sceneKey);
    }

    public void Configure(string id, bool onEnter)
    {
        dialogueId = id;
        triggerOnEnter = onEnter;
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
        if (flow != null && flow.PlayDialogue(dialogueId))
        {
            accepted = true;
            GameManager.RememberObject(sceneKey);
        }
    }
}
