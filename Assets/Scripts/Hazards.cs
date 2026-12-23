using System.Collections.Generic;
using UnityEngine;

/// Anything the Noon King puts into the world that can hurt: first a mark on the ground, then the blow.
public class Hazard : MonoBehaviour
{
    static readonly List<Hazard> all = new(); static Shader shader;
    static readonly Color Danger = new(1, .34f, .08f, 1);
    float age, wait, life, dmg, push; Material mat; System.Func<Vector3, bool> hits; System.Action land; System.Action<float> after; Lamp lamp; bool landed, struck;

    static Hazard Make(string name, Vector3 at, Vector3 dir, Mesh mesh, float wait, float dmg, float push)
    {
        var g = new GameObject(name); g.transform.SetPositionAndRotation(new(at.x, .05f + all.Count % 5 * .004f, at.z), Quaternion.LookRotation(dir.sqrMagnitude > .01f ? new Vector3(dir.x, 0, dir.z) : Vector3.forward)); var h = g.AddComponent<Hazard>();
        if (!shader) shader = Resources.Load<Shader>("Warn"); h.mat = new Material(shader); h.mat.SetColor("_Tint", Danger); h.wait = wait; h.dmg = dmg; h.push = push; if (mesh) Shape.Put("Mark", mesh, h.mat, g.transform, false); all.Add(h); return h;
    }
    public static void Clear() { foreach (var h in all.ToArray()) if (h) Destroy(h.gameObject); all.Clear(); }

#if GNOMON_TEST
    /// For the test player: is this spot marked, and is a wave or a beam about to arrive?
    public static bool Marked(Vector3 p) => all.Exists(h => h && !h.landed && h.hits != null && h.hits(p));
    public static bool Sweeping(Vector3 p) => all.Exists(h => h && h.landed && h.near != null && h.near(p));
#endif
    System.Func<Vector3, bool> near;

    // ---------- flat shapes; uv.x is how soon that spot fills, uv.y marks the outline ----------
    static Mesh Flat(List<Vector3> v, List<Vector2> uv, List<int> t)
    {
        var m = new Mesh(); var n = new List<Vector3>(); var c = new List<Color>(); foreach (var _ in v) { n.Add(Vector3.up); c.Add(new Color(1, 1, 1, 1)); } m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
    }
    static void Quad(List<Vector3> v, List<Vector2> uv, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float u0, float u1, float edge) { int i = v.Count; v.Add(a); v.Add(b); v.Add(c); v.Add(d); uv.Add(new(u0, edge)); uv.Add(new(u0, edge)); uv.Add(new(u1, edge)); uv.Add(new(u1, edge)); t.Add(i); t.Add(i + 2); t.Add(i + 1); t.Add(i); t.Add(i + 3); t.Add(i + 2); }
    static Mesh Fan(float r0, float r1, float half)
    {
        List<Vector3> v = new(); List<Vector2> uv = new(); List<int> t = new(); int n = Mathf.CeilToInt(half / 6) * 2; const float line = .07f; bool whole = half >= 180;
        Vector3 P(float a, float r) => new(Mathf.Sin(a * Mathf.Deg2Rad) * r, 0, Mathf.Cos(a * Mathf.Deg2Rad) * r);
        for (int i = 0; i < n; i++)
        {
            float a = -half + 2 * half * i / n, b = -half + 2 * half * (i + 1) / n; bool rim = !whole && (i == 0 || i == n - 1); Quad(v, uv, t, P(a, r0), P(b, r0), P(b, r1 - line), P(a, r1 - line), 0, 1, 0); Quad(v, uv, t, P(a, r1 - line), P(b, r1 - line), P(b, r1), P(a, r1), 1, 1, 1); if (r0 > .1f) Quad(v, uv, t, P(a, r0 - line), P(b, r0 - line), P(b, r0), P(a, r0), 0, 0, 1);
            if (rim) { float s = i == 0 ? a : b, w = (i == 0 ? 1 : -1) * line / r1 * Mathf.Rad2Deg; Quad(v, uv, t, P(s, r0) + Vector3.up * .002f, P(s + w * 2, r0 + .1f) + Vector3.up * .002f, P(s + w, r1) + Vector3.up * .002f, P(s, r1) + Vector3.up * .002f, 0, 1, 1); }
        }
        return Flat(v, uv, t);
    }
    static Mesh Strip(float len, float half)
    {
        List<Vector3> v = new(); List<Vector2> uv = new(); List<int> t = new(); const float w = .07f; Quad(v, uv, t, new(-half, 0, 0), new(half, 0, 0), new(half, 0, len), new(-half, 0, len), 0, 1, 0);
        foreach (int s in new[] { -1, 1 }) Quad(v, uv, t, new(s * half - w, .002f, 0), new(s * half + w, .002f, 0), new(s * half + w, .002f, len), new(s * half - w, .002f, len), 0, 1, 1); Quad(v, uv, t, new(-half, .002f, len - w), new(half, .002f, len - w), new(half, .002f, len + w), new(-half, .002f, len + w), 1, 1, 1); return Flat(v, uv, t);
    }
    static Vector3 Flatten(Vector3 v) { v.y = 0; return v; }

    // ---------- the blows ----------
    /// A slice of a circle in front of the attacker.
    public static void Arc(Vector3 at, Vector3 dir, float radius, float half, float wait, float dmg, System.Action land = null)
    {
        var h = Make("Arc", at, dir, Fan(.3f, radius, half), wait, dmg, 9); h.land = land; h.hits = p => { var d = Flatten(p - at); return d.magnitude < radius + .2f && (d.magnitude < .8f || Vector3.Angle(d, Flatten(dir)) < half + 4); };
    }
    public static void Circle(Vector3 at, float radius, float wait, float dmg, System.Action land = null)
    {
        var h = Make("Circle", at, Vector3.forward, Fan(0, radius, 180), wait, dmg, 8); h.land = land; h.hits = p => Flatten(p - at).magnitude < radius + .15f;
    }
    /// All of the noon at once. Everything burns except the few places where a shadow still falls.
    public static void Noon(Vector3 at, float radius, Vector3[] shade, float r, float wait, float dmg, System.Action land = null)
    {
        var h = Make("Noon", at, Vector3.forward, Fan(0, radius, 180), wait, dmg, 9); var cool = new Material(shader); cool.SetColor("_Tint", new Color(.45f, .25f, 1)); cool.SetFloat("_Fill", 1); foreach (var s in shade) { var o = Shape.Put("Shade", Fan(0, r, 180), cool, h.transform, false).transform; o.position = s + Vector3.up * .09f; } h.lamp = new Lamp { Pos = at + Vector3.up * 5, Col = new Color(1, .4f, .12f) * 1.6f, Range = 16, Flicker = .2f }; World.I.Lamps.Add(h.lamp);
        h.land = () => { Destroy(cool, .2f); land?.Invoke(); }; h.hits = p => Flatten(p - at).magnitude < radius + 1 && !System.Array.Exists(shade, s => Flatten(p - s).magnitude < r);
    }
    public static void Lane(Vector3 at, Vector3 dir, float len, float half, float wait)
    {
        Make("Lane", at, dir, Strip(len, half), wait, 0, 0);
    }
    /// A wall of light that runs outwards along the ground. Dash through it.
    public static void Wave(Vector3 at, float speed, float reach, float dmg, float delay = 0)
    {
        var h = Make("Wave", at, Vector3.forward, null, delay, dmg, 7); h.life = reach / speed; h.hits = null; var parts = new List<Transform>(); const int n = 40; var glow = Art.Surf("white", new Color(1, .55f, .16f), 1, 0, 8, 0, 1.5f); var mesh = new Shape().Mid(new(0, .25f, 0), new(.5f, .5f, .16f)).Mesh();
        h.land = () => { for (int i = 0; i < n; i++) { var o = Shape.Put("Crest", mesh, glow, h.transform, false).transform; o.localRotation = Quaternion.Euler(0, i * 360f / n, 0); parts.Add(o); } };
        h.after = t =>
        {
            float r = .8f + t * speed, fade = Mathf.Clamp01((h.life - t) * 3); for (int i = 0; i < parts.Count; i++) { var d = Quaternion.Euler(0, i * 360f / n, 0) * Vector3.forward; parts[i].localPosition = d * r + Vector3.up * -.05f; parts[i].localScale = new(r * .32f, (.6f + .4f * Mathf.Sin(t * 30 + i * 2)) * fade + .02f, 1); }
            h.near = q => Mathf.Abs(Flatten(q - at).magnitude - r - .5f) < .5f; var p = Game.I.P; bool meets = Mathf.Abs(Flatten(p.transform.position - at).magnitude - r) < .32f; if (!h.struck && meets && p.Dashing) { h.struck = true; p.Perfect(); } if (!h.struck && meets && !p.Invulnerable) { h.struck = true; p.Hurt(dmg, Flatten(p.transform.position - at).normalized * 8); }
        };
    }
    /// The hands of a clock made of light, turning round the attacker.
    public static void Hands(Transform centre, int count, float speed, float wait, float life, float dmg)
    {
        const float len = 8.8f; float start = Random.Range(0, 360f); var h = Make("Hands", centre.position, Vector3.forward, null, wait, dmg, 6); h.life = life; var marks = new List<Transform>(); var beams = new List<Transform>(); var glow = Art.Surf("white", new Color(1, .6f, .22f), 1, 0, 8, 0, 1.7f);
        for (int i = 0; i < count; i++) { var pivot = new GameObject("Hand").transform; pivot.SetParent(h.transform, false); marks.Add(pivot); Shape.Put("Mark", Strip(len, .34f), h.mat, pivot, false); }
        void Turn(float t) { h.transform.position = new(centre.position.x, .06f, centre.position.z); float a = start + t * speed; for (int i = 0; i < marks.Count; i++) marks[i].localRotation = Quaternion.Euler(0, a + i * 360f / count, 0); }
        Turn(0); var beam = new Shape().Mid(new(0, .62f, len / 2 + .5f), new(.16f, .16f, len - 1)).Mid(new(0, .62f, len - 1.4f), new(.6f, .1f, .5f)).Mesh();
        h.land = () => { Sfx.Play("beam"); foreach (var m in marks) beams.Add(Shape.Put("Beam", beam, glow, m, false).transform); };
        h.after = t =>
        {
            if (!centre) { Destroy(h.gameObject); return; } float ease = Mathf.Min(1, t / 1.2f); Turn(t * ease * .5f + Mathf.Max(0, t - 1.2f) * .5f); foreach (var b in beams) b.localScale = new(1 + .3f * Mathf.Sin(Time.time * 40), 1 + .3f * Mathf.Sin(Time.time * 40), 1);
            h.near = q => { var e = Flatten(q - h.transform.position); return marks.Exists(m => { float along = Vector3.Dot(e, m.forward); return along > .4f && (e - m.forward * along).magnitude < .9f; }); };
            var p = Game.I.P; if (p.Invulnerable) return; var d = Flatten(p.transform.position - h.transform.position); foreach (var m in marks) { var f = m.forward; float along = Vector3.Dot(d, f); if (along > .6f && along < len && (d - f * along).magnitude < .36f) { p.Hurt(dmg, Vector3.Cross(Vector3.up, f) * Mathf.Sign(speed) * 7); break; } }
        };
    }
    /// A spear of sunlight that drops out of the sky onto a marked spot, and stays there glowing for a moment.
    public static void Spear(Vector3 at, float wait, float dmg)
    {
        var g = new GameObject("Spear"); g.transform.position = at; var b = Body.Make(g, "spear"); b.Lift = 16; var h = Make("Spear mark", at, Vector3.forward, Fan(0, 1.15f, 180), wait, dmg, 6); h.hits = p => Flatten(p - at).magnitude < 1.25f; g.transform.SetParent(h.transform, true); h.life = .7f; h.lamp = new Lamp { Pos = at + Vector3.up, Col = Palette.Gold * 1.5f, Range = 0 }; World.I.Lamps.Add(h.lamp);
        h.after = t => { if (t < 0) b.Lift = Mathf.Max(0, -t - .02f) * 60; else { b.Lift = -t * t * 3; h.lamp.Range = 5 * (1 - t / .7f); } }; h.land = () => { Sfx.Play("spear", .6f); Fx.Burst(at + Vector3.up * .2f, 10, 4, Palette.Gold, Palette.GoldLight); Fx.Shake = Mathf.Max(Fx.Shake, .16f); };
    }

    void Update()
    {
        if (Game.I.State != GameState.Playing || Fx.Stopped) return; age += Time.deltaTime; mat.SetFloat("_Fill", Mathf.Clamp01(age / Mathf.Max(.01f, wait)));
        if (!landed && age >= wait)
        {
            landed = true; land?.Invoke(); var p = Game.I.P; bool on = hits != null && dmg > 0 && hits(p.transform.position); if (on && p.Dashing) p.Perfect(); else if (on && !p.Invulnerable) p.Hurt(dmg, Flatten(p.transform.position - transform.position).normalized * push);
            if (after == null) { Destroy(gameObject, .1f); var flash = Color.Lerp(mat.GetColor("_Tint"), Palette.GoldLight, .5f); flash.a = .7f; mat.SetColor("_Tint", flash); }
        }
        if (after != null && this) { after(age - wait); if (age - wait > life) Destroy(gameObject); }
    }
    void OnDestroy() { all.Remove(this); if (lamp != null && World.I) World.I.Lamps.Remove(lamp); if (mat) Destroy(mat); }
}
