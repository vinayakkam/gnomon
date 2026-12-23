using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// Builds smooth 3D meshes out of tubes, blobs, slabs and cards. Texture coordinates are in world units.
public class Shape
{
    readonly List<Vector3> v = new(), n = new(); readonly List<Vector2> uv = new(); readonly List<Color> c = new(); readonly List<int> t = new(), g = new();
    int group; public Color Col = new(1, 1, 1, 1);
    /// Spread one copy of the texture over the whole tube instead of repeating it.
    public bool Whole;
    public bool Empty => v.Count == 0;

    int P(Vector3 p, Vector2 u, int grp, Vector3 nor = default) { v.Add(p); uv.Add(u); n.Add(nor); g.Add(grp); c.Add(Col); return v.Count - 1; }
    void Tri(int a, int b, int d) { t.Add(a); t.Add(b); t.Add(d); }

    /// A tube through the given points; r holds the width and the depth at each of them.
    public Shape Tube(int sides, params (Vector3 p, float rx, float rz)[] k) => Tube(sides, 0, 360, k);
    public Shape Tube(int sides, float from, float to, params (Vector3 p, float rx, float rz)[] k)
    {
        int grp = ++group, first = v.Count; float along = 0; bool full = to - from >= 360;
        for (int i = 0; i < k.Length; i++)
        {
            var dir = (k[Mathf.Min(i + 1, k.Length - 1)].p - k[Mathf.Max(i - 1, 0)].p).normalized; if (dir.sqrMagnitude < .1f) dir = Vector3.up;
            var right = Mathf.Abs(dir.x) > .9f ? Vector3.forward : Vector3.right; right = (right - dir * Vector3.Dot(right, dir)).normalized; var fwd = Vector3.Cross(right, dir);
            if (i > 0) along += (k[i].p - k[i - 1].p).magnitude + Mathf.Abs(k[i].rx - k[i - 1].rx) * .5f; float round = Mathf.PI * (k[k.Length / 2].rx + k[k.Length / 2].rz);
            for (int s = 0; s <= sides; s++) { float a = Mathf.Lerp(from, to, s / (float)sides) * Mathf.Deg2Rad; if (Whole) Col = new(1, 1, 1, 1 - i / (k.Length - 1f)); P(k[i].p + right * Mathf.Cos(a) * k[i].rx + fwd * Mathf.Sin(a) * k[i].rz, new(s / (float)sides * (Whole ? 1 : round), Whole ? i / (k.Length - 1f) : along), grp); }
        }
        int w = sides + 1;
        for (int i = 0; i < k.Length - 1; i++) for (int s = 0; s < sides; s++) { int a = first + i * w + s; Tri(a, a + w, a + 1); Tri(a + 1, a + w, a + w + 1); }
        if (full) foreach (int i in new[] { 0, k.Length - 1 }) if (k[i].rx > .02f) { int gc = ++group, m = P(k[i].p, new(0, 0), gc), f = v.Count; for (int s = 0; s <= sides; s++) { var q = v[first + i * w + s]; P(q, new((q - k[i].p).x, (q - k[i].p).z), gc); } for (int s = 0; s < sides; s++) Tri(m, f + s, f + s + 1); }
        return this;
    }
    public Shape Blob(Vector3 at, Vector3 r, int sides = 12, float rough = 0, int seed = 0)
    {
        int rings = Mathf.Max(5, sides * 2 / 3), grp = ++group, first = v.Count;
        for (int i = 0; i <= rings; i++) for (int s = 0; s <= sides; s++)
        {
            float a = Mathf.PI * i / rings, b = s % sides / (float)sides * Mathf.PI * 2; var d = new Vector3(Mathf.Sin(a) * Mathf.Cos(b), -Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(b)); float k = 1;
            if (rough > 0) k += rough * ((Mathf.PerlinNoise(d.x * 1.3f + seed * 7.3f + 50, d.y * 1.3f + d.z * 1.7f + 50) - .5f) * 2 + (Mathf.PerlinNoise(d.x * 3.1f + seed + 90, d.z * 3.1f + d.y * 2 + 90) - .5f));
            P(at + Vector3.Scale(d, r) * k, new(s / (float)sides * Mathf.PI * (r.x + r.z), a * r.y), grp);
        }
        int w = sides + 1; for (int i = 0; i < rings; i++) for (int s = 0; s < sides; s++) { int a = first + i * w + s; Tri(a, a + w, a + 1); Tri(a + 1, a + w, a + w + 1); }
        return this;
    }
    public Shape Face(Vector3 a, Vector3 b, Vector3 d, Vector3 e, float cut = 0, bool stretch = false)
    {
        int grp = ++group; float w = (b - a).magnitude, h = (e - a).magnitude; if (stretch) w = h = 1; var r = (b - a).normalized; var up = (e - a) - r * Vector3.Dot(e - a, r); up.Normalize();
        Vector2 U(Vector3 q) => stretch ? default : new(Vector3.Dot(q - a, r) + a.x + a.z, Vector3.Dot(q - a, up) + a.y);
        int i = P(a, stretch ? new(0, 0) : U(a), grp); P(b, stretch ? new(1, 0) : U(b), grp); P(d, stretch ? new(1, 1) : U(d), grp); P(e, stretch ? new(0, 1) : U(e), grp); Tri(i, i + 2, i + 1); Tri(i, i + 3, i + 2); return this;
    }
    /// A solid with eight corners: four below, then the four above them.
    public Shape Hex(params Vector3[] p)
    {
        Face(p[0], p[1], p[5], p[4]); Face(p[1], p[2], p[6], p[5]); Face(p[2], p[3], p[7], p[6]); Face(p[3], p[0], p[4], p[7]); Face(p[4], p[5], p[6], p[7]); Face(p[0], p[1], p[2], p[3]); return this;
    }
    public Shape Box(Vector3 a, Vector3 b) => Hex(a, new(b.x, a.y, a.z), new(b.x, a.y, b.z), new(a.x, a.y, b.z), new(a.x, b.y, a.z), new(b.x, b.y, a.z), b, new(a.x, b.y, b.z));
    public Shape Mid(Vector3 c, Vector3 s) => Box(c - s / 2, c + s / 2);
    /// A cut-out card with chosen normals, for leaves and grass. The colour's alpha is how much it sways.
    public Shape Card(Vector3 low, Vector3 half, Vector3 up, Vector3 nl, Vector3 nh, Color bottom, Color top)
    {
        var keep = Col; Col = bottom; int i = P(low - half, new(0, 0), -1, nl); P(low + half, new(1, 0), -1, nl); Col = top; P(low + half + up, new(1, 1), -1, nh); P(low - half + up, new(0, 1), -1, nh); Tri(i, i + 2, i + 1); Tri(i, i + 3, i + 2); Col = keep; return this;
    }

    /// A drooping branch: the card's left edge sits at the trunk.
    public Shape Card3(Vector3 at, Vector3 outward, Vector3 half, Vector3 nor, Color trunk, Color tip)
    {
        var keep = Col; Col = trunk; int i = P(at - half, new(0, 0), -1, nor); P(at + half, new(0, 1), -1, nor); Col = tip; P(at + outward + half, new(1, 1), -1, nor); P(at + outward - half, new(1, 0), -1, nor); Tri(i, i + 1, i + 2); Tri(i, i + 2, i + 3); Col = keep; return this;
    }

    public Mesh Mesh()
    {
        var sum = new Dictionary<(int, int, int, int), Vector3>(); (int, int, int, int) K(int i) => (g[i], Mathf.RoundToInt(v[i].x * 2000), Mathf.RoundToInt(v[i].y * 2000), Mathf.RoundToInt(v[i].z * 2000));
        for (int i = 0; i < t.Count; i += 3) { if (g[t[i]] < 0) continue; var f = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]); for (int j = 0; j < 3; j++) { var k = K(t[i + j]); sum.TryGetValue(k, out var s); sum[k] = s + f; } }
        for (int i = 0; i < v.Count; i++) if (g[i] >= 0) n[i] = sum.TryGetValue(K(i), out var s) && s.sqrMagnitude > 0 ? s.normalized : Vector3.up;
        var m = new Mesh { indexFormat = IndexFormat.UInt32 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds(); return m;
    }
    public GameObject Put(string name, Material m, Transform parent, bool shadow = true) => Put(name, Mesh(), m, parent, shadow);
    public static GameObject Put(string name, Mesh mesh, Material m, Transform parent, bool shadow = true)
    {
        var o = new GameObject(name); o.transform.SetParent(parent, false); o.AddComponent<MeshFilter>().sharedMesh = mesh; var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off; return o;
    }
}
