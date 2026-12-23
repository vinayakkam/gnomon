using System.Collections.Generic;
using UnityEngine;

/// Sculpts block models: fill simple volumes with little cubes, paint them, wrap straps round them, then turn the skin into a mesh.
/// Every block gets its own slightly different colour, and blocks in a crease are darker.
public class Voxel
{
    public enum Mat { Cloth, Metal, Glow }
    struct Cell { public Color c; public Mat m; }
    readonly Dictionary<Vector3Int, Cell> cells = new(); readonly float s; readonly int seed;
    /// How much the colour differs from block to block.
    public float Vary = .1f;
    public Voxel(float size, int seed = 0) { s = size; this.seed = seed; }
    public int Count => cells.Count;

    Vector3 At(Vector3Int i) => new((i.x + .5f) * s, (i.y + .5f) * s, (i.z + .5f) * s);
    static float Hash(int x, int y, int z, int k) { uint h = (uint)(x * 374761393 + y * 668265263 + z * 1274126177 + k * 974711); h = (h ^ (h >> 13)) * 1274126177u; return ((h ^ (h >> 16)) & 0xFFFF) / 65535f; }

    // ---------- adding ----------
    /// Fills every block between lo and hi whose middle passes the test.
    public Voxel Fill(Vector3 lo, Vector3 hi, Color c, System.Func<Vector3, bool> inside, Mat m = Mat.Cloth)
    {
        for (int x = Mathf.FloorToInt(lo.x / s); x <= Mathf.FloorToInt(hi.x / s); x++) for (int y = Mathf.FloorToInt(lo.y / s); y <= Mathf.FloorToInt(hi.y / s); y++) for (int z = Mathf.FloorToInt(lo.z / s); z <= Mathf.FloorToInt(hi.z / s); z++)
        {
            var i = new Vector3Int(x, y, z); if (inside(At(i))) cells[i] = new Cell { c = c, m = m };
        }
        return this;
    }
    public Voxel Box(Vector3 mid, Vector3 size, Color c, Mat m = Mat.Cloth)
    {
        Vector3 a = mid - size / 2, b = mid + size / 2; return Fill(a, b, c, p => p.x > a.x && p.y > a.y && p.z > a.z && p.x < b.x && p.y < b.y && p.z < b.z, m);
    }
    static float Round(float x, float y, float p) => Mathf.Pow(Mathf.Abs(x), p) + Mathf.Pow(Mathf.Abs(y), p);
    /// An egg; a higher power makes it squarer.
    public Voxel Ball(Vector3 mid, Vector3 r, Color c, float power = 2.4f, Mat m = Mat.Cloth) => Fill(mid - r, mid + r, c, p => { var d = p - mid; return Round(d.x / r.x, d.y / r.y, power) + Mathf.Pow(Mathf.Abs(d.z / r.z), power) <= 1; }, m);
    /// A limb from a to b. r0 and r1 are the half width and half depth at each end. hollow leaves only a wall that thick.
    public Voxel Limb(Vector3 a, Vector3 b, Vector2 r0, Vector2 r1, Color c, float power = 3, float hollow = 0, Mat m = Mat.Cloth, System.Func<Vector3, bool> only = null)
    {
        var d = b - a; float len = d.magnitude; d /= len; var right = Mathf.Abs(d.x) > .9f ? Vector3.forward : Vector3.right; right = (right - d * Vector3.Dot(right, d)).normalized; var fwd = Vector3.Cross(right, d);
        float big = Mathf.Max(Mathf.Max(r0.x, r0.y), Mathf.Max(r1.x, r1.y)); var pad = Vector3.one * big;
        return Fill(Vector3.Min(a, b) - pad, Vector3.Max(a, b) + pad, c, p =>
        {
            var q = p - a; float t = Vector3.Dot(q, d); if (t < 0 || t > len || only != null && !only(p)) return false; var r = Vector2.Lerp(r0, r1, t / len); float x = Vector3.Dot(q, right), y = Vector3.Dot(q, fwd);
            return Round(x / r.x, y / r.y, power) <= 1 && (hollow <= 0 || Round(x / Mathf.Max(.001f, r.x - hollow), y / Mathf.Max(.001f, r.y - hollow), power) > 1);
        }, m);
    }
    /// Lays one more layer of blocks over the skin wherever the test passes: belts, straps, hems, plates.
    public Voxel Wrap(Color c, System.Func<Vector3, bool> where, Mat m = Mat.Cloth, bool sidesOnly = true)
    {
        var add = new List<Vector3Int>(); foreach (var i in cells.Keys) foreach (var n in Around) { if (sidesOnly && n.y != 0) continue; var k = i + n; if (!cells.ContainsKey(k) && where(At(k))) add.Add(k); }
        foreach (var k in add) cells[k] = new Cell { c = c, m = m }; return this;
    }

    // ---------- changing ----------
    public Voxel Paint(Color c, System.Func<Vector3, bool> where, Mat m = Mat.Cloth)
    {
        foreach (var i in new List<Vector3Int>(cells.Keys)) if (where(At(i))) cells[i] = new Cell { c = c, m = m }; return this;
    }
    /// Multiplies the colour, for folds, dirt and wear.
    public Voxel Tone(System.Func<Vector3, float> k)
    {
        foreach (var i in new List<Vector3Int>(cells.Keys)) { var e = cells[i]; float f = k(At(i)); e.c = new Color(e.c.r * f, e.c.g * f, e.c.b * f, 1); cells[i] = e; } return this;
    }
    public Voxel Cut(System.Func<Vector3, bool> where)
    {
        foreach (var i in new List<Vector3Int>(cells.Keys)) if (where(At(i))) cells.Remove(i); return this;
    }
    /// Copies everything to the other side.
    public Voxel Mirror()
    {
        foreach (var (i, e) in new List<KeyValuePair<Vector3Int, Cell>>(cells).ConvertAll(p => (p.Key, p.Value))) cells[new Vector3Int(-1 - i.x, i.y, i.z)] = e; return this;
    }

    // ---------- the mesh ----------
    static readonly Vector3Int[] Around = { new(1, 0, 0), new(-1, 0, 0), new(0, 1, 0), new(0, -1, 0), new(0, 0, 1), new(0, 0, -1) };
    static readonly float[] Crease = { .5f, .68f, .85f, 1 };

    /// Counted from the grid itself, so neighbouring blocks share exactly the same corners and no gaps can show.
    float Corner(int cell, int side) => (cell + (side > 0 ? 1 : 0)) * s;

    /// One mesh for each material that was used, with colours already in linear light.
    public List<(Mat mat, Mesh mesh)> Build()
    {
        var made = new List<(Mat, Mesh)>();
        foreach (var mat in new[] { Mat.Cloth, Mat.Metal, Mat.Glow })
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var c = new List<Color>(); var t = new List<int>();
            foreach (var (i, e) in cells)
            {
                if (e.m != mat) continue; Vector3 soft = Vector3.zero; bool asked = false; float k = 1 + (Hash(i.x, i.y, i.z, seed) - .5f) * 2 * Vary, warm = (Hash(i.x, i.y, i.z, seed + 7) - .5f) * Vary * .5f; var col = new Color(Mathf.Clamp01(e.c.r * (k + warm)), Mathf.Clamp01(e.c.g * k), Mathf.Clamp01(e.c.b * (k - warm)), 1).linear;
                foreach (var d in Around)
                {
                    if (cells.ContainsKey(i + d)) continue;
                    // Blocks are lit by the shape they belong to, not each by itself, so thin edges do not flare up in lamplight.
                    if (!asked) { asked = true; for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++) for (int z = -1; z <= 1; z++) { var o3 = new Vector3Int(x, y, z); if (x == 0 && y == 0 && z == 0) continue; var w3 = ((Vector3)o3).normalized; if (!cells.ContainsKey(i + o3)) soft += w3; if (!cells.ContainsKey(i + o3 * 2)) soft += w3; if (!cells.ContainsKey(i + o3 * 3)) soft += w3 * .7f; } if (soft.sqrMagnitude > .01f) soft.Normalize(); }
                    var lit = mat == Mat.Glow ? (Vector3)d : ((Vector3)d * .42f + soft * .9f).normalized; if (Vector3.Dot(lit, d) < .12f) lit = (lit + (Vector3)d * (.12f - Vector3.Dot(lit, d))).normalized; Vector3Int a = d.x != 0 ? new(0, 1, 0) : new(1, 0, 0), b = d.z != 0 ? new(0, 1, 0) : new(0, 0, 1); if (d.x != 0) b = new(0, 0, 1);
                    int f = v.Count; Vector3 A = a, B = b; var q = new float[4];
                    for (int j = 0; j < 4; j++)
                    {
                        int x = j is 1 or 2 ? 1 : -1, y = j is 2 or 3 ? 1 : -1; bool s1 = cells.ContainsKey(i + d + a * x), s2 = cells.ContainsKey(i + d + b * y), s3 = cells.ContainsKey(i + d + a * x + b * y);
                        q[j] = mat == Mat.Glow ? 1 : Crease[s1 && s2 ? 0 : 3 - (s1 ? 1 : 0) - (s2 ? 1 : 0) - (s3 ? 1 : 0)]; v.Add(new Vector3(Corner(i.x, d.x + a.x * x + b.x * y), Corner(i.y, d.y + a.y * x + b.y * y), Corner(i.z, d.z + a.z * x + b.z * y))); n.Add(lit); uv.Add(new Vector2(x, y) * .5f); c.Add(new Color(col.r * q[j], col.g * q[j], col.b * q[j], 0));
                    }
                    // Split along the diagonal that keeps the shading even, and wind the face outwards.
                    bool turn = Vector3.Dot(Vector3.Cross(A, B), d) < 0; int o = q[0] + q[2] < q[1] + q[3] ? 1 : 0; int P(int j) => f + (j + o) % 4;
                    foreach (var (x, y, z) in new[] { (0, 1, 2), (0, 2, 3) }) { t.Add(P(x)); t.Add(P(turn ? z : y)); t.Add(P(turn ? y : z)); }
                }
            }
            if (v.Count == 0) continue; var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds(); made.Add((mat, m));
        }
        return made;
    }
}
