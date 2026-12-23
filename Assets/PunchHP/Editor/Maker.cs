using PunchHP.Demo;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using static PunchHP.EditorTools.Kit;

namespace PunchHP.EditorTools
{
    static class Maker
    {
        static PunchingBag.Style S(string n, BarStyle b, string wall, string fill, string lost, string back, string rim, string low, string ink, int seg = 10) => new PunchingBag.Style { Name = n, Bar = b, Wall = Hex(wall), Fill = Hex(fill), Lost = Hex(lost), Back = Hex(back), Rim = Hex(rim), Low = Hex(low), Ink = Hex(ink), Segments = seg };
        public static void Make()
        {
            var c = UI; Color dark = Hex("1D1A2B"); var demo = new GameObject("Demo").AddComponent<PunchingBag>(); demo.Cam = Cam;
            demo.Looks = new[] { S("Fighter", BarStyle.Slanted, "F2A541", "FFE14D", "FF4B3E", "3A2140", "1D1A2B", "FF5A2B", "1D1A2B"), S("Cartoon", BarStyle.Chunky, "7FD1C7", "5BD75B", "FFF4C2", "27506B", "17324D", "FF4D5E", "17324D"), S("Grim", BarStyle.Plain, "2B2A30", "9E1B22", "E0B24A", "121115", "6E6250", "C4161C", "D9CBB0"), S("Mech", BarStyle.Cells, "12263A", "3EE6D0", "FFFFFF", "0B1622", "2F5D73", "FF7A1A", "BFF7F0", 14), S("Hearts", BarStyle.Hearts, "FFD3DC", "F2385A", "FFFFFF", "F7A8B8", "5C1430", "F2385A", "5C1430", 8) };
            demo.Floor = Box(c, "floor", 0, -430, 4000, 330, dark);
            demo.Bag = Add<RectTransform>(c, "bag", 0, 330, 330, 640); demo.Bag.pivot = new Vector2(0.5f, 1); demo.Bag.anchoredPosition = new Vector2(0, 330);
            Box(demo.Bag, "chain", 0, 270, 14, 180, dark); Box(demo.Bag, "body", 0, -40, 270, 480, dark, Round, true); Box(demo.Bag, "leather", 0, -40, 246, 456, Hex("C8443C"), Round, true); Box(demo.Bag, "band", 0, 90, 246, 46, Hex("F4EFE6")); Box(demo.Bag, "band", 0, -170, 246, 46, Hex("F4EFE6")); Box(demo.Bag, "shine", -86, -40, 22, 330, new Color(1, 1, 1, 0.28f), Round, true);
            var star = Pic("burst", 256, 256, (x, y) => { float a = Mathf.Atan2(y, x), r = new Vector2(x, y).magnitude, e = 74 + 50 * Mathf.Abs(Mathf.Cos(a * 5)) * (0.7f + 0.3f * Mathf.Cos(a * 3)); var o = Color.Lerp(Hex("FFE14D"), Color.white, Mathf.Clamp01(e * 0.62f - r)); if (r > e - 9) o = Hex("1D1A2B"); o.a = Mathf.Clamp01(e - r); return o; }); Box(c, "hook", 0, 334, 46, 46, dark, Disc); demo.Burst = Box(c, "burst", 0, 0, 300, 300, Color.clear, star);
            demo.Glove = Add<RectTransform>(c, "glove", 0, 0, 220, 200); Box(demo.Glove, "cuff", -118, -14, 100, 120, Hex("F4EFE6"), Round, true); Box(demo.Glove, "line", 0, 0, 222, 204, dark, Disc); Box(demo.Glove, "fist", 0, 0, 200, 182, Hex("3568D4"), Disc); Box(demo.Glove, "thumb", -14, 52, 116, 74, Hex("5B8BF0"), Disc); Box(demo.Glove, "shine", 44, 40, 40, 26, new Color(1, 1, 1, 0.6f), Disc);
            demo.Bar = Add<PunchBar>(c, "health", 0, 420, 1280, 100); demo.Bar.raycastTarget = false; demo.Count = Label(c, "100 / 100", -480, 320, 500, 80, 60, dark); demo.Shout = Label(c, "", 560, 90, 760, 220, 170, dark);
            string p = Root + "Demo/Art/letters_hit.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(p); if (!m) { m = new Material(Face.material); m.EnableKeyword("OUTLINE_ON"); m.EnableKeyword("UNDERLAY_ON"); m.SetColor("_OutlineColor", dark); m.SetFloat("_OutlineWidth", 0.25f); m.SetFloat("_FaceDilate", 0.15f); m.SetColor("_UnderlayColor", dark); m.SetFloat("_UnderlayOffsetX", 0.6f); m.SetFloat("_UnderlayOffsetY", -0.6f); m.SetFloat("_UnderlayDilate", 0.3f); AssetDatabase.CreateAsset(m, p); }
            demo.Numbers = Add<HitNumbers>(c, "numbers", 0, 0, 100, 100); demo.Numbers.Font = Face; demo.Numbers.FontMaterial = m; demo.Numbers.Size = 110;
            string[] n = { "Jab", "Hook", "Haymaker" }; string[] col = { "3568D4", "8E44DD", "E0322F" }; demo.Punches = new Button[3]; for (int i = 0; i < 3; i++) demo.Punches[i] = Btn(c, n[i], -720 + i * 330, -440, 306, 116, Hex(col[i]), Color.white, 56); demo.Heal = Btn(c, "Heal", 270, -440, 260, 116, Hex("2FA15A"), Color.white, 56); demo.Look = Btn(c, "Look: Fighter", 640, -440, 430, 116, Color.white, dark, 50); demo.LookName = demo.Look.GetComponentInChildren<TMP_Text>();
        }
    }
}
