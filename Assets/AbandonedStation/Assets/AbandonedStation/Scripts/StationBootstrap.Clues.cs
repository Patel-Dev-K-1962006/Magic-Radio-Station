using UnityEngine;

namespace AbandonedStation
{
    // Where every clue lives. Edit here to move or add clues.
    //  HISTORY (Mystery): emblem on the old plaque (symbol 1), the ghost in the vending machine glass (flavour)
    //  DANGER  (Tension): scratches around the door + a symbol gouged into the wall (symbol 2)
    //  SOUND   (Silence): knocks inside the wall (WallKnocker) = symbol 3, via the numbered decal on the keypad
    public partial class StationBootstrap
    {
        void BuildClues()
        {
            int[] sol = StationPuzzle.Solution;

            // ---------------- HISTORY
            Box("Plaque", new Vector3(5.97f, 1.5f, -6.6f), new Vector3(0.03f, 0.5f, 0.8f), Lit(new Color(0.3f, 0.24f, 0.1f), null, 1, 1, 0.4f), null, false);
            MakeQuad("Plaque Text", new Vector3(5.945f, 1.47f, -6.6f), Vector3.left, new Vector2(0.7f, 0.7f * 160f / 256f),
                     StationTextures.PlaqueLines(), new Color(0.12f, 0.09f, 0.04f, 0.75f), 0f, dyn);

            var emblem = AddClue(ClueCategory.History, "Old Emblem", new Vector3(5.95f, 1.6f, -6.6f), Vector3.left, new Vector2(0.28f, 0.28f),
                                 StationTextures.Emblem(sol[0]), new Color(0.85f, 0.75f, 0.45f), 0f);
            emblem.nearAlpha = 0.22f;
            emblem.keyClue = true;
            emblem.symbol = sol[0];
            emblem.note = "History: an old emblem is painted on the plaque.";

            // ---------------- DANGER
            var scratchTex = StationTextures.Scratches();
            Color scratchCol = new Color(0.16f, 0.12f, 0.12f);

            var gouge = AddClue(ClueCategory.Danger, "Gouged Symbol", new Vector3(5.98f, 1.3f, 4.2f), Vector3.left, new Vector2(0.7f, 0.7f),
                                StationTextures.GougedSymbol(sol[1]), new Color(0.3f, 0.06f, 0.05f), 0f);
            gouge.keyClue = true;
            gouge.symbol = sol[1];
            gouge.note = "Danger: a symbol has been clawed into the wall.";

            AddClue(ClueCategory.Danger, "Scratches Wall A", new Vector3(5.98f, 1.0f, 4.95f), Vector3.left, new Vector2(0.9f, 1.05f), scratchTex, scratchCol, 8f);
            AddClue(ClueCategory.Danger, "Scratches Wall B", new Vector3(5.98f, 0.45f, 5.1f), Vector3.left, new Vector2(0.7f, 0.75f), scratchTex, scratchCol, -22f);
            AddClue(ClueCategory.Danger, "Scratches Wall C", new Vector3(5.98f, 0.45f, 7.25f), Vector3.left, new Vector2(0.7f, 0.7f), scratchTex, scratchCol, 14f);
            AddClue(ClueCategory.Danger, "Scratches Door", new Vector3(5.74f, 1.1f, 6f), Vector3.left, new Vector2(1.2f, 1.6f), scratchTex, scratchCol, 4f, doorRoot);
            AddClue(ClueCategory.Danger, "Scratches Train A", new Vector3(-1.87f, 0.9f, -5.35f), Vector3.right, new Vector2(1.1f, 1.5f), scratchTex, scratchCol, -6f);
            AddClue(ClueCategory.Danger, "Scratches Train B", new Vector3(-1.87f, 0.9f, 5.25f), Vector3.right, new Vector2(1.1f, 1.5f), scratchTex, scratchCol, 10f);

            // SOUND clues have no decals: see WallKnocker (created in BuildPlayerAndRadio).
        }
    }
}
