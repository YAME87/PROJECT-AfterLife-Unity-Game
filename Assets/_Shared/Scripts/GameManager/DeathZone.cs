using UnityEngine;

// Put on a trigger collider (e.g. a big flat box under the map). The player dies on contact.
[DisallowMultipleComponent]
[RequireComponent(typeof(Collider))]
public sealed class DeathZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerOxygenConsumption>() == null) return;
        if (GameManager.Instance != null) GameManager.Instance.KillPlayer();
    }

    private void OnDrawGizmos()
    {
        Collider area = GetComponent<Collider>();
        if (area == null) return;

        Gizmos.color = new Color(1f, 0.1f, 0.1f, 0.35f);
        Gizmos.matrix = transform.localToWorldMatrix;
        if (area is BoxCollider box) Gizmos.DrawCube(box.center, box.size);
    }
}
