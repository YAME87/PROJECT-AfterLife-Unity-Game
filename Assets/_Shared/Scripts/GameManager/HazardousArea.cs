using UnityEngine;

// Decides the HUD icon and the colour of the toxicity part of the oxygen bar.
public enum HazardType
{
    Toxic,
    Fire
}

[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class HazardousArea : MonoBehaviour
{
    [SerializeField] private HazardType type = HazardType.Toxic;
    [SerializeField, Min(1f)] private float oxygenConsumptionMultiplier = 3f;
    [SerializeField, Min(0f)] private float toxicityPerSecond = 3f;

    public HazardType Type => type;

    private void Start()
    {
        // The existing ground disc is easy to miss among foliage and terrain.
        // A raised boundary makes the hazardous volume legible during play.
        CapsuleCollider area = GetComponent<CapsuleCollider>();
        MeshRenderer disc = GetComponent<MeshRenderer>();
        if (area == null || disc == null) return;

        GameObject marker = new GameObject("Toxic Region Boundary");
        marker.transform.SetParent(transform, false);
        LineRenderer line = marker.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.loop = true;
        line.positionCount = 48;
        line.widthMultiplier = 0.12f;
        line.numCornerVertices = 4;
        line.numCapVertices = 4;
        line.sharedMaterial = disc.sharedMaterial;

        Vector3 center = transform.TransformPoint(area.center) + Vector3.up * 0.9f;
        float radius = area.radius * Mathf.Max(
            Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.z));
        for (int i = 0; i < line.positionCount; i++)
        {
            float angle = i * Mathf.PI * 2f / line.positionCount;
            line.SetPosition(i, center + new Vector3(
                Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius));
        }
    }

    private void OnDrawGizmosSelected()
    {
        CapsuleCollider area = GetComponent<CapsuleCollider>();
        if (area == null) return;
        Gizmos.DrawWireSphere(transform.TransformPoint(area.center),
            area.radius * Mathf.Max(Mathf.Abs(transform.lossyScale.x),
                                    Mathf.Abs(transform.lossyScale.z)));
    }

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
            player.EnterHazard(this, oxygenConsumptionMultiplier, toxicityPerSecond);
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
        toxicityPerSecond = Mathf.Max(0f, toxicityPerSecond);

        Collider areaCollider = GetComponent<Collider>();
        if (areaCollider != null)
        {
            areaCollider.isTrigger = true;
        }
    }
}
