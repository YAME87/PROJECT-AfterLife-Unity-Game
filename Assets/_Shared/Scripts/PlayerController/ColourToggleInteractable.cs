using UnityEngine;

namespace Afterlife.Interaction
{
    /// <summary>
    /// Simple prototype target that changes colour whenever the player interacts with it.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Renderer))]
    public sealed class ColourToggleInteractable : MonoBehaviour, IInteractable
    {
        private static readonly int ColourProperty = Shader.PropertyToID("_Color");
        private static readonly int BaseColourProperty = Shader.PropertyToID("_BaseColor");

        [Header("Prompt Text")]
        [SerializeField] private string activatePrompt = "Activate sample";
        [SerializeField] private string deactivatePrompt = "Deactivate sample";

        [Header("Appearance")]
        [SerializeField] private Color inactiveColour = new Color(0.55f, 0.55f, 0.55f, 1f);
        [SerializeField] private Color activeColour = new Color(0.1f, 0.9f, 1f, 1f);
        [SerializeField] private bool startsActive;

        private Renderer targetRenderer;
        private MaterialPropertyBlock propertyBlock;

        public string InteractionPrompt => isActive ? deactivatePrompt : activatePrompt;

        public bool IsActive => isActive;

        private bool isActive;

        private void Awake()
        {
            targetRenderer = GetComponent<Renderer>();
            propertyBlock = new MaterialPropertyBlock();
            SetActive(startsActive);
        }

        public void Interact(GameObject interactor)
        {
            SetActive(!isActive);
        }

        public void SetActive(bool active)
        {
            isActive = active;

            if (targetRenderer == null)
            {
                return;
            }

            Color targetColour = isActive ? activeColour : inactiveColour;

            targetRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetColor(ColourProperty, targetColour);
            propertyBlock.SetColor(BaseColourProperty, targetColour);
            targetRenderer.SetPropertyBlock(propertyBlock);
        }
    }
}
