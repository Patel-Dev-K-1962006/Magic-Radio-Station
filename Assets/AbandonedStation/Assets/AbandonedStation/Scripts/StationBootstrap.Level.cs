using UnityEngine;

namespace AbandonedStation
{
    // Layout (metres). X across the hall, Z along it, Y up.
    //   x -6 .. -1.5  : track pit (floor at y = -1.1) with the stopped train
    //   x -1.5 .. 6   : platform (floor at y = 0), back wall at x = 6
    //   z -12 .. 12   : hall length. Stairs (collapsed) at the south end, maintenance door at z 5.3 .. 6.7
    public partial class StationBootstrap
    {
        // ------------------------------------------------------------ room shell
        void BuildRoom()
        {
            Box("Platform", new Vector3(2.25f, -0.55f, 0f), new Vector3(7.5f, 1.1f, 24f), Lit(new Color(0.6f, 0.6f, 0.58f), concrete, 2.5f, 8f));
            Box("Track Bed", new Vector3(-3.75f, -1.15f, 0f), new Vector3(4.5f, 0.1f, 24f), Lit(new Color(0.3f, 0.28f, 0.25f), concrete, 1.5f, 8f));
            Box("Tactile Strip", new Vector3(-1.35f, 0.006f, 0f), new Vector3(0.3f, 0.012f, 24f), Lit(new Color(0.72f, 0.6f, 0.12f)), null, false);

            var dark = Lit(new Color(0.22f, 0.23f, 0.23f), concrete, 8f, 1.9f);
            var end = Lit(new Color(0.42f, 0.43f, 0.42f), concrete, 4f, 1.9f);
            var ceil = Lit(new Color(0.3f, 0.3f, 0.3f), concrete, 4f, 8f);
            var wall = Lit(new Color(0.5f, 0.52f, 0.5f), concrete, 8f, 1.9f);

            Box("Wall Tunnel", new Vector3(-6.05f, 1.75f, 0f), new Vector3(0.1f, 5.7f, 24.2f), dark);
            Box("Wall South", new Vector3(0f, 1.75f, -12.05f), new Vector3(12.2f, 5.7f, 0.1f), end);
            Box("Wall North", new Vector3(0f, 1.75f, 12.05f), new Vector3(12.2f, 5.7f, 0.1f), end);
            Box("Ceiling", new Vector3(0f, CH + 0.05f, 0f), new Vector3(12.2f, 0.1f, 24.2f), ceil);

            // platform-side wall in two pieces, leaving the maintenance door opening (z 5.3 .. 6.7)
            BackWall(-12.1f, 5.3f);
            BackWall(6.7f, 12.1f);
            Box("Door Lintel", new Vector3(6.05f, 3.45f, 6f), new Vector3(0.1f, 2.3f, 1.4f), wall);
            Box("Door Filler", new Vector3(6.05f, -0.55f, 6f), new Vector3(0.1f, 1.1f, 1.4f), wall);

            // depth cues: pillars, ceiling beams, pipes, skirting
            var pillar = Lit(new Color(0.55f, 0.55f, 0.53f), concrete, 1f, 2f);
            foreach (float z in new[] { -5f, 1f, 7f })
                Box("Pillar", new Vector3(0.8f, CH * 0.5f, z), new Vector3(0.6f, CH, 0.6f), pillar);
            foreach (float z in new[] { -9f, -3f, 3f, 9f })
                Box("Beam", new Vector3(0f, CH - 0.2f, z), new Vector3(12f, 0.4f, 0.35f), ceil, null, false);

            var pipe = Lit(new Color(0.2f, 0.2f, 0.22f), null, 1, 1, 0.4f);
            Cyl("Pipe A", new Vector3(4.8f, CH - 0.45f, 0f), 0.3f, 24f, true, pipe, false);
            Cyl("Pipe B", new Vector3(3.9f, CH - 0.35f, 0f), 0.12f, 24f, true, pipe, false);

            // invisible barrier so nobody walks off the platform edge into the train gap
            var edge = new GameObject("Edge Barrier");
            edge.transform.SetParent(dyn, false);
            var bc = edge.AddComponent<BoxCollider>();
            bc.center = new Vector3(-1.5f, 1f, 0f);
            bc.size = new Vector3(0.2f, 2f, 24f);
        }

        void BackWall(float z0, float z1)
        {
            float len = z1 - z0, zc = (z0 + z1) * 0.5f;
            Box("Wall Back", new Vector3(BackX + 0.05f, 1.75f, zc), new Vector3(0.1f, 5.7f, len), Lit(new Color(0.5f, 0.52f, 0.5f), concrete, len / 3f, 1.9f));
            Box("Wall Back Tiles", new Vector3(BackX - 0.01f, 1.1f, zc), new Vector3(0.02f, 2.2f, len), Lit(new Color(0.9f, 0.95f, 0.9f), tiles, len / 1.2f, 2.2f / 1.2f, 0.3f), null, false);
        }

        // ------------------------------------------------------------ stairs (dead end, collapsed)
        void BuildStairs()
        {
            var step = Lit(new Color(0.5f, 0.5f, 0.48f), concrete, 1.2f, 0.2f);
            for (int i = 0; i < 10; i++)
            {
                float h = 0.2f * (i + 1);
                Box("Step " + i, new Vector3(3f, h * 0.5f, -8.2f - 0.4f * i), new Vector3(3f, h, 0.4f), step);
            }
            var rubble = Lit(new Color(0.34f, 0.33f, 0.31f), concrete, 1f, 1f);
            Box("Collapse", new Vector3(3f, 3.3f, -11.3f), new Vector3(3.4f, 2.6f, 1.3f), rubble);
            BoxRot("Slab 1", new Vector3(2.2f, 3.0f, -10.8f), new Vector3(2.0f, 0.5f, 1.4f), new Vector3(15f, 10f, 20f), rubble);
            BoxRot("Slab 2", new Vector3(4.0f, 2.6f, -10.7f), new Vector3(1.6f, 0.5f, 1.2f), new Vector3(-12f, -8f, -25f), rubble);
            BoxRot("Chunk 1", new Vector3(2.4f, 1.3f, -9.6f), new Vector3(0.5f, 0.4f, 0.5f), new Vector3(20f, 35f, 10f), rubble);
            BoxRot("Chunk 2", new Vector3(3.9f, 1.0f, -9.0f), new Vector3(0.4f, 0.3f, 0.4f), new Vector3(-15f, 20f, 5f), rubble);
            BoxRot("Chunk 3", new Vector3(3.2f, 0.18f, -7.4f), new Vector3(0.45f, 0.3f, 0.35f), new Vector3(10f, 50f, 0f), rubble);
        }

        // ------------------------------------------------------------ the stopped train + rails
        void BuildTrain()
        {
            Carriage("Car A", -9.5f, -1.2f);
            Carriage("Car B", 1.0f, 9.5f);

            var rail = Lit(new Color(0.25f, 0.25f, 0.27f), null, 1, 1, 0.5f);
            Box("Rail L", new Vector3(-4.3f, -1.0f, 0f), new Vector3(0.08f, 0.12f, 24f), rail, null, false);
            Box("Rail R", new Vector3(-2.7f, -1.0f, 0f), new Vector3(0.08f, 0.12f, 24f), rail, null, false);
            var sleeper = Lit(new Color(0.2f, 0.17f, 0.14f));
            for (float z = -11.6f; z <= 11.6f; z += 0.7f)
                Box("Sleeper", new Vector3(-3.5f, -1.04f, z), new Vector3(2.2f, 0.08f, 0.22f), sleeper, null, false);
        }

        void Carriage(string n, float z0, float z1)
        {
            float len = z1 - z0, zc = (z0 + z1) * 0.5f;
            var body = Lit(new Color(0.3f, 0.34f, 0.37f), null, 1, 1, 0.35f);
            var stripe = Lit(new Color(0.5f, 0.1f, 0.1f));
            var glass = Lit(new Color(0.02f, 0.03f, 0.04f), null, 1, 1, 0.85f);
            var doorMat = Lit(new Color(0.2f, 0.22f, 0.24f), null, 1, 1, 0.3f);
            var under = Lit(new Color(0.08f, 0.08f, 0.09f));

            Box(n + " Body", new Vector3(-3.5f, 0.85f, zc), new Vector3(3.2f, 3.2f, len), body);
            Box(n + " Underframe", new Vector3(-3.5f, -0.925f, zc), new Vector3(2.2f, 0.35f, len - 1.5f), under, null, false);
            Box(n + " Stripe", new Vector3(-1.885f, 0.35f, zc), new Vector3(0.03f, 0.22f, len), stripe, null, false);
            foreach (float t in new[] { 0.12f, 0.3f, 0.7f, 0.88f })
                Box(n + " Window", new Vector3(-1.885f, 1.5f, z0 + len * t), new Vector3(0.03f, 0.9f, 1.3f), glass, null, false);
            Box(n + " Door", new Vector3(-1.89f, 0.6f, zc), new Vector3(0.04f, 2.1f, 1.3f), doorMat, null, false);
            Box(n + " Door Window", new Vector3(-1.87f, 1.3f, zc), new Vector3(0.03f, 0.8f, 0.7f), glass, null, false);
        }

        // ------------------------------------------------------------ benches, bin, signs
        void BuildPlatformProps()
        {
            var metal = Lit(new Color(0.18f, 0.19f, 0.2f), null, 1, 1, 0.4f);
            var wood = Lit(new Color(0.34f, 0.25f, 0.17f), null, 1, 1, 0.15f);
            foreach (float z in new[] { -10f, 9.6f })
            {
                Box("Bench Seat", new Vector3(5.5f, 0.45f, z), new Vector3(0.5f, 0.06f, 1.8f), wood);
                Box("Bench Back", new Vector3(5.72f, 0.8f, z), new Vector3(0.05f, 0.5f, 1.8f), wood);
                Box("Bench Leg", new Vector3(5.5f, 0.22f, z - 0.8f), new Vector3(0.45f, 0.44f, 0.06f), metal);
                Box("Bench Leg", new Vector3(5.5f, 0.22f, z + 0.8f), new Vector3(0.45f, 0.44f, 0.06f), metal);
            }
            Cyl("Bin", new Vector3(5.55f, 0.4f, -4.3f), 0.5f, 0.8f, false, metal, true);

            var blue = Lit(new Color(0.08f, 0.12f, 0.25f));
            Box("Name Plate", new Vector3(5.96f, 3.1f, 2.4f), new Vector3(0.04f, 0.75f, 2.7f), blue, null, false);
            Label("ELM ROAD", new Vector3(5.94f, 3.1f, 2.4f), Vector3.left, 0.075f, new Color(0.92f, 0.92f, 0.95f));
            Box("Name Plate (tunnel)", new Vector3(-5.96f, 3.2f, -2f), new Vector3(0.04f, 0.75f, 2.7f), blue, null, false);
            Label("ELM ROAD", new Vector3(-5.94f, 3.2f, -2f), Vector3.right, 0.075f, new Color(0.92f, 0.92f, 0.95f));
        }

        // ------------------------------------------------------------ vending machine
        void BuildVendingMachine()
        {
            const float fx = 5.15f, zc = -1.8f;
            Box("Vending Body", new Vector3(fx + 0.425f, 0.95f, zc), new Vector3(0.85f, 1.9f, 1.1f), Lit(new Color(0.12f, 0.16f, 0.28f), null, 1, 1, 0.4f));
            Box("Vending Panel", new Vector3(fx - 0.008f, 1.15f, zc + 0.5f), new Vector3(0.016f, 0.55f, 0.2f), Lit(new Color(0.06f, 0.07f, 0.09f)), null, false);
            Box("Vending Slot", new Vector3(fx - 0.008f, 0.32f, zc), new Vector3(0.016f, 0.18f, 0.55f), Lit(new Color(0.02f, 0.02f, 0.03f)), null, false);

            var tex = StationTextures.VendingFront();
            var glassMat = new Material(lit);
            glassMat.color = new Color(0.55f, 0.55f, 0.55f);
            glassMat.mainTexture = tex;
            glassMat.SetTexture("_EmissionMap", tex);
            glassMat.EnableKeyword("_EMISSION");
            glassMat.SetColor("_EmissionColor", Color.white * 1.2f);
            glassMat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;

            var glass = GameObject.CreatePrimitive(PrimitiveType.Quad);
            glass.name = "Vending Glass";
            Destroy(glass.GetComponent<Collider>());
            glass.transform.SetParent(dyn, true);
            glass.transform.position = new Vector3(fx - 0.004f, 1.15f, zc - 0.15f);
            glass.transform.rotation = Quaternion.LookRotation(Vector3.right, Vector3.up);   // faces -X
            glass.transform.localScale = new Vector3(0.75f, 1.3f, 1f);
            glass.GetComponent<Renderer>().sharedMaterial = glassMat;
            Label("SNAX", new Vector3(fx - 0.01f, 1.735f, zc - 0.15f), Vector3.left, 0.014f, new Color(0.1f, 0.1f, 0.15f));

            var lg = new GameObject("Vending Glow");
            lg.transform.SetParent(dyn, false);
            lg.transform.position = new Vector3(4.8f, 1.3f, zc);
            var l = lg.AddComponent<Light>();
            l.type = LightType.Point;
            l.range = 5.5f;
            l.intensity = 1.4f;
            l.color = new Color(0.65f, 0.82f, 1f);

            var ghost = GameObject.CreatePrimitive(PrimitiveType.Quad);
            ghost.name = "Reflection";
            Destroy(ghost.GetComponent<Collider>());
            ghost.transform.SetParent(dyn, false);
            var gm = new Material(sprite);
            gm.mainTexture = StationTextures.Ghost();
            gm.color = new Color(0.02f, 0.02f, 0.03f, 0f);
            var gr = ghost.GetComponent<Renderer>();
            gr.sharedMaterial = gm;
            gr.enabled = false;

            var fxs = lg.AddComponent<StationVendingFx>();
            fxs.glassMat = glassMat;
            fxs.glow = l;
            fxs.ghostRenderer = gr;
            fxs.ghostMat = gm;
            fxs.frontX = fx;
            fxs.zRange = new Vector2(zc - 0.15f - 0.375f, zc - 0.15f + 0.375f);
            fxs.yRange = new Vector2(0.5f, 1.8f);
            fxs.ghostPos = new Vector3(1.5f, 0f, zc + 0.2f);
        }

        // ------------------------------------------------------------ maintenance door, keypad, corridor behind it
        void BuildMaintenanceDoor()
        {
            var steel = Lit(new Color(0.26f, 0.31f, 0.28f), null, 1, 1, 0.3f);
            var darkSteel = Lit(new Color(0.12f, 0.13f, 0.14f), null, 1, 1, 0.3f);

            Box("Door Housing L", new Vector3(5.9f, 1.15f, 5.3f), new Vector3(0.2f, 2.3f, 0.14f), darkSteel);
            Box("Door Housing R", new Vector3(5.9f, 1.15f, 6.7f), new Vector3(0.2f, 2.3f, 0.14f), darkSteel);
            Box("Door Housing Top", new Vector3(5.9f, 2.36f, 6f), new Vector3(0.2f, 0.12f, 1.54f), darkSteel);

            // the dark corridor behind the door
            var cm = Lit(new Color(0.07f, 0.07f, 0.08f));
            Box("Corridor Floor", new Vector3(7.6f, -0.05f, 6f), new Vector3(3f, 0.1f, 1.4f), cm);
            Box("Corridor Ceiling", new Vector3(7.6f, 2.35f, 6f), new Vector3(3f, 0.1f, 1.4f), cm);
            Box("Corridor Wall L", new Vector3(7.6f, 1.15f, 5.25f), new Vector3(3f, 2.3f, 0.1f), cm);
            Box("Corridor Wall R", new Vector3(7.6f, 1.15f, 6.75f), new Vector3(3f, 2.3f, 0.1f), cm);
            Box("Corridor End", new Vector3(9.15f, 1.15f, 6f), new Vector3(0.1f, 2.3f, 1.5f), cm);
            Box("Exit Light", new Vector3(9.08f, 1.5f, 6f), new Vector3(0.02f, 0.35f, 0.5f), Glow(new Color(0.3f, 1f, 0.5f), 2.5f), null, false);
            var cl = new GameObject("Corridor Light");
            cl.transform.SetParent(dyn, false);
            cl.transform.position = new Vector3(8.6f, 1.6f, 6f);
            var cll = cl.AddComponent<Light>();
            cll.type = LightType.Point;
            cll.range = 4f;
            cll.intensity = 0.8f;
            cll.color = new Color(0.3f, 1f, 0.5f);

            // the lifting slab (everything attached to doorRoot moves with it)
            doorRoot = new GameObject("Maintenance Door").transform;
            doorRoot.SetParent(dyn, false);
            var slab = Box("Door Slab", new Vector3(5.77f, 1.15f, 6f), new Vector3(0.06f, 2.3f, 1.64f), steel, doorRoot);
            for (int i = 0; i < 4; i++)
                Box("Door Rib", new Vector3(5.735f, 0.45f + i * 0.55f, 6f), new Vector3(0.02f, 0.07f, 1.5f), darkSteel, doorRoot, false);
            Box("Door Handle", new Vector3(5.72f, 1.05f, 6.5f), new Vector3(0.04f, 0.3f, 0.06f), darkSteel, doorRoot, false);

            // staff-only sign
            Box("Sign Plate", new Vector3(5.97f, 2.05f, 4.6f), new Vector3(0.03f, 0.4f, 1.0f), Lit(new Color(0.45f, 0.07f, 0.07f)), null, false);
            Label("MAINTENANCE\nSTAFF ONLY", new Vector3(5.95f, 2.05f, 4.6f), Vector3.left, 0.012f, new Color(0.95f, 0.95f, 0.95f));

            // emergency lamp above the door (pulses under Tension)
            var lampMat = Glow(new Color(1f, 0.1f, 0.05f), 0.4f);
            Box("Emergency Lamp", new Vector3(5.88f, 2.62f, 6f), new Vector3(0.12f, 0.14f, 0.14f), lampMat, dyn, false);
            var elg = new GameObject("Emergency Light");
            elg.transform.SetParent(dyn, false);
            elg.transform.position = new Vector3(5.3f, 2.5f, 6f);
            var el = elg.AddComponent<Light>();
            el.type = LightType.Point;
            el.range = 5f;
            el.intensity = 0f;
            el.color = new Color(1f, 0.15f, 0.1f);
            var lamp = elg.AddComponent<EmergencyLamp>();
            lamp.lamp = el;
            lamp.mat = lampMat;

            // keypad: three symbol slots (LED colour = the radio state that "belongs" to that slot) + decal
            const float fxp = 5.84f;
            Box("Keypad", new Vector3(5.9f, 1.3f, 7.4f), new Vector3(0.12f, 0.9f, 0.62f), darkSteel);

            var sfxGo = new GameObject("Keypad Audio");
            sfxGo.transform.SetParent(dyn, false);
            sfxGo.transform.position = new Vector3(5.7f, 1.3f, 7.4f);
            var sfx = sfxGo.AddComponent<AudioSource>();
            sfx.spatialBlend = 0.85f;
            sfx.playOnAwake = false;
            sfx.minDistance = 1f;
            sfx.maxDistance = 15f;

            var door = doorRoot.gameObject.AddComponent<MaintenanceDoor>();
            door.sfx = sfx;
            door.beep = StationAudio.Click();
            door.buzzer = StationAudio.Buzzer();
            door.unlock = StationAudio.Unlock();
            door.slabCollider = slab.GetComponent<Collider>();

            var icons = new Texture2D[StationTextures.SymbolCount];
            for (int i = 0; i < icons.Length; i++) icons[i] = StationTextures.SymbolIcon(i);
            var blank = StationTextures.BlankSlot();
            var slots = new PuzzleSlot[3];
            var leds = new Material[3];
            for (int i = 0; i < 3; i++)
            {
                float z = 7.4f + (i - 1) * 0.19f;
                leds[i] = Glow(StationColors.ForCategory((ClueCategory)i), 2f);
                Box("Keypad LED " + i, new Vector3(fxp - 0.012f, 1.66f, z), new Vector3(0.024f, 0.05f, 0.05f), leds[i], dyn, false);
                Box("Slot Back " + i, new Vector3(fxp - 0.006f, 1.38f, z), new Vector3(0.012f, 0.17f, 0.17f), Lit(new Color(0.03f, 0.04f, 0.04f)), null, false);

                var q = MakeQuad("Slot " + i, new Vector3(fxp - 0.014f, 1.38f, z), Vector3.left, new Vector2(0.14f, 0.14f), blank, new Color(0.75f, 1f, 0.8f, 1f), 0f, dyn);
                var bc = q.AddComponent<BoxCollider>();
                bc.size = new Vector3(1.3f, 1.3f, 0.05f);
                var slot = q.AddComponent<PuzzleSlot>();
                slot.door = door;
                slot.mat = q.GetComponent<Renderer>().sharedMaterial;
                slot.blank = blank;
                slot.icons = icons;
                slots[i] = slot;
            }
            door.slots = slots;
            door.ledMats = leds;

            // maintenance decal: the five symbols numbered 1-5 (always visible)
            MakeQuad("Keypad Decal", new Vector3(fxp - 0.012f, 1.0f, 7.4f), Vector3.left, new Vector2(0.5f, 0.5f / StationTextures.LegendAspect),
                     StationTextures.Legend(), new Color(0.8f, 0.85f, 0.8f, 0.9f), 0f, dyn);
        }

        // ------------------------------------------------------------ ceiling tubes (most are dead)
        void BuildLights()
        {
            float[] zs = { -9f, -5f, -1f, 3f, 7f, 11f };
            bool[] alive = { false, true, false, true, true, false };
            float[] broken = { 0f, 0.05f, 0f, 0.15f, 0.55f, 0f };
            var dead = Lit(new Color(0.18f, 0.19f, 0.2f));
            for (int i = 0; i < zs.Length; i++)
            {
                Vector3 pos = new Vector3(2.5f, CH - 0.12f, zs[i]);
                if (!alive[i]) { Box("Tube (dead)", pos, new Vector3(0.25f, 0.06f, 1.4f), dead, null, false); continue; }

                var tube = Box("Tube", pos, new Vector3(0.25f, 0.06f, 1.4f), Glow(new Color(0.85f, 0.95f, 1f), 2f), dyn, false);
                var lgo = new GameObject("Tube Light");
                lgo.transform.SetParent(dyn, false);
                lgo.transform.position = pos + Vector3.down * 0.5f;
                var l = lgo.AddComponent<Light>();
                l.type = LightType.Point;
                l.range = 9f;
                l.intensity = 0.9f;
                l.color = new Color(0.85f, 0.95f, 1f);
                l.shadows = i == 1 ? LightShadows.Soft : LightShadows.None;
                var f = lgo.AddComponent<FlickerLight>();
                f.lamp = l;
                f.tube = tube.GetComponent<Renderer>();
                f.brokenness = broken[i];
                f.baseIntensity = 0.9f;
            }
        }
    }
}
