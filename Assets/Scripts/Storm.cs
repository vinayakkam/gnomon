using System.Collections.Generic;
using UnityEngine;

/// Light that is only there for a moment: lightning, rings, beams and the dark before a storm.
public class Storm : MonoBehaviour
{
    enum Kind { Bolt, Beam, Ring } Kind kind; float age, life, grow, power = 1; Lamp lamp; Color lampCol; static float dark; static Storm sky; static Shader shader; Material mat; Mesh mesh; Vector3 to; float thick; int strokes;
    public static readonly Color Gold = new(1, .56f, .06f);

    /// Strands of light, gathered into one mesh.
    class Strands
    {
        readonly List<Vector3> v = new(), n = new(); readonly List<Vector2> uv = new(), wide = new(); readonly List<int> t = new();
        public void Add(List<Vector3> p, float w0, float w1, float a0, float a1) { for (int i = 0; i < p.Count; i++) { float k = i / (p.Count - 1f); var d = (p[Mathf.Min(i + 1, p.Count - 1)] - p[Mathf.Max(i - 1, 0)]).normalized; for (int s = -1; s <= 1; s += 2) { v.Add(p[i]); n.Add(d); uv.Add(new(s, Mathf.Lerp(a0, a1, k))); wide.Add(new(Mathf.Lerp(w0, w1, k), 0)); } if (i > 0) { int o = v.Count - 4; t.AddRange(new[] { o, o + 1, o + 2, o + 1, o + 3, o + 2 }); } } }
        public Mesh Make(Mesh m) { m.Clear(); m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetUVs(1, wide); m.SetTriangles(t, 0); m.RecalculateBounds(); var b = m.bounds; b.Expand(2); m.bounds = b; return m; }
    }
    /// A crooked line: halve it, push the middle aside, and do the same to both halves.
    static List<Vector3> Crooked(Vector3 a, Vector3 b, float off, float finest)
    {
        var p = new List<Vector3> { a, b }; while ((p[1] - p[0]).magnitude > finest && p.Count < 200) { var q = new List<Vector3> { p[0] }; for (int i = 1; i < p.Count; i++) { var d = p[i] - p[i - 1]; q.Add((p[i] + p[i - 1]) / 2 + Vector3.ProjectOnPlane(Random.onUnitSphere, d.normalized) * d.magnitude * off * Random.Range(.4f, 1)); q.Add(p[i]); } p = q; } return p;
    }
    void Fork()
    {
        var s = new Strands(); var main = Crooked(Vector3.zero, to, .2f, .5f); s.Add(main, .34f * thick, .26f * thick, 0, 1); var all = to; float len = all.magnitude;
        // Branches leave it downwards and never get anywhere.
        int forks = Mathf.Clamp((int)(len / 2.2f), 2, 8); for (int i = 0; i < forks; i++) { int at = Random.Range(1, main.Count * 4 / 5); float k = at / (float)main.Count, l = Random.Range(.12f, .3f) * len * (1 - k * .5f); var d = (all.normalized + Vector3.ProjectOnPlane(Random.onUnitSphere, all.normalized) * Random.Range(.5f, 1.1f)).normalized; var limb = Crooked(main[at], main[at] + d * l, .24f, .35f); s.Add(limb, .17f * thick, .02f, k, k + .3f); if (Random.value < .6f) { int q = limb.Count / 2; s.Add(Crooked(limb[q], limb[q] + (d + Random.onUnitSphere * .8f).normalized * l * .45f, .26f, .3f), .1f * thick, .01f, k + .15f, k + .4f); } }
        // It runs out over the ground where it lands.
        if (all.y < -4) for (int i = 0; i < 6; i++) { float a = (i + Random.value * .8f) * 1.047f, l = Random.Range(.8f, 1.9f) * Mathf.Min(1.5f, thick); var limb = Crooked(to + Vector3.up * .1f, to + new Vector3(Mathf.Cos(a) * l, .08f, Mathf.Sin(a) * l), .22f, .25f); for (int q = 0; q < limb.Count; q++) limb[q] = new(limb[q].x, Mathf.Max(limb[q].y, to.y + .06f), limb[q].z); s.Add(limb, .13f * thick, .01f, .95f, 1.25f); }
        s.Make(mesh);
    }
    static Storm Make(Kind kind, Vector3 at, Color c, float life, float hot, Vector3 light, float range)
    {
        var g = new GameObject(kind.ToString()); g.transform.position = at; var o = g.AddComponent<Storm>(); o.kind = kind; o.life = life; if (!shader) shader = Resources.Load<Shader>("Bolt"); o.mat = new Material(shader); o.mat.SetColor("_Tint", c); o.mat.SetFloat("_Hot", hot); o.mesh = new Mesh(); g.AddComponent<MeshFilter>().sharedMesh = o.mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = o.mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        o.lampCol = c * 3.4f; o.lamp = new Lamp { Pos = light, Col = o.lampCol, Range = range }; World.I.Lamps.Add(o.lamp); return o;
    }
    public static void Bolt(Vector3 from, Vector3 to, float thick) { var o = Make(Kind.Bolt, from, Gold, to.y - from.y < -4 ? .46f : .26f, 1, to + Vector3.up, Mathf.Min(16, 9 + 4 * thick)); o.to = to - from; o.thick = Mathf.Clamp(thick, .6f, 1.9f); o.Fork(); Fx.Burst(to + Vector3.up * .15f, 14, 5, Palette.GoldLight, Gold); }
    public static void Beam(Vector3 a, Vector3 b, Color c, float r) { var o = Make(Kind.Beam, a, c, .28f, .7f, (a + b) / 2, 8); var s = new Strands(); float w = Mathf.Max(.05f, r * 3.6f); s.Add(Crooked(Vector3.zero, b - a, .035f, .4f), w, w * .8f, 0, 1); s.Add(Crooked(Vector3.zero, b - a, .11f, .3f), w * .35f, w * .3f, 0, 1); s.Make(o.mesh); Fx.Burst(b, 14, 4, c, Palette.GoldLight); }
    public static void Ring(Vector3 at, float r, Color c)
    {
        var o = Make(Kind.Ring, at + Vector3.up * .2f, c, .42f, .5f, at + Vector3.up, r * 1.6f); o.grow = r; var s = new Strands(); for (int q = 0; q < 2; q++) { var p = new List<Vector3>(); const int n = 56; for (int i = 0; i <= n; i++) { float a = i * Mathf.PI * 2 / n, w = 1 - q * .16f + .012f * Mathf.Sin(a * 9 + q); p.Add(new(Mathf.Cos(a) * w, q * .05f, Mathf.Sin(a) * w)); } s.Add(p, q == 0 ? .3f : .13f, q == 0 ? .3f : .13f, 0, 1); } s.Make(o.mesh);
    }
    /// One tongue of fire, a metre high, made of three strands that lean on each other.
    public static Transform Flame(Transform on, Vector3 at, Color c, float wide)
    {
        if (!shader) shader = Resources.Load<Shader>("Bolt"); var s = new Strands(); for (int k = 0; k < 3; k++) { var p = new List<Vector3>(); float q = Random.value * 6.28f, h = k == 0 ? 1 : Random.Range(.5f, .8f), x = (k - 1) * wide * .3f; for (int i = 0; i <= 7; i++) { float u = i / 7f; p.Add(new(x * (1 - u) + Mathf.Sin(u * 5 + q) * .1f * u, u * h, Mathf.Cos(u * 4 + q) * .08f * u)); } s.Add(p, wide * (k == 0 ? 1 : .7f), .02f, 0, 1); }
        var g = new GameObject("Flame"); g.transform.SetParent(on, false); g.transform.localPosition = at; g.AddComponent<MeshFilter>().sharedMesh = s.Make(new Mesh()); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = FlameMat(c); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return g.transform;
    }
    static readonly Dictionary<Color, Material> fires = new(); static Material FlameMat(Color c) { if (fires.TryGetValue(c, out var m) && m) return m; m = new Material(shader); m.SetColor("_Tint", c); m.SetFloat("_Hot", .35f); m.SetFloat("_Power", .85f); return fires[c] = m; }
    /// Clouds over for a moment.
    public static void Dark(float seconds) { dark = seconds; if (!sky) { sky = new GameObject("Storm sky").AddComponent<Storm>(); sky.life = 1e9f; } }
    void Update()
    {
        if (this == sky) { dark -= Time.deltaTime; if (Game.I && !Game.I.Boss && !Game.I.Guard && Game.I.State == GameState.Playing) Game.I.Sun.Gloom = dark > 0 ? .55f : 0; return; }
        age += Time.deltaTime; if (age > life) { Destroy(gameObject); return; } float k = age / life;
        if (kind == Kind.Ring) { float r = grow * (1 - Mathf.Pow(1 - k, 3)); transform.localScale = new(r, 1, r); power = (1 - k) * (1 - k); }
        else if (kind == Kind.Beam) power = (1 - k) * (Random.value < .3f ? .6f : 1);
        else
        {
            // It reaches down, strikes, and strikes again along a slightly different path, and then it is only a glow.
            mat.SetFloat("_Reveal", age < .05f ? age / .05f : 2); int now = age < .14f ? 0 : age < .24f ? 1 : 2; if (now != strokes && life > .4f) { strokes = now; if (now < 2) Fork(); } float since = age - (now == 0 ? .05f : now == 1 ? .14f : .24f); power = age < .05f ? .7f : (now == 0 ? 1.5f : now == 1 ? 1.2f : .55f) * Mathf.Exp(-Mathf.Max(0, since) * 13);
        }
        mat.SetFloat("_Power", power); lamp.Col = lampCol * Mathf.Min(1.3f, power);
    }
    void OnDestroy() { if (lamp != null && World.I) World.I.Lamps.Remove(lamp); if (mat) Destroy(mat); if (mesh) Destroy(mesh); }
}

/// The streak of light a weapon leaves in the air.
public class Ribbon : MonoBehaviour
{
    readonly List<(Vector3 a, Vector3 b, float t)> path = new(); Mesh mesh; Material mat; MeshRenderer r;
    public static Ribbon Make() { var g = new GameObject("Ribbon"); var x = g.AddComponent<Ribbon>(); x.mesh = new Mesh(); x.mesh.MarkDynamic(); g.AddComponent<MeshFilter>().sharedMesh = x.mesh; x.r = g.AddComponent<MeshRenderer>(); x.r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; x.mat = Art.Surf("white", Palette.ShadeLight, 1, 0, 8, 0, .55f); x.r.sharedMaterial = x.mat; return x; }
    public void Add(Vector3 a, Vector3 b, Color c) { if (path.Count > 0 && Time.time - path[^1].t > .1f) path.Clear(); path.Add((a, b, Time.time)); mat.SetColor("_Tint", c * .8f); }
    public void Rest() { }
    void LateUpdate()
    {
        const float keep = .13f; path.RemoveAll(p => Time.time - p.t > keep); mesh.Clear(); r.enabled = path.Count > 1; if (path.Count < 2) return; var v = new List<Vector3>(); var n = new List<Vector3>(); var c = new List<Color>(); var uv = new List<Vector2>(); var t = new List<int>();
        // Smooth curve through the points, thin at the tail; only the outer edge of the blade draws it.
        const int cut = 5; Vector3 Curve(System.Func<int, Vector3> p, float x) { int i = Mathf.Min((int)x, path.Count - 2); float t = x - i; Vector3 a = p(Mathf.Max(0, i - 1)), b = p(i), c2 = p(i + 1), d = p(Mathf.Min(path.Count - 1, i + 2)); return .5f * (2 * b + (c2 - a) * t + (2 * a - 5 * b + 4 * c2 - d) * t * t + (3 * b - a - 3 * c2 + d) * t * t * t); }
        int count = (path.Count - 1) * cut + 1; for (int i = 0; i < count; i++) { float x = i / (float)cut, k = x / (path.Count - 1); var o2 = Curve(q => path[q].b, x); var i2 = Curve(q => path[q].a, x); v.Add(Vector3.Lerp(o2, i2, k * k * .5f)); v.Add(o2); for (int q = 0; q < 2; q++) { n.Add(Vector3.up); c.Add(new Color(1, 1, 1, 1)); uv.Add(Vector2.zero); } if (i > 0) { int o = i * 2; t.AddRange(new[] { o - 2, o - 1, o, o - 1, o + 1, o }); } }
        mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetColors(c); mesh.SetUVs(0, uv); mesh.SetTriangles(t, 0); mesh.RecalculateBounds();
    }
    void OnDestroy() { Destroy(mesh); Destroy(mat); }
}
