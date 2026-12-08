using UnityEngine;

namespace AbandonedStation
{
    public enum ClueCategory { History = 0, Danger = 1, Sound = 2 }

    public static class StationColors
    {
        public static readonly Color Mystery = new Color(0.35f, 0.62f, 1f);
        public static readonly Color Tension = new Color(1f, 0.27f, 0.22f);
        public static readonly Color Silence = new Color(1f, 0.78f, 0.3f);

        public static Color ForCategory(ClueCategory c)
        {
            switch (c)
            {
                case ClueCategory.History: return Mystery;
                case ClueCategory.Danger: return Tension;
                default: return Silence;
            }
        }
    }

    /// What the player has worked out so far (shown in the HUD, one slot per category).
    public static class StationJournal
    {
        public static readonly bool[] Found = new bool[3];
        public static readonly int[] Value = { -1, -1, -1 };   // symbol index, or knock count for Sound

        public static void Reset()
        {
            for (int i = 0; i < 3; i++) { Found[i] = false; Value[i] = -1; }
        }

        public static void Record(ClueCategory c, int value, string note)
        {
            int i = (int)c;
            if (Found[i]) return;
            Found[i] = true;
            Value[i] = value;
            StationHud.Toast(note, StationColors.ForCategory(c));
        }
    }

    /// A flat decal (scratches, emblem, gouged symbol...). It is always there and readable up close;
    /// the radio state that matches its category simply makes it much easier to see.
    public class StationClue : MonoBehaviour
    {
        public ClueCategory category = ClueCategory.Danger;

        [Header("Visibility")]
        public float farAlpha = 0.02f;
        public float nearAlpha = 0.35f;
        public float boostedAlpha = 0.95f;
        public float nearDistance = 1.6f;
        public float farDistance = 4.5f;

        [Header("Journal (only for the three puzzle clues)")]
        public bool keyClue;
        public int symbol = -1;
        public string note;

        Renderer rend;
        Material mat;
        Color baseColor;
        Camera cam;
        float lastAlpha = -1f, lastBoost = -1f;
        bool found;

        void Awake()
        {
            rend = GetComponent<Renderer>();
            mat = rend.material;
            baseColor = mat.color;
        }

        void Update()
        {
            var radio = RadioDevice.Instance;
            if (radio == null) return;
            if (cam == null) cam = Camera.main;
            if (cam == null) return;

            float boost = radio.Factor(category);
            Vector3 toClue = transform.position - cam.transform.position;
            float dist = toClue.magnitude;

            float close = 1f - Mathf.InverseLerp(nearDistance, farDistance, dist);
            float a = Mathf.Lerp(Mathf.Lerp(farAlpha, nearAlpha, close), boostedAlpha, boost);
            a *= 1f + 0.08f * Mathf.Sin(Time.time * 3f) * boost;
            a = Mathf.Clamp01(a);

            if (Mathf.Abs(a - lastAlpha) > 0.004f || Mathf.Abs(boost - lastBoost) > 0.004f)
            {
                lastAlpha = a;
                lastBoost = boost;
                Color c = Color.Lerp(baseColor, StationColors.ForCategory(category), 0.4f * boost);
                c.a = a;
                mat.color = c;
            }

            if (keyClue && !found && boost > 0.6f && dist < 7f && dist > 0.01f
                && Vector3.Dot(cam.transform.forward, toClue / dist) > 0.9f)
            {
                found = true;
                StationJournal.Record(category, symbol, note);
            }
        }
    }
}
