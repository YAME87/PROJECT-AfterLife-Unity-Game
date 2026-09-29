using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class HazardousArea : MonoBehaviour
{
    [SerializeField, Min(1f)] private float oxygenConsumptionMultiplier = 3f;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerOxygenConsumption player =
            other.GetComponentInParent<PlayerOxygenConsumption>();

        if (player != null)
        {
            player.EnterHazard(this, oxygenConsumptionMultiplier);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerOxygenConsumption player =
            other.GetComponentInParent<PlayerOxygenConsumption>();

        if (player != null)
        {
            player.ExitHazard(this);
        }
    }

    private void OnValidate()
    {
        oxygenConsumptionMultiplier = Mathf.Max(1f, oxygenConsumptionMultiplier);

        Collider areaCollider = GetComponent<Collider>();
        if (areaCollider != null)
        {
            areaCollider.isTrigger = true;
        }
    }
}
