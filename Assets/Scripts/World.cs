using System.Collections.Generic;
using UnityEngine;

public class Lamp { public Vector3 Pos; public Color Col; public float Range, Flicker; }

/// Builds the valley: rolling ground, trees, grass, houses and ruins. Answers "can I stand here" and feeds the lamps to the shaders.
public partial class World : MonoBehaviour
{
    public const int W = 92, H = 132;
    public static World I;
    public static readonly Vector2 Village = new(30, 12), Cross = new(30, 29), Grove = new(11, 32), Pond = new(49, 32), Ruins = new(30, 49), Dial = new(30, 67);
    public static readonly Vector2 VesperPos = new(30, 14.5f), ChildPos = new(25.5f, 9.5f), SmithPos = new(23, 11.8f);
    public static readonly Vector2 Field = new(9, 11), Mill = new(53, 11), Garden = new(9, 54), Quarry = new(51, 53), Palace = new(77, 32), Marsh = new(77, 10), Tower = new(77, 55);
    public static readonly (string name, Vector2 c, float r)[] Places =
    {
        ("THE VILLAGE", Village, 7), ("THE CROSSROADS", Cross, 4.5f), ("THE OLD GROVE", Grove, 6), ("THE STILL POND", Pond, 6), ("THE RUINS", Ruins, 6), ("THE GREAT DIAL", Dial, 9), ("OSRIC'S FIELD", Field, 6.5f), ("THE SILENT MILL", Mill, 6.5f), ("THE QUEEN'S GARDEN", Garden, 6.5f), ("THE GEAR QUARRY", Quarry, 6), ("THE SUMMER PALACE", Palace, 8), ("CANDLE MARSH", Marsh, 7), ("THE STAR TOWER", Tower, 7),
    };
    static readonly (Vector2 c, Vector2 r)[] pools = { (Pond + new Vector2(1, 2.6f), new(4.6f, 3)), (Marsh + new Vector2(-3.6f, 3.2f), new(2.7f, 2)), (Marsh + new Vector2(3.8f, -2.6f), new(2.9f, 2.2f)), (Marsh + new Vector2(3.6f, 4), new(1.7f, 1.3f)) };
    static readonly (Vector2 c, float r)[] rooms = { (Village, 9.8f), (Cross, 6.5f), (Grove, 7.5f), (Pond, 7.8f), (Ruins, 7), (Dial, 9.2f), (Field, 7.5f), (Mill, 7.5f), (Garden, 7.5f), (Quarry, 7.2f), (Palace, 9), (Marsh, 8), (Tower, 8) };

    readonly bool[,] solid = new bool[W, H]; public readonly List<Lamp> Lamps = new();
    GameObject gate; readonly System.Random rnd = new(11); readonly Dictionary<string, Shape> parts = new();
    bool ivory; Shape S(string mat) => ivory && mat is "keep" or "stone" or "pale" && ivory ? S2(mat switch { "keep" => "ivory", "stone" => "plinth", _ => "marble" }) : S2(mat); Shape S2(string mat) => parts.TryGetValue(mat, out var s) ? s : parts[mat] = new Shape();
    float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
    static Vector3 V(float x, float y, float z) => new(x, y, z);
    static float Step(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
    static float N(float x, float z, float f, float o = 0) => Mathf.PerlinNoise(x * f + 300 + o, z * f + 300 - o);

    // ---------- the lie of the land ----------
    static float Seg(Vector2 p, Vector2 a, Vector2 b) { var d = b - a; return (p - a - d * Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude)).magnitude; }
    static float PathDist(Vector2 p) => Mathf.Min(Mathf.Min(Seg(p, Village, Cross), Seg(p, Cross, Ruins)), Mathf.Min(Mathf.Min(Seg(p, Cross, Grove), Seg(p, Cross, Pond)), Mathf.Min(Seg(p, Ruins, Dial), Roads(p))));
    /// How far outside the walkable valley a point is; negative inside.
    static float Edge(float x, float z)
    {
        var p = new Vector2(x, z); float d = PathDist(p) - 2.3f, wob = (N(x, z, .19f) - .5f) * 3.4f; foreach (var (c, r) in rooms) d = Mathf.Min(d, (p - c).magnitude - r + (c == Dial ? 0 : wob)); if (Risen) d = Mathf.Min(d, Mathf.Min(Seg(p, new(30, 70), new(30, 90)) - 4.2f, Court(p))); return d;
    }
    static float Pool(float x, float z) { float d = 9; foreach (var (c, r) in pools) d = Mathf.Min(d, new Vector2((x - c.x) / r.x, (z - c.y) / r.y).magnitude); return d + (N(x, z, .5f, 9) - .5f) * .25f; }
    public float Height(float x, float z)
    {
        if (x > 500) return Mathf.Abs(x - 1000) < 11.4f && z > 26 && z < 44 ? Stair(z) : 0; float e = Edge(x, z), h = 0;
        if (e > 0) h = Step(0, 6, e) * (2.6f + 3.4f * N(x, z, .09f, 5)) + Step(0, 2.4f, e) * (N(x, z, .35f, 3) * 1.5f) + Mathf.Max(0, e - 5) * .16f * (.4f + N(x, z, .06f, 8) * 1.6f) + Step(25, 90, e) * N(x, z, .021f, 2) * 46;
        float p = Pool(x, z); return h - 1.1f * (1 - Step(.55f, 1.08f, p));
    }

    void Awake()
    {
        I = this; Risen = Grand = false;
        for (int x = 0; x < W; x++) for (int z = 0; z < H; z++) solid[x, z] = Edge(x + .5f, z + .5f) > .35f || Pool(x + .5f, z + .5f) < 1.02f || x < 1 || z < 1 || x > W - 2 || z > H - 2;
        Buildings(); FarPlaces(); Ground(); Water(); Forest(); Grass();
        foreach (var (m, s) in parts) s.Put(m, Art.Scene(m), transform);
    }

    void Ground()
    {
        var sh = Resources.Load<Shader>("Ground"); var m = new Material(sh); foreach (var (p, t) in new[] { ("_Grass", "grass"), ("_Dirt", "dirt"), ("_Rock", "rock"), ("_Cobble", "cobble") }) { var x = Art.Tex(t); m.SetTexture(p, x.tex); m.SetTexture(p + "N", x.bump); }
        Sheet("Valley", -14, -14, 120, 150, .5f, m, 0); Sheet("Hills", -170, -170, 440, 420, 5, m, -.6f);
    }
    void Sheet(string name, float x0, float z0, float w, float d, float step, Material m, float drop)
    {
        int nx = (int)(w / step), nz = (int)(d / step); var v = new List<Vector3>(); var n = new List<Vector3>(); var c = new List<Color>(); var t = new List<int>();
        for (int j = 0; j <= nz; j++) for (int i = 0; i <= nx; i++)
        {
            float x = x0 + i * step, z = z0 + j * step, k = step * .8f; var p = new Vector2(x, z); v.Add(new(x, Height(x, z) + drop, z)); n.Add(new Vector3(Height(x - k, z) - Height(x + k, z), 2 * k, Height(x, z - k) - Height(x, z + k)).normalized);
            float path = 1 - Step(.7f, 2, PathDist(p) + (N(x, z, .6f) - .5f) * .9f); path = Mathf.Max(path, 1 - Step(2.6f, 5, (p - Village).magnitude + (N(x, z, .4f) - .5f) * 2)); path = Mathf.Max(path, 1 - Step(.9f, 1.35f, Pool(x, z)));
            float cob = Mathf.Max(1 - Step(3.6f, 6.5f, (p - Ruins).magnitude + (N(x, z, .5f) - .5f) * 5), 1 - Step(2, 4.4f, (p - Village).magnitude + (N(x, z, .5f, 4) - .5f) * 2)); cob = Mathf.Max(cob, 1 - Step(8.6f, 9.8f, (p - Dial).magnitude)); foreach (var (q, r) in new[] { (Palace, 7f), (Tower, 5.5f), (Garden, 2.4f) }) cob = Mathf.Max(cob, 1 - Step(r - 2, r + 1.4f, (p - q).magnitude + (N(x, z, .5f) - .5f) * 4)); path = Mathf.Max(path, 1 - Step(3, 7, (p - Quarry).magnitude + (N(x, z, .5f) - .5f) * 3)); float e = Edge(x, z); if (Risen) cob = Mathf.Max(cob, 1 - Step(-1.4f, .6f, Mathf.Min(Court(p), Seg(p, new(30, 70), new(30, 90)) - 3.6f)));
            c.Add(new(path, cob, Mathf.Lerp(1, .72f, Step(-.8f, .2f, e) * (1 - Step(.2f, 1.6f, e))), 1));
        }
        for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { float x = x0 + i * step, z = z0 + j * step; if (step > 1 && x >= -14 && z >= -14 && x + step <= 106 && z + step <= 136) continue; int a = j * (nx + 1) + i, b = a + nx + 1; t.Add(a); t.Add(b); t.Add(a + 1); t.Add(a + 1); t.Add(b); t.Add(b + 1); }
        var mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetColors(c); mesh.SetTriangles(t, 0); mesh.RecalculateBounds(); Shape.Put(name, mesh, m, transform, step < 1);
    }
    void Water() { var m = new Material(Resources.Load<Shader>("Water")); m.SetTexture("_Bump", Art.Tex("dirt").bump); foreach (var (c, r) in pools) new Shape().Face(V(c.x - r.x - 1.4f, -.28f, c.y - r.y - 1.4f), V(c.x + r.x + 1.4f, -.28f, c.y - r.y - 1.4f), V(c.x + r.x + 1.4f, -.28f, c.y + r.y + 1.4f), V(c.x - r.x - 1.4f, -.28f, c.y + r.y + 1.4f)).Put("Water", m, transform, false); }

    // ---------- things people built ----------
    void Block(float x0, float z0, float x1, float z1) { for (int x = Mathf.FloorToInt(x0); x < Mathf.CeilToInt(x1); x++) for (int z = Mathf.FloorToInt(z0); z < Mathf.CeilToInt(z1); z++) if (x >= 0 && z >= 0 && x < W && z < H) solid[x, z] = true; }

    void Buildings()
    {
        House(20, 14, 5, 4); House(35, 15, 5, 4); House(35, 6, 4, 4);
        // The village sundial.
        S("column").Tube(16, (V(30, -.1f, 11), 1.05f, 1.05f), (V(30, .16f, 11), 1.05f, 1.05f)).Tube(14, (V(30, .16f, 11), .42f, .42f), (V(30, .3f, 11), .3f, .3f), (V(30, .8f, 11), .27f, .27f), (V(30, .92f, 11), .5f, .5f), (V(30, 1, 11), .52f, .52f)); S("brass").Tube(16, (V(30, 1, 11), .46f, .46f), (V(30, 1.025f, 11), .46f, .46f)).Hex(V(29.98f, 1, 10.7f), V(30.02f, 1, 10.7f), V(30.02f, 1, 11.35f), V(29.98f, 1, 11.35f), V(29.99f, 1.02f, 10.7f), V(30.01f, 1.02f, 10.7f), V(30.01f, 1.45f, 11.35f), V(29.99f, 1.45f, 11.35f)); Block(29, 10, 31, 12);
        foreach (var p in new[] { new Vector2(27, 14), new(33, 9), new(28, 20.5f), new(33, 26), new(20, 31.5f), new(40.5f, 33), new(28, 38.5f), new(27, 55), new(33, 55), new(16, 8), new(45, 13), new(62, 28), new(65, 9), new(41, 53), new(19, 53), new(64, 56), new(78, 21), new(78, 44) }) LampPost(p.x, p.y);
        for (int i = 0; i < 12; i++)
        {
            float a = (i + .5f) / 12 * Mathf.PI * 2, x = Mathf.Floor(Ruins.x + Mathf.Cos(a) * 5.2f) + .5f, z = Mathf.Floor(Ruins.y + Mathf.Sin(a) * 4.8f) + .5f; if (Mathf.Abs(x - 30) < 2.2f) continue; Pillar(x, z, i % 3 == 0 ? R(.7f, 1.4f) : R(2.2f, 4.2f), .36f, i % 3 != 1); Block(x - .5f, z - .5f, x + .5f, z + .5f);
        }
        S("column").Hex(V(24.6f, 4.3f, 46.6f), V(25.5f, 4.3f, 46.6f), V(25.5f, 4.3f, 51.6f), V(24.6f, 4.3f, 51.6f), V(24.6f, 4.8f, 46.6f), V(25.5f, 4.8f, 46.6f), V(25.5f, 4.8f, 51.6f), V(24.6f, 4.8f, 51.6f));
        for (int i = 0; i < 9; i++) { float a = R(0, 6.28f), d = R(5.6f, 7), x = Ruins.x + Mathf.Cos(a) * d, z = Ruins.y + Mathf.Sin(a) * d; if (Mathf.Abs(x - 30) > 2.5f) S("column").Blob(V(x, .1f, z), V(R(.25f, .5f), R(.2f, .35f), R(.25f, .5f)), 7, .3f, i); }
        GreatDial(); Forge();
        for (int i = 0; i < 6; i++) { float x = 22.5f + i; S("beam").Tube(6, (V(x, -.1f, 5.5f), .06f, .06f), (V(x + R(-.04f, .04f), R(.95f, 1.1f), 5.5f), .05f, .05f)); if (i < 5) { S("beam").Tube(5, (V(x, .8f, 5.5f), .035f, .035f), (V(x + 1, R(.74f, .86f), 5.5f), .035f, .035f)).Tube(5, (V(x, .42f, 5.5f), .035f, .035f), (V(x + 1, R(.36f, .48f), 5.5f), .035f, .035f)); solid[(int)x, 5] = true; } }
        foreach (var (x, z) in new[] { (25.6f, 14.6f), (26.2f, 15.2f), (34.4f, 10.6f), (40.4f, 15.6f) }) { S("wood").Tube(12, (V(x, 0, z), .24f, .24f), (V(x, .2f, z), .3f, .3f), (V(x, .5f, z), .3f, .3f), (V(x, .7f, z), .25f, .25f)); S("brass").Tube(12, (V(x, .14f, z), .285f, .285f), (V(x, .2f, z), .305f, .305f)).Tube(12, (V(x, .5f, z), .305f, .305f), (V(x, .56f, z), .29f, .29f)); Block(x - .2f, z - .2f, x + .2f, z + .2f); }
        // The ward across the north road.
        var g = new Shape(); for (int i = 0; i < 9; i++) { float x = 27.4f + i * .65f; g.Tube(6, (V(x, -.1f, 57.4f), .05f, .05f), (V(x + .05f, 1.3f, 57.4f), .035f, .035f), (V(x, 2.5f + Mathf.Sin(i / 8f * Mathf.PI) * .9f, 57.4f), .004f, .004f)); } for (int i = 0; i < 3; i++) g.Tube(5, (V(27.2f, .5f + i * .7f, 57.4f), .025f, .025f), (V(32.8f, .5f + i * .7f, 57.4f), .025f, .025f)); gate = g.Put("Ward", Art.Scene("ward"), transform); foreach (float x in new[] { 26.6f, 33.4f }) Pillar(x, 57.4f, 3.4f, .45f, true); for (int x = 25; x < 36; x++) solid[x, 57] = true;
    }

    void Pillar(float x, float z, float h, float r, bool whole)
    {
        float y = Height(x, z) - .1f; var s = S("column"); s.Mid(V(x, y + .12f, z), V(r * 2.7f, .3f, r * 2.7f)); s.Tube(12, (V(x, y + .25f, z), r * 1.2f, r * 1.2f), (V(x, y + .4f, z), r, r), (V(x, y + h * .5f, z), r * .95f, r * .95f), (V(x, y + h, z), r * .86f, r * .86f)); if (whole) s.Tube(12, (V(x, y + h, z), r * .86f, r * .86f), (V(x, y + h + .16f, z), r * 1.25f, r * 1.25f)).Mid(V(x, y + h + .25f, z), V(r * 2.6f, .2f, r * 2.6f)); else s.Blob(V(x, y + h, z), V(r * .84f, .22f, r * .84f), 9, .5f, (int)(x * 3));
    }

    void GreatDial()
    {
        float x = Dial.x, z = Dial.y; Vector3 P(float a, float r, float y) => V(x + Mathf.Cos(a) * r, y, z + Mathf.Sin(a) * r);
        void Ring(string mat, float r0, float r1, float y, float a0 = 0, float a1 = Mathf.PI * 2, int n = 48) { for (int i = 0; i < n; i++) { float a = Mathf.Lerp(a0, a1, i / (float)n), b = Mathf.Lerp(a0, a1, (i + 1) / (float)n); S(mat).Face(P(a, r0, y), P(b, r0, y), P(b, r1, y), P(a, r1, y)); } }
        S("slab").Face(V(x - 6, .02f, z - 6), V(x + 6, .02f, z - 6), V(x + 6, .02f, z + 6), V(x - 6, .02f, z + 6)); Ring("slab", 5.8f, 8.4f, .022f); Ring("brass", 8.2f, 8.45f, .035f); Ring("brass", 4.3f, 4.42f, .035f); Ring("brass", 0, .7f, .035f, 0, Mathf.PI * 2, 20);
        for (int i = 0; i < 12; i++) { float a = i / 12f * Mathf.PI * 2, w = i % 3 == 0 ? .05f : .025f; Ring("brass", 7.45f, 8.2f, .036f, a - w, a + w, 2); Ring("brass", 4.42f, 5.5f, .036f, a - w * .7f, a + w * .7f, 2); if (Mathf.Sin(a) > -.4f && i != 3) { var p = P(a, 9.9f, 0); Pillar(p.x, p.z, 4.2f, .42f, i % 4 != 2); } }
        // Twelve engraved numerals, readable from the middle of the dial.
        string[] roman = { "XII", "I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X", "XI" };
        for (int i = 0; i < 12; i++)
        {
            float a = Mathf.PI / 2 - i / 12f * Mathf.PI * 2; Vector3 o = V(Mathf.Cos(a), 0, Mathf.Sin(a)), r = V(o.z, 0, -o.x), at = V(x, .037f, z) + o * 6.55f; float w = 0; foreach (char ch in roman[i]) w += ch == 'I' ? .24f : .5f; float p = -w / 2;
            void Stroke(float x0, float x1) { Vector3 b = at + r * x0 - o * .42f, t = at + r * x1 + o * .42f, h = r * .05f; S("brass").Face(b - h, b + h, t + h, t - h); }
            foreach (char ch in roman[i]) { if (ch == 'I') { Stroke(p + .12f, p + .12f); p += .24f; } else { if (ch == 'V') { Stroke(p + .25f, p + .06f); Stroke(p + .25f, p + .44f); } else { Stroke(p + .06f, p + .44f); Stroke(p + .44f, p + .06f); } p += .5f; } }
        }
        // The gnomon itself: a great leaning blade of stone edged in brass.
        float b0 = z + 9.6f; blade = Raise("Gnomon", () => { S("column").Hex(V(x - .7f, -.5f, b0), V(x + .7f, -.5f, b0), V(x + .7f, -.5f, b0 + 9), V(x - .7f, -.5f, b0 + 9), V(x - .25f, 1.4f, b0), V(x + .25f, 1.4f, b0), V(x + .25f, 13, b0 + 9), V(x - .25f, 13, b0 + 9)); S("brass").Hex(V(x - .3f, 1.3f, b0 - .1f), V(x + .3f, 1.3f, b0 - .1f), V(x + .3f, 12.9f, b0 + 9), V(x - .3f, 12.9f, b0 + 9), V(x - .2f, 1.7f, b0 - .15f), V(x + .2f, 1.7f, b0 - .15f), V(x + .2f, 13.4f, b0 + 9), V(x - .2f, 13.4f, b0 + 9)); });
    }

    /// Bram's open forge: a stone hearth with a chimney, a lean-to roof, an anvil, a trough and a rack of tools.
    void Forge()
    {
        float x = 20.6f, z = 11.2f; S("stone").Box(V(x - .7f, -.1f, z - .5f), V(x + .6f, .8f, z + .9f)).Box(V(x - .7f, .8f, z - .5f), V(x - .35f, 1.7f, z + .9f)).Box(V(x - .7f, 1.65f, z - .5f), V(x + .35f, 2, z + .9f)).Box(V(x - .65f, 2, z - .2f), V(x - .05f, 3.5f, z + .6f)).Box(V(x - .73f, 3.45f, z - .28f), V(x + .03f, 3.62f, z + .68f));
        S("coals").Blob(V(x + .12f, .82f, z + .2f), V(.4f, .13f, .5f), 8, .35f, 4); Lamps.Add(new Lamp { Pos = V(x + .6f, 1.3f, z + .2f), Col = Palette.Ember * 1.7f, Range = 6, Flicker = .3f });
        // Anvil on a stump, in front of the smith.
        float ax = SmithPos.x, az = SmithPos.y - .75f; S("wood").Tube(10, (V(ax, -.05f, az), .27f, .27f), (V(ax, .5f, az), .23f, .23f)); S("iron").Mid(V(ax, .56f, az), V(.42f, .1f, .24f)).Mid(V(ax, .67f, az), V(.22f, .14f, .16f)).Mid(V(ax, .8f, az), V(.56f, .14f, .24f)).Hex(V(ax + .28f, .76f, az - .08f), V(ax + .52f, .82f, az - .02f), V(ax + .52f, .82f, az + .02f), V(ax + .28f, .76f, az + .08f), V(ax + .28f, .87f, az - .08f), V(ax + .52f, .87f, az - .02f), V(ax + .52f, .87f, az + .02f), V(ax + .28f, .87f, az + .08f)); S("coals").Mid(V(ax - .05f, .885f, az), V(.24f, .03f, .06f));
        // Lean-to.
        foreach (float pz in new[] { z - .9f, z + 1.3f }) S("beam").Tube(6, (V(x + 1.3f, -.1f, pz), .08f, .08f), (V(x + 1.3f, 2.25f, pz), .07f, .07f)); S("beam").Tube(5, (V(x + 1.3f, 2.22f, z - 1.2f), .07f, .07f), (V(x + 1.3f, 2.22f, z + 1.6f), .07f, .07f)); Vector3 a = V(x + 1.6f, 2.2f, z - 1.3f), b = V(x + 1.6f, 2.2f, z + 1.7f), c = V(x - .2f, 2.95f, z + 1.7f), d = V(x - .2f, 2.95f, z - 1.3f), u = V(0, .13f, 0); S("roof").Hex(a, b, c, d, a + u, b + u, c + u, d + u);
        // Trough and tools.
        S("wood").Box(V(x + .1f, 0, z - 1.35f), V(x + 1.1f, .42f, z - .85f)); S("glass_dark").Box(V(x + .16f, .38f, z - 1.29f), V(x + 1.04f, .43f, z - .91f)); foreach (float k in new[] { 0f, .22f, .44f }) { S("wood").Tube(5, (V(x - .33f, 1, z + .15f + k), .025f, .025f), (V(x - .33f, 1.5f, z + .15f + k), .025f, .025f)); S("iron").Mid(V(x - .32f, 1.5f, z + .15f + k), V(.09f, .1f, .18f)); }
        Block(x - .7f, z - .5f, x + .6f, z + .9f); Block(ax - .3f, az - .3f, ax + .3f, az + .3f);
    }

    void House(float x, float z, float w, float d)
    {
        float X = x + w, Z = z + d, mz = z + d / 2, top = 2.7f, ridge = 4.9f; S("stone").Box(V(x - .12f, -.2f, z - .12f), V(X + .12f, .55f, Z + .12f)); S("plaster").Box(V(x, .5f, z), V(X, top, Z));
        foreach (float gx in new[] { x, X }) S("plaster").Face(V(gx, top, z), V(gx, top, Z), V(gx, ridge, mz), V(gx, ridge, mz));
        var b = S("beam"); void Beam(Vector3 a, Vector3 c, float r = .085f) => b.Tube(4, (a, r, r), (c, r, r));
        foreach (float gx in new[] { x, X }) { foreach (float gz in new[] { z, Z }) Beam(V(gx, .45f, gz), V(gx, top, gz), .12f); Beam(V(gx, top, z), V(gx, top, Z)); Beam(V(gx, .6f, z), V(gx, .6f, Z)); Beam(V(gx, top, mz), V(gx, ridge, mz)); Beam(V(gx, top, z), V(gx, ridge, mz)); Beam(V(gx, top, Z), V(gx, ridge, mz)); Beam(V(gx, .6f, mz), V(gx, top, mz)); }
        foreach (float gz in new[] { z, Z }) { Beam(V(x, top, gz), V(X, top, gz)); Beam(V(x, .6f, gz), V(X, .6f, gz)); for (float i = 1.25f; i < w - .5f; i += 1.25f) Beam(V(x + i, .6f, gz), V(x + i, top, gz)); Beam(V(x, .65f, gz), V(x + 1.2f, top, gz), .06f); Beam(V(X, .65f, gz), V(X - 1.2f, top, gz), .06f); }
        // Roof: two thick slopes that overhang the walls.
        float o = .5f, drop = (ridge - top) / (d / 2) * o; void Slope(float e, float s) { Vector3 a = V(x - o, top - drop + .1f, e), c = V(X + o, top - drop + .1f, e), r1 = V(X + o, ridge + .1f, mz), r0 = V(x - o, ridge + .1f, mz), u = V(0, .16f, 0); S("roof").Hex(a, c, r1, r0, a + u, c + u, r1 + u, r0 + u); b.Tube(4, (a + V(.05f, 0, 0), .07f, .07f), (r0 + V(.05f, 0, 0), .07f, .07f)).Tube(4, (c - V(.05f, 0, 0), .07f, .07f), (r1 - V(.05f, 0, 0), .07f, .07f)); } Slope(z - o, -1); Slope(Z + o, 1); S("roof").Tube(8, (V(x - o, ridge + .24f, mz), .12f, .1f), (V(X + o, ridge + .24f, mz), .12f, .1f));
        S("stone").Box(V(X - 1.4f, 3, mz + .3f), V(X - .7f, 5.9f, mz + 1)).Box(V(X - 1.48f, 5.8f, mz + .22f), V(X - .62f, 6, mz + 1.08f));
        float dx = x + w / 2; S("wood").Box(V(dx - .45f, .15f, z - .1f), V(dx + .45f, 2.05f, z)); S("stone").Box(V(dx - .7f, -.1f, z - .7f), V(dx + .7f, .16f, z)); b.Mid(V(dx - .5f, 1.1f, z - .08f), V(.12f, 2, .16f)).Mid(V(dx + .5f, 1.1f, z - .08f), V(.12f, 2, .16f)).Mid(V(dx, 2.12f, z - .1f), V(1.2f, .14f, .2f)); S("brass").Blob(V(dx + .3f, 1.1f, z - .13f), Vector3.one * .045f, 6);
        void Win(Vector3 c, Vector3 r, Vector3 n) { S("window").Face(c - r * .4f - V(0, .42f, 0) + n * .03f, c + r * .4f - V(0, .42f, 0) + n * .03f, c + r * .4f + V(0, .42f, 0) + n * .03f, c - r * .4f + V(0, .42f, 0) + n * .03f, 0, true); b.Tube(4, (c - r * .5f - V(0, .46f, 0) + n * .06f, .06f, .06f), (c + r * .5f - V(0, .46f, 0) + n * .06f, .06f, .06f)).Tube(4, (c - r * .5f + V(0, .46f, 0) + n * .04f, .05f, .05f), (c + r * .5f + V(0, .46f, 0) + n * .04f, .05f, .05f)); foreach (int k in new[] { -1, 1 }) S("wood").Hex(c + r * (k * .45f) - V(0, .44f, 0), c + r * (k * .78f) - V(0, .44f, 0), c + r * (k * .78f) - V(0, .44f, 0) + n * .06f, c + r * (k * .45f) - V(0, .44f, 0) + n * .06f, c + r * (k * .45f) + V(0, .44f, 0), c + r * (k * .78f) + V(0, .44f, 0), c + r * (k * .78f) + V(0, .44f, 0) + n * .06f, c + r * (k * .45f) + V(0, .44f, 0) + n * .06f); }
        Win(V(x + .9f, 1.6f, z), Vector3.right, Vector3.back); Win(V(X - .9f, 1.6f, z), Vector3.right, Vector3.back); Win(V(X, 1.6f, z + 1), Vector3.forward, Vector3.right); Win(V(x, 1.6f, z + 1), Vector3.forward, Vector3.left); Win(V(x + 1, 1.6f, Z), Vector3.right, Vector3.forward);
        Lamps.Add(new Lamp { Pos = V(dx, 1.8f, z - .9f), Col = Palette.Ember * .9f, Range = 5, Flicker = .1f }); Block(x, z, X, Z);
    }

    void LampPost(float x, float z)
    {
        x = Mathf.Floor(x) + .5f; z = Mathf.Floor(z) + .5f; float y = Height(x, z); S("stone").Tube(8, (V(x, y - .1f, z), .24f, .24f), (V(x, y + .22f, z), .19f, .19f)); S("beam").Tube(7, (V(x, y + .2f, z), .075f, .075f), (V(x, y + 2.35f, z), .055f, .055f)).Tube(5, (V(x, y + 2.25f, z), .04f, .04f), (V(x + .5f, y + 2.35f, z), .03f, .03f)).Tube(4, (V(x, y + 1.85f, z), .03f, .03f), (V(x + .32f, y + 2.3f, z), .025f, .025f));
        float a = x + .42f, b = y + 1.8f; S("brass").Tube(8, (V(a, b, z), .13f, .13f), (V(a, b + .04f, z), .13f, .13f)).Tube(8, (V(a, b + .34f, z), .15f, .15f), (V(a, b + .46f, z), .03f, .03f), (V(a, b + .54f, z), .012f, .012f)); S("glass").Tube(8, (V(a, b + .04f, z), .09f, .09f), (V(a, b + .34f, z), .1f, .1f));
        Lamps.Add(new Lamp { Pos = V(a, b + .1f, z - .1f), Col = Palette.Gold * 1.3f, Range = 6.5f, Flicker = .08f }); Block(x - .5f, z - .5f, x + .5f, z + .5f);
    }

    // ---------- things that grow ----------
    Mesh Oak(int seed, out Mesh wood)
    {
        var r = new System.Random(seed); float F(float a, float b) => a + (float)r.NextDouble() * (b - a); var bark = new Shape(); var leaf = new Shape(); float h = F(2, 2.7f); var top = V(F(-.3f, .3f), h, F(-.3f, .3f));
        bark.Tube(10, (V(0, -.4f, 0), .5f, .5f), (V(0, .1f, 0), .3f, .3f), (V(0, .6f, 0), .21f, .21f), (top * .6f, .18f, .18f), (top, .14f, .14f)); for (int i = 0; i < 5; i++) { float a = i * 1.26f + F(0, .5f); bark.Tube(6, (V(0, .35f, 0), .11f, .11f), (V(Mathf.Cos(a) * .42f, .06f, Mathf.Sin(a) * .42f), .07f, .07f), (V(Mathf.Cos(a) * .85f, -.15f, Mathf.Sin(a) * .85f), .02f, .02f)); }
        for (int i = 0; i < 8; i++)
        {
            float a = i * 2.4f + F(0, .5f), len = i == 0 ? .3f : F(.9f, 1.7f); var end = top + V(Mathf.Cos(a) * len, i == 0 ? 1.7f : F(.35f, 1.35f), Mathf.Sin(a) * len); var from = top * F(.75f, 1); bark.Tube(7, (from, .1f, .1f), (Vector3.Lerp(from, end, .5f) + V(0, -.1f, 0), .07f, .07f), (end, .025f, .025f)); float br = F(.75f, 1.1f);
            for (int k = 0; k < 24; k++)
            {
                var d = new Vector3(F(-1, 1), F(-.8f, 1), F(-1, 1)).normalized; var at = end + Vector3.Scale(d, V(br, br * .72f, br)) * F(.55f, 1); var nor = (d + (at - top - Vector3.up * .5f).normalized * .8f + Vector3.up * .35f).normalized; var side = Vector3.Cross(d, V(F(-1, 1), F(-1, 1), F(-1, 1))).normalized; var up = Vector3.Cross(side, (d + V(F(-1, 1), F(-1, 1), F(-1, 1)) * .5f).normalized).normalized; float s = F(.42f, .62f), sh = Mathf.Lerp(.5f, 1.1f, Mathf.Clamp01(.45f + d.y * .4f + (at.y - top.y) * .16f)); var c = new Color(sh * F(.88f, 1.12f), sh, sh * F(.8f, 1), .7f); leaf.Card(at - up * s, side * s, up * 2 * s, nor, nor, c, c);
            }
        }
        wood = bark.Mesh(); return leaf.Mesh();
    }
    Mesh Pine(int seed, out Mesh wood)
    {
        var r = new System.Random(seed); float F(float a, float b) => a + (float)r.NextDouble() * (b - a); float h = F(5, 6.6f); wood = new Shape().Tube(8, (V(0, -.4f, 0), .28f, .28f), (V(0, .4f, 0), .18f, .18f), (V(F(-.1f, .1f), h * .6f, 0), .1f, .1f), (V(0, h, 0), .012f, .012f)).Mesh(); var leaf = new Shape();
        for (float y = .95f; y < h; y += .27f) { float t = 1 - (y - .5f) / h, len = 1.75f * t + .15f; int n = Mathf.RoundToInt(5 + 5 * t); float off = F(0, 6); for (int i = 0; i < n; i++) { float a = off + i * Mathf.PI * 2 / n + F(-.2f, .2f), l = len * F(.8f, 1.15f); var o = V(Mathf.Cos(a), 0, Mathf.Sin(a)); var outv = o * l + V(0, -.32f * l, 0); var w = Vector3.Cross(o, Vector3.up) * l * .36f; var nor = (o * .7f + Vector3.up).normalized; float s = F(.75f, 1.1f); Color a0 = new(.5f * s, .55f * s, .5f * s, 0), a1 = new(1.05f * s, 1.1f * s, s, .55f); var b0 = V(0, y, 0); leaf.Card3(b0, outv, w, nor, a0, a1); } }
        return leaf.Mesh();
    }
    void Forest()
    {
        var kinds = new List<(Mesh leaf, Mesh wood, string mat)>(); for (int i = 0; i < 4; i++) { var l = Oak(i + 3, out var w); kinds.Add((l, w, "leaf")); } for (int i = 0; i < 3; i++) { var l = Pine(i + 20, out var w); kinds.Add((l, w, "needle")); }
        plant = Tree; void Tree(float x, float z, float s, bool pine) { var k = kinds[pine ? 4 + rnd.Next(3) : rnd.Next(4)]; var g = new GameObject("Tree").transform; g.SetParent(transform, false); g.position = V(x, Height(x, z), z); g.localRotation = Quaternion.Euler(R(-3, 3), R(0, 360), R(-3, 3)); g.localScale = V(s, s * R(.9f, 1.15f), s); Shape.Put("Leaves", k.leaf, Art.Scene(k.mat), g); Shape.Put("Trunk", k.wood, Art.Scene("bark"), g); }
        var spots = new List<Vector2>();
        for (int i = 0; i < 8000 && spots.Count < 620; i++)
        {
            float x = R(-28, 120), z = R(-24, 104), e = Edge(x, z); if (e < 1.5f || e > 26 || new Vector2(x - 30, z - 81).magnitude < 7.5f) continue; if (N(x, z, .1f, 6) < (e < 5 ? .5f : .34f)) continue; var p = new Vector2(x, z); if (spots.Exists(q => (q - p).sqrMagnitude < 4.6f)) continue; spots.Add(p); Tree(x, z, R(.85f, 1.35f), N(x, z, .07f, 12) + e * .012f > .52f);
        }
        for (int x = 2; x < W - 2; x++) for (int z = 2; z < 76; z++) { var p = new Vector2(x + .5f, z + .5f); float g = (p - Grove).magnitude; if (solid[x, z] || PathDist(p) < 2.6f || g < 3.6f || (p - Dial).magnitude < 10 || Open(p)) continue; if (rnd.NextDouble() < (g < 9 ? .1 : .014)) { Tree(p.x, p.y, R(.7f, 1), false); solid[x, z] = true; } }
        for (int i = 0; i < 240; i++) { float x = R(-6, 98), z = R(-4, 82), e = Edge(x, z); if (e < -.4f || e > 9 || z > 74 && x > 4 && x < 56) continue; float s = R(.25f, 1.1f); S("rock").Blob(V(x, Height(x, z) + s * .1f, z), V(s * R(.8f, 1.3f), s * R(.6f, .95f), s * R(.8f, 1.2f)), 10, .38f, i); }
    }
    System.Action<float, float, float, bool> plant;
    void Grass()
    {
        const int size = 12;
        for (int cx = -1; cx < 9; cx++) for (int cz = -1; cz < 8; cz++)
        {
            Shape g = new(), f = new();
            for (int i = 0; i < size * size * 9; i++)
            {
                float x = cx * size + R(0, size), z = cz * size + R(0, size), e = Edge(x, z); if (e > 7 || z > 74.5f && x > 3 && x < 57) continue; var p = new Vector2(x, z); float path = PathDist(p) + (N(x, z, .6f) - .5f) * .9f, cl = N(x, z, .45f, 7); if (path < 1.75f || (p - Village).magnitude < 4.4f || Pool(x, z) < 1.1f || (p - Dial).magnitude < 9.4f || (p - Ruins).magnitude < 4.6f + cl * 2.5f || Paved(p, cl) || R(.12f, .7f) > cl + .12f) continue;
                if (e < 0 && House(x, z)) continue; float h = Height(x, z); if (Mathf.Abs(Height(x + .4f, z) - h) + Mathf.Abs(Height(x, z + .4f) - h) > .42f) continue;
                bool fl = rnd.NextDouble() < .035; float s = fl ? R(.18f, .26f) : R(.22f, .42f), tall = fl ? R(.4f, .6f) : R(.24f, .3f) + cl * .42f, a = R(0, 3.14f), k = R(.75f, 1.15f); Color b = new(.42f * k, .46f * k, .4f * k, 0), t = new(k * R(.95f, 1.2f), k, k * .85f, 1);
                for (int q = 0; q < 2; q++) { var hv = V(Mathf.Cos(a + q * 1.57f), 0, Mathf.Sin(a + q * 1.57f)) * s; (fl ? f : g).Card(V(x, h - .04f, z), hv, V(R(-.08f, .08f), tall, R(-.08f, .08f)), Vector3.up, Vector3.up, b, t); }
            }
            if (!g.Empty) g.Put("Grass", Art.Scene("blades"), transform, false); if (!f.Empty) f.Put("Flowers", Art.Scene("flower"), transform, false);
        }
    }
    static bool House(float x, float z) => (x > 19.5f && x < 25.5f && z > 13.3f && z < 18.5f) || (x > 34.5f && x < 40.5f && z > 14.3f && z < 19.5f) || (x > 34.5f && x < 39.5f && z > 5.3f && z < 10.5f);

    // ---------- questions the game asks ----------
    public bool Solid(float x, float z) { if (x > 500) return Walled(x - 1000, z); int a = Mathf.FloorToInt(x), b = Mathf.FloorToInt(z); return a < 0 || b < 0 || a >= W || b >= H || solid[a, b]; }
    bool Hits(float x, float z, float r) => Solid(x - r, z - r) || Solid(x + r, z - r) || Solid(x - r, z + r) || Solid(x + r, z + r);
    /// Slides along walls instead of stopping. Returns true if something was in the way.
    public bool Move(ref Vector3 p, Vector3 d, float r)
    {
        bool hit = false; int n = Mathf.CeilToInt(d.magnitude / .2f);
        for (int i = 0; i < n; i++)
        {
            if (!Hits(p.x + d.x / n, p.z, r)) p.x += d.x / n; else hit |= Mathf.Abs(d.x) > .001f;
            if (!Hits(p.x, p.z + d.z / n, r)) p.z += d.z / n; else hit |= Mathf.Abs(d.z) > .001f;
        }
        return hit;
    }
    public void OpenGate()
    {
        if (!gate.activeSelf) return; for (int i = 0; i < 60; i++) Fx.Bit(new(Random.Range(27.4f, 32.6f), Random.Range(0f, 3), 57.4f), Palette.ShadeLight, 3);
        Gate(false);
    }
    /// The King shuts the ward behind you.
    public void Gate(bool shut) { gate.SetActive(shut); for (int x = 27; x < 33; x++) solid[x, 57] = shut; }
    static readonly Vector4[] lp = new Vector4[16], lc = new Vector4[16];
    void LateUpdate()
    {
        var c = Game.I && Game.I.P ? Game.I.P.transform.position : Vector3.zero; /* In a scene the lights that matter are the ones in front of the camera. */ if (Game.I && Game.I.Filming && Camera.main) { var v = Camera.main.transform; c = v.position + v.forward * 4; } Lamps.Sort((a, b) => (a.Pos - c).sqrMagnitude.CompareTo((b.Pos - c).sqrMagnitude)); int n = Mathf.Min(16, Lamps.Count);
        for (int i = 0; i < n; i++) { var l = Lamps[i]; float f = 1 + (Mathf.PerlinNoise(Time.time * 5, l.Pos.x * 3) - .5f) * l.Flicker * 2; lp[i] = new(l.Pos.x, l.Pos.y, l.Pos.z, Mathf.Max(.1f, l.Range * f)); lc[i] = l.Col.linear * f; }
        Shader.SetGlobalVectorArray("_LampPos", lp); Shader.SetGlobalVectorArray("_LampCol", lc); Shader.SetGlobalInt("_LampCount", n);
    }
}
