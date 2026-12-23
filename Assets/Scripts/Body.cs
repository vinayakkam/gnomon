using System.Collections.Generic;
using UnityEngine;

/// A jointed 3D figure that walks, floats, flaps and strikes. Also used, flattened, as the player's shadow.
public class Body : MonoBehaviour
{
    public Vector2 Squash = Vector2.one; public float Lift, Shake, Speed, Lean, Strike, Windup; public Vector3 Facing = Vector3.back;
    public float Height { get; private set; } = 1.8f;
    readonly Dictionary<string, Transform> j = new(); readonly List<Material> mats = new(); readonly Dictionary<string, Material> own = new(); readonly List<GameObject> glowing = new();
    Transform root; string kind; bool shade; float phase, yaw = 180, flash; public Body Follow; public System.Action Step; Color flashCol; Color tint = new(1, 1, 1, 1); readonly List<Color> baseTint = new(); readonly List<float> baseGlow = new(); float size = 1;

    public static Body Make(GameObject on, string kind, bool shade = false)
    {
        var b = on.AddComponent<Body>(); b.kind = kind; b.shade = shade; b.root = new GameObject(kind).transform; b.root.SetParent(on.transform, false); b.phase = Random.value * 6;
        switch (kind)
        {
            case "gnomon": b.Human(Palette.Coat, Palette.Leather, true, false, Palette.CloakDark); break;
            case "vesper": b.Human(Palette.Rust, Palette.Linen, false, true, Palette.Rust); break;
            case "pip": b.Human(Palette.Moss, Palette.Linen, false, false, null); b.size = .66f; break;
            case "king": b.Human(Palette.Linen, Palette.Brass, false, false, Palette.Linen, true); b.size = 1.75f; break;
            case "wisp": b.Wraith(); break; case "hound": b.Beast(false); break; case "stag": b.Beast(true); break; case "moth": b.Moth(); break;
            case "lantern": b.Lantern(b.root, 1.25f); b.Height = .5f; break; case "hour": b.Hour(); break; case "heart": b.Vial(); break; case "orb": b.Add(b.root, new Shape().Blob(Vector3.zero, Vector3.one * .16f, 10), b.M("white", Palette.Gold, 1, 0, 8, 0, 3)); break;
        }
        b.Height *= b.size; foreach (var m in b.mats) { b.baseTint.Add(m.GetColor("_Tint")); b.baseGlow.Add(shade ? 0 : m.GetFloat("_Glow")); }
        return b;
    }

    // ---------- helpers ----------
    static Vector3 V(float x, float y, float z) => new(x, y, z);
    Transform J(string name, Transform parent, Vector3 at) { var o = new GameObject(name).transform; o.SetParent(parent, false); o.localPosition = at; j[name] = o; return o; }
    Material M(string tex, Color c, float scale = 1, float spec = .03f, float gloss = 14, float metal = 0, float glow = 0)
    {
        string k = tex + c + metal + glow; if (own.TryGetValue(k, out var m)) return m;
        m = shade ? Art.Shade(tex, scale) : Art.Surf(tex, c, scale, spec, gloss, metal, glow); mats.Add(m); return own[k] = m;
    }
    GameObject Add(Transform at, Shape s, Material m) => s.Put("part", m, at, !shade && kind != "gnomon" && kind != "orb");
    static (Vector3, float, float) R(float y, float rx, float rz, float z = 0, float x = 0) => (new Vector3(x, y, z), rx, rz);

    // ---------- figures ----------
    void Human(Color coat, Color trim, bool hat, bool beard, Color? cloak, bool king = false)
    {
        Material cl = M("cloth", coat, 1.6f), tr = king ? M("metal", Palette.Brass, 1.2f, .6f, 40, .9f) : M("leather", trim, 3, .08f, 24), sk = M("skin", Palette.Face, 3, .05f, 20), dark = M("leather", Palette.LeatherDark, 3, .08f, 24), hair = M("fur", beard ? Palette.Grey : Palette.Hair, 3);
        var hips = J("hips", root, V(0, .93f, 0)); var chest = J("chest", hips, V(0, .1f, 0));
        Add(hips, new Shape().Tube(14, R(-.1f, .15f, .11f), R(.02f, .17f, .125f), R(.14f, .155f, .11f)), cl);
        Add(chest, new Shape().Tube(16, R(0, .15f, .108f), R(.14f, .165f, .12f, .008f), R(.28f, .2f, .135f, .012f), R(.38f, .205f, .12f), R(.44f, .15f, .09f), R(.48f, .07f, .065f), R(.56f, .055f, .058f, .012f)), cl);
        Add(chest, new Shape().Tube(16, R(-.03f, .165f, .122f), R(.03f, .165f, .122f)).Mid(V(0, 0, .125f), V(.07f, .06f, .02f)), tr);
        // Coat skirt, split at the front.
        float hem = beard || king ? -.86f : -.42f, wide = beard || king ? .33f : .28f; Add(J("skirt", hips, V(0, .08f, 0)), new Shape().Tube(18, -76, 256, R(0, .165f, .122f), R(-.15f, .2f, .155f), R(hem * .6f, (wide + .2f) / 2, .2f), R(hem, wide, wide * .86f)), cl);
        if (!king) Add(chest, new Shape().Tube(8, (V(-.16f, .4f, .1f), .025f, .012f), (V(0, .2f, .15f), .025f, .012f), (V(.15f, .02f, .11f), .025f, .012f)).Mid(V(.17f, -.06f, .06f), V(.1f, .12f, .09f)), dark);
        // Head.
        var head = J("head", chest, V(0, .54f, .015f));
        Add(head, new Shape().Tube(14, R(.0f, .045f, .05f, .02f), R(.03f, .062f, .075f, .025f), R(.075f, .078f, .094f, .015f), R(.135f, .087f, .104f, .004f), R(.2f, .083f, .1f, -.003f), R(.245f, .055f, .068f, -.008f), R(.262f, .01f, .012f, -.01f))
            .Tube(6, (V(0, .165f, .1f), .01f, .008f), (V(0, .125f, .124f), .017f, .014f), (V(0, .108f, .1f), .014f, .01f)).Blob(V(-.09f, .13f, 0), V(.014f, .03f, .02f), 6).Blob(V(.09f, .13f, 0), V(.014f, .03f, .02f), 6), king ? tr : sk);
        var eye = king ? M("white", Palette.GoldLight, 1, 0, 8, 0, 4) : M("white", Palette.Void, 1, .4f, 40); Add(head, new Shape().Blob(V(-.036f, .15f, .094f), V(.016f, king ? .008f : .011f, .012f), 6).Blob(V(.036f, .15f, .094f), V(.016f, king ? .008f : .011f, .012f), 6), eye);
        if (!king)
        {
            Add(head, new Shape().Mid(V(-.037f, .172f, .1f), V(.04f, .009f, .012f)).Mid(V(.037f, .172f, .1f), V(.04f, .009f, .012f)).Tube(14, 150, 390, R(.09f, .092f, .1f, -.012f), R(.17f, .1f, .115f, -.01f), R(.235f, .085f, .1f, -.012f), R(.28f, .02f, .025f, -.015f)), hair);
            Add(head, new Shape().Tube(14, 0, 360, R(.2f, .096f, .112f, -.012f), R(.25f, .08f, .092f, -.014f), R(.283f, .02f, .02f, -.015f)), hair);
        }
        if (beard) Add(J("beard", head, V(0, .07f, .06f)), new Shape().Tube(10, R(.04f, .07f, .045f, .01f), R(-.02f, .075f, .055f, .02f), R(-.12f, .06f, .045f, .03f), R(-.24f, .035f, .025f, .02f), R(-.32f, .008f, .008f, .01f)), hair);
        if (hat)
        {
            var felt = M("cloth", new Color(.13f, .2f, .23f), 2); var h = J("hat", head, V(0, .19f, -.01f)); h.localRotation = Quaternion.Euler(-7, 0, 3);
            Add(h, new Shape().Tube(20, R(-.045f, .31f, .33f), R(-.012f, .2f, .21f), R(.012f, .11f, .125f), R(.1f, .096f, .108f), R(.2f, .066f, .072f, -.02f), R(.3f, .04f, .042f, -.06f), R(.36f, .02f, .02f, -.115f), R(.37f, .004f, .004f, -.17f)), felt); Add(h, new Shape().Tube(20, R(.012f, .116f, .131f), R(.05f, .11f, .124f)), M("metal", Palette.Brass, 1.5f, .5f, 36, .9f));
        }
        if (king)
        {
            var gold = M("metal", Palette.Gold, 1, .7f, 40, .7f, .9f); var halo = J("halo", head, V(0, .15f, -.13f)); var s = new Shape();
            for (int i = 0; i < 24; i++) { float a = i * 15 * Mathf.Deg2Rad, b = a + 15 * Mathf.Deg2Rad; Vector3 A = V(Mathf.Cos(a), Mathf.Sin(a), 0), B = V(Mathf.Cos(b), Mathf.Sin(b), 0), C = (A + B).normalized; s.Hex(A * .25f, B * .25f, B * .3f, A * .3f, A * .25f + V(0, 0, .02f), B * .25f + V(0, 0, .02f), B * .3f + V(0, 0, .02f), A * .3f + V(0, 0, .02f)); if (i % 2 == 0) s.Tube(4, (C * .3f, .025f, .01f), (C * (i % 6 == 0 ? .56f : .43f), .003f, .003f)); }
            Add(halo, s, gold); for (int i = 0; i < 7; i++) { float a = (i - 3) * .42f; Add(head, new Shape().Tube(5, (V(Mathf.Sin(a) * .09f, .2f, Mathf.Cos(a) * .1f), .018f, .012f), (V(Mathf.Sin(a) * .12f, i % 2 == 1 ? .38f : .31f, Mathf.Cos(a) * .13f), .002f, .002f)), gold); }
            Add(chest, new Shape().Tube(16, R(.06f, .17f, .13f, .01f), R(.2f, .19f, .145f, .015f), R(.3f, .215f, .15f, .015f), R(.39f, .2f, .125f), R(.45f, .1f, .09f)).Blob(V(-.25f, .4f, 0), V(.1f, .075f, .1f)).Blob(V(.25f, .4f, 0), V(.1f, .075f, .1f)), tr);
        }
        foreach (int s in new[] { -1, 1 })
        {
            string e = s < 0 ? "L" : "R"; var leg = J("leg" + e, hips, V(s * .085f, -.04f, 0)); Add(leg, new Shape().Tube(10, R(.02f, .082f, .09f), R(-.2f, .07f, .075f), R(-.4f, .052f, .056f)), M("cloth", Palette.LeatherDark * 1.4f, 2));
            var shin = J("shin" + e, leg, V(0, -.42f, 0)); Add(shin, new Shape().Tube(10, R(.03f, .056f, .06f), R(-.12f, .06f, .066f, -.008f), R(-.34f, .043f, .048f), R(-.42f, .045f, .055f)), king ? tr : dark); Add(J("foot" + e, shin, V(0, -.42f, 0)), new Shape().Tube(8, (V(0, -.01f, -.055f), .045f, .035f), (V(0, -.005f, .05f), .05f, .042f), (V(0, -.02f, .15f), .043f, .025f), (V(0, -.03f, .185f), .015f, .008f)), king ? tr : dark);
            var arm = J("arm" + e, chest, V(s * .215f, .385f, 0)); Add(arm, new Shape().Blob(V(0, 0, 0), V(.07f, .07f, .07f), 10).Tube(10, R(.02f, .062f, .064f), R(-.13f, .054f, .056f), R(-.29f, .045f, .046f)), cl);
            var fore = J("fore" + e, arm, V(0, -.29f, 0)); Add(fore, new Shape().Tube(10, R(.02f, .047f, .048f), R(-.1f, .052f, .052f), R(-.23f, .046f, .05f)), cl); Add(fore, new Shape().Tube(10, R(-.17f, .053f, .055f), R(-.24f, .05f, .054f)), tr);
            Add(fore, new Shape().Tube(8, R(-.22f, .03f, .034f), R(-.28f, .024f, .042f, .005f), R(-.35f, .017f, .035f, .012f), R(-.375f, .006f, .012f, .015f)).Tube(5, (V(0, -.26f, .035f), .012f, .012f), (V(-s * .01f, -.31f, .062f), .009f, .009f)), king ? tr : sk);
        }
        if (cloak is { } cc) { var k = J("cloak", chest, V(0, .44f, -.05f)); float len = king ? 1.38f : beard ? .5f : 1.02f; var m = M("cloth", cc * 1.15f, 1.3f); Add(k, new Shape().Tube(16, 2, 178, R(.03f, .13f, .06f), R(-.06f, .23f, .13f), R(-len * .4f, .27f, .17f, -.02f), R(-len * .75f, .32f, .22f, -.05f), R(-len, .37f, .25f, -.08f)).Tube(16, 0, 360, R(.0f, .16f, .13f, .05f), R(.05f, .12f, .11f, .05f), R(.09f, .085f, .085f, .05f)), m); }
        if (kind == "gnomon") { var l = J("lamp", j["foreL"], V(0, -.36f, .02f)); Lantern(l, .8f, -.42f); }
        if (beard) Add(j["foreR"], new Shape().Tube(8, (V(0, -.34f, -.62f), .02f, .02f), (V(0, -.3f, .1f), .024f, .024f), (V(.01f, -.32f, .8f), .02f, .02f)).Blob(V(.01f, -.32f, .84f), Vector3.one * .055f, 8), M("bark", Palette.Leather, 2));
        Height = hat ? 2.05f : 1.75f;
    }

    void Lantern(Transform at, float k, float y = 0)
    {
        var iron = M("metal", new Color(.32f, .28f, .26f), 2, .3f, 24, .6f); var s = new Shape(); Vector3 S(float x, float h, float z) => V(x, h, z) * k + V(0, y, 0);
        s.Tube(8, (S(0, 0, 0), .1f * k, .1f * k), (S(0, .035f, 0), .1f * k, .1f * k)).Tube(8, (S(0, .25f, 0), .1f * k, .1f * k), (S(0, .29f, 0), .075f * k, .075f * k), (S(0, .35f, 0), .03f * k, .03f * k), (S(0, .37f, 0), .03f * k, .03f * k));
        for (int i = 0; i < 4; i++) { float a = i * 90 * Mathf.Deg2Rad + .785f; s.Tube(4, (S(Mathf.Cos(a) * .085f, .03f, Mathf.Sin(a) * .085f), .009f * k, .009f * k), (S(Mathf.Cos(a) * .085f, .26f, Mathf.Sin(a) * .085f), .009f * k, .009f * k)); }
        for (int i = 0; i < 8; i++) { float a = i / 8f * Mathf.PI, b = (i + 1) / 8f * Mathf.PI; s.Tube(4, (S(Mathf.Cos(a) * .06f, .37f + Mathf.Sin(a) * .07f, 0), .007f * k, .007f * k), (S(Mathf.Cos(b) * .06f, .37f + Mathf.Sin(b) * .07f, 0), .007f * k, .007f * k)); }
        Add(at, s, iron); Add(at, new Shape().Tube(8, (S(0, .04f, 0), .068f * k, .068f * k), (S(0, .245f, 0), .068f * k, .068f * k)), M("white", Palette.Glass, 1, .1f, 30, 0, 2.2f));
    }

    void Wraith()
    {
        Material rag = M("rag", Palette.Pale, 1), vd = M("white", Palette.Void), eye = M("white", new Color(.8f, .95f, 1), 1, 0, 8, 0, 3.5f), bone = M("skin", Palette.Bone, 3, .1f, 20); if (!shade) { rag.SetFloat("_Trans", .4f); rag.SetFloat("_Wind", .16f); }
        // Torn robe: two ragged layers over a dark hollow, spread so the holes sit at the hem.
        var b = J("chest", root, V(0, .95f, 0)); Add(b, new Shape { Whole = true }.Tube(20, R(-.93f, .43f, .4f, -.22f), R(-.72f, .35f, .33f, -.14f), R(-.45f, .25f, .22f, -.06f), R(-.18f, .18f, .14f), R(.08f, .2f, .14f), R(.28f, .235f, .13f), R(.37f, .19f, .115f, .01f), R(.43f, .1f, .09f, .03f)), rag);
        Add(b, new Shape { Whole = true }.Tube(18, R(-.62f, .38f, .34f, -.13f), R(-.4f, .29f, .26f, -.07f), R(-.1f, .215f, .175f), R(.1f, .225f, .16f), R(.3f, .25f, .145f), R(.4f, .17f, .11f, .015f)), rag); Add(b, new Shape().Tube(12, R(-.5f, .13f, .11f, -.07f), R(-.1f, .13f, .09f), R(.3f, .17f, .09f), R(.42f, .07f, .06f)), vd);
        for (int i = 0; i < 7; i++) { float a = i * .9f; Add(b, new Shape { Whole = true }.Tube(5, (V(Mathf.Cos(a) * .22f, -1.05f - i % 3 * .05f, -.28f + Mathf.Sin(a) * .16f), .035f, .012f), (V(Mathf.Cos(a) * .2f, -.7f, -.12f + Mathf.Sin(a) * .16f), .06f, .02f), (V(Mathf.Cos(a) * .15f, -.35f, Mathf.Sin(a) * .1f), .05f, .02f)), rag); }
        var h = J("head", b, V(0, .42f, .05f)); Add(h, new Shape().Tube(18, 128, 412, R(-.08f, .15f, .14f, -.01f), R(.02f, .145f, .16f, .02f), R(.12f, .15f, .185f, .03f), R(.21f, .13f, .165f, .015f), R(.285f, .075f, .1f, -.03f), R(.32f, .03f, .035f, -.1f), R(.31f, .008f, .008f, -.17f)), M("cloth", Palette.Pale * .9f, 1.4f)); Add(h, new Shape().Blob(V(0, .1f, -.01f), V(.125f, .15f, .12f)), vd);
        Add(h, new Shape().Tube(10, R(.02f, .035f, .04f, .06f), R(.06f, .05f, .055f, .06f), R(.12f, .064f, .06f, .055f), R(.19f, .06f, .055f, .045f)), M("skin", Palette.Bone * .55f, 3)); Add(h, new Shape().Blob(V(-.026f, .125f, .11f), V(.017f, .012f, .012f), 6).Blob(V(.026f, .125f, .11f), V(.017f, .012f, .012f), 6), eye);
        foreach (int s in new[] { -1, 1 })
        {
            string e = s < 0 ? "L" : "R"; var arm = J("arm" + e, b, V(s * .23f, .32f, .02f)); Add(arm, new Shape { Whole = true }.Tube(12, R(-.46f, .14f, .16f, -.06f), R(-.3f, .1f, .11f, -.03f), R(-.12f, .075f, .08f), R(.05f, .06f, .065f)), rag); Add(arm, new Shape().Tube(6, R(-.1f, .022f, .022f), R(-.36f, .02f, .02f), R(-.52f, .026f, .03f)), bone);
            for (int f = -1; f <= 2; f++) Add(arm, new Shape().Tube(5, (V(f * .014f, -.51f, f * .01f), .009f, .009f), (V(f * .028f, -.6f, .02f), .009f, .009f), (V(f * .03f, -.68f, .065f), .002f, .002f)), bone);
        }
        Height = 1.75f;
    }

    void Beast(bool stag)
    {
        Material hide = stag ? M("fur", Palette.Leather, 2) : M("hide", Palette.Pale, 1.4f, .12f, 22), claw = M("leather", Palette.LeatherDark, 3, .1f), eye = M("white", new Color(.8f, .95f, 1), 1, 0, 8, 0, 3.5f); float y = stag ? 1.05f : .72f;
        var b = J("chest", root, V(0, y, 0)); Add(b, new Shape().Tube(14, (V(0, .02f, -.52f), .05f, .06f), (V(0, .03f, -.42f), .13f, .14f), (V(0, .01f, -.2f), .115f, .125f), (V(0, -.02f, .05f), .15f, .19f), (V(0, 0, .27f), .165f, .215f), (V(0, .06f, .42f), .12f, .16f), (V(0, .13f, .5f), .08f, .1f)), hide);
        if (!stag) for (int i = 0; i < 9; i++) Add(b, new Shape().Tube(5, (V(0, .14f + Mathf.Sin(i * .4f) * .06f, -.36f + i * .09f), .02f, .02f), (V(0, .23f + Mathf.Sin(i * .4f) * .07f, -.42f + i * .09f), .003f, .003f)), claw);
        var nk = J("neck", b, V(0, .08f, .42f)); float up = stag ? .42f : .12f; Add(nk, new Shape().Tube(12, (V(0, -.03f, -.06f), .105f, .14f), (V(0, up * .5f, .1f), .075f, .095f), (V(0, up, .2f), .06f, .075f)), hide);
        var h = J("head", nk, V(0, up + .02f, .2f)); Add(h, new Shape().Tube(12, (V(0, .02f, -.08f), .04f, .05f), (V(0, .035f, .0f), .085f, .085f), (V(0, .02f, .1f), .07f, .07f), (V(0, -.005f, .2f), .042f, .045f), (V(0, -.015f, .31f), .034f, .034f), (V(0, -.02f, .35f), .01f, .012f)), hide);
        Add(J("jaw", h, V(0, -.03f, .06f)), new Shape().Tube(8, (V(0, 0, 0), .045f, .025f), (V(0, -.02f, .14f), .028f, .018f), (V(0, -.018f, .24f), .012f, .01f)), hide); Add(h, new Shape().Blob(V(-.058f, .05f, .09f), Vector3.one * .015f, 6).Blob(V(.058f, .05f, .09f), Vector3.one * .015f, 6), eye);
        foreach (int s in new[] { -1, 1 })
        {
            Add(h, new Shape().Tube(6, (V(s * .05f, .08f, -.02f), .028f, .014f), (V(s * .075f, .16f, -.05f), .022f, .01f), (V(s * .085f, .23f, -.09f), .002f, .002f)), hide);
            if (stag) { var a = new Shape(); a.Tube(6, (V(s * .04f, .09f, 0), .02f, .02f), (V(s * .16f, .28f, -.1f), .017f, .017f), (V(s * .3f, .48f, -.08f), .013f, .013f), (V(s * .3f, .74f, .02f), .003f, .003f)); for (int i = 0; i < 4; i++) a.Tube(5, (V(s * (.1f + i * .065f), .18f + i * .1f, -.06f), .012f, .012f), (V(s * (.09f + i * .1f), .36f + i * .11f, .1f), .002f, .002f)); Add(h, a, claw); }
            foreach (int f in new[] { -1, 1 })
            {
                string e = (f > 0 ? "f" : "b") + (s < 0 ? "L" : "R"); var leg = J("leg" + e, b, V(s * .11f, -.04f, f > 0 ? .27f : -.38f)); float a = y * .5f, c = y - .04f - a; Add(leg, new Shape().Tube(10, (V(0, .06f, 0), .06f, .095f), (V(0, -a * .5f, f * -.02f), .045f, .065f), (V(0, -a, f * -.05f), .03f, .035f)), hide);
                var sh = J("shin" + e, leg, V(0, -a, f * -.05f)); Add(sh, new Shape().Tube(8, (V(0, .02f, 0), .03f, .036f), (V(0, -c * .6f, f < 0 ? -.05f : .02f), .02f, .024f), (V(0, -c + .04f, .0f), .023f, .026f)), hide); Add(sh, new Shape().Tube(6, (V(0, -c + .05f, -.02f), .028f, .03f), (V(0, -c + .02f, .07f), .034f, .018f), (V(0, -c + .01f, .12f), .006f, .004f)), claw);
            }
        }
        Add(J("tail", b, V(0, .04f, -.5f)), new Shape().Tube(6, (V(0, 0, 0), .035f, .035f), (V(0, -.03f, -.18f), .024f, .024f), (V(0, .02f, -.38f), .014f, .014f), (V(0, .1f, -.52f), .002f, .002f)), hide); Height = stag ? 2.25f : 1.15f;
    }

    void Moth()
    {
        Material fur = M("fur", Palette.Bone, 3), wing = M("wing", new Color(1, 1, 1, 1), 1), eye = M("white", Palette.Ember, 1, .5f, 40, 0, 1.4f); if (!shade) wing.SetFloat("_Trans", .8f);
        var b = J("chest", root, V(0, 1.1f, 0)); Add(b, new Shape().Blob(V(0, .02f, .02f), V(.13f, .15f, .14f), 12, .08f).Tube(10, (V(0, -.02f, -.05f), .1f, .1f), (V(0, -.16f, -.16f), .1f, .1f), (V(0, -.36f, -.24f), .07f, .07f), (V(0, -.52f, -.26f), .012f, .012f)).Tube(12, R(.08f, .15f, .13f, .03f), R(.15f, .12f, .11f, .04f), R(.19f, .06f, .06f, .05f)), fur);
        Add(b, new Shape().Blob(V(0, .2f, .1f), V(.075f, .07f, .075f), 10), fur); Add(b, new Shape().Blob(V(-.055f, .21f, .15f), V(.034f, .04f, .03f), 8).Blob(V(.055f, .21f, .15f), V(.034f, .04f, .03f), 8), eye);
        foreach (int s in new[] { -1, 1 })
        {
            Add(b, new Shape().Tube(5, (V(s * .03f, .26f, .12f), .01f, .01f), (V(s * .1f, .4f, .2f), .018f, .006f), (V(s * .2f, .46f, .24f), .002f, .002f)), fur); for (int i = 0; i < 3; i++) Add(b, new Shape().Tube(5, (V(s * .07f, -.05f - i * .05f, .06f), .012f, .012f), (V(s * .16f, -.16f - i * .06f, .14f), .008f, .008f), (V(s * .12f, -.32f - i * .05f, .16f), .002f, .002f)), fur);
            var w = J(s < 0 ? "wingL" : "wingR", b, V(s * .08f, .08f, -.02f)); Add(w, new Shape().Face(V(0, -.36f, .1f), V(s * 1.05f, -.12f, .02f), V(s * 1.05f, .78f, -.1f), V(0, .42f, 0), 0, true).Face(V(0, -.55f, .02f), V(s * .72f, -.78f, -.06f), V(s * .72f, .12f, -.1f), V(0, .2f, -.02f), 0, true), wing);
        }
        Height = 1.75f;
    }

    void Hour()
    {
        var gold = M("metal", Palette.Gold, 1.5f, .7f, 40, .7f, 1.3f); var s = new Shape(); for (int i = 0; i < 24; i++) { float a = i * 15 * Mathf.Deg2Rad, b = a + 15 * Mathf.Deg2Rad; s.Tube(6, (V(Mathf.Cos(a), Mathf.Sin(a), 0) * .3f, .03f, .03f), (V(Mathf.Cos(b), Mathf.Sin(b), 0) * .3f, .03f, .03f)); if (i % 2 == 0) s.Tube(4, (V(Mathf.Cos(a), Mathf.Sin(a), 0) * .27f, .01f, .01f), (V(Mathf.Cos(a), Mathf.Sin(a), 0) * .21f, .006f, .006f)); }
        s.Tube(5, (V(0, 0, 0), .018f, .012f), (V(0, .23f, 0), .003f, .003f)).Tube(5, (V(0, 0, 0), .018f, .012f), (V(.14f, -.07f, 0), .003f, .003f)).Blob(Vector3.zero, Vector3.one * .035f, 8); Add(root, s, gold);
    }
    void Vial()
    {
        Add(root, new Shape().Blob(V(0, .12f, 0), V(.12f, .13f, .12f), 12), M("white", Palette.Rose, 1, .6f, 50, 0, 1.1f)); Add(root, new Shape().Tube(8, R(.22f, .045f, .045f), R(.31f, .04f, .04f), R(.33f, .055f, .055f)), M("white", new Color(.7f, .8f, .8f), 1, .6f, 50)); Add(root, new Shape().Tube(8, R(.32f, .036f, .036f), R(.39f, .042f, .042f)), M("bark", Palette.Leather, 2));
    }

    // ---------- being alive ----------
    public void Flash(float s = .12f, Color? c = null) { flash = s; flashCol = c ?? Palette.GoldLight; }
    public Color Tint { set { if (value == tint) return; tint = value; for (int i = 0; i < mats.Count; i++) mats[i].SetColor("_Tint", baseTint[i] * value); } }
    public float Glow { set { for (int i = 0; i < mats.Count; i++) mats[i].SetFloat("_Glow", baseGlow[i] + value); } }
    public bool Visible { set => root.gameObject.SetActive(value); }
    public void HoldLamp(bool on) { if (j.TryGetValue("lamp", out var l)) l.gameObject.SetActive(on); }
    /// For the shadow only: which way it falls, how long it is and how wide.
    public void Cast(Vector3 feet, Vector3 dir, float length, float width, Color c) { foreach (var m in mats) { m.SetVector("_Base", new(feet.x, feet.y, feet.z, width)); m.SetVector("_Cast", new(dir.x, 0, dir.z, length / Height)); m.SetColor("_Tint", c); } }

    // A spring that overshoots a little and settles: this is what gives cloaks, tails and flinches their weight.
    class Spring { public float x, v; public float To(float goal, float stiff, float damp, float dt) { for (int i = 0; i < 2; i++) { v += ((goal - x) * stiff - v * damp) * dt * .5f; x += v * dt * .5f; } return x; } }
    readonly Dictionary<string, Spring> springs = new(); Spring Sp(string n) => springs.TryGetValue(n, out var q) ? q : springs[n] = new Spring();
    float clock, turn, gait, dead = -1, talk; bool hitSide, swinging; Vector3 last, vel, lean; bool placed; int planted;

    void Rot(string n, float x, float y = 0, float z = 0) { if (j.TryGetValue(n, out var t)) t.localRotation = Quaternion.Euler(x, y, z); }
    static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
    /// Reads a value off a list of (time, value) poses, easing between them.
    static float Key(float t, params (float t, float v)[] k) { if (t <= k[0].t) return k[0].v; for (int i = 1; i < k.Length; i++) if (t < k[i].t) return Mathf.Lerp(k[i - 1].v, k[i].v, Ease((t - k[i - 1].t) / (k[i].t - k[i - 1].t))); return k[^1].v; }

    /// Bends a two-part leg so that its foot reaches the target. bend: 1 = knee forward, -1 = backward.
    void Leg(string e, float a, float b, Vector3 t, float bend, float pitch)
    {
        float d = Mathf.Clamp(new Vector2(t.y, t.z).magnitude, (a + b) * .3f, (a + b) * .998f), al = Mathf.Acos(Mathf.Clamp((a * a + d * d - b * b) / (2 * a * d), -1, 1)) * Mathf.Rad2Deg, kn = 180 - Mathf.Acos(Mathf.Clamp((a * a + b * b - d * d) / (2 * a * b), -1, 1)) * Mathf.Rad2Deg;
        float th = -(Mathf.Atan2(t.z, -t.y) * Mathf.Rad2Deg + bend * al), sh = bend * kn; Rot("leg" + e, th, 0, Mathf.Atan2(t.x, -t.y) * Mathf.Rad2Deg); Rot("shin" + e, sh); Rot("foot" + e, pitch - th - sh);
    }
    /// Where a foot is in its stride. While it is down it moves back exactly as fast as the body moves on, so it never slides.
    static (float z, float y, float pitch) Stride(float p, float duty, float len, float lift)
    {
        p = Mathf.Repeat(p, 1); float half = duty * len / 2; if (p < duty) { float s = p / duty; return (Mathf.Lerp(half, -half, s), Mathf.Max(0, s - .72f) * .22f, s < .2f ? Mathf.Lerp(-20, 0, s * 5) : s > .7f ? Mathf.Lerp(0, 38, (s - .7f) / .3f) : 0); }
        float q = (p - duty) / (1 - duty); return (Mathf.Lerp(-half, half, Ease(q)), Mathf.Sin(Mathf.Pow(q, .8f) * Mathf.PI) * lift + .06f * (1 - q), Mathf.Lerp(48, -20, Ease(q)));
    }

    /// Knocks the figure away from a blow.
    public void Hit(Vector3 dir, float power) { var l = Quaternion.Euler(0, -yaw, 0) * dir.normalized; Sp("hitX").v += l.z * 260 * power; Sp("hitZ").v -= l.x * 260 * power; Sp("hitHead").v -= l.z * 420 * power; }
    /// Falls down, dissolves, and removes itself.
    public void Die(Vector3 dir) { if (dead >= 0) return; dead = 0; Lift = 0; var l = Quaternion.Euler(0, -yaw, 0) * dir; hitSide = l.x < 0; Hit(dir, .8f); Tint = new Color(1, 1, 1, 1); Glow = 0; }
    public bool Dying => dead >= 0;

    void LateUpdate()
    {
        if (Follow) { Copy(Follow); return; }
        var g = Game.I ? Game.I.State : GameState.Playing; float dt = dead >= 0 || g == GameState.Talking ? Mathf.Min(.05f, Time.unscaledDeltaTime) : Fx.Stopped ? 0 : Mathf.Min(.05f, Time.deltaTime); clock += dt; float T = clock + phaseSeed;
        flash -= Time.unscaledDeltaTime; if (!shade) foreach (var m in mats) m.SetColor("_Flash", flashCol.A(flash > 0 ? .55f : 0)); if (dt <= 0) return;
        Squash = Vector2.Lerp(Squash, Vector2.one, 1 - Mathf.Exp(-14 * dt)); if (Strike > .98f && !swinging) { swinging = true; hitSide = !hitSide; } Strike = Mathf.MoveTowards(Strike, 0, dt / SwingTime); if (Strike < .6f) swinging = false;

        // How is the body really moving? Everything below follows from this.
        var pos = transform.position; if (!placed) { last = pos; placed = true; } var now = Vector3.ClampMagnitude((pos - last) / dt, 14); now.y = 0; last = pos; var old = vel; vel = Vector3.Lerp(vel, now, 1 - Mathf.Exp(-16 * dt)); lean = Vector3.Lerp(lean, Vector3.ClampMagnitude((vel - old) / dt, 30), 1 - Mathf.Exp(-9 * dt));
        if (Facing.sqrMagnitude > .01f && dead < 0) yaw = Mathf.SmoothDampAngle(yaw, Mathf.Atan2(Facing.x, Facing.z) * Mathf.Rad2Deg, ref turn, kind == "king" ? .16f : .075f, 1400, dt);
        var inv = Quaternion.Euler(0, -yaw, 0); Vector3 lv = inv * vel / size, la = inv * lean; float v = Mathf.Min(6.5f, lv.magnitude), run = Mathf.InverseLerp(1.2f, 4.2f, v); gait = Mathf.MoveTowards(gait, v > .25f ? 1 : 0, dt * 6);
        float hx = Sp("hitX").To(0, 190, 15, dt), hz = Sp("hitZ").To(0, 190, 15, dt), hh = Sp("hitHead").To(0, 150, 11, dt), pitch = Lean + hx * .5f + Mathf.Clamp(la.z * .5f, -9, 11), bank = hz * .5f - Mathf.Clamp(la.x * .55f + turn * .006f * v, -13, 13), sink = 0;
        if (dead >= 0) Fall(dt, ref pitch, ref bank, ref sink);
        root.localPosition = V(Mathf.Sin(T * 60) * Shake * .012f, Lift - sink, 0); root.localRotation = Quaternion.Euler(pitch * .5f, yaw, bank); root.localScale = V(Squash.x, Squash.y, Squash.x) * size;
        switch (kind)
        {
            case "gnomon": case "vesper": case "pip": case "king": Walker(T, dt, v, run, lv, pitch, hx, hh, g); break;
            case "hound": case "stag": Runner(T, dt, v, lv, hx, hh); break;
            case "wisp": Drifter(T, dt, lv, la, hx, hh); break;
            case "moth": Flyer(T, dt, v, la, hx); break;
            case "hour": root.localRotation = Quaternion.Euler(0, T * 90, 0); break; case "heart": root.localRotation = Quaternion.Euler(0, T * 60, 12); break;
        }
    }
    float SwingTime => kind switch { "king" => .8f, "gnomon" => .42f, "wisp" => .5f, _ => .45f }; readonly float phaseSeed = Random.value * 20;

    void Walker(float T, float dt, float v, float run, Vector3 lv, float pitch, float hx, float hh, GameState g)
    {
        float len = Mathf.Lerp(1.15f, 2.5f, Mathf.InverseLerp(.4f, 5, v)), duty = Mathf.Lerp(.62f, .4f, run), lift = Mathf.Lerp(.11f, .3f, run); phase = Mathf.Repeat(phase + v * dt / len, 1); bool dash = Lean > 14; float breathe = Mathf.Sin(T * 1.8f), sway = Mathf.Sin(T * .7f) * (1 - gait), c = Mathf.Cos(phase * Mathf.PI * 2), s = Mathf.Sin(phase * Mathf.PI * 2);
        float at = 1 - Strike; bool hit = Strike > 0; float side = hitSide ? 1 : -1; bool crook = kind == "vesper";
        // Attack: coil back, whip through, carry past the target, recover.
        float twist = hit ? Key(at, (0, -20), (.1f, -42), (.32f, 46), (.55f, 38), (1, 0)) * side : 0, bow = hit ? Key(at, (0, -4), (.1f, -9), (.32f, 24), (.55f, 17), (1, 0)) : 0, arm = hit ? Key(at, (0, -60), (.1f, -150), (.3f, -34), (.48f, 18), (1, 0)) : 0, step = hit ? Key(at, (0, 0), (.28f, 1), (.6f, .9f), (1, 0)) : 0;
        twist -= Windup * 38; bow -= Windup * 13;
        float drop = .035f + gait * Mathf.Lerp(.02f, .075f, run) + step * .07f + Windup * .07f + (dash ? .18f : 0) + Sp("land").To(0, 160, 16, dt), bounce = gait * Mathf.Cos(phase * Mathf.PI * 4 + Mathf.Lerp(2.6f, .5f, run)) * Mathf.Lerp(.018f, -.045f, run); float hipY = .93f - drop + bounce - breathe * .004f, hipX = gait * s * .025f + sway * .022f;
        j["hips"].localPosition = V(hipX, hipY, 0); Rot("hips", 0, gait * -c * Mathf.Lerp(6, 11, run) + twist * .3f, gait * s * 3 + sway * 2);
        var dir = v > .1f ? lv / Mathf.Max(lv.magnitude, .01f) : Vector3.forward; int down = 0;
        foreach (int f in new[] { -1, 1 })
        {
            string e = f < 0 ? "L" : "R"; var (z, y, fp) = Stride(phase + (f > 0 ? .5f : 0), duty, len, lift); if (Mathf.Repeat(phase + (f > 0 ? .5f : 0), 1) < duty) down |= f < 0 ? 1 : 2; bool front = f == (hitSide ? 1 : -1); float rest = (front ? .05f : -.05f) + step * (front ? .34f : -.3f) + Windup * (f < 0 ? .2f : -.2f), pz = Mathf.Lerp(rest, z * dir.z, gait), px = Mathf.Lerp(f * .035f, z * dir.x, gait), py = y * gait; if (dash) { pz = f < 0 ? .42f : -.52f; py = f < 0 ? .16f : .2f; fp = f < 0 ? -10 : 50; }
            Leg(e, .42f, .42f, V(px - hipX, .055f + py - (hipY - .04f), pz), 1, fp * gait + (step > .2f && !front ? step * 22 : 0));
        }
        if ((down & ~planted) != 0 && gait > .8f && v > 1) { Step?.Invoke(); if (kind == "king") Fx.Shake = Mathf.Max(Fx.Shake, .06f); } planted = down;
        float up = Sp("spine").To(hx * .6f + bow + gait * Mathf.Lerp(2, 9, run), 260, 24, dt), look = Mathf.Sin(T * .45f) * 13 * (1 - gait); Rot("chest", up + breathe * 1.1f, gait * c * Mathf.Lerp(8, 17, run) + twist * .75f, -gait * s * 2.5f - sway * 2.5f); Rot("head", -up * .7f + hh * .35f + breathe * .5f, look - twist * .8f - gait * c * 7, 0);
        // Arms: opposite to the legs, elbows bend more in a run and lag behind the shoulders.
        talk = Mathf.MoveTowards(talk, g == GameState.Talking && kind != "gnomon" && kind != "king" ? 1 : 0, dt * 3); float reach = gait * Mathf.Lerp(20, 44, run), aL = Sp("aL").To(c * reach, 200, 20, dt), aR = Sp("aR").To(-c * reach, 200, 20, dt), bent = -14 - gait * Mathf.Lerp(8, 62, run), open = 7 + breathe * 1.2f;
        if (kind == "gnomon" && HasLamp) { Rot("armL", -16 + aL * .35f - bow * .5f, 0, -open - 4); Rot("foreL", -52 + aL * .2f); } else Rot("armL", aL + (dash ? 62 : 0) - talk * (34 + Mathf.Sin(T * 2.7f) * 14) - Windup * 118, talk * 20, -open - (dash ? 14 : 0) - Windup * 16 - talk * 8);
        if (!(kind == "gnomon" && HasLamp)) Rot("foreL", bent + aL * .35f - talk * (38 + Mathf.Sin(T * 3.4f + 1) * 20));
        if (crook) { Rot("armR", -32 + aR * .3f, 0, open); Rot("foreR", -58); } else { Rot("armR", aR * (hit ? .2f : 1) + arm + (dash ? 62 : 0) - Windup * 142, hit ? -twist * .5f : 0, open + (dash ? 14 : 0) + Windup * 16 + (hit ? Key(at, (0, 20), (.12f, 34), (.32f, -28), (.55f, -20), (1, 0)) : 0)); Rot("foreR", hit ? Key(at, (0, -60), (.12f, -78), (.3f, -8), (.55f, -14), (1, bent)) : bent + aR * .35f - Windup * 26); }
        // Everything loose swings after the body.
        Rot("cloak", Sp("ck").To(5 + v * 6.5f + Mathf.Sin(T * 5.5f) * v * .9f + (dash ? 34 : 0) - up * .6f, 70, 8, dt), Sp("cy").To(-twist * .5f - turn * .03f, 60, 7, dt), Sp("cz").To(gait * s * 5, 60, 7, dt)); Rot("skirt", Sp("sk").To(v * 2.2f - up * .3f, 90, 9, dt), Sp("sy").To(gait * -c * 8 - turn * .02f, 80, 8, dt), 0);
        if (j.TryGetValue("lamp", out var lamp)) lamp.rotation = Quaternion.Euler(Sp("lx").To(Mathf.Clamp(-lean.z * .9f, -34, 34) + gait * s * 6, 55, 3.2f, dt), yaw, Sp("lz").To(Mathf.Clamp(lean.x * .9f, -34, 34) + gait * c * 5, 55, 3.2f, dt)); if (j.TryGetValue("beard", out _)) Rot("beard", Sp("bd").To(-up * .5f + breathe * 2, 60, 6, dt), 0, Sp("bz").To(-look * .3f, 50, 6, dt)); if (kind == "king") Rot("halo", 0, 0, T * 14);
    }
    bool HasLamp => j.TryGetValue("lamp", out var l) && l.gameObject.activeSelf;

    void Runner(float T, float dt, float v, Vector3 lv, float hx, float hh)
    {
        bool stag = kind == "stag"; float y = stag ? 1.05f : .72f, a = y * .5f, b = y - .04f - a, run = Mathf.InverseLerp(1.4f, 3, v), len = Mathf.Lerp(.8f, 2.3f, Mathf.InverseLerp(.3f, 5, v)) * y / .72f, duty = Mathf.Lerp(.6f, .36f, run); phase = Mathf.Repeat(phase + v * dt / len, 1); float leap = Sp("leap").To(Lift > .02f || Strike > .55f ? 1 : 0, 220, 22, dt), breathe = Mathf.Sin(T * 3.1f);
        // Trot moves the legs in diagonal pairs; a gallop throws the front pair and then the back pair, and the spine flexes between them.
        float wave = Mathf.Sin(phase * Mathf.PI * 2 + .6f) * run * gait, hipY = y - .045f - gait * .03f - Windup * .2f * y / .72f + gait * Mathf.Abs(Mathf.Sin(phase * Mathf.PI * 2)) * Mathf.Lerp(.02f, .09f, run) + breathe * .004f - Sp("land").To(0, 170, 13, dt), tilt = wave * 9 + Windup * 11 - leap * 13 + hx * .7f; j["chest"].localPosition = V(0, hipY, -Windup * .12f); Rot("chest", tilt, Mathf.Sin(T * 1.1f) * 2 * (1 - gait), Mathf.Sin(phase * Mathf.PI * 2) * gait * (1 - run) * 3);
        foreach (int f in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 })
        {
            string e = (f > 0 ? "f" : "b") + (q < 0 ? "L" : "R"); float off = Mathf.Lerp(f * q > 0 ? 0 : .5f, (f > 0 ? .5f : 0) + (q > 0 ? .11f : 0), run); var (z, up, _) = Stride(phase + off, duty, len, Mathf.Lerp(.1f, .26f, run)); float rad = tilt * Mathf.Deg2Rad, pz = f > 0 ? .27f : -.38f, drop = -Mathf.Sin(rad) * pz, rest = (f > 0 ? .03f : -.05f) + Windup * (f > 0 ? .16f : .1f); z = Mathf.Lerp(rest, z, gait); float gy = up * gait; if (leap > .05f) { z = Mathf.Lerp(z, f > 0 ? .46f : -.5f, leap); gy = Mathf.Lerp(gy, f > 0 ? .34f : .2f, leap); }
            var t = Quaternion.Euler(-tilt, 0, 0) * V(0, gy + .03f - (hipY - .04f + drop), z); Leg(e, a, b, t, f > 0 ? 1 : -1, 0);
        }
        Rot("neck", Sp("nk").To(-tilt * .8f + Mathf.Sin(T * .8f) * 4 * (1 - gait) - Windup * 12 + leap * 6, 120, 12, dt), Mathf.Sin(T * .55f) * 16 * (1 - gait)); Rot("head", Sp("hd").To(-hh * .3f - Windup * 10 + wave * -5, 120, 11, dt), 0, Mathf.Sin(T * .37f) * 5); Rot("jaw", Sp("jw").To(5 + breathe * 2 + Windup * 30 + leap * 26, 200, 18, dt)); Rot("tail", Sp("tx").To(-v * 5 + leap * 26 + 6, 55, 5, dt), Sp("ty").To(Mathf.Sin(T * 2.4f) * 14 - turn * .09f, 45, 5, dt));
    }
    void Drifter(float T, float dt, Vector3 lv, Vector3 la, float hx, float hh)
    {
        float at = 1 - Strike; bool hit = Strike > 0; float slash = hit ? Key(at, (0, -128), (.28f, -18), (.5f, 6), (1, -26)) : 0, bow = Sp("bow").To(6 + lv.z * 5 - Windup * 24 + (hit ? Key(at, (0, -10), (.25f, 34), (.55f, 22), (1, 0)) : 0) + hx, 120, 12, dt), roll = Sp("rl").To(Mathf.Sin(T * 1.5f) * 5 - lv.x * 5, 60, 7, dt); j["chest"].localPosition = V(0, .95f - Windup * .06f + Mathf.Sin(T * 2) * .02f, Mathf.Sin(T * .9f) * .02f); Rot("chest", bow, Mathf.Sin(T * .8f) * 7, roll);
        Rot("head", Sp("hd").To(-bow * .6f - hh * .3f + Mathf.Sin(T * 1.3f) * 5, 90, 8, dt), Mathf.Sin(T * .7f) * 16, Mathf.Sin(T * .5f) * 9); foreach (int f in new[] { -1, 1 }) { string e = f < 0 ? "L" : "R"; float idle = -24 + Mathf.Sin(T * 1.9f + f) * 9 - Windup * 108; Rot("arm" + e, Sp("a" + e).To(hit ? slash + f * 8 : idle, hit ? 420 : 110, hit ? 34 : 12, dt), 0, f * (10 + Windup * 22 - (hit ? 16 : 0) + Mathf.Sin(T * 1.4f + f * 2) * 5)); }
    }
    void Flyer(float T, float dt, float v, Vector3 la, float hx)
    {
        // Quick down-stroke, slower recovery; the body rises on every beat. It hangs with its wings raised before it shoots.
        phase = Mathf.Repeat(phase + dt * Mathf.Lerp(shade ? 1.4f : 2.7f, 4.6f, Mathf.InverseLerp(0, 3, v)) * (1 - Windup * .6f), 1); float w = phase < .38f ? Mathf.Lerp(58, -34, Ease(phase / .38f)) : Mathf.Lerp(-34, 58, Ease((phase - .38f) / .62f)); w = Mathf.Lerp(w, 64, Windup * .8f); float beat = phase < .38f ? phase / .38f : 1 - (phase - .38f) / .62f; if (Strike > .5f) w = -46;
        j["chest"].localPosition = V(Mathf.Sin(T * 1.3f) * .05f, 1.06f + Ease(beat) * .1f, 0); Rot("chest", Sp("bx").To(16 + v * 6 - Windup * 30 + hx - Mathf.Clamp(la.z, -8, 8), 90, 9, dt), Mathf.Sin(T * .9f) * 8, Sp("bz").To(Mathf.Sin(T * 1.7f) * 6 - Mathf.Clamp(la.x * 1.5f, -20, 20), 70, 7, dt)); float tip = Mathf.Cos(phase * Mathf.PI * 2) * 13; Rot("wingL", tip, 0, w); Rot("wingR", tip, 0, -w);
    }

    void Fall(float dt, ref float pitch, ref float bank, ref float sink)
    {
        dead += dt; float t = dead, len = kind == "king" ? 3 : kind == "gnomon" ? 99 : 1.35f, side = hitSide ? 1 : -1; Shake = 0; Windup = 0; Strike = 0;
        switch (kind)
        {
            case "hound": bank += side * Key(t, (0, 0), (.12f, -8), (.45f, 92), (.55f, 84), (.68f, 88)); sink = Key(t, (0, 0), (.42f, .3f), (.55f, .24f), (.7f, .27f)); break;
            case "moth": bank += side * Key(t, (0, 0), (.7f, 110), (1, 96)); sink = Key(t, (0, 0), (.15f, -.12f), (.62f, .92f), (.72f, .84f), (.85f, .9f)); Windup = .9f; break;
            case "wisp": pitch += Key(t, (0, -26), (.18f, -40), (.8f, 26)); sink = Key(t, (0, 0), (.15f, -.1f), (1, 1.05f)); Squash = new(1 + Mathf.Clamp01(t) * .3f, Mathf.Max(.25f, 1 - Ease(t) * .7f)); break;
            case "king": pitch += Key(t, (0, -30), (.5f, -14), (1.1f, 30), (1.8f, 34)); sink = Key(t, (0, 0), (.4f, 0), (.95f, .42f), (1.1f, .38f), (1.3f, .4f)) * size; Shake = Mathf.Clamp01(1.4f - t); if (Random.value < dt * 50) Fx.Bit(transform.position + new Vector3(Random.Range(-.7f, .7f), Random.Range(.3f, 3), Random.Range(-.5f, .5f)), Palette.GoldLight, 2.4f); break;
            default: pitch += Key(t, (0, 0), (.25f, -14), (.8f, 0), (1.25f, 164), (1.4f, 154), (1.55f, 160)); sink = Key(t, (0, 0), (.3f, .05f), (.75f, .42f), (1.2f, .1f), (1.4f, -.12f)); break;
        }
        float gone = kind == "gnomon" ? 0 : Mathf.Clamp01((t - len * .42f) / (len * .58f)); foreach (var m in mats) m.SetFloat("_Dissolve", gone); if (gone > .45f) foreach (var q in GetComponentsInChildren<MeshRenderer>()) q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (gone > 0 && Random.value < dt * 26) Fx.Bit(transform.position + new Vector3(Random.Range(-.5f, .5f), Random.Range(.05f, .6f) * size, Random.Range(-.5f, .5f)), Palette.ShadeLight, 1.3f, .05f); if (t > len) Destroy(gameObject);
    }

    /// The player's own shadow takes exactly the pose of the body that casts it.
    void Copy(Body o)
    {
        root.localPosition = o.root.localPosition; root.localRotation = o.root.localRotation; root.localScale = o.root.localScale; foreach (var (n, t) in j) if (o.j.TryGetValue(n, out var q)) { t.localPosition = q.localPosition; t.localRotation = q.localRotation; if (n == "lamp") t.gameObject.SetActive(q.gameObject.activeSelf); }
    }
    void OnDestroy() { foreach (var m in mats) if (m) Destroy(m); }
}
