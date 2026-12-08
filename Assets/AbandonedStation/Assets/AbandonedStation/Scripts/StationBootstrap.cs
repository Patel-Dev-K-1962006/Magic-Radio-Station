using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AbandonedStation
{
    /// Builds the whole level at runtime (geometry, textures, clues, player, radio, HUD).
    /// Put this on one empty GameObject in an empty scene, or use Tools > Abandoned Station > Create And Open Scene.
    /// The level itself lives in StationBootstrap.Level.cs and the clue placement in StationBootstrap.Clues.cs.
    public partial class StationBootstrap : MonoBehaviour
    {
        [Tooltip("Merge the static level geometry into a few meshes (fewer draw calls).")]
        public bool staticBatching = true;

        const float CH = 4.6f;        // ceiling height
        const float BackX = 6f;       // x of the platform-side wall
        static readonly Vector3 StartPos = new Vector3(3f, 0.05f, -6.2f);

        Transform root;               // static geometry (batched at the end)
        Transform dyn;                // everything that moves, changes or is a clue
        Transform doorRoot;           // the lifting door (clues can be parented to it)
        Transform playerTf;
        Shader lit, sprite;
        Font font;
        Texture2D concrete, tiles;
        readonly Dictionary<string, Material> matCache = new Dictionary<string, Material>();

        void Awake()
        {
            StationJournal.Reset();
            foreach (var c in Camera.allCameras) c.gameObject.SetActive(false);   // we bring our own camera

            root = new GameObject("Station (static)").transform;
            dyn = new GameObject("Station (dynamic)").transform;
            lit = PickLit();
            sprite = Shader.Find("Sprites/Default");
            concrete = StationTextures.Concrete(1);
            tiles = StationTextures.Tiles();
            try { font = Font.CreateDynamicFontFromOSFont(new[] { "Arial", "Helvetica", "Liberation Sans", "DejaVu Sans" }, 64); }
            catch { font = null; }

            SetupAtmosphere();
            BuildRoom();
            BuildStairs();
            BuildTrain();
            BuildPlatformProps();
            BuildVendingMachine();
            BuildMaintenanceDoor();
            BuildLights();
            BuildClues();
            BuildPlayerAndRadio();

            if (staticBatching) StaticBatchingUtility.Combine(root.gameObject);
        }

        // ------------------------------------------------------------ helpers
        static Shader PickLit()
        {
            Shader s = null;
            if (GraphicsSettings.currentRenderPipeline != null) s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Standard");
            if (s == null) s = Shader.Find("Universal Render Pipeline/Lit");
            if (s == null) s = Shader.Find("Unlit/Color");
            return s;
        }

        /// Cached material: identical settings share one material (fewer draw calls, less memory).
        Material Lit(Color c, Texture2D tex = null, float tx = 1f, float ty = 1f, float smooth = 0.08f)
        {
            string key = c.ToString() + "|" + (tex != null ? tex.GetInstanceID() : 0) + "|" + tx.ToString("F2") + "|" + ty.ToString("F2") + "|" + smooth.ToString("F2");
            Material m;
            if (matCache.TryGetValue(key, out m)) return m;
            m = new Material(lit);
            m.color = c;
            if (tex != null) { m.mainTexture = tex; m.mainTextureScale = new Vector2(tx, ty); }
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smooth);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smooth);
            matCache[key] = m;
            return m;
        }

        /// A NEW emissive material (not cached, because scripts animate it).
        Material Glow(Color c, float intensity)
        {
            var m = new Material(lit);
            m.color = new Color(c.r * 0.3f, c.g * 0.3f, c.b * 0.3f, 1f);
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", c * intensity);
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            return m;
        }

        GameObject Box(string n, Vector3 c, Vector3 s, Material m, Transform parent = null, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = n;
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = c;
            go.transform.localScale = s;
            go.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) Destroy(go.GetComponent<Collider>());
            return go;
        }

        GameObject BoxRot(string n, Vector3 c, Vector3 s, Vector3 euler, Material m)
        {
            var go = Box(n, c, s, m);
            go.transform.localRotation = Quaternion.Euler(euler);
            return go;
        }

        GameObject Cyl(string n, Vector3 c, float diameter, float length, bool alongZ, Material m, bool collider)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = n;
            go.transform.SetParent(root, false);
            go.transform.localPosition = c;
            go.transform.localRotation = alongZ ? Quaternion.Euler(90f, 0f, 0f) : Quaternion.identity;
            go.transform.localScale = new Vector3(diameter, length * 0.5f, diameter);
            go.GetComponent<Renderer>().sharedMaterial = m;
            if (!collider) Destroy(go.GetComponent<Collider>());
            return go;
        }

        /// A flat quad lying on a surface. 'normal' is the direction it faces (towards the viewer).
        GameObject MakeQuad(string n, Vector3 pos, Vector3 normal, Vector2 size, Texture2D tex, Color color, float roll, Transform parent)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = n;
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent != null ? parent : dyn, true);
            Vector3 up = Mathf.Abs(Vector3.Dot(normal, Vector3.up)) > 0.9f ? Vector3.forward : Vector3.up;
            go.transform.position = pos;
            go.transform.rotation = Quaternion.AngleAxis(roll, normal) * Quaternion.LookRotation(-normal, up);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var m = new Material(sprite);
            m.mainTexture = tex;
            m.color = color;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go;
        }

        StationClue AddClue(ClueCategory cat, string n, Vector3 surfacePos, Vector3 normal, Vector2 size, Texture2D mask, Color color, float roll, Transform parent = null)
        {
            var go = MakeQuad(n, surfacePos + normal * 0.015f, normal, size, mask, new Color(color.r, color.g, color.b, 0.05f), roll, parent);
            var clue = go.AddComponent<StationClue>();   // Awake reads the material colour, so the material is set first
            clue.category = cat;
            return clue;
        }

        void Label(string text, Vector3 pos, Vector3 normal, float charSize, Color col)
        {
            if (font == null) return;
            var go = new GameObject("Label");
            go.transform.SetParent(dyn, true);
            go.transform.position = pos + normal * 0.02f;
            go.transform.rotation = Quaternion.LookRotation(-normal, Vector3.up);
            var tm = go.AddComponent<TextMesh>();
            tm.text = text;
            tm.font = font;
            tm.fontSize = 64;
            tm.characterSize = charSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = col;
            go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        }

        // ------------------------------------------------------------ atmosphere / player / radio
        void SetupAtmosphere()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.17f, 0.18f, 0.21f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.028f;
            RenderSettings.fogColor = new Color(0.05f, 0.06f, 0.07f);
        }

        void BuildPlayerAndRadio()
        {
            var p = new GameObject("Player");
            p.transform.position = StartPos;
            var pc = p.AddComponent<StationPlayer>();          // also adds the CharacterController
            var cc = p.GetComponent<CharacterController>();
            cc.height = 1.75f;
            cc.radius = 0.3f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            cc.stepOffset = 0.3f;

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            camGo.transform.SetParent(p.transform, false);
            camGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = RenderSettings.fogColor;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 60f;
            cam.fieldOfView = 72f;
            camGo.AddComponent<AudioListener>();
            pc.cam = camGo.transform;
            playerTf = p.transform;

            var radio = new GameObject("Radio");
            radio.transform.SetParent(dyn, false);
            radio.AddComponent<RadioDevice>();
            radio.AddComponent<StationHud>();

            var k = new GameObject("Wall Knocker");
            k.transform.SetParent(dyn, false);
            var wk = k.AddComponent<WallKnocker>();
            wk.knockCount = StationPuzzle.Solution[2] + 1;        // N knocks = symbol number N on the decal
            wk.pathStart = new Vector3(6.25f, 1.1f, 2.4f);
            wk.pathEnd = new Vector3(6.25f, 1.3f, 4.6f);
        }
    }
}
