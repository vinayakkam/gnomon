using System.Collections.Generic;
using UnityEngine;

/// Light that is only there for a moment: lightning, rings, beams and the dark before a storm.
public class Storm : MonoBehaviour
{
    float age, life, grow; Lamp lamp; Color lampCol; static float dark; static Storm sky; readonly static Dictionary<Color, Material> mats = new();
    static Material Glow(Color c) => mats.TryGetValue(c, out var m) && m ? m : mats[c] = Art.Surf("white", c, 1, 0, 8, 0, c == Gold ? 1.9f : 1.3f);
    static Storm Make(string name, Shape s, Vector3 at, Color c, float life, float grow, Vector3? light, float range)
    {
        var g = new GameObject(name); g.transform.position = at; var o = g.AddComponent<Storm>(); o.life = life; o.grow = grow; s.Put("Light", Glow(c), g.transform, false); if (light != null) { o.lampCol = c * 3; o.lamp = new Lamp { Pos = light.Value, Col = o.lampCol, Range = range }; World.I.Lamps.Add(o.lamp); } return o;
    }
    static readonly Color Gold = new(1, .66f, .16f);
    public static void Bolt(Vector3 from, Vector3 to, float thick)
    {
        var c = Gold; var s = new Shape(); int n = Mathf.Max(4, (int)((to - from).magnitude / 1.1f)); var side = Vector3.Cross(to - from, Vector3.up).sqrMagnitude > .1f ? Vector3.Cross(to - from, Vector3.up).normalized : Vector3.right; var other = Vector3.Cross(side, to - from).normalized; var last = Vector3.zero;
        for (int i = 1; i <= n; i++)
        {
            float k = i / (float)n; var p = (to - from) * k + (i == n ? Vector3.zero : (side * Random.Range(-1f, 1) + other * Random.Range(-1f, 1)) * .55f * thick); Rod(s, last, p, .07f * thick);
            if (Random.value < .3f && i < n) { var q = p + ((to - from).normalized + side * Random.Range(-1.2f, 1.2f) + other * Random.Range(-1.2f, 1.2f)) * 1.1f; Rod(s, p, q, .035f * thick); } last = p;
        }
        Make("Bolt", s, from, c, .2f, 0, to + Vector3.up, 9 * thick);
    }
    static void Rod(Shape s, Vector3 a, Vector3 b, float r) { var d = (b - a).normalized; var x = Vector3.Cross(d, Mathf.Abs(d.y) > .9f ? Vector3.right : Vector3.up).normalized * r; var y = Vector3.Cross(d, x).normalized * r; s.Hex(a - x - y, a + x - y, a + x + y, a - x + y, b - x - y, b + x - y, b + x + y, b - x + y); }
    public static void Beam(Vector3 a, Vector3 b, Color c, float r) { var s = new Shape(); Rod(s, Vector3.zero, b - a, r); Make("Beam", s, a, c, .26f, 0, (a + b) / 2, 8); Fx.Burst(b, 14, 4, c, Palette.GoldLight); }
    public static void Ring(Vector3 at, float r, Color c) { var s = new Shape(); const int n = 36; for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n, b = (i + 1) * Mathf.PI * 2 / n; Rod(s, new(Mathf.Cos(a), 0, Mathf.Sin(a)), new(Mathf.Cos(b), 0, Mathf.Sin(b)), .035f); } Make("Ring", s, at + Vector3.up * .25f, c, .34f, r, at + Vector3.up, r * 1.6f); }
    /// Clouds over for a moment.
    public static void Dark(float seconds) { dark = seconds; if (!sky) { sky = new GameObject("Storm sky").AddComponent<Storm>(); sky.life = 1e9f; } }
    void Update()
    {
        if (this == sky) { dark -= Time.deltaTime; if (Game.I && !Game.I.Boss && Game.I.State == GameState.Playing) Game.I.Sun.Gloom = dark > 0 ? .55f : 0; return; }
        age += Time.deltaTime; if (age > life) { Destroy(gameObject); return; } float k = age / life; if (lamp != null) lamp.Col = lampCol * (1 - k); if (grow > 0) { float r = grow * (1 - (1 - k) * (1 - k)); transform.localScale = new(r, 1 - k, r); } else transform.localScale = Vector3.one * (Random.value < .2f ? 1.01f : 1);
    }
    void OnDestroy() { if (lamp != null && World.I) World.I.Lamps.Remove(lamp); }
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
