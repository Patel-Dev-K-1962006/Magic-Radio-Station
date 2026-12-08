using UnityEngine;

namespace AbandonedStation
{
    /// A ceiling tube + its light. Flickers more under Tension, dims a little under Silence.
    public class FlickerLight : MonoBehaviour
    {
        public Light lamp;
        public Renderer tube;
        public float baseIntensity = 0.9f;
        public float baseEmission = 2f;
        public float brokenness = 0.1f;
        public Color emissionColor = new Color(0.85f, 0.95f, 1f);

        Material mat;
        float seed;

        void Start()
        {
            mat = tube.sharedMaterial;
            seed = Random.value * 100f;
        }

        void Update()
        {
            var r = RadioDevice.Instance;
            float tens = r != null ? r.Tension : 0f;
            float sil = r != null ? r.Silence : 0f;

            float n = Mathf.PerlinNoise(Time.time * 9f, seed);
            float threshold = Mathf.Lerp(0.08f, 0.5f, Mathf.Clamp01(brokenness + tens * 0.5f));
            float k = (n < threshold ? 0.05f : 1f) * (1f - 0.35f * sil);

            mat.SetColor("_EmissionColor", emissionColor * (baseEmission * k));
            if (lamp != null) lamp.intensity = baseIntensity * k;
        }
    }

    /// Red lamp above the maintenance door. Pulses while Tension plays.
    public class EmergencyLamp : MonoBehaviour
    {
        public Light lamp;
        public Material mat;

        void Update()
        {
            var r = RadioDevice.Instance;
            float tens = r != null ? r.Tension : 0f;
            float k = 0.12f + 0.88f * tens * (0.5f + 0.5f * Mathf.Sin(Time.time * 5f));
            mat.SetColor("_EmissionColor", new Color(1f, 0.1f, 0.05f) * (k * 3f));
            if (lamp != null) lamp.intensity = 1.6f * k;
        }
    }

    /// The vending machine: lit glass that stutters under Mystery, and the "reflection" of someone standing behind you.
    /// The reflection is a real planar reflection of a fixed spot on the platform, so it slides across the glass as you move.
    /// It fades out when you look at the spot where the figure would be standing: you turn around, nobody there.
    public class StationVendingFx : MonoBehaviour
    {
        public Material glassMat;
        public Light glow;
        public Renderer ghostRenderer;
        public Material ghostMat;

        public float frontX = 5.15f;
        public Vector2 zRange, yRange;
        public Vector3 ghostPos = new Vector3(1.5f, 0f, -1.6f);
        public float ghostHeight = 1.8f, ghostWidth = 0.9f;
        public float baseEmission = 1.2f, baseLight = 1.4f;

        Camera cam;
        Transform ghostTf;
        bool seen, saidNobody;

        void Start()
        {
            ghostTf = ghostRenderer.transform;
            ghostTf.rotation = Quaternion.LookRotation(Vector3.right, Vector3.up);   // faces -X, toward the platform
        }

        void Update()
        {
            var radio = RadioDevice.Instance;
            if (radio == null) return;
            if (cam == null) cam = Camera.main;
            if (cam == null) return;

            float m = radio.Mystery;

            // ---- flicker: a rare dim when idle, hard stutter while Mystery plays
            float stutterNoise = Mathf.PerlinNoise(Time.time * 16f, 1.7f);
            float idleNoise = Mathf.PerlinNoise(Time.time * 0.8f, 9.3f);
            float idle = idleNoise > 0.86f ? 0.35f : 1f;
            float stutter = stutterNoise < 0.38f ? 0.08f : 1f;
            float k = idle * Mathf.Lerp(1f, stutter, m);
            glassMat.SetColor("_EmissionColor", Color.white * (baseEmission * k));
            glow.intensity = baseLight * k;

            // ---- reflection
            Vector3 c = cam.transform.position;
            Vector3 image = new Vector3(2f * frontX - ghostPos.x, ghostPos.y + ghostHeight * 0.5f, ghostPos.z);
            Vector3 dir = image - c;
            Vector3 toGhost = (ghostPos + Vector3.up * 1.2f) - c;
            float gaze = Vector3.Dot(cam.transform.forward, toGhost.normalized);
            float alpha = 0f;

            if (c.x < frontX - 0.05f && dir.x > 0.01f)
            {
                float t = (frontX - c.x) / dir.x;               // where the camera->image ray crosses the glass plane
                Vector3 hit = c + dir * t;
                float edge = Mathf.Min(Mathf.Min(hit.z - zRange.x, zRange.y - hit.z), Mathf.Min(hit.y - yRange.x, yRange.y - hit.y));
                float edgeK = Mathf.Clamp01(edge / 0.18f);
                float away = 1f - Mathf.InverseLerp(0.5f, 0.85f, gaze);
                alpha = Mathf.Lerp(0.03f, 0.62f, m) * edgeK * away;
                ghostTf.position = new Vector3(frontX - 0.012f, hit.y, hit.z);
                ghostTf.localScale = new Vector3(ghostWidth * t, ghostHeight * t, 1f);
            }

            ghostRenderer.enabled = alpha > 0.004f;
            ghostMat.color = new Color(0.02f, 0.02f, 0.03f, alpha);

            if (!seen && alpha > 0.3f)
            {
                seen = true;
                StationHud.Toast("In the glass: someone is standing behind you.", StationColors.Mystery);
            }
            else if (seen && !saidNobody && m > 0.5f && gaze > 0.8f)
            {
                saidNobody = true;
                StationHud.Toast("You turn around. Nobody there.", StationColors.Mystery);
            }
        }
    }
}
