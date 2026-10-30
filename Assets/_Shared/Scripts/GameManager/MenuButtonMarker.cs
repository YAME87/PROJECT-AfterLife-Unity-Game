using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Add to a Button. While hovered or selected it shows a separate marker text (">")
// just left of the label. The label itself is never changed, so it stays centred.
public sealed class MenuButtonMarker : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private TMP_Text markerLabel;
    [SerializeField] private float gap = 20f;

    private bool hovered;
    private bool selected;

    private void Awake()
    {
        if (label == null)
        {
            foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
            {
                if (text != markerLabel) { label = text; break; }
            }
        }
    }

    private void OnEnable()
    {
        hovered = selected = false;
        Refresh();
    }

    public void OnPointerEnter(PointerEventData eventData) { hovered = true; Refresh(); }
    public void OnPointerExit(PointerEventData eventData) { hovered = false; Refresh(); }
    public void OnSelect(BaseEventData eventData) { selected = true; Refresh(); }
    public void OnDeselect(BaseEventData eventData) { selected = false; Refresh(); }

    private void Refresh()
    {
        if (markerLabel == null) return;

        bool active = hovered || selected;
        markerLabel.gameObject.SetActive(active);
        if (!active || label == null) return;

        // Park the marker against the left edge of the word, whatever its length.
        RectTransform rect = markerLabel.rectTransform;
        rect.anchoredPosition = new Vector2(
            -label.preferredWidth * 0.5f - gap, rect.anchoredPosition.y);
    }
}
