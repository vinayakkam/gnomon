using System.Collections.Generic;
using UnityEngine;

/// What everyone looks like: block figures sculpted around the joints that Body.cs moves.
/// Legs must stay .42 + .42 long with the hips at .93, because the walking is worked out from that.
public partial class Body
{
    static readonly Dictionary<string, List<(Voxel.Mat mat, Mesh mesh)>> sculpted = new(); int part;
    static readonly Color White = new(1, 1, 1, 1);
    static Vector2 W(float x, float z) => new(x, z);
    static Color C(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);
    const Voxel.Mat Cloth = Voxel.Mat.Cloth, Metal = Voxel.Mat.Metal, Glows = Voxel.Mat.Glow;

    /// Sculpts one part and hangs it on a joint. The same part of the same kind of figure is only ever built once.
    void Vox(Transform at, float block, System.Action<Voxel> sculpt)
    {
        string key = kind + (kind == "gnomon" ? Hero + Regal * 10 : 0) + "/" + part++; if (!sculpted.TryGetValue(key, out var made) || made.Count > 0 && !made[0].mesh) { var x = new Voxel(block * Fine, part * 31) { Vary = .06f }; sculpt(x); sculpted[key] = made = x.Build(); }
        foreach (var (mat, mesh) in made) Shape.Put("part", mesh, mat switch { Metal => M("white", White, 1, .1f, 24, .62f), Glows => M("white", White, 1, 0, 8, 0, 2.4f), _ => M("white", White, 1, .025f, 12) }, at, !shade && kind != "gnomon" && kind != "orb");
    }

    /// Every figure is built from blocks this much smaller than the sizes written below.
    const float Fine = .7f;

    void Sculpt()
    {
        switch (kind)
        {
            case "gnomon": Gnomon(); break;
            case "vesper": Vesper(); break;
            case "pip": Pip(); break;
            case "smith": Smith(); break;
            case "father": Father(); break; case "dwarf": Dwarf(); break; case "empress": Empress(); break;
            case "farmer": case "weaver": case "miller": Villager(); break;
            case "king": King(); break;
            case "knight": Knight(); break; case "bear": Bear(); break; case "raven": Raven(); break;
            case "wisp": Wraith(); break; case "hound": Beast(false); break; case "stag": Beast(true); break; case "moth": Moth(); break;
            case "lantern": Vox(root, .025f, v => Lantern(v, V(0, 0, 0), 1.25f)); Height = .5f; break;
            case "lily": case "horse": case "ribbon": case "marble": case "kite": case "gear": case "thread": case "bottle": case "page": case "waylamp": Trinket(); break;
            case "hour": Hour(); break; case "heart": Vial(); break;
            case "shard": Vox(root, .03f, v => v.Box(V(0, .17f, 0), V(.13f, .06f, .05f), Palette.Brass, Metal).Box(V(.03f, .24f, 0), V(.06f, .12f, .05f), Palette.Gold, Metal).Box(V(-.06f, .12f, 0), V(.06f, .06f, .05f), Palette.GoldLight, Glows)); Height = .3f; break;
            case "orb": Vox(root, .05f, v => v.Ball(Vector3.zero, Vector3.one * .17f, Palette.GoldLight, 2, Glows).Tone(p => p.magnitude > .13f ? .7f : 1)); break;
            case "spear": Vox(root, .05f, v => v.Limb(V(0, 0, 0), V(0, 1.1f, 0), W(.03f, .03f), W(.16f, .16f), Palette.Gold, 2, 0, Glows).Limb(V(0, 1.1f, 0), V(0, 2.6f, 0), W(.09f, .09f), W(.05f, .05f), Palette.GoldLight, 2, 0, Glows)); break;
            case "shade": Vox(root, .04f, v => v.Ball(V(0, .3f, 0), V(.16f, .3f, .12f), Palette.Shade).Ball(V(0, .68f, 0), V(.12f, .14f, .12f), Palette.Shade).Box(V(-.06f, .7f, .11f), V(.04f, .04f, .06f), Palette.ShadeLight, Glows).Box(V(.06f, .7f, .11f), V(.04f, .04f, .06f), Palette.ShadeLight, Glows)); Height = .85f; break;
        }
    }

    // ---------- people ----------
    class Look
    {
        public Color Coat, CoatDark, Trim, Shirt, Trousers, Boot, Skin, Hair, Metal; public float Bulk = 1, Shoulder = .27f, Hem = -.36f, Flare = .27f, Head = 1; public bool Bracers = true, Pads, Gloves;
    }

    /// The parts every person shares: hips, legs, boots, body, arms and hands.
    void Person(Look o)
    {
        const float B = .03f; float k = o.Bulk; var hips = J("hips", root, V(0, .93f, 0)); var chest = J("chest", hips, V(0, .1f, 0));
        Vox(hips, B, v => v.Limb(V(0, -.14f, 0), V(0, .12f, 0), W(.17f * k, .13f * k), W(.17f * k, .13f * k), o.Trousers, 4));
        Vox(chest, B, v =>
        {
            // A wedge of a body: narrow at the belt, broad at the shoulders, with a hollow down the spine and a ribbed chest.
            v.Limb(V(0, -.06f, 0), V(0, .3f, .01f), W(.17f * k, .13f * k), W(o.Shoulder, .17f * k), o.Coat, 4).Limb(V(0, .27f, .01f), V(0, .45f, 0), W(o.Shoulder, .17f * k), W(.13f, .1f), o.Coat, 3).Limb(V(0, .42f, 0), V(0, .56f, .01f), W(.075f, .075f), W(.07f, .07f), o.Skin, 3);
            v.Paint(o.Shirt, p => p.z > .02f && Mathf.Abs(p.x) < .035f + Mathf.Max(0, p.y - .1f) * .16f && p.y < .44f).Paint(o.CoatDark, p => p.z < 0 && Mathf.Abs(p.x) < .02f && p.y < .4f).Paint(o.CoatDark, p => Mathf.Abs(p.x) > .17f * k && p.y < .24f && Mathf.Abs(p.z) < .05f);
            v.Tone(p => .82f + .4f * Mathf.Clamp01(p.y / .4f));
            v.Paint(o.CoatDark, p => p.y > .345f && p.y < .36f || p.z > 0 && p.y > .18f && p.y < .195f && Mathf.Abs(p.x) > .08f).Wrap(o.Coat * 1.12f, p => p.y > .385f && p.y < .47f && !(p.z > 0 && Mathf.Abs(p.x) < .05f));   // seams and a standing collar
            for (int i = 0; i < 4; i++) foreach (int s in new[] { -1, 1 }) v.Wrap(o.Metal, p => p.z > .08f && Mathf.Abs(p.x - s * (.055f + i * .013f)) < .012f && Mathf.Abs(p.y - (.06f + i * .085f)) < .012f, Metal);
            v.Wrap(o.Trim, p => p.y > -.05f && p.y < .025f).Wrap(o.Trim * .7f, p => p.y > -.018f && p.y < -.006f).Box(V(-.13f * k, -.06f, .11f * k), V(.075f, .1f, .07f), o.Trim * 1.2f).Box(V(-.13f * k, -.02f, .115f * k), V(.085f, .03f, .08f), o.Trim * .8f).Box(V(0, -.012f, .13f * k + .045f), V(.1f, .1f, .04f), o.Metal, Metal);
        });
        Vox(J("skirt", hips, V(0, .08f, 0)), B, v =>
        {
            bool Open(Vector3 p) => !(p.z > 0 && Mathf.Abs(p.x) < .05f + -p.y * .16f) && !(p.z < -.05f && Mathf.Abs(p.x) < -p.y * .05f - .004f);
            v.Limb(V(0, o.Hem, 0), V(0, 0, 0), W(o.Flare, o.Flare * .82f), W(.19f * k, .15f * k), o.Coat, 3.2f, .045f, Cloth, Open).Tone(p => .72f + .28f * Mathf.Abs(Mathf.Sin(Mathf.Atan2(p.x, p.z) * 5)) + p.y * .2f).Paint(o.Trim, p => p.y < o.Hem + .035f);
        });
        foreach (int s in new[] { -1, 1 })
        {
            string e = s < 0 ? "L" : "R"; var leg = J("leg" + e, hips, V(s * .105f, -.04f, 0));
            Vox(leg, B, v => v.Limb(V(0, .03f, 0), V(0, -.42f, 0), W(.095f * k, .11f * k), W(.075f, .085f), o.Trousers, 3.5f).Tone(p => .8f + .3f * Mathf.Abs(Mathf.Sin(p.y * 21))).Box(V(s * .085f * k, -.2f, 0), V(.05f, .12f, .12f), o.Trim));
            var shin = J("shin" + e, leg, V(0, -.42f, 0));
            Vox(shin, B, v => v.Limb(V(0, .05f, 0), V(0, -.42f, 0), W(.085f, .095f), W(.075f, .085f), o.Boot, 3.5f).Ball(V(0, .0f, .06f), V(.07f, .085f, .07f), o.Trim, 4).Wrap(o.Boot * 1.35f, p => p.y > -.12f && p.y < -.06f).Wrap(o.Trim, p => p.y > -.31f && p.y < -.27f).Box(V(s * .1f, -.29f, 0), V(.04f, .06f, .06f), o.Metal, Metal));
            Vox(J("foot" + e, shin, V(0, -.42f, 0)), B, v => v.Limb(V(0, .01f, -.1f), V(0, .0f, .13f), W(.085f, .075f), W(.095f, .07f), o.Boot, 5).Limb(V(0, -.015f, .1f), V(0, -.02f, .22f), W(.095f, .055f), W(.075f, .04f), o.Boot * 1.15f, 4).Paint(o.Boot * .45f, p => p.y < -.03f).Paint(o.Trim * 1.4f, p => p.z > .0f && p.y > .03f && Mathf.Repeat(p.z, .045f) < .013f && Mathf.Abs(p.x) < .04f));
            var arm = J("arm" + e, chest, V(s * (o.Shoulder + .035f), .37f, 0));
            Vox(arm, B, v => { v.Limb(V(0, .05f, 0), V(0, -.29f, 0), W(.085f * k, .095f * k), W(.07f * k, .078f * k), o.Coat, 3.2f).Ball(V(0, .015f, 0), V(.1f * k, .095f, .11f * k), o.Coat, 3).Tone(p => .85f + .25f * Mathf.Abs(Mathf.Sin(p.y * 24 + p.x * 9))); if (o.Pads) v.Ball(V(s * .015f, .05f, 0), V(.13f, .085f, .14f), o.Trim, 3.2f).Cut(p => p.y < -.0f && Mathf.Abs(p.x) > .1f * k).Wrap(o.Metal, p => p.y > -.0f && p.y < .028f, Metal); });
            var fore = J("fore" + e, arm, V(0, -.29f, 0));
            Vox(fore, B, v =>
            {
                v.Limb(V(0, .04f, 0), V(0, -.1f, 0), W(.075f * k, .08f * k), W(.095f * k, .1f * k), o.Bracers ? o.Coat : o.Skin, 3.2f).Limb(V(0, -.1f, 0), V(0, -.24f, 0), W(.095f * k, .1f * k), W(.065f, .072f), o.Bracers ? o.Trim : o.Skin, 3.2f); if (o.Bracers) v.Wrap(o.Trim * 1.3f, p => p.y > -.13f && p.y < -.1f).Wrap(o.Trim * .7f, p => p.y > -.22f && p.y < -.19f);
                Color hand = o.Gloves ? o.Trim * .8f : o.Skin; v.Box(V(0, -.29f, .005f), V(.09f, .11f, .12f), hand).Box(V(0, -.36f, .015f), V(.09f, .06f, .12f), hand * .85f).Box(V(-s * .05f, -.29f, .06f), V(.03f, .09f, .06f), hand).Paint(hand * .62f, p => p.y < -.31f && Mathf.Repeat(p.z + .055f, .032f) < .011f);
            });
        }
    }

    /// An angular face looking along +z: heavy brows, a hard nose, cheekbones and a square jaw.
    static Voxel Face(Voxel v, Color skin, Color hair, float jaw = 1, bool stern = true)
    {
        v.Limb(V(0, .0f, .02f), V(0, .09f, .015f), W(.075f * jaw, .085f), W(.115f, .125f), skin, 4).Limb(V(0, .09f, .01f), V(0, .28f, 0), W(.115f, .125f), W(.105f, .115f), skin, 4.5f);
        v.Box(V(0, .12f, .15f), V(.044f, .09f, .05f), skin * 1.06f).Box(V(0, .09f, .16f), V(.066f, .03f, .05f), skin * .95f);                               // nose
        v.Paint(skin * .78f, p => p.z > .05f && p.y < .1f && p.y > .05f && Mathf.Abs(p.x) > .06f).Paint(skin * .55f, p => p.z > .06f && p.y > .044f && p.y < .066f && Mathf.Abs(p.x) < .045f);  // cheeks, mouth
        foreach (int s in new[] { -1, 1 })
        {
            v.Fill(V(-.12f, .12f, .09f), V(.12f, .17f, .16f), C(0xEDE6DA), p => p.x * s > .03f && p.x * s < .09f && p.y > .132f && p.y < .176f && p.z > .1f && p.z < .132f).Fill(V(-.12f, .12f, .09f), V(.12f, .17f, .16f), C(0x15202A), p => p.x * s > .042f && p.x * s < .076f && p.y > .132f && p.y < .176f && p.z > .1f && p.z < .132f);
            v.Fill(V(-.13f, .15f, .1f), V(.13f, .23f, .17f), hair * .8f, p => { float x = p.x * s, y = p.y - (stern ? .172f + x * .22f : .192f); return x > .018f && x < .105f && y > 0 && y < .036f && p.z > .1f && p.z < .154f; });   // brows
            v.Paint(C(0x4F7F86), p => p.z > .118f && Mathf.Abs(p.x * s - .059f) < .009f && Mathf.Abs(p.y - .152f) < .012f).Paint(C(0xFFFFFF), p => p.z > .118f && Mathf.Abs(p.x * s - .067f) < .006f && Mathf.Abs(p.y - .163f) < .006f).Paint(skin * .7f, p => p.z > .1f && p.y > .118f && p.y < .131f && p.x * s > .03f && p.x * s < .09f);
            v.Box(V(s * .125f, .13f, 0), V(.03f, .07f, .05f), skin * .9f).Paint(skin * .68f, p => p.x * s > .122f && Mathf.Abs(p.y - .13f) < .014f && Mathf.Abs(p.z) < .012f);
        }
        v.Paint(new Color(skin.r * .82f, skin.g * .56f, skin.b * .52f), p => p.z > .07f && p.y > .03f && p.y < .044f && Mathf.Abs(p.x) < .034f).Paint(skin * .84f, p => p.y < .016f).Paint(new Color(skin.r * 1.02f, skin.g * .84f, skin.b * .8f), p => p.z > .08f && p.y > .1f && p.y < .12f && Mathf.Abs(p.x) > .045f && Mathf.Abs(p.x) < .09f);
        return v;
    }
    /// Hair as a cap of blocks, longer at the back and sides.
    static Voxel HairCap(Voxel v, Color c, float back = .06f, float side = .14f) => v.Fill(V(-.16f, back, -.17f), V(.16f, .34f, .16f), c, p =>
    {
        bool skull = Mathf.Pow(Mathf.Abs(p.x) / .14f, 3.5f) + Mathf.Pow(Mathf.Abs(p.z + .012f) / .152f, 3.5f) + Mathf.Pow(Mathf.Max(0, p.y - .15f) / .17f, 3) <= 1; if (!skull) return false;
        return p.y > .245f || p.z < -.02f && p.y > back || Mathf.Abs(p.x) > .105f && p.z < .06f && p.y > side;
    });

    /// A cape in stepped folds with a trimmed hem, and a sun on its back if wanted.
    void Cape(Transform chest, Color c, Color dark, Color trim, float len, float wide, bool half, bool torn = false)
    {
        Vox(J("cloak", chest, V(0, .43f, -.05f)), .03f, v =>
        {
            v.Fill(V(-wide - .1f, -len, -.4f), V(wide + .1f, .03f, .1f), c, p =>
            {
                float t = -p.y / len; if (half && p.x > .06f + t * .06f) return false; if (torn && p.y < -len + .16f * Mathf.Abs(Mathf.Sin(p.x * 17)) + .05f * Mathf.Sin(p.x * 41)) return false;
                float w = Mathf.Lerp(.24f, wide, t), fold = Mathf.Sin(p.x * 34) * .018f * (1 + t), z = -.13f - t * .12f + fold + Mathf.Pow(Mathf.Abs(p.x) / w, 4) * .12f; return Mathf.Abs(p.x) < w && Mathf.Abs(p.z - z) < .027f;
            }).Tone(p => (.8f + .28f * Mathf.Sin(p.x * 34 + 1.5f)) * (1.1f + p.y * .3f)).Paint(trim, p => !torn && p.y < -len + .04f).Paint(dark, p => p.y > -.05f);
        });
    }

    static void Lantern(Voxel v, Vector3 o, float k)
    {
        Color iron = C(0x54483F); v.Box(o + V(0, .03f, 0) * k, V(.2f, .05f, .2f) * k, iron, Metal).Box(o + V(0, .16f, 0) * k, V(.13f, .2f, .13f) * k, Palette.GoldLight, Glows).Box(o + V(0, .28f, 0) * k, V(.2f, .05f, .2f) * k, iron, Metal).Box(o + V(0, .32f, 0) * k, V(.12f, .05f, .12f) * k, iron, Metal);
        foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) v.Box(o + V(x * .08f, .16f, z * .08f) * k, V(.03f, .24f, .03f) * k, iron, Metal);
        v.Fill(o + V(-.09f, .34f, -.02f) * k, o + V(.09f, .48f, .02f) * k, iron, p => { var q = p - o - V(0, .36f, 0) * k; float r = new Vector2(q.x, q.y).magnitude; return r < .085f * k && r > .052f * k && Mathf.Abs(q.z) < .018f; }, Metal);
    }

    void Vesper()
    {
        Color robe = C(0x8C3F2E), dark = C(0x5A2822), linen = C(0xC7B48E); Person(new Look { Coat = robe, CoatDark = dark, Trim = C(0x5D4028), Shirt = linen, Trousers = dark, Boot = C(0x3B2A20), Skin = C(0xC08A68), Hair = Palette.Grey, Metal = Palette.Brass, Shoulder = .23f, Hem = -.76f, Flare = .33f });
        var chest = j["chest"]; var head = J("head", chest, V(0, .5f, .03f)); Vox(head, .022f, v => HairCap(Face(v, C(0xC08A68), Palette.Grey), Palette.Grey, -.02f, .06f).Cut(p => p.y > .285f && p.z > -.02f && Mathf.Abs(p.x) < .06f));
        Vox(J("beard", head, V(0, .07f, .06f)), .022f, v => v.Limb(V(0, .03f, .02f), V(0, -.14f, .07f), W(.11f, .08f), W(.09f, .055f), Palette.Grey, 3).Limb(V(0, -.14f, .07f), V(0, -.34f, .06f), W(.085f, .055f), W(.025f, .025f), Palette.Grey, 3).Cut(p => p.y > -.028f && Mathf.Abs(p.x) < .05f && p.z > .05f).Tone(p => .75f + .35f * Mathf.Abs(Mathf.Sin(p.x * 45 + p.y * 9))));
        Vox(chest, .03f, v => v.Limb(V(0, .26f, -.01f), V(0, .5f, -.03f), W(.29f, .22f), W(.15f, .16f), dark, 2.8f, .06f).Paint(Palette.Brass, p => p.y < .3f).Tone(p => .85f + .3f * Mathf.Abs(Mathf.Sin(Mathf.Atan2(p.x, p.z) * 6))).Box(V(0, .1f, .2f), V(.13f, .16f, .04f), linen).Box(V(0, .1f, .23f), V(.06f, .09f, .03f), Palette.Brass, Metal));
        Vox(j["foreR"], .03f, v => v.Box(V(0, -.31f, .1f), V(.05f, .05f, 1.75f), C(0x5A3D28)).Ball(V(0, -.31f, 1), V(.12f, .12f, .12f), Palette.Brass, 2, Metal).Cut(p => p.z > .92f && (p - V(0, -.31f, 1)).magnitude < .085f).Ball(V(0, -.31f, 1), V(.055f, .055f, .055f), Palette.GoldLight, 2, Glows)); Height = 1.8f;
    }

    void Pip()
    {
        Color dress = C(0x7F9450), dark = C(0x55683A), hair = C(0xC98A3C); Person(new Look { Coat = dress, CoatDark = dark, Trim = C(0x7A5230), Shirt = C(0xE2D3AE), Trousers = C(0xB59F7C), Boot = C(0x5B3B28), Skin = C(0xE6B18C), Hair = hair, Metal = Palette.Gold, Shoulder = .19f, Bulk = .85f, Hem = -.42f, Flare = .31f, Bracers = false });
        var head = J("head", j["chest"], V(0, .5f, .01f)); head.localScale = Vector3.one * 1.35f; Vox(head, .022f, v => { HairCap(Face(v, C(0xE6B18C), hair, .95f, false), hair, .02f, .05f).Fill(V(-.13f, .22f, .08f), V(.13f, .3f, .16f), hair, p => p.y > .22f + Mathf.Abs(p.x) * .1f && p.z < .15f && Mathf.Abs(p.x) < .125f).Tone(p => .88f + .2f * Mathf.Abs(Mathf.Sin(p.x * 50))); foreach (int s in new[] { -1, 1 }) v.Ball(V(s * .16f, .16f, -.04f), V(.05f, .05f, .05f), Palette.Gold, 3, Glows).Limb(V(s * .17f, .14f, -.04f), V(s * .19f, -.12f, -.02f), W(.045f, .045f), W(.025f, .025f), hair, 3); });
        size = .62f; Height = 1.85f;
    }

    void Smith()
    {
        Color skin = C(0xA8714E), apron = C(0x6B4528), shirt = C(0x7C7466), hair = C(0x2A211D); Person(new Look { Coat = shirt, CoatDark = shirt * .7f, Trim = apron, Shirt = shirt, Trousers = C(0x3D3A3B), Boot = C(0x2F2520), Skin = skin, Hair = hair, Metal = C(0x9A9A98), Shoulder = .33f, Bulk = 1.22f, Hem = -.12f, Flare = .24f, Bracers = false });
        var chest = j["chest"]; var head = J("head", chest, V(0, .5f, .03f)); Vox(head, .022f, v => Face(v, skin, hair, 1.25f).Fill(V(-.13f, -.1f, .0f), V(.13f, .11f, .2f), hair, p => p.y < .1f - (.13f - Mathf.Abs(p.x)) * .25f && Mathf.Abs(p.x) < .125f - Mathf.Max(0, -p.y) * .5f && p.z < .165f + p.y * .1f && p.z > .02f && !(p.y > .04f && p.y < .068f && Mathf.Abs(p.x) < .04f)).Wrap(C(0xA03A2A), p => p.y > .235f && p.y < .27f));
        Vox(chest, .03f, v => v.Fill(V(-.2f, -.05f, .1f), V(.2f, .36f, .3f), apron, p => Mathf.Abs(p.x) < .19f - Mathf.Max(0, p.y - .15f) * .25f && p.z > .17f + p.y * .1f && p.z < .215f + p.y * .1f).Fill(V(-.2f, -.05f, -.26f), V(.2f, .45f, -.1f), apron, p => Mathf.Abs(Mathf.Abs(p.x) - Mathf.Abs(p.y - .1f) * .55f) < .035f && p.z < -.17f - p.y * .06f && p.z > -.215f - p.y * .08f).Box(V(.05f, .08f, .22f), V(.12f, .1f, .04f), apron * .7f));
        Vox(j["hips"], .03f, v => v.Fill(V(-.2f, -.5f, .15f), V(.2f, .1f, .25f), apron, p => Mathf.Abs(p.x) < .17f && p.z > .17f && p.z < .215f).Tone(p => .75f + .3f * Mathf.Abs(Mathf.Sin(p.x * 22))));
        Vox(j["foreR"], .03f, v => v.Box(V(0, -.31f, .1f), V(.05f, .05f, .62f), C(0x6A4A30)).Box(V(0, -.31f, .42f), V(.15f, .34f, .16f), C(0x8B8D90), Metal).Box(V(0, -.14f, .42f), V(.18f, .06f, .19f), C(0xB9BCC0), Metal)); size = 1.06f; Height = 1.8f;
    }

    /// The deep folk: as wide as they are tall, and most of the rest is beard.
    void Dwarf()
    {
        Color skin = C(0xC98A66), beard = new[] { C(0xC4602A), C(0xD8D2C4), C(0x5A3A26) }[dwarfs++ % 3], iron = C(0x6B7080), gold = C(0xE6A02E), hide = C(0x5A3B28), coat = C(0x3C4A5E); Person(new Look { Coat = coat, CoatDark = coat * .7f, Trim = hide, Shirt = hide, Trousers = C(0x342C2C), Boot = C(0x2A211C), Skin = skin, Hair = beard, Metal = iron, Pads = true, Gloves = true, Shoulder = .4f, Bulk = 1.62f, Hem = -.3f, Flare = .34f });
        kind = "dwarf" + dwarfs % 3; var chest = j["chest"]; var head = J("head", chest, V(0, .48f, .04f));
        Vox(head, .024f, v => Face(v, skin, beard, 1.3f).Limb(V(0, .13f, 0), V(0, .25f, 0), W(.2f, .22f), W(.185f, .2f), iron, 2.6f, 0, Metal).Limb(V(0, .24f, 0), V(0, .36f, -.01f), W(.185f, .2f), W(.05f, .06f), iron, 2.4f, 0, Metal).Paint(gold, p => p.y > .13f && p.y < .17f || p.y > .14f && Mathf.Abs(p.x) < .016f, Metal).Box(V(0, .1f, .2f), V(.03f, .12f, .04f), iron, Metal));
        foreach (int s in new[] { -1, 1 }) Vox(head, .024f, v => v.Limb(V(s * .17f, .2f, 0), V(s * .3f, .26f, .01f), W(.045f, .045f), W(.035f, .035f), C(0xE8DEC4), 2.4f).Limb(V(s * .29f, .25f, .01f), V(s * .34f, .4f, .03f), W(.035f, .035f), W(.008f, .008f), C(0xE8DEC4), 2.4f));
        Vox(J("beard", head, V(0, 0, .1f)), .024f, v => { v.Limb(V(0, .04f, .06f), V(0, -.2f, .1f), W(.17f, .08f), W(.2f, .08f), beard, 2.6f).Limb(V(0, -.18f, .1f), V(0, -.46f, .08f), W(.2f, .08f), W(.05f, .04f), beard, 2.4f).Tone(p => .72f + .5f * Mathf.Abs(Mathf.Sin(p.x * 46 + p.y * 9))); foreach (int s in new[] { -1, 1 }) v.Limb(V(s * .14f, -.02f, .1f), V(s * .16f, -.36f, .13f), W(.035f, .035f), W(.03f, .03f), beard * 1.2f, 2.4f).Box(V(s * .16f, -.34f, .13f), V(.075f, .04f, .075f), gold, Metal); });
        Vox(chest, .03f, v => v.Fill(V(-.3f, -.1f, .1f), V(.3f, .3f, .38f), hide, p => Mathf.Abs(p.x) < .25f && p.z > .235f && p.z < .285f)); Vox(j["foreR"], .03f, v => v.Box(V(0, -.31f, .14f), V(.055f, .055f, .74f), C(0x5A3E2A)).Box(V(0, -.31f, .48f), V(.2f, .4f, .2f), iron, Metal).Box(V(0, -.09f, .48f), V(.23f, .06f, .23f), gold, Metal).Box(V(0, -.53f, .48f), V(.23f, .06f, .23f), gold, Metal)); size = .72f; Height = 1.75f;
    }
    static int dwarfs;
    /// The Empress of Noon: white and gold, a robe like a furnace door, and a sunrise standing behind her head.
    void Empress()
    {
        Color white = C(0xF1E6CF), gold = C(0xF0AE34), red = C(0xB5341F), skin = C(0x9A6246); Person(new Look { Coat = white, CoatDark = C(0xCDB890), Trim = gold, Shirt = gold, Trousers = white, Boot = gold, Skin = skin, Hair = C(0x1E1512), Metal = gold, Pads = true, Gloves = true, Shoulder = .28f, Bulk = 1.02f, Hem = -.3f, Flare = .3f }); var chest = j["chest"]; var hips = j["hips"]; var head = J("head", chest, V(0, .5f, .015f));
        Vox(hips, .03f, v => v.Limb(V(0, .06f, -.02f), V(0, -.78f, -.06f), W(.2f, .17f), W(.5f, .5f), white, 2.4f, .04f, Cloth, p => !(p.z > .05f && Mathf.Abs(p.x) < .1f + (.06f - p.y) * .12f)).Tone(p => .72f + .4f * Mathf.Abs(Mathf.Sin(Mathf.Atan2(p.x, p.z) * 9))).Paint(gold, p => p.y < -.72f || Mathf.Abs(p.y + .6f) < .014f, Metal).Paint(red, p => p.y < -.62f && p.y > -.7f));
        Vox(chest, .028f, v => v.Limb(V(0, .02f, .01f), V(0, .32f, .02f), W(.2f, .17f), W(.29f, .21f), gold, 3.4f, .05f, Metal).Paint(red, p => p.z > .05f && Mathf.Abs(p.x) < .05f - Mathf.Abs(p.y - .18f) * .3f, Metal).Ball(V(0, .24f, .22f), V(.07f, .07f, .05f), Palette.GoldLight, 2, Glows)); foreach (int s in new[] { -1, 1 }) Vox(j[s < 0 ? "armL" : "armR"], .028f, v => { for (int i = 0; i < 4; i++) v.Limb(V(s * (.02f + i * .03f), .06f, 0), V(s * (.12f + i * .07f), .2f - i * .06f, 0), W(.05f, .1f), W(.01f, .03f), gold, 2.6f, 0, Metal); });
        Vox(head, .022f, v => HairCap(Face(v, skin, C(0x1E1512), .9f, false), C(0x1E1512), -.12f, .08f).Fill(V(-.14f, .06f, .05f), V(.14f, .2f, .2f), gold, p => p.y > .085f && p.y < .165f + Mathf.Abs(p.x) * .3f && p.z > .11f && p.z < .175f, Metal).Box(V(-.055f, .118f, .18f), V(.045f, .018f, .02f), Palette.GoldLight, Glows).Box(V(.055f, .118f, .18f), V(.045f, .018f, .02f), Palette.GoldLight, Glows));
        // The sunrise: a ring and sixteen blades of light.
        Vox(head, .026f, v => { v.Fill(V(-.75f, -.55f, -.24f), V(.75f, 1.05f, -.16f), gold, p => { float x = p.x, y = p.y - .2f, r = new Vector2(x, y).magnitude, a = Mathf.Abs(Mathf.Repeat(Mathf.Atan2(x, y) / Mathf.PI * 8 + .5f, 1) - .5f); int k = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(x, y) / Mathf.PI * 8 + 16, 16)); return y > -.42f && (Mathf.Abs(r - .32f) < .035f || r > .36f && r < (k % 2 == 0 ? .72f : .54f) && a < (k % 2 == 0 ? .72f - r : .54f - r) * .85f); }, Metal).Paint(new Color(.6f, .34f, .1f), p => { float r = new Vector2(p.x, p.y - .2f).magnitude; return r > .29f && r < .315f || r > .4f && Mathf.Abs(Mathf.Repeat(Mathf.Atan2(p.x, p.y - .2f) / Mathf.PI * 8 + .5f, 1) - .5f) < .06f; }, Glows); });
        Vox(j["foreR"], .028f, v => v.Limb(V(0, -.31f, -.9f), V(0, -.31f, 1.3f), W(.03f, .03f), W(.03f, .03f), gold, 2.4f, 0, Metal).Fill(V(-.035f, -.62f, 1.2f), V(.035f, 0, 1.85f), gold, p => { float y = Mathf.Abs(p.y + .31f), z = p.z - 1.2f; return y < (z < .16f ? z * 1.5f : (.65f - z) * .48f); }, Metal).Paint(new Color(.62f, .3f, .06f), p => { float y = Mathf.Abs(p.y + .31f), z = p.z - 1.2f; return z > 0 && y > (z < .16f ? z * 1.5f : (.65f - z) * .48f) - .035f || z > .08f && z < .5f && y < .014f; }, Glows)); Height = 2.1f; size = 1.02f;
    }

    void Villager()
    {
        var (coat, shirt, hair, skin) = kind switch { "farmer" => (C(0x8A6A35), C(0xD8C49A), C(0x5B3A22), C(0xCF9C7C)), "weaver" => (C(0x6A4A78), C(0xD9CDB8), C(0x8A8076), C(0x9A6B4C)), _ => (C(0x48627E), C(0xE0D8C4), C(0x231C1A), C(0xE0AE88)) };
        Person(new Look { Coat = coat, CoatDark = coat * .7f, Trim = C(0x5E4330), Shirt = shirt, Trousers = C(0x4B4238), Boot = C(0x3C2A20), Skin = skin, Hair = hair, Metal = Palette.Brass, Shoulder = .24f, Hem = kind == "weaver" ? -.72f : -.26f, Flare = kind == "weaver" ? .32f : .25f, Bracers = false });
        var head = J("head", j["chest"], V(0, .5f, .015f)); Vox(head, .022f, v => { HairCap(Face(v, skin, hair, 1, false), hair, kind == "weaver" ? -.08f : .06f, .1f); if (kind == "farmer") v.Limb(V(0, .23f, 0), V(0, .26f, 0), W(.27f, .27f), W(.25f, .25f), C(0xC9A65A), 2.2f).Limb(V(0, .25f, 0), V(0, .35f, 0), W(.14f, .15f), W(.11f, .12f), C(0xC9A65A), 3); }); Height = 1.8f;
    }

    /// The King without his light: an ordinary tired man in a good coat.
    void Father()
    {
        Color coat = C(0x9C2F28), hair = C(0x4F3A2C); Person(new Look { Coat = coat, CoatDark = C(0x661F22), Trim = C(0x5E4028), Shirt = C(0xE4D8BC), Trousers = C(0x3A3034), Boot = C(0x3A271D), Skin = C(0xDDA582), Hair = hair, Metal = Palette.Gold, Shoulder = .27f, Hem = -.5f, Flare = .3f, Pads = false });
        var chest = j["chest"]; var head = J("head", chest, V(0, .5f, .015f)); Vox(head, .022f, v => HairCap(Face(v, C(0xDDA582), hair, 1.1f), hair, .0f, .06f).Fill(V(-.13f, -.05f, .0f), V(.13f, .1f, .2f), hair, p => p.y < .1f - (.13f - Mathf.Abs(p.x)) * .3f && Mathf.Abs(p.x) < .12f && p.z < .15f && p.z > .02f && !(p.y > .044f && p.y < .066f && Mathf.Abs(p.x) < .04f)).Wrap(Palette.Gold, p => p.y > .235f && p.y < .262f, Metal));
        Vox(chest, .03f, v => v.Limb(V(0, .34f, -.01f), V(0, .5f, -.02f), W(.25f, .21f), W(.15f, .15f), C(0xD8CDB8), 2.8f, .06f).Tone(p => .75f + .35f * Mathf.Abs(Mathf.Sin(p.x * 31 + p.z * 27)))); Height = 1.8f;
    }

    void King()
    {
        const float B = .026f; Color plate = C(0xE8971C), deep = C(0x8E4A12), cloth = C(0xE4D8BC), dark = C(0x2B2230), ember = C(0xFFB347);
        var hips = J("hips", root, V(0, .93f, 0)); var chest = J("chest", hips, V(0, .1f, 0));
        Vox(hips, B, v => v.Limb(V(0, -.16f, 0), V(0, .12f, 0), W(.19f, .15f), W(.19f, .15f), dark, 4).Wrap(plate, p => p.y > .02f, Metal));
        // Breastplate with a burning sun set in it, ribs of dark mail under the arms, a ridge down the back.
        Vox(chest, B, v =>
        {
            v.Limb(V(0, -.06f, 0), V(0, .28f, .01f), W(.19f, .15f), W(.33f, .22f), plate, 4.5f, 0, Metal).Limb(V(0, .26f, .01f), V(0, .46f, 0), W(.33f, .22f), W(.15f, .13f), plate, 3.2f, 0, Metal).Limb(V(0, .42f, 0), V(0, .56f, .02f), W(.1f, .1f), W(.09f, .09f), dark, 3);
            v.Paint(dark, p => p.y < .1f && Mathf.Repeat(p.y + .06f, .08f) < .03f).Paint(deep, p => Mathf.Abs(p.x) < .02f && p.y > .3f || Mathf.Abs(p.x) > .27f, Metal).Wrap(plate * 1.15f, p => p.z < -.1f && Mathf.Abs(p.x) < .035f && p.y > -.05f && p.y < .42f, Metal);
            v.Fill(V(-.2f, .05f, .16f), V(.2f, .42f, .28f), ember, p => { var q = new Vector2(p.x, p.y - .23f); float a = Mathf.Atan2(q.y, q.x), r = q.magnitude; return p.z < .25f && r < .085f + .07f * Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 4)), 6); }, Glows).Paint(Palette.GoldLight, p => p.z > .2f && new Vector2(p.x, p.y - .23f).magnitude < .06f, Glows);
            v.Wrap(deep, p => p.y > -.05f && p.y < .02f, Metal).Box(V(0, -.01f, .19f), V(.14f, .13f, .05f), plate, Metal).Box(V(0, -.01f, .22f), V(.06f, .06f, .03f), ember, Glows);
        });
        Vox(J("skirt", hips, V(0, .08f, 0)), B, v => v.Limb(V(0, -.68f, 0), V(0, 0, 0), W(.36f, .32f), W(.21f, .17f), cloth, 3, .045f, Cloth, p => !(Mathf.Abs(p.x) > .1f && p.z > 0 && p.y < -.14f && Mathf.Abs(p.x) < .1f - p.y * .2f)).Cut(p => p.y < -.68f + .1f * Mathf.Abs(Mathf.Sin(Mathf.Atan2(p.x, p.z) * 7))).Tone(p => (.66f + .36f * Mathf.Abs(Mathf.Sin(Mathf.Atan2(p.x, p.z) * 6))) * (1.05f + p.y * .5f)).Paint(plate, p => p.z > .1f && Mathf.Abs(Mathf.Abs(p.x) - .085f) < .014f, Metal).Wrap(plate, p => p.y > -.2f && Mathf.Abs(p.x) > .1f && Mathf.Repeat(p.y, .08f) > .02f, Metal));
        var head = J("head", chest, V(0, .54f, .03f));
        // A golden mask with burning eyes, heavy brows and a tall crown of rays.
        Vox(head, .02f, v =>
        {
            v.Limb(V(0, -.03f, .03f), V(0, .1f, .015f), W(.055f, .08f), W(.12f, .13f), plate, 4, 0, Metal).Limb(V(0, .1f, .01f), V(0, .27f, 0), W(.12f, .13f), W(.115f, .125f), plate, 4.5f, 0, Metal).Box(V(0, .11f, .15f), V(.04f, .13f, .05f), plate * 1.15f, Metal).Paint(dark, p => p.z < -.02f || p.z > .06f && p.y < .055f && p.y > .03f && Mathf.Abs(p.x) < .05f);
            foreach (int s in new[] { -1, 1 }) v.Fill(V(-.12f, .11f, .09f), V(.12f, .19f, .17f), dark, p => p.x * s > .022f && p.x * s < .102f && p.y > .122f && p.y < .17f && p.z > .1f && p.z < .15f).Fill(V(-.12f, .11f, .09f), V(.12f, .19f, .17f), Palette.GoldLight, p => p.x * s > .03f && p.x * s < .088f && p.y > .13f && p.y < .154f && p.z > .11f && p.z < .162f, Glows).Fill(V(-.14f, .14f, .1f), V(.14f, .25f, .2f), plate * 1.1f, p => { float x = p.x * s, y = p.y - .16f - x * .4f; return x > .01f && x < .13f && y > 0 && y < .036f && p.z < .175f; }, Metal);
            v.Limb(V(0, .23f, -.01f), V(0, .29f, -.01f), W(.145f, .155f), W(.15f, .16f), plate, 3, .045f, Metal); for (int i = 0; i < 9; i++) { float a = i * 40 * Mathf.Deg2Rad, h = i % 2 == 0 ? .27f : .16f; v.Limb(V(Mathf.Sin(a) * .135f, .27f, Mathf.Cos(a) * .145f - .01f), V(Mathf.Sin(a) * .185f, .27f + h, Mathf.Cos(a) * .195f - .01f), W(.032f, .032f), W(.01f, .01f), plate * 1.1f, 2, 0, Metal); }
            v.Box(V(0, .26f, .16f), V(.06f, .06f, .04f), ember, Glows);
        });
        Vox(J("halo", head, V(0, .16f, -.2f)), .026f, v => v.Fill(V(-.6f, -.6f, -.03f), V(.6f, .6f, .03f), Palette.Gold, p => { float r = new Vector2(p.x, p.y).magnitude, a = Mathf.Repeat(Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg + 15, 30) - 15; int n = Mathf.RoundToInt(Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg / 30); float tip = n % 3 == 0 ? .58f : .46f; return p.z > -.02f && p.z < .02f && (r > .29f && r < .345f || r > .33f && r < tip && Mathf.Abs(a) * Mathf.Deg2Rad * r < (tip - r) * .22f + .008f); }, Glows).Tone(p => .75f + .3f * Mathf.Sin(p.magnitude * 30)));
        foreach (int s in new[] { -1, 1 })
        {
            string e = s < 0 ? "L" : "R"; var leg = J("leg" + e, hips, V(s * .12f, -.04f, 0)); Vox(leg, B, v => v.Limb(V(0, .03f, 0), V(0, -.42f, 0), W(.11f, .12f), W(.085f, .095f), dark, 3.5f).Wrap(plate, p => p.z > .03f && p.y < -.08f && p.y > -.36f, Metal));
            var shin = J("shin" + e, leg, V(0, -.42f, 0)); Vox(shin, B, v => v.Limb(V(0, .04f, 0), V(0, -.42f, 0), W(.1f, .11f), W(.085f, .095f), plate, 3.5f, 0, Metal).Ball(V(0, .02f, .08f), V(.085f, .11f, .08f), plate * 1.12f, 3, Metal).Limb(V(0, .08f, .12f), V(0, .2f, .14f), W(.035f, .03f), W(.01f, .01f), plate, 2, 0, Metal).Paint(deep, p => Mathf.Abs(p.x) > .07f, Metal));
            Vox(J("foot" + e, shin, V(0, -.42f, 0)), B, v => v.Limb(V(0, .01f, -.12f), V(0, 0, .14f), W(.1f, .08f), W(.105f, .075f), plate, 5, 0, Metal).Limb(V(0, -.01f, .12f), V(0, -.025f, .27f), W(.1f, .055f), W(.03f, .03f), plate * 1.1f, 3, 0, Metal).Paint(deep, p => p.y < -.025f || Mathf.Repeat(p.z, .08f) < .025f, Metal));
            var arm = J("arm" + e, chest, V(s * .37f, .37f, 0));
            Vox(arm, B, v => { v.Limb(V(0, .04f, 0), V(0, -.29f, 0), W(.1f, .11f), W(.085f, .09f), dark, 3); for (int i = 0; i < 3; i++) v.Ball(V(s * (.03f + i * .008f), .1f - i * .085f, 0), V(.2f - i * .035f, .085f, .19f - i * .025f), i % 2 == 0 ? plate : plate * .8f, 3, Metal); v.Limb(V(s * .1f, .14f, 0), V(s * .22f, .36f, -.02f), W(.05f, .045f), W(.012f, .012f), plate * 1.1f, 2, 0, Metal).Limb(V(s * .02f, .15f, 0), V(s * .06f, .3f, -.02f), W(.04f, .04f), W(.012f, .012f), plate, 2, 0, Metal); });
            var fore = J("fore" + e, arm, V(0, -.29f, 0)); Vox(fore, B, v => v.Limb(V(0, .05f, 0), V(0, -.12f, 0), W(.09f, .095f), W(.12f, .125f), plate, 3, 0, Metal).Limb(V(0, -.12f, 0), V(0, -.25f, 0), W(.12f, .125f), W(.085f, .09f), plate, 3, 0, Metal).Paint(deep, p => p.y > -.14f && p.y < -.11f, Metal).Limb(V(s * .1f, -.08f, 0), V(s * .17f, .1f, -.02f), W(.035f, .035f), W(.01f, .01f), plate * 1.1f, 2, 0, Metal).Box(V(0, -.32f, .01f), V(.12f, .15f, .15f), dark).Paint(deep, p => p.y < -.28f && p.y > -.33f && p.z > .03f, Metal));
        }
        Cape(chest, C(0xA8382A), deep, plate, 1.28f, .46f, false, true);
        // The great clock hand he fights with: a pierced spade of brass with a white-hot edge.
        Vox(J("sword", j["foreR"], V(0, -.32f, .02f)), .028f, v => v.Box(V(0, 0, -.05f), V(.055f, .055f, .5f), dark).Box(V(0, 0, -.33f), V(.12f, .12f, .1f), plate, Metal).Fill(V(-.04f, -.34f, .2f), V(.04f, .34f, 2), plate, p =>
        {
            float y = Mathf.Abs(p.y), z = p.z, r = new Vector2(p.y, z - .42f).magnitude; float w = z < .3f ? .0f : z < 1.15f ? .07f : z < 1.38f ? .07f + (z - 1.15f) * .75f : (1.95f - z) * .42f; return Mathf.Abs(p.x) < .03f && (r < .19f && r > .085f || y < w && !(z > 1.3f && z < 1.62f && y < .05f - Mathf.Abs(z - 1.46f) * .2f));
        }, Metal).Paint(ember, p => p.z > .62f && Mathf.Abs(p.y) > (p.z < 1.15f ? .045f : p.z < 1.38f ? .045f + (p.z - 1.15f) * .75f : (1.95f - p.z) * .42f - .028f), Glows).Box(V(0, 0, .2f), V(.08f, .36f, .08f), deep, Metal));
        size = 2.15f; Height = 1.95f;
    }

    // ---------- the Hollows ----------
    void Wraith()
    {
        Color rag = C(0x6D6A80), dark = C(0x2A2638), bone = C(0xC9C2B2), pale = C(0x9FE3F0);
        var b = J("chest", root, V(0, .95f, 0));
        // A torn robe over nothing: ragged tails, a rib cage showing through, a deep hood.
        Vox(b, .032f, v =>
        {
            v.Limb(V(0, -.92f, -.2f), V(0, -.1f, 0), W(.36f, .32f), W(.2f, .15f), rag, 2.6f, .05f).Cut(p => p.y < -.5f + .42f * Mathf.Abs(Mathf.Sin(Mathf.Atan2(p.x, p.z + .15f) * 3.5f)) - .38f).Limb(V(0, -.12f, 0), V(0, .3f, 0), W(.19f, .15f), W(.27f, .17f), rag, 3.2f).Limb(V(0, .28f, 0), V(0, .44f, .02f), W(.27f, .17f), W(.13f, .12f), rag, 3);
            v.Cut(p => p.z > .06f && Mathf.Abs(p.x) < .11f && p.y > -.1f && p.y < .24f).Limb(V(0, -.14f, 0), V(0, .28f, 0), W(.13f, .1f), W(.17f, .12f), dark, 3); for (int i = 0; i < 4; i++) v.Box(V(0, -.05f + i * .085f, .13f), V(.2f, .032f, .05f), bone);
            v.Box(V(0, .07f, .13f), V(.036f, .34f, .06f), bone).Tone(p => .72f + .4f * Mathf.Abs(Mathf.Sin(Mathf.Atan2(p.x, p.z + .1f) * 5 + p.y * 3))).Wrap(C(0x4E3A2C), p => p.y > -.17f && p.y < -.12f);
        });
        Vox(b, .032f, v => { for (int i = 0; i < 5; i++) { float x = -.24f + i * .12f; v.Limb(V(x, .3f, -.17f), V(x * 1.3f, -.35f - i % 2 * .15f, -.3f), W(.055f, .02f), W(.025f, .02f), rag * .75f, 4); } });
        var h = J("head", b, V(0, .42f, .05f));
        Vox(h, .026f, v => v.Limb(V(0, -.06f, 0), V(0, .2f, .01f), W(.17f, .17f), W(.165f, .175f), rag * .85f, 2.8f, .05f, Cloth, p => !(p.z > .06f && Mathf.Abs(p.x) < .105f && p.y < .2f)).Limb(V(0, .19f, .01f), V(0, .33f, -.06f), W(.165f, .175f), W(.06f, .06f), rag * .85f, 2.8f).Limb(V(0, .3f, -.05f), V(0, .33f, -.22f), W(.06f, .055f), W(.02f, .02f), rag * .75f, 3).Limb(V(0, -.02f, 0), V(0, .18f, 0), W(.1f, .1f), W(.11f, .1f), dark, 3)
            .Limb(V(0, .0f, .07f), V(0, .07f, .07f), W(.045f, .05f), W(.07f, .055f), bone, 4).Limb(V(0, .07f, .06f), V(0, .19f, .05f), W(.085f, .06f), W(.085f, .06f), bone, 4).Paint(dark, p => p.z > .08f && (p.y > .09f && p.y < .15f && Mathf.Abs(p.x) > .012f && Mathf.Abs(p.x) < .072f || p.y > .01f && p.y < .04f && Mathf.Repeat(p.x, .04f) < .02f)).Box(V(-.042f, .12f, .11f), V(.03f, .03f, .04f), pale, Glows).Box(V(.042f, .12f, .11f), V(.03f, .03f, .04f), pale, Glows));
        foreach (int s in new[] { -1, 1 })
        {
            var arm = J(s < 0 ? "armL" : "armR", b, V(s * .29f, .32f, .02f));
            Vox(arm, .03f, v => { v.Limb(V(0, .07f, 0), V(0, -.36f, -.03f), W(.08f, .09f), W(.12f, .13f), rag, 3, .045f).Cut(p => p.y < -.24f - .12f * Mathf.Abs(Mathf.Sin(p.x * 28 + p.z * 22))).Limb(V(0, .02f, 0), V(0, -.5f, 0), W(.035f, .035f), W(.03f, .03f), bone, 4).Box(V(0, -.52f, .01f), V(.12f, .09f, .06f), bone); for (int f = -1; f <= 1; f++) v.Limb(V(f * .045f, -.55f, .01f), V(f * .055f, -.74f, .08f), W(.018f, .018f), W(.014f, .014f), bone * .9f, 4); v.Tone(p => .82f + .25f * Mathf.Abs(Mathf.Sin(p.y * 20))); });
        }
        Height = 1.75f;
    }

    void Beast(bool stag)
    {
        Color hide = stag ? C(0x4F5570) : C(0x59566B), back = stag ? C(0x2C2F48) : C(0x312D42), bone = C(0xCFC7B4), pale = C(0x9FE3F0); float y = stag ? 1.05f : .72f, B = stag ? .035f : .03f;
        var b = J("chest", root, V(0, y, 0));
        Vox(b, B, v =>
        {
            v.Limb(V(0, .01f, -.52f), V(0, .0f, -.12f), W(.13f, .14f), W(.12f, .135f), hide, 3).Limb(V(0, .0f, -.14f), V(0, .02f, .3f), W(.12f, .14f), W(.19f, .23f), hide, 3).Limb(V(0, .02f, .28f), V(0, .1f, .5f), W(.19f, .22f), W(.11f, .13f), hide, 3).Paint(back, p => p.y > .08f);
            if (!stag) { for (int i = 0; i < 4; i++) v.Wrap(bone, p => Mathf.Abs(p.z - (-.1f + i * .1f)) < .016f && p.y < .09f && p.y > -.12f); for (int i = 0; i < 8; i++) v.Limb(V(0, .1f + Mathf.Sin(i * .45f) * .08f, -.42f + i * .115f), V(0, .27f + Mathf.Sin(i * .45f) * .1f, -.5f + i * .115f), W(.032f, .04f), W(.012f, .014f), bone, 3); }
            v.Tone(p => .85f + .25f * Mathf.Abs(Mathf.Sin(p.z * 30 + p.y * 12)));
        });
        float up = stag ? .42f : .12f; var nk = J("neck", b, V(0, .08f, .42f)); Vox(nk, B, v => v.Limb(V(0, -.05f, -.08f), V(0, up, .2f), W(.12f, .16f), W(.075f, .09f), hide, 3).Paint(back, p => p.y > up * .5f + (p.z - .06f) * -.6f + .06f).Tone(p => .85f + .25f * Mathf.Abs(Mathf.Sin(p.z * 26))));
        var h = J("head", nk, V(0, up + .02f, .2f));
        Vox(h, .024f, v =>
        {
            v.Limb(V(0, .03f, -.1f), V(0, .03f, .13f), W(.105f, .105f), W(.095f, .09f), hide, 3.5f).Limb(V(0, .01f, .12f), V(0, -.01f, .36f), W(.065f, .06f), W(.045f, .045f), stag ? hide * .9f : bone, 4).Box(V(0, .02f, .36f), V(.07f, .04f, .04f), back); foreach (int s in new[] { -1, 1 })
            {
                v.Limb(V(s * .07f, .1f, -.05f), V(s * .11f, .27f, -.12f), W(.04f, .025f), W(.012f, .012f), back, 3).Box(V(s * .09f, .05f, .1f), V(.04f, .036f, .05f), pale, Glows).Box(V(s * .08f, .09f, .1f), V(.06f, .03f, .1f), back);
                if (!stag) for (int i = 0; i < 4; i++) v.Box(V(s * .045f, -.06f, .18f + i * .048f), V(.022f, .05f, .022f), bone); else { v.Limb(V(s * .05f, .1f, -.02f), V(s * .22f, .36f, -.12f), W(.03f, .03f), W(.026f, .026f), bone, 3).Limb(V(s * .21f, .34f, -.12f), V(s * .34f, .78f, .0f), W(.026f, .026f), W(.012f, .012f), bone, 3); for (int i = 0; i < 3; i++) v.Limb(V(s * (.2f + i * .04f), .34f + i * .13f, -.1f), V(s * (.13f + i * .09f), .52f + i * .14f, .12f), W(.022f, .022f), W(.01f, .01f), bone, 3); }
            }
        });
        Vox(J("jaw", h, V(0, -.04f, .06f)), .024f, v => { v.Limb(V(0, 0, 0), V(0, -.02f, .26f), W(.06f, .03f), W(.035f, .022f), stag ? hide * .8f : bone * .85f, 4); if (!stag) foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) v.Box(V(s * .036f, .03f, .14f + i * .05f), V(.022f, .04f, .022f), bone); });
        foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 })
        {
            string e = (f > 0 ? "f" : "b") + (s < 0 ? "L" : "R"); float a = y * .5f, c = y - .04f - a; var leg = J("leg" + e, b, V(s * .12f, -.04f, f > 0 ? .27f : -.38f)); Vox(leg, B, v => v.Limb(V(0, .1f, 0), V(0, -a, f * -.05f), W(.075f, .12f), W(.045f, .055f), hide, 3).Tone(p => 1 + p.y * .5f));
            Vox(J("shin" + e, leg, V(0, -a, f * -.05f)), B, v => { v.Limb(V(0, .04f, 0), V(0, -c + .04f, 0), W(.042f, .052f), W(.036f, .042f), stag ? hide * .8f : bone, 4).Box(V(0, -c + .035f, .03f), V(.09f, .06f, .15f), back); if (!stag) foreach (int q in new[] { -1, 0, 1 }) v.Box(V(q * .032f, -c + .02f, .12f), V(.02f, .035f, .06f), bone); });
        }
        Vox(J("tail", b, V(0, .04f, -.5f)), B, v => v.Limb(V(0, 0, .03f), V(0, .0f, -.3f), W(.045f, .045f), W(.04f, .04f), stag ? hide : bone, 4).Limb(V(0, .0f, -.28f), V(0, .1f, stag ? -.3f : -.6f), W(.035f, .035f), W(.012f, .012f), back, 4)); Height = stag ? 2.25f : 1.15f;
    }

    void Moth()
    {
        Color fur = C(0xB9AE9C), dark = C(0x4A3F4C); var b = J("chest", root, V(0, 1.1f, 0));
        Vox(b, .03f, v => { v.Ball(V(0, .03f, .02f), V(.16f, .17f, .16f), fur, 2.6f).Limb(V(0, -.02f, -.04f), V(0, -.5f, -.28f), W(.13f, .13f), W(.04f, .04f), fur, 3).Tone(p => p.y < -.04f && Mathf.Repeat(p.y, .12f) < .05f ? .5f : 1).Ball(V(0, .22f, .1f), V(.1f, .09f, .1f), dark, 3).Wrap(C(0xE3DBCB), p => p.y > .1f && p.y < .17f); foreach (int s in new[] { -1, 1 }) { v.Ball(V(s * .08f, .23f, .16f), V(.05f, .055f, .045f), Palette.Ember, 2.4f, Glows).Limb(V(s * .04f, .29f, .12f), V(s * .2f, .52f, .24f), W(.02f, .02f), W(.018f, .018f), dark, 4); for (int i = 1; i < 4; i++) v.Box(V(s * (.06f + i * .045f), .32f + i * .05f, .15f + i * .025f), V(.03f, .09f, .02f), fur); for (int i = 0; i < 3; i++) v.Limb(V(s * .08f, -.05f - i * .06f, .08f), V(s * .17f, -.26f - i * .07f, .18f), W(.018f, .018f), W(.014f, .014f), dark, 4); } });
        foreach (int s in new[] { -1, 1 }) Vox(J(s < 0 ? "wingL" : "wingR", b, V(s * .08f, .08f, -.02f)), .035f, v =>
        {
            // Two wings on each side, with dark veins, a pale rim and a burning eye spot.
            v.Fill(V(-1.1f, -.75f, -.02f), V(1.1f, .75f, .02f), C(0x8E8294), p =>
            {
                float x = p.x * s; if (x < 0 || p.z < 0 || p.z > .035f) return false; var a = new Vector2(x * .86f + p.y * .5f, p.y * .86f - x * .5f); var c = new Vector2(x * .75f - p.y * .66f, p.y * .75f + x * .66f); return a.x < 1.06f && Mathf.Abs(a.y) < .3f * Mathf.Pow(Mathf.Clamp01(a.x), .55f) * (1.06f - Mathf.Pow(a.x / 1.06f, 5)) || c.x < .72f && c.x > 0 && Mathf.Abs(c.y) < .24f * Mathf.Pow(c.x, .5f) * (1.03f - Mathf.Pow(c.x / .72f, 5));
            }).Tone(p => { float an = Mathf.Atan2(p.y, p.x * s); return (Mathf.Abs(Mathf.Sin(an * 9)) < .28f ? .5f : 1) * (.75f + new Vector2(p.x, p.y).magnitude * .5f); });
            var eye = new Vector2(.58f, .35f); v.Paint(dark * .5f, p => (new Vector2(p.x * s, p.y) - eye).magnitude < .15f).Paint(Palette.Ember, p => (new Vector2(p.x * s, p.y) - eye).magnitude < .09f, Glows).Paint(dark * .4f, p => (new Vector2(p.x * s, p.y) - eye).magnitude < .04f);
        }); Height = 1.75f;
    }

    // ---------- things ----------
    void Hour() => Vox(root, .03f, v => v.Fill(V(-.4f, -.4f, -.05f), V(.4f, .4f, .05f), Palette.Gold, p =>
    {
        float r = new Vector2(p.x, p.y).magnitude, a = Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg; bool tick = Mathf.Abs(Mathf.Repeat(a + 15, 30) - 15) * r < 1.3f; return Mathf.Abs(p.z) < .045f && r < .36f && r > .285f || Mathf.Abs(p.z) < .02f && (r < .29f && r > .22f && tick || Mathf.Abs(p.x) < .025f && p.y > 0 && p.y < .2f || Mathf.Abs(p.y) < .025f && p.x > 0 && p.x < .13f || r < .05f);
    }, Glows).Tone(p => .7f + .35f * Mathf.Abs(Mathf.Sin(p.x * 12 + p.y * 7))));
    void Vial() => Vox(root, .03f, v => v.Ball(V(0, .13f, 0), V(.14f, .14f, .14f), Palette.Rose, 2.4f, Glows).Limb(V(0, .24f, 0), V(0, .33f, 0), W(.05f, .05f), W(.05f, .05f), C(0xB8CCCC), 3).Box(V(0, .35f, 0), V(.13f, .04f, .13f), C(0xB8CCCC)).Box(V(0, .4f, 0), V(.08f, .07f, .08f), Palette.Leather));
}
