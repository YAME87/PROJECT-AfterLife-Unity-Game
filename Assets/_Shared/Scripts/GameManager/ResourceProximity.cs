using UnityEngine;

public class ResourceProximity : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private float nearDistance = 2f;
    [SerializeField] private float farDistance = 8f;

    private Transform player;
    private MaterialPropertyBlock propertyBlock;

    private static readonly int ProximityID =
        Shader.PropertyToID("_Proximity");

    private void Awake()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("Resource cannot find an object tagged Player.");
        }

        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }

        propertyBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        if (player == null || targetRenderer == null)
            return;

        float distance = Vector3.Distance(
            player.position,
            transform.position
        );

        //the closer to object, proximity approaching from 0 -> 1
        float proximity = 1f - Mathf.InverseLerp(
            nearDistance,
            farDistance,
            distance
        );

        targetRenderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(ProximityID, proximity);
        targetRenderer.SetPropertyBlock(propertyBlock);
    }
}