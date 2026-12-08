using UnityEngine;

namespace AbandonedStation
{
    /// IMGUI HUD (no Canvas/fonts needed): radio status, journal, prompts, subtitles, screen tint.
    /// Only draws on Repaint events to keep it cheap.
    public class StationHud : MonoBehaviour
    {
        static StationHud inst;

        GUIStyle label, centered, small;
        Texture2D vignette;

        string toastText, prompt;
        Color toastColor;
        float toastTime;

        readonly string[] capText = new string[3];
        readonly float[] capTime = new float[3];

        float introTime = 12f;
        bool ended;
        float endFade;

        const string Intro = "ELM ROAD  -  closed since 1994\nFind a way through the maintenance door.";
        static readonly string[] CategoryNames = { "HISTORY", "DANGER", "SOUND" };

        public static void Toast(string text, Color color, float seconds = 4.5f)
        {
            if (inst == null) return;
            inst.toastText = text; inst.toastColor = color; inst.toastTime = seconds;
        }

        public static void Caption(string text, float seconds)
        {
            if (inst == null) return;
            int slot = 0;
            for (int i = 0; i < 3; i++)
            {
                if (inst.capTime[i] <= 0f) { slot = i; break; }
                if (inst.capTime[i] < inst.capTime[slot]) slot = i;
            }
            inst.capText[slot] = text;
            inst.capTime[slot] = seconds;
        }

        public static void SetPrompt(string p) { if (inst != null) inst.prompt = p; }
        public static void ShowEnd() { if (inst != null) inst.ended = true; }

        void Awake() { inst = this; vignette = StationTextures.Vignette(); }
        void OnDestroy() { if (inst == this) inst = null; }

        void Update()
        {
            float dt = Time.deltaTime;
            toastTime -= dt;
            introTime -= dt;
            for (int i = 0; i < 3; i++) capTime[i] -= dt;
            if (ended) endFade = Mathf.Min(1f, endFade + dt * 0.35f);
        }

        void EnsureStyles()
        {
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { richText = true, alignment = TextAnchor.MiddleCenter, wordWrap = true };
                centered = new GUIStyle(label);
                small = new GUIStyle(label);
            }
            label.fontSize = Mathf.Max(13, Mathf.RoundToInt(Screen.height * 0.024f));
            centered.fontSize = Mathf.RoundToInt(label.fontSize * 1.35f);
            small.fontSize = Mathf.RoundToInt(label.fontSize * 0.8f);
        }

        static void Fill(Rect r, Color c)
        {
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
        }

        static void Frame(Rect r, Color c, float t)
        {
            Fill(new Rect(r.x, r.y, r.width, t), c);
            Fill(new Rect(r.x, r.yMax - t, r.width, t), c);
            Fill(new Rect(r.x, r.y, t, r.height), c);
            Fill(new Rect(r.xMax - t, r.y, t, r.height), c);
        }

        static void Text(Rect r, string s, GUIStyle st, Color c)
        {
            st.normal.textColor = c;
            GUI.Label(r, s, st);
        }

        void OnGUI()
        {
            if (Event.current.type != EventType.Repaint) return;
            var radio = RadioDevice.Instance;
            if (radio == null) return;
            EnsureStyles();

            float W = Screen.width, H = Screen.height;
            int fs = label.fontSize;
            var full = new Rect(0, 0, W, H);
            Color prev = GUI.color;

            // ---- screen tint + vignette
            Color m = StationColors.Mystery, t = StationColors.Tension;
            Fill(full, new Color(m.r, m.g, m.b, 0.10f * radio.Mystery));
            Fill(full, new Color(t.r, t.g, t.b, 0.12f * radio.Tension));
            GUI.color = new Color(0f, 0f, 0f, Mathf.Clamp01(0.45f + 0.35f * radio.Silence + 0.2f * radio.Tension));
            GUI.DrawTexture(full, vignette);

            // ---- crosshair
            bool hasPrompt = !string.IsNullOrEmpty(prompt);
            float ch = hasPrompt ? 8f : 4f;
            Fill(new Rect(W * 0.5f - ch * 0.5f, H * 0.5f - ch * 0.5f, ch, ch),
                 hasPrompt ? new Color(1f, 0.9f, 0.6f, 0.95f) : new Color(1f, 1f, 1f, 0.55f));

            // ---- interaction prompt
            if (hasPrompt)
                Text(new Rect(0, H * 0.5f + fs * 1.2f, W, fs * 2f), prompt, label, new Color(1f, 0.93f, 0.75f, 1f));

            // ---- radio bar (bottom)
            float bw = Mathf.Min(W * 0.92f, fs * 30f), cellW = bw / 3f, x0 = (W - bw) * 0.5f, y0 = H - fs * 3.3f;
            DrawRadioCell(new Rect(x0, y0, cellW, fs * 1.6f), "[1] MYSTERY", StationColors.Mystery, radio.Mystery);
            DrawRadioCell(new Rect(x0 + cellW, y0, cellW, fs * 1.6f), "[2] TENSION", StationColors.Tension, radio.Tension);
            DrawRadioCell(new Rect(x0 + cellW * 2f, y0, cellW, fs * 1.6f), "[3] SILENCE", StationColors.Silence, radio.Silence);
            Text(new Rect(0, y0 + fs * 2.1f, W, fs * 1.3f), "WASD move   Shift sprint   E / click interact   0 radio off   Esc free mouse", small, new Color(1f, 1f, 1f, 0.35f));

            // ---- journal (top right)
            float sz = H * 0.075f, gap = sz * 0.2f, jx = W - (sz * 3f + gap * 2f) - W * 0.02f, jy = H * 0.03f;
            for (int i = 0; i < 3; i++)
            {
                var cat = (ClueCategory)i;
                Color cc = StationColors.ForCategory(cat);
                var r = new Rect(jx + i * (sz + gap), jy, sz, sz);
                Fill(r, new Color(0f, 0f, 0f, 0.5f));
                Frame(r, new Color(cc.r, cc.g, cc.b, StationJournal.Found[i] ? 0.95f : 0.35f), 2f);
                if (StationJournal.Found[i])
                {
                    if (cat == ClueCategory.Sound)
                        Text(r, StationJournal.Value[i] + "\nknocks", small, cc);
                    else
                    {
                        GUI.color = cc;
                        GUI.DrawTexture(new Rect(r.x + sz * 0.12f, r.y + sz * 0.12f, sz * 0.76f, sz * 0.76f), StationTextures.SymbolIcon(StationJournal.Value[i]));
                    }
                }
                else Text(r, "?", centered, new Color(cc.r, cc.g, cc.b, 0.4f));
                Text(new Rect(r.x - gap, r.yMax, r.width + gap * 2f, fs * 1.2f), CategoryNames[i], small, new Color(cc.r, cc.g, cc.b, 0.75f));
            }

            // ---- toast (top centre)
            if (toastTime > 0f)
            {
                float a = Mathf.Clamp01(toastTime);
                var r = new Rect(W * 0.2f, H * 0.06f, W * 0.6f, fs * 2.4f);
                Fill(r, new Color(0f, 0f, 0f, 0.45f * a));
                Text(r, toastText, label, new Color(toastColor.r, toastColor.g, toastColor.b, a));
            }

            // ---- subtitles for sounds
            float cy = y0 - fs * 1.7f;
            for (int i = 0; i < 3; i++)
            {
                if (capTime[i] <= 0f || string.IsNullOrEmpty(capText[i])) continue;
                Text(new Rect(0, cy, W, fs * 1.4f), "<i>" + capText[i] + "</i>", label, new Color(1f, 0.85f, 0.5f, Mathf.Clamp01(capTime[i])));
                cy -= fs * 1.5f;
            }

            // ---- intro
            if (introTime > 0f)
                Text(new Rect(W * 0.1f, H * 0.58f, W * 0.8f, fs * 4f), Intro, centered, new Color(1f, 1f, 1f, Mathf.Clamp01(introTime * 0.5f)));

            // ---- end screen
            if (ended)
            {
                Fill(full, new Color(0f, 0f, 0f, 0.88f * endFade));
                Text(new Rect(0, H * 0.4f, W, fs * 5f), "The door grinds open.\nThe dark beyond is not empty.\n\n<b>Prototype complete</b>", centered, new Color(1f, 1f, 1f, endFade));
            }

            GUI.color = prev;
        }

        static void DrawRadioCell(Rect r, string s, Color c, float f)
        {
            Fill(new Rect(r.x + 6f, r.y, r.width - 12f, r.height), new Color(0f, 0f, 0f, 0.35f + 0.2f * f));
            Text(r, s, CellStyle, new Color(c.r, c.g, c.b, 0.45f + 0.55f * f));
            Fill(new Rect(r.x + 6f, r.yMax - 3f, (r.width - 12f) * f, 3f), c);
        }

        static GUIStyle CellStyle
        {
            get
            {
                if (inst == null) return GUI.skin.label;
                return inst.label;
            }
        }
    }
}
