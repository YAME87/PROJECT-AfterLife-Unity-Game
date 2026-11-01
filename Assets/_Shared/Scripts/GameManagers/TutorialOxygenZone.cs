using UnityEngine;

// The starting valley is safe until the player crosses its boundary.
[RequireComponent(typeof(BoxCollider))]
public sealed class TutorialOxygenZone : MonoBehaviour
{
    private BoxCollider zone;
    private Transform player;

    private void Awake()
    {
        zone = GetComponent<BoxCollider>();
        zone.isTrigger = true;
    }

    private void Update()
    {
        GameManager manager = GameManager.Instance;
        if (manager == null || !manager.IsTutorialOxygenPaused) return;

        if (player == null)
        {
            PlayerOxygenConsumption oxygen = FindFirstObjectByType<PlayerOxygenConsumption>();
            if (oxygen == null) return;
            player = oxygen.transform;
        }

        // Also catches a teleport or a missed trigger-exit event.
        Vector3 localPosition = zone.transform.InverseTransformPoint(player.position) - zone.center;
        Vector3 halfSize = zone.size * 0.5f;
        if (Mathf.Abs(localPosition.x) > halfSize.x ||
            Mathf.Abs(localPosition.y) > halfSize.y ||
            Mathf.Abs(localPosition.z) > halfSize.z)
            manager.LeaveTutorialZone();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerOxygenConsumption>() != null)
            GameManager.Instance?.LeaveTutorialZone();
    }

    private void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }
}
