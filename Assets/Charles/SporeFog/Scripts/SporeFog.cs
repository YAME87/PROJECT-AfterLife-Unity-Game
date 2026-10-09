using UnityEngine;

namespace Kings.Effects
{
    [ExecuteAlways]
    [DisallowMultipleComponent]
    public sealed class SporeFog : MonoBehaviour
    {
        [Min(0.5f)] public float radius = 3.5f;
        [Min(0.5f)] public float height = 4f;
        [Tooltip("Round footprint (cylinder) instead of a square box.")] public bool circular = true;
        [Range(0.2f, 3f)] public float density = 2.2f;
        public Color shadowColour = new Color(0.28f, 0.025f, 0.12f, 0.88f);
        public Color cloudColour = new Color(0.8f, 0.055f, 0.31f, 0.9f);
        [ColorUsage(true, true)] public Color sporeColour = new Color(3f, 0.15f, 2.1f, 0.85f);
        public Material cloudMaterial;
        public Material sporeMaterial;
        [Range(0.05f, 4f)] public float boundarySoftness = 0.35f;
        [Tooltip("Circular only: how unevenly the rim and top are pulled inwards.")]
        [Range(0f, 1f)] public float edgeIrregularity = 0.5f;
        private ParticleSystemRenderer[] fogRenderers;
        private MaterialPropertyBlock boundsProperties;

        private void OnEnable() { RefreshBounds(); }
        private void LateUpdate() { RefreshBounds(); }

        private void RefreshBounds()
        {
            if (fogRenderers == null) fogRenderers = GetComponentsInChildren<ParticleSystemRenderer>();
            if (boundsProperties == null) boundsProperties = new MaterialPropertyBlock();
            foreach (var renderer in fogRenderers)
            {
                if (renderer == null) continue;
                renderer.GetPropertyBlock(boundsProperties);
                boundsProperties.SetMatrix("_FogWorldToLocal", transform.worldToLocalMatrix);
                boundsProperties.SetVector("_FogHalfExtents", new Vector4(radius, height * 0.5f, radius, 0));
                boundsProperties.SetVector("_FogCentre", new Vector4(0, height * 0.5f, 0, 0));
                boundsProperties.SetFloat("_FogFeather", boundarySoftness);
                boundsProperties.SetFloat("_FogCircular", circular ? 1f : 0f);
                boundsProperties.SetFloat("_FogIrregularity", circular ? edgeIrregularity : 0f);
                renderer.SetPropertyBlock(boundsProperties);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(1f, 0.15f, 0.65f, 1f);
            if (!circular)
            {
                Gizmos.DrawWireCube(Vector3.up * height * 0.5f, new Vector3(radius * 2f, height, radius * 2f));
                return;
            }
            const int segments = 48;
            for (int i = 0; i < segments; i++)
            {
                float a = i * Mathf.PI * 2f / segments;
                float b = (i + 1) * Mathf.PI * 2f / segments;
                Vector3 from = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius;
                Vector3 to = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * radius;
                Gizmos.DrawLine(from, to);
                Gizmos.DrawLine(from + Vector3.up * height, to + Vector3.up * height);
                if (i % 12 == 0) Gizmos.DrawLine(from, from + Vector3.up * height);
            }
        }

        // All motion is local: relocating the root relocates the whole fixed patch.
        [ContextMenu("Apply Fog Settings")]
        public void ApplySettings()
        {
            radius = Mathf.Max(0.5f, radius);
            height = Mathf.Max(0.5f, height);
            Configure("Dense clouds", 11f, 14f * density, radius * 1.05f, shadowColour, cloudColour, false, 341u);
            Configure("Drifting edges", 9f, 5f * density, radius * 0.8f,
                new Color(cloudColour.r, cloudColour.g, cloudColour.b, 0.26f),
                new Color(0.65f, 0.04f, 0.4f, 0.42f), false, 719u);
            Configure("Glowing spores", 7f, 4f * density, 0.075f, sporeColour, sporeColour, true, 127u);
            fogRenderers = GetComponentsInChildren<ParticleSystemRenderer>();
            RefreshBounds();
            var trigger = GetComponent<BoxCollider>();
            if (trigger != null)
            {
                trigger.center = Vector3.up * height * 0.5f;
                trigger.size = new Vector3(radius * 2f, height, radius * 2f);
                trigger.isTrigger = true;
            }
        }

        private void Configure(string childName, float lifetime, float rate, float size,
            Color first, Color second, bool spores, uint seed)
        {
            var child = transform.Find(childName);
            if (child == null)
            {
                child = new GameObject(childName).transform;
                child.SetParent(transform, false);
            }
            child.localPosition = Vector3.up * height * 0.5f;
            var ps = child.GetComponent<ParticleSystem>();
            if (ps == null) ps = child.gameObject.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.useAutoRandomSeed = false;
            ps.randomSeed = seed;
            var main = ps.main;
            main.duration = lifetime;
            main.loop = true;
            main.prewarm = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * 0.7f, lifetime);
            main.startSpeed = 0f;
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.65f, size * 1.3f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.startColor = new ParticleSystem.MinMaxGradient(first, second);
            main.maxParticles = Mathf.CeilToInt(rate * lifetime) + 16;
            var emission = ps.emission;
            emission.enabled = true;
            emission.rateOverTime = rate;
            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(radius * 1.4f, height * 0.7f, radius * 1.4f);
            var noise = ps.noise;
            noise.enabled = true;
            noise.strength = spores ? 0.12f : 0.22f;
            noise.frequency = spores ? 0.35f : 0.16f;
            noise.scrollSpeed = 0.12f;
            noise.damping = true;
            noise.quality = ParticleSystemNoiseQuality.Medium;
            var spin = ps.rotationOverLifetime;
            spin.enabled = !spores;
            spin.z = new ParticleSystem.MinMaxCurve(-0.07f, 0.07f);
            var colour = ps.colorOverLifetime;
            colour.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.18f),
                    new GradientAlphaKey(0.85f, 0.7f), new GradientAlphaKey(0, 1) });
            colour.color = gradient;
            var growth = ps.sizeOverLifetime;
            growth.enabled = true;
            growth.size = new ParticleSystem.MinMaxCurve(1f,
                AnimationCurve.EaseInOut(0, 0.65f, 1, 1.15f));
            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial = spores ? sporeMaterial : cloudMaterial;
            renderer.sortMode = ParticleSystemSortMode.Distance;
            renderer.maxParticleSize = 1f;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            if (Application.isPlaying) ps.Play();
        }
    }
}
