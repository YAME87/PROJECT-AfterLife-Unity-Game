using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One cell of the resource book. Its children are laid out in the ResourceBookEntry
/// prefab; ResourceBookPanel fills it from ResourceBookData using the resource below.
/// </summary>
public sealed class ResourceBookEntry : MonoBehaviour
{
    [SerializeField] private GameManager.RequiredResource resource;
    [SerializeField] private Image picture;
    [SerializeField] private TextMeshProUGUI title;
    [SerializeField] private TextMeshProUGUI description;
    [Tooltip("Shown over the picture once the resource is collected.")]
    [SerializeField] private GameObject collectedBox;

    public GameManager.RequiredResource Resource => resource;

    public void Fill(ResourceBookData.Entry entry)
    {
        title.text = entry.title;
        description.text = entry.description;
        if (entry.picture != null)
        {
            picture.sprite = entry.picture;
            picture.color = Color.white;
        }
    }

    public void SetCollected(bool collected)
    {
        collectedBox.SetActive(collected);
    }
}
