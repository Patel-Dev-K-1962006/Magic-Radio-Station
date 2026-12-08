using UnityEngine;

namespace AbandonedStation
{
    public static class StationPuzzle
    {
        // Slot 0 = History clue (Mystery), slot 1 = Danger clue (Tension), slot 2 = Sound clue (Silence).
        // Symbols: 0 Circle, 1 Triangle, 2 Square, 3 Cross, 4 Diamond.
        // Slot 2 is told by KNOCKS: N knocks = symbol number N on the maintenance decal (3 knocks = Square).
        public static readonly int[] Solution = { 1, 3, 2 };
    }

    /// One of the three symbol slots on the keypad. Looks like a world-space button: look at it, press E / click.
    public class PuzzleSlot : MonoBehaviour
    {
        public MaintenanceDoor door;
        public Material mat;
        public Texture2D blank;
        public Texture2D[] icons;

        public int Value { get; private set; }
        public bool Locked { get; set; }
        public string Prompt { get { return Locked ? null : "Change symbol  [E / click]"; } }

        void Awake() { Value = -1; }

        void Start() { Apply(); }

        public void Cycle()
        {
            if (Locked) return;
            Value = (Value + 1) % icons.Length;
            Apply();
            if (door != null) door.OnSlotChanged(this);
        }

        void Apply()
        {
            mat.mainTexture = Value < 0 ? blank : icons[Value];
        }
    }

    /// The locked maintenance door: checks the 3-symbol code, plays feedback and lifts the door when correct.
    public class MaintenanceDoor : MonoBehaviour
    {
        public PuzzleSlot[] slots;
        public Material[] ledMats;
        public AudioSource sfx;
        public AudioClip beep, buzzer, unlock;
        public float liftHeight = 2.4f;
        public float liftTime = 2.8f;
        public Collider slabCollider;

        bool unlocked, ended;
        float openT, flash;
        Vector3 closedPos;

        public string Prompt { get { return unlocked ? null : "Maintenance door - locked.\nIt wants a three-symbol code."; } }

        void Start() { closedPos = transform.position; }

        public void OnSlotChanged(PuzzleSlot changed)
        {
            sfx.pitch = 0.9f + 0.15f * System.Array.IndexOf(slots, changed);
            sfx.PlayOneShot(beep, 0.6f);

            for (int i = 0; i < slots.Length; i++)
                if (slots[i].Value < 0) return;

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i].Value == StationPuzzle.Solution[i]) continue;
                flash = 0.7f;
                sfx.pitch = 1f;
                sfx.PlayOneShot(buzzer, 0.8f);
                return;
            }

            unlocked = true;
            for (int i = 0; i < slots.Length; i++) slots[i].Locked = true;
            sfx.pitch = 1f;
            sfx.PlayOneShot(unlock, 1f);
            StationHud.Toast("The lock releases.", new Color(0.6f, 1f, 0.7f));
        }

        void Update()
        {
            var radio = RadioDevice.Instance;
            if (radio != null)
            {
                flash -= Time.deltaTime;
                bool blink = flash > 0f && ((int)(flash * 10f) % 2 == 0);
                for (int i = 0; i < ledMats.Length; i++)
                {
                    Color c = StationColors.ForCategory((ClueCategory)i);
                    // each LED glows brighter while the matching radio state is active
                    float k = 0.25f + 0.75f * radio.Factor((ClueCategory)i);
                    if (unlocked) { c = new Color(0.4f, 1f, 0.5f); k = 1f; }
                    else if (blink) { c = new Color(1f, 0.1f, 0.1f); k = 1.2f; }
                    ledMats[i].SetColor("_EmissionColor", c * (k * 2f));
                }
            }

            if (!unlocked) return;

            if (openT < 1f)
            {
                openT = Mathf.Min(1f, openT + Time.deltaTime / liftTime);
                transform.position = closedPos + Vector3.up * Mathf.SmoothStep(0f, liftHeight, openT);
                if (openT > 0.4f && slabCollider != null) slabCollider.enabled = false;
            }

            if (!ended && StationPlayer.Instance != null)
            {
                Vector3 p = StationPlayer.Instance.transform.position;
                if (p.x > 6.5f && Mathf.Abs(p.z - 6f) < 0.8f) { ended = true; StationHud.ShowEnd(); }
            }
        }
    }
}
