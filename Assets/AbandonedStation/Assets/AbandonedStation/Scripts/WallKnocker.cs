using UnityEngine;

namespace AbandonedStation
{
    /// "Something is moving inside the wall." A hidden 3D sound source: it drags along the wall, then knocks N times, forever.
    /// The ambience normally drowns it out; the Silence radio state ducks the ambience so it comes through.
    public class WallKnocker : MonoBehaviour
    {
        public int knockCount = 3;
        public Vector3 pathStart, pathEnd;

        AudioSource src;
        AudioClip knock, scrape;
        int phase, heard, knocksDone;
        float timer, scrapeT, scrapeLen;
        Transform listener;
        static readonly string[] Words = { "zero", "one", "two", "three", "four", "five" };

        void Awake()
        {
            src = gameObject.AddComponent<AudioSource>();
            src.spatialBlend = 1f;
            src.rolloffMode = AudioRolloffMode.Linear;
            src.minDistance = 1.5f;
            src.maxDistance = 16f;
            src.dopplerLevel = 0f;
            src.playOnAwake = false;
            src.volume = 0.05f;
            knock = StationAudio.Knock();
            scrape = StationAudio.Scrape();
            scrapeLen = scrape.length;
            timer = 5f;
        }

        void Start() { transform.position = pathEnd; }

        void Update()
        {
            var radio = RadioDevice.Instance;
            if (radio == null) return;
            if (listener == null) { if (Camera.main == null) return; listener = Camera.main.transform; }

            float sil = radio.Silence;
            src.volume = Mathf.Lerp(0.05f, 1f, sil);   // barely there unless you are listening for it

            float dist = Vector3.Distance(listener.position, transform.position);
            bool audible = sil > 0.45f && dist < 13f;
            timer -= Time.deltaTime;

            switch (phase)
            {
                case 0:   // waiting
                    if (timer <= 0f)
                    {
                        phase = 1;
                        scrapeT = 0f;
                        transform.position = pathStart;
                        src.PlayOneShot(scrape, 1f);
                        if (audible) StationHud.Caption("*something drags inside the wall*", 3f);
                    }
                    break;

                case 1:   // dragging along the wall
                    scrapeT += Time.deltaTime;
                    transform.position = Vector3.Lerp(pathStart, pathEnd, Mathf.Clamp01(scrapeT / scrapeLen));
                    if (scrapeT >= scrapeLen) { phase = 2; timer = 1.1f; heard = 0; knocksDone = 0; transform.position = pathEnd; }
                    break;

                case 2:   // knocking
                    if (timer <= 0f)
                    {
                        src.PlayOneShot(knock, 1f);
                        if (audible) { heard++; StationHud.Caption("*knock*", 1.2f); }
                        timer = 0.6f;
                        knocksDone++;
                        if (knocksDone >= knockCount) { phase = 3; timer = 0.9f; }
                    }
                    break;

                case 3:
                    if (timer <= 0f)
                    {
                        if (heard >= knockCount && dist < 9.5f)
                            StationJournal.Record(ClueCategory.Sound, knockCount,
                                "Knocking inside the wall: " + Words[Mathf.Clamp(knockCount, 0, 5)] + ".");
                        phase = 0;
                        timer = 5f;
                    }
                    break;
            }
        }
    }
}
