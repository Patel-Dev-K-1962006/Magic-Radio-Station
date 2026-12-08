using UnityEngine;

namespace AbandonedStation
{
    public enum RadioState { Off, Mystery, Tension, Silence }

    /// The magic radio. 1 = Mystery, 2 = Tension, 3 = Silence, 0 = off (pressing the active key again also turns it off).
    /// Everything else in the game just reads the smooth 0..1 factors below.
    public class RadioDevice : MonoBehaviour
    {
        public static RadioDevice Instance { get; private set; }

        public float fadeSpeed = 1.6f;

        public RadioState State { get; private set; }
        public float Mystery { get; private set; }
        public float Tension { get; private set; }
        public float Silence { get; private set; }

        AudioSource ambience, mysteryMelody, tensionMelody, ui;
        AudioClip click;

        public float Factor(ClueCategory c)
        {
            switch (c)
            {
                case ClueCategory.History: return Mystery;
                case ClueCategory.Danger: return Tension;
                default: return Silence;
            }
        }

        void Awake()
        {
            Instance = this;
            ambience = MakeSource("Ambience", StationAudio.Ambience(), true);
            mysteryMelody = MakeSource("Mystery Melody", StationAudio.Mystery(), true);
            tensionMelody = MakeSource("Tension Melody", StationAudio.Tension(), true);
            ui = MakeSource("Radio Click", null, false);
            ui.volume = 1f;
            click = StationAudio.Click();
            ambience.volume = 0.42f;
        }

        AudioSource MakeSource(string n, AudioClip clip, bool loop)
        {
            var go = new GameObject(n);
            go.transform.SetParent(transform, false);
            var s = go.AddComponent<AudioSource>();
            s.spatialBlend = 0f;
            s.playOnAwake = false;
            s.loop = loop;
            s.volume = 0f;
            if (clip != null) { s.clip = clip; s.Play(); }
            return s;
        }

        void Update()
        {
            if (StationInput.Key1Down) Toggle(RadioState.Mystery);
            if (StationInput.Key2Down) Toggle(RadioState.Tension);
            if (StationInput.Key3Down) Toggle(RadioState.Silence);
            if (StationInput.Key0Down && State != RadioState.Off) Set(RadioState.Off);

            float step = fadeSpeed * Time.deltaTime;
            Mystery = Mathf.MoveTowards(Mystery, State == RadioState.Mystery ? 1f : 0f, step);
            Tension = Mathf.MoveTowards(Tension, State == RadioState.Tension ? 1f : 0f, step);
            Silence = Mathf.MoveTowards(Silence, State == RadioState.Silence ? 1f : 0f, step);

            // Silence ducks the station ambience so very quiet sounds can be heard.
            ambience.volume = 0.42f * (1f - 0.93f * Silence) * (1f - 0.3f * Mathf.Max(Mystery, Tension));
            mysteryMelody.volume = Mystery * 0.5f;
            tensionMelody.volume = Tension * 0.55f;
        }

        void Toggle(RadioState s) { Set(State == s ? RadioState.Off : s); }

        void Set(RadioState s)
        {
            State = s;
            ui.PlayOneShot(click, 0.5f);
        }
    }
}
