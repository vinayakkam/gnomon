using System.Collections.Generic;
using UnityEngine;

/// Every texture in the game, generated when it starts: colour, a height in alpha, and a bump map made from it.
public static class Art
{
    static readonly Dictionary<string, (Texture2D tex, Texture2D bump)> cache = new();
    static readonly Dictionary<string, Material> mats = new();
    const TextureWrapMode Rep = TextureWrapMode.Repeat, Cl = TextureWrapMode.Clamp;

    static Texture2D New(int w, int h, bool mips = false, TextureWrapMode wrap = Cl, bool linear = false) => new(w, h, TextureFormat.RGBA32, mips, linear) { filterMode = FilterMode.Point, wrapMode = wrap };

    // ---- noise that repeats without a seam ----
    static float Hash(int x, int y, int s) { uint h = (uint)(x * 374761393 + y * 668265263 + s * 974711); h = (h ^ (h >> 13)) * 1274126177u; return ((h ^ (h >> 16)) & 0xFFFFFF) / 16777215f; }
    static int Mod(int a, int m) => (a % m + m) % m;
    static float Noise(float u, float v, int px, int py, int s)
    {
        u *= px; v *= py; int x = Mathf.FloorToInt(u), y = Mathf.FloorToInt(v); float fx = u - x, fy = v - y; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        float H(int a, int b) => Hash(Mod(x + a, px), Mod(y + b, py), s); return Mathf.Lerp(Mathf.Lerp(H(0, 0), H(1, 0), fx), Mathf.Lerp(H(0, 1), H(1, 1), fx), fy);
    }
    static float Fbm(float u, float v, int px, int py, int s, int oct = 5) { float a = 0, k = .5f, t = 0; for (int i = 0; i < oct; i++) { a += Noise(u, v, px << i, py << i, s + i) * k; t += k; k *= .55f; } return a / t; }
    /// Scattered cells: distance to the nearest point, to the gap between two cells, and the cell's own random number.
    static (float d, float edge, float id) Cells(float u, float v, int n, int s)
    {
        u *= n; v *= n; int x = Mathf.FloorToInt(u), y = Mathf.FloorToInt(v); float a = 9, b = 9, id = 0;
        for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++)
        {
            int cx = Mod(x + i, n), cy = Mod(y + j, n); float dx = x + i + .15f + .7f * Hash(cx, cy, s) - u, dy = y + j + .15f + .7f * Hash(cx, cy, s + 1) - v, d = Mathf.Sqrt(dx * dx + dy * dy);
            if (d < a) { b = a; a = d; id = Hash(cx, cy, s + 2); } else if (d < b) b = d;
        }
        return (a, b - a, id);
    }
    static Color Rgb(int c) => new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);
    static Color Mix(int a, int b, float t) => Color.Lerp(Rgb(a), Rgb(b), t);
    static Color Mul(Color c, float k) => new(c.r * k, c.g * k, c.b * k, 1);
    static float Step(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }

    /// f returns colour with height in alpha. For cut-out textures alpha stays the shape.
    static (Texture2D, Texture2D) Paint(int n, float depth, System.Func<float, float, Color> f, bool cut = false)
    {
        var px = new Color[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) px[y * n + x] = f((x + .5f) / n, (y + .5f) / n);
        var nm = new Color[n * n];
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
        {
            float A(int i, int j) => px[Mod(y + j, n) * n + Mod(x + i, n)].a; var v = cut ? Vector3.forward : new Vector3((A(-1, 0) - A(1, 0)) * depth, (A(0, -1) - A(0, 1)) * depth, 1).normalized;
            nm[y * n + x] = new Color(v.x * .5f + .5f, v.y * .5f + .5f, v.z * .5f + .5f, 1);
        }
        if (!cut && depth > 0) Hand(px, nm, n);
        var t = New(n, n, true, cut ? Cl : Rep); t.SetPixels(px); t.Apply(true); var b = New(n, n, true, cut ? Cl : Rep, true); b.SetPixels(nm); b.Apply(true); return (t, b);
    }

    /// Makes noise look drawn: edges that face up and left catch light, the others fall dark, hollows get darker,
    /// and brightness is cut into a few clear steps, dithered where two steps meet. Shadows lean cool, lights lean warm.
    static void Hand(Color[] px, Color[] nm, int n)
    {
        const float steps = 13; float mean = 0; foreach (var p in px) mean += p.a; mean /= px.Length;
        for (int i = 0; i < px.Length; i++)
        {
            int x = i % n, y = i / n; var c = px[i]; float lit = Mathf.Clamp(((nm[i].g - .5f) - (nm[i].r - .5f)) * 1.1f, -.32f, .3f) + Mathf.Clamp((c.a - mean) * .35f, -.16f, .12f), k = 1 + lit, l = Mathf.Max(.004f, (c.r * .35f + c.g * .5f + c.b * .15f)), want = l * k;
            float dither = ((x + y) % 2 == 0 ? .16f : -.16f), cut = Mathf.Round(want * steps + dither) / steps; k = Mathf.Max(.03f, Mathf.Lerp(want, cut, .8f)) / l; float warm = Mathf.Clamp((cut - .38f) * .22f, -.07f, .06f);
            px[i] = new Color(Mathf.Clamp01(c.r * k * (1 + warm)), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k * (1 - warm)), c.a);
        }
    }

    public static (Texture2D tex, Texture2D bump) Tex(string name)
    {
        if (cache.TryGetValue(name, out var c) && c.tex) return c; return cache[name] = Make(name);
    }
    static (Texture2D, Texture2D) Make(string name)
    {
        switch (name)
        {
            case "grass": return Paint(256, 5, (u, v) =>
            {
                float soil = Fbm(u, v, 5, 5, 1), blade = Mathf.Max(Noise(u + v * .25f, v, 90, 22, 3), Noise(u - v * .5f, v, 80, 20, 4)) * .7f + Noise(u, v, 128, 128, 5) * .3f; float h = blade * .7f + soil * .3f;
                var col = Color.Lerp(Mix(0x2C3018, 0x4A5726, blade), Mix(0x5B6B2E, 0x8A8B47, blade), Step(.35f, .75f, h)); col = Color.Lerp(col, Mix(0x7A6A42, 0x9A8A58, blade), Step(.62f, .8f, Fbm(u, v, 9, 9, 8)) * .55f); col.a = h; return col;
            });
            case "dirt": return Paint(256, 7, (u, v) =>
            {
                float w = Fbm(u, v, 3, 3, 9) - .5f, f = Fbm(u + w * .15f, v + w * .15f, 5, 5, 11, 6), fine = Noise(u, v, 128, 128, 12), clod = Fbm(u, v, 22, 22, 17, 3), damp = Step(.42f, .66f, Fbm(u + w * .2f, v, 3, 3, 14));
                float crack = Mathf.Lerp(1, Step(0, .045f, Mathf.Abs(Fbm(u + w * .2f, v - w * .2f, 9, 9, 15, 3) - .5f)), Step(.5f, .62f, Noise(u, v, 5, 5, 16)));
                float h = (f * .4f + clod * .42f + fine * .1f) * (.65f + .35f * crack); var col = Mul(Mix(0x4A3727, 0x8A6E50, Step(.28f, .72f, f * .5f + clod * .5f)), (.8f + fine * .32f) * (.6f + .4f * crack)); col = Color.Lerp(col, Mul(col, .66f), damp);
                // A few half-buried stones of different sizes, the colour of the earth they lie in.
                foreach (var (n, seed, rare) in new[] { (11, 13, .86f), (24, 18, .88f) }) { var (d, _, id) = Cells(u + (clod - .5f) * .02f, v, n, seed); if (id < rare) continue; float r = .2f + (id - rare) * 1.6f, k = Step(r, r * .55f, d + (clod - .5f) * .2f); h = Mathf.Lerp(h * (d < r * 1.5f ? .8f : 1), .5f + .35f * (1 - d / r), k); col = Color.Lerp(d < r * 1.4f ? Mul(col, .72f) : col, Mul(Mix(0x5B5044, 0x857864, id * 41 % 1), .62f + clod * .7f), k); }
                col.a = h; return col;
            });
            case "rock": return Paint(256, 6, (u, v) =>
            {
                // Tilted beds of rock, broken by a few natural joints, then weathered, streaked and spotted with lichen.
                float wx = Fbm(u, v, 3, 3, 21, 4) - .5f, wy = Fbm(u, v, 3, 3, 26, 4) - .5f, x = u + wx * .22f, y = v + wy * .16f; float mass = Fbm(x, y, 4, 5, 22, 6), bed = Noise(x * 1f, y, 2, 17, 30) * .6f + Noise(x, y, 5, 41, 31) * .4f, grit = Noise(u, v, 128, 128, 23) * .5f + Noise(u, v, 64, 64, 24) * .5f;
                float rid = 1 - Mathf.Abs(Fbm(x, y, 6, 4, 27, 4) * 2 - 1), joint = Mathf.Abs(Fbm(u + wy * .3f, v + wx * .3f, 5, 2, 28, 3) - .5f), cr = Mathf.Lerp(1, Step(0, .02f, joint), .75f * Step(.56f, .7f, Noise(u, v, 5, 5, 37))), chip = Step(.35f, .65f, Fbm(x, y, 13, 11, 29, 3));
                float h = (mass * .34f + bed * .24f + rid * .16f + chip * .18f + grit * .08f) * (.5f + .5f * cr); float t = Step(.3f, .72f, mass * .45f + bed * .3f + chip * .25f);
                var col = Color.Lerp(Mix(0x5A554D, 0x8A8172, t), Mix(0x685846, 0x988669, t), Step(.45f, .65f, Fbm(u, v, 3, 4, 33))); col = Mul(col, (.88f + grit * .2f) * (.5f + .5f * cr)); col = Mul(col, .82f + .3f * Noise(u + wx * .05f, v, 34, 2, 35));
                float li = Step(.6f, .68f, Fbm(u, v, 10, 10, 36, 4)); col = Color.Lerp(col, Mul(Mix(0x8B8E72, 0xA8A98C, grit), .9f), li * .45f); col = Color.Lerp(col, Mul(Mix(0x3C4426, 0x66703C, grit), .9f), Step(.56f, .7f, Fbm(u, v, 5, 5, 25) + (1 - bed) * .06f) * .28f); col.a = Mathf.Clamp01(h * 1.25f); return col;
            });
            case "cobble": return Paint(256, 10, (u, v) =>
            {
                float w = Fbm(u, v, 12, 12, 31, 3) - .5f; var (d, e, id) = Cells(u + w * .03f, v + w * .03f, 11, 32); float st = Step(.03f, .26f, e), dome = Mathf.Clamp01(1.05f - d * d * 1.5f), f = Fbm(u, v, 18, 18, 33, 4), g = Noise(u, v, 128, 128, 34), wear = Step(.36f, .5f, Fbm(u, v, 26, 26, 35, 2)); float h = st * (.35f + .35f * dome + .2f * f + .1f * id);
                var stone = id < .33f ? Mix(0x5F5B55, 0x8B857A, f) : id < .66f ? Mix(0x6B5C4B, 0x99866C, f) : Mix(0x57544F, 0x7B7A78, f); var col = Mul(stone, (.55f + .5f * dome) * (.8f + g * .3f) * (.82f + .18f * wear)); var gap = Color.Lerp(Mix(0x2C251B, 0x51432F, g), Mix(0x333A1E, 0x5A6433, g), Step(.45f, .6f, Fbm(u, v, 5, 5, 36))); col = Color.Lerp(gap, col, st); col.a = h; return col;
            });
            case "stone": return Paint(128, 6, (u, v) =>
            {
                // Rubble masonry: irregular dressed stones in rough courses with recessed mortar.
                float w = Fbm(u, v, 8, 8, 40, 3) - .5f, y = v + w * .018f; int row = Mathf.FloorToInt(y * 8); float bu = u * 4 + Hash(Mod(row, 8), 3, 42) * 4 + w * .1f; int n = Mathf.FloorToInt(bu); float cut = .5f + (Hash(Mod(n, 4), Mod(row, 8), 47) - .5f) * .5f, fx = bu - n; bool split = Hash(Mod(n, 4), Mod(row, 8), 48) > .45f; float a = split ? (fx < cut ? fx : fx - cut) : fx, b = split ? (fx < cut ? cut - fx : 1 - fx) : 1 - fx, fy = y * 8 - row;
                float id = Hash(Mod(n, 4) * 2 + (split && fx >= cut ? 1 : 0), Mod(row, 8), 43), e = Mathf.Min(Mathf.Min(a, b) * 2, Mathf.Min(fy, 1 - fy)) + w * .12f, st = Step(.03f, .17f, e), f = Fbm(u, v, 13, 13, 44, 5), g = Noise(u, v, 128, 128, 46), chip = Step(.36f, .5f, Fbm(u, v, 21, 21, 49, 3));
                float h = st * (.55f + .2f * f + .12f * chip + id * .12f); var col = Mul(Color.Lerp(Mix(0x6A635A, 0x9C907C, id), Mix(0x7D6A54, 0x8E8E88, id * 7 % 1), .4f), (.5f + f * .75f) * (.85f + g * .25f) * (.8f + .2f * chip)); col = Color.Lerp(Mul(Rgb(0x4E4538), .6f + f * .7f), col, st); col = Color.Lerp(col, Mul(Mix(0x414A28, 0x6D7644, g), .95f), Step(.58f, .72f, Fbm(u, v, 5, 5, 45) + (1 - st) * .1f) * .6f); col.a = h; return col;
            });
            case "column": return Paint(128, 2.6f, (u, v) =>
            {
                // Old limestone: pale and pitted, stained by rain, green low in the cracks.
                float w = Fbm(u, v, 4, 4, 141, 4) - .5f, f = Fbm(u + w * .1f, v + w * .1f, 6, 6, 142, 6), g = Noise(u, v, 128, 128, 143), pit = Step(.3f, .42f, Fbm(u, v, 34, 34, 144, 2)), cr = Mathf.Lerp(1, Step(.002f, .022f, Mathf.Abs(Fbm(u + w * .2f, v, 4, 3, 145, 4) - .5f)), Step(.42f, .6f, Noise(u, v, 4, 4, 146))), rain = Noise(u + w * .04f, v, 30, 2, 147) * .6f + Noise(u, v, 70, 3, 148) * .4f;
                float h = (.35f + f * .4f + g * .08f) * (.7f + .3f * pit) * (.5f + .5f * cr); var col = Mul(Mix(0x7A7061, 0xAC9F84, Step(.3f, .7f, f)), (.86f + g * .2f) * (.86f + .14f * pit) * (.55f + .45f * cr)); col = Mul(col, .78f + .3f * rain); col = Color.Lerp(col, Mix(0x4A5030, 0x7C8052, g), Step(.55f, .7f, Fbm(u, v, 4, 4, 149)) * .5f); col.a = h; return col;
            });
            case "slab": return Paint(256, 5, (u, v) =>
            {
                float fx = Mathf.Repeat(u * 4, 1), fy = Mathf.Repeat(v * 4, 1), id = Hash(Mathf.FloorToInt(u * 4), Mathf.FloorToInt(v * 4), 51), e = Mathf.Min(Mathf.Min(fx, 1 - fx), Mathf.Min(fy, 1 - fy)), f = Fbm(u, v, 9, 9, 52, 6), cr = Step(0, .03f, Cells(u, v, 6, 53).edge + (id > .28f ? 1 : 0)); float st = Step(.01f, .05f, e) * (.5f + .5f * cr);
                float wear = Step(.12f, .5f, e), stain = Step(.5f, .68f, Fbm(u, v, 4, 4, 54)), pit = Step(.3f, .4f, Fbm(u, v, 40, 40, 55, 2)); var tone = id < .4f ? Mix(0x6F675C, 0x958A76, f) : id < .75f ? Mix(0x7B6A55, 0xA08C6E, f) : Mix(0x5F6066, 0x85868A, f);
                var col = Mul(tone, (.7f + f * .5f) * (.86f + .14f * wear) * (.78f + .22f * pit)); col = Color.Lerp(col, Mul(col, .68f), stain * .7f); col = Color.Lerp(Mix(0x2C2A20, 0x4C5430, Noise(u, v, 64, 64, 56)), col, st); col.a = st * (.55f + .15f * id + .22f * f + .08f * pit); return col;
            });
            case "plaster": return Paint(128, 1.3f, (u, v) => { float f = Fbm(u, v, 4, 4, 61, 6), g = Noise(u, v, 64, 64, 62), st = Step(.6f, .78f, Fbm(u, v, 3, 8, 63)); var c = Mul(Mix(0x94866C, 0xBDAF92, Step(.3f, .7f, f)), .88f + g * .2f); c = Color.Lerp(c, Rgb(0x8A7658), st * .5f); c.a = f * .6f + g * .4f; return c; });
            case "wood": return Paint(64, 4, (u, v) =>
            {
                int pl = Mathf.FloorToInt(u * 6); float fx = Mathf.Repeat(u * 6, 1), id = Hash(pl, 0, 71), wv = Fbm(u, v, 6, 2, 72) * .05f, gr = Noise(u + wv, v + id, 90, 5, 73) * .6f + Noise(u + wv, v, 48, 3, 74) * .4f, e = Step(.02f, .1f, Mathf.Min(fx, 1 - fx)); var c = Mul(Mix(0x4A3424, 0x86674A, gr), (.75f + id * .45f) * (.35f + .65f * e)); c.a = e * (.6f + .4f * gr); return c;
            });
            case "bark": return Paint(64, 6, (u, v) => { float w = Fbm(u, v, 4, 3, 81) * .16f, r = 1 - Mathf.Abs(Noise(u + w, v, 12, 3, 82) * 2 - 1), f = Fbm(u, v, 14, 7, 83); float h = r * .65f + f * .35f; var c = Mix(0x2A211B, 0x7A6853, Step(.2f, .85f, h)); c = Color.Lerp(c, Mix(0x4D5630, 0x7B8350, f), Step(.55f, .7f, Fbm(u, v, 3, 3, 85)) * .5f); c.a = h; return c; });
            case "roof": return Paint(128, 8, (u, v) =>
            {
                int row = Mathf.FloorToInt(v * 8); float bu = u * 8 + row % 2 * .5f, fx = Mathf.Repeat(bu, 1), fy = Mathf.Repeat(v * 8, 1), id = Hash(Mod(Mathf.FloorToInt(bu), 8), row, 91), f = Fbm(u, v, 12, 12, 92); float e = Step(.02f, .12f, Mathf.Min(fx, 1 - fx)) * Step(0, .12f, fy + id * .06f); float h = (1 - fy * .75f) * e;
                var c = Mul(Mix(0x6A3B2C, 0x9A5C42, id), (.5f + f * .8f) * (.45f + .55f * e)); c = Color.Lerp(c, Mix(0x4D5230, 0x7A7A4C, f), Step(.58f, .72f, Fbm(u, v, 4, 4, 93)) * .6f); c.a = h; return c;
            });
            case "cloth": return Paint(128, 5, (u, v) => { float w = Fbm(u, v, 3, 3, 103, 3) - .5f, fold = 1 - Mathf.Abs(Noise(u + w * .12f, v, 9, 2, 101) * 2 - 1), soft = Fbm(u, v, 6, 3, 102, 4), weave = ((int)(u * 128) + (int)(v * 128)) % 2 * .5f + Noise(u, v, 128, 128, 104) * .5f, worn = Step(.55f, .72f, Fbm(u, v, 5, 5, 105)); float k = (.42f + fold * .28f + soft * .5f) * (.88f + weave * .2f); var c = Color.Lerp(new Color(k, k, k), new Color(k * 1.12f, k * 1.02f, k * .84f), worn * .8f); c.a = fold * .55f + soft * .3f + weave * .1f; return c; });
            case "rag": return Paint(128, 4, (u, v) => { float fold = Fbm(u, v, 9, 2, 111), f = Fbm(u, v, 12, 12, 112), edge = v - (Noise(u, 0, 22, 1, 113) * .28f + Noise(u, 0, 7, 1, 114) * .12f); float k = (.45f + fold * .65f) * (.75f + f * .4f) * Mathf.Lerp(.45f, 1, Step(0, .5f, v)); var c = new Color(k, k, k * 1.02f); c.a = edge > 0 && Fbm(u, v, 12, 10, 115) + v * .5f > .42f ? 1 : 0; return c; }, true);
            case "leather": return Paint(64, 1.6f, (u, v) => { float e = Step(0, .3f, Cells(u, v, 13, 121).edge), f = Fbm(u, v, 5, 5, 122), g = Noise(u, v, 64, 64, 123), scuff = Step(.56f, .74f, Fbm(u, v, 7, 5, 124)); float k = (.5f + f * .55f) * (.88f + e * .12f) * (.9f + g * .15f) + scuff * .22f; var c = new Color(k, k, k); c.a = e * .5f + f * .5f; return c; });
            case "skin": return Paint(64, 2, (u, v) => { float f = Fbm(u, v, 6, 6, 131), k = .85f + f * .28f; var c = new Color(k, k * .98f, k * .96f); c.a = f; return c; });
            case "hide": return Paint(128, 3, (u, v) => { float w = Fbm(u, v, 4, 4, 151, 3) - .5f, f = Fbm(u + w * .1f, v, 7, 7, 152, 6), wr = Noise(u + w * .08f, v, 9, 34, 153) * .5f + Noise(u + w * .06f, v, 17, 60, 157) * .5f, g = Noise(u, v, 100, 100, 154), bruise = Step(.46f, .72f, Fbm(u, v, 3, 3, 155)); float k = (.42f + f * .6f) * (.8f + .24f * wr) * (.9f + g * .18f); var c = Color.Lerp(new Color(k, k * .94f, k * .9f), new Color(k * .6f, k * .47f, k * .52f), bruise * .8f); c.a = f * .5f + wr * .4f + g * .1f; return c; });
            case "fur": return Paint(128, 3, (u, v) => { float h = Noise(u + v * .1f, v, 100, 14, 151) * .6f + Noise(u, v, 60, 8, 152) * .4f, f = Fbm(u, v, 5, 5, 153), k = .35f + h * .6f + f * .2f; var c = new Color(k, k * .98f, k * .95f); c.a = h; return c; });
            case "metal": return Paint(64, 1.4f, (u, v) => { float f = Fbm(u, v, 5, 5, 161), s = Noise(u, v, 60, 6, 162), k = .7f + f * .35f + s * .1f; var c = new Color(k, k, k); c.a = f * .7f + s * .3f; return c; });
            case "leaf": return Card(128, 162, (r, add) => { for (int i = 0; i < 74; i++) { float a = (float)r.NextDouble() * 6.28f, d = Mathf.Sqrt((float)r.NextDouble()) * .4f; add(.5f + Mathf.Cos(a) * d, .5f + Mathf.Sin(a) * d, (float)r.NextDouble() * 6.28f, .085f, .042f, Mix(0x39451F, 0x8A9148, (float)r.NextDouble())); } });
            case "needle": return Card(128, 163, (r, add) => { for (int i = 0; i < 26; i++) { float x = i / 26f; add(.06f + x * .86f, .5f, 0, .03f, .012f, Rgb(0x4A3A28)); for (int s = -1; s <= 1; s += 2) for (int k = 0; k < 3; k++) add(.08f + x * .8f + k * .02f, .5f + s * (.06f + k * .075f) * (1.15f - x), s * (1.05f - k * .1f), .075f * (1.15f - x), .016f, Mix(0x202E20, 0x55683E, (float)r.NextDouble())); } });
            case "blades": return Card(128, 164, (r, add) => { for (int i = 0; i < 34; i++) { float x = .08f + .84f * (float)r.NextDouble(), h = .35f + .6f * (float)r.NextDouble(), bend = ((float)r.NextDouble() - .5f) * .35f; var c = Mix(0x55642B, 0x9C9A55, (float)r.NextDouble()); for (int k = 0; k < 22; k++) { float t = k / 22f; add(x + bend * t * t, t * h, Mathf.PI / 2 - bend * t * 2, .035f, Mathf.Max(.006f, .016f * (1 - t)), Mul(c, .45f + t * .75f)); } } });
            case "flower": return Card(64, 165, (r, add) => { for (int i = 0; i < 5; i++) { float x = .15f + .7f * (float)r.NextDouble(), h = .45f + .45f * (float)r.NextDouble(); for (int k = 0; k < 14; k++) add(x, h * k / 14f, 1.57f, .05f, .012f, Mix(0x3C4A20, 0x6E7A3C, k / 14f)); for (int k = 0; k < 7; k++) { float a = k / 7f * 6.28f; add(x + Mathf.Cos(a) * .045f, h + Mathf.Sin(a) * .045f, a, .045f, .024f, Rgb(0xE8E0D0)); } add(x, h, 0, .025f, .025f, Rgb(0xD0A040)); } });
            case "wing": return Paint(64, 0, (u, v) =>
            {
                float x = u, y = v - .5f, top = .44f * Mathf.Sin(Mathf.Pow(x, .75f) * Mathf.PI * .92f + .12f), vein = Mathf.Abs(Mathf.Sin(Mathf.Atan2(y, x + .05f) * 14)); float eye = new Vector2(x - .62f, (y - .06f) * 1.1f).magnitude, k = .5f + .35f * vein + Fbm(u, v, 9, 9, 171) * .3f;
                var c = Mul(Mix(0x8C8276, 0xD6CDBC, k), 1); if (eye < .13f) c = eye < .06f ? Rgb(0x120E16) : eye < .09f ? Rgb(0xD8A048) : Rgb(0x3A2E34); if (Mathf.Abs(y) > top - .05f) c = Mul(c, .45f); c.a = Mathf.Abs(y) < top ? 1 : 0; return c;
            }, true);
            case "window": return Paint(64, 3, (u, v) => { bool fr = u < .1f || u > .9f || v < .08f || v > .92f || Mathf.Abs(u - .5f) < .045f || Mathf.Abs(v - .5f) < .035f; float g = Noise(u, v, 14, 14, 181); var c = fr ? Mul(Rgb(0x4A3626), .7f + g * .5f) : Mul(Mix(0xD08A3A, 0xFFD890, v * .6f + g * .4f), 1); c.a = fr ? 1 : .5f; return c; });
            case "disc": return Disc();
            default: return Paint(4, 0, (u, v) => new Color(1, 1, 1, 1));
        }
    }
    delegate void Leaf(float x, float y, float ang, float len, float wid, Color c);
    /// A cut-out card covered in small overlapping leaves or blades, each shaded along its rib.
    static (Texture2D, Texture2D) Card(int n, int seed, System.Action<System.Random, Leaf> draw)
    {
        var px = new Color[n * n]; for (int i = 0; i < px.Length; i++) px[i] = new Color(.24f, .28f, .14f, 0);
        draw(new System.Random(seed), (x, y, a, len, wid, c) =>
        {
            float ca = Mathf.Cos(a), sa = Mathf.Sin(a), m = Mathf.Max(len, wid); int R = Mathf.CeilToInt(m * n) + 1, X = (int)(x * n), Y = (int)(y * n);
            for (int j = -R; j <= R; j++) for (int i = -R; i <= R; i++)
            {
                int qx = X + i, qy = Y + j; if (qx < 0 || qy < 0 || qx >= n || qy >= n) continue; float dx = (qx + .5f) / n - x, dy = (qy + .5f) / n - y, l = (dx * ca + dy * sa) / len, w = (-dx * sa + dy * ca) / wid;
                if (l * l + Mathf.Abs(w) > 1) continue; px[qy * n + qx] = Mul(c, w > 0 ? 1.12f : .8f);
            }
        });
        var t = New(n, n, true); t.SetPixels(px); t.Apply(true); return (t, Tex("white").bump);
    }
    static (Texture2D, Texture2D) Disc()
    {
        var t = New(24, 24); for (int y = 0; y < 24; y++) for (int x = 0; x < 24; x++) t.SetPixel(x, y, new Vector2(x - 11.5f, y - 11.5f).magnitude < 11.6f ? new Color(1, 1, 1, 1) : Palette.Clear); t.Apply(); return (t, null);
    }

    // ---- materials ----
    static float Cuts(string tex) => tex is "leaf" or "needle" or "blades" or "flower" or "rag" or "wing" ? 1 : 0;
    static Shader surf, shade;
    /// scale = how many times the texture repeats per unit. Every call gives a new material.
    public static Material Surf(string tex, Color tint, float scale = 1, float spec = .03f, float gloss = 14, float metal = 0, float glow = 0)
    {
        if (!surf) surf = Resources.Load<Shader>("Surf"); var (t, b) = Tex(tex); var m = new Material(surf);
        m.SetTexture("_MainTex", t); m.SetTexture("_Bump", b); m.SetColor("_Tint", tint); m.SetFloat("_Scale", scale); m.SetFloat("_Spec", spec); m.SetFloat("_Gloss", gloss); m.SetFloat("_Metal", metal); m.SetFloat("_Glow", glow); m.SetFloat("_Cut", Cuts(tex)); return m;
    }
    /// Materials shared by the scenery.
    public static Material Scene(string name)
    {
        if (mats.TryGetValue(name, out var m) && m) return m; Color w = new(1, 1, 1, 1);
        m = name switch
        {
            "stone" => Surf("stone", w, .4f, .05f, 20), "keep" => Surf("stone", new Color(1.3f, 1.2f, 1.06f), .3f, .06f, 22), "pale" => Surf("plaster", new Color(1.12f, 1.05f, .92f), .3f, .1f, 24), "slate" => Surf("roof", new Color(.5f, 1.25f, 2.1f), .42f, .08f, 22), "slab" => Surf("slab", w, .25f, .06f, 24), "plaster" => Surf("plaster", w, .33f), "wood" => Surf("wood", w, .7f, .04f), "beam" => Surf("bark", new Color(.75f, .6f, .5f), .9f),
            "bark" => Surf("bark", w, .8f), "roof" => Surf("roof", w, .42f, .05f, 18), "rock" => Surf("rock", w, .3f, .05f, 18), "column" => Surf("column", w, .4f, .04f, 16), "brass" => Surf("white", Palette.Brass * 1.1f, 1, .55f, 46, .75f, .05f), "oak" => Surf("wood", new Color(1.7f, 1.3f, .95f), .6f, .06f, 20),
            "straw" => Surf("fur", new Color(.95f, .74f, .36f), 2.2f), "red" => Surf("cloth", new Color(.72f, .16f, .15f), .8f), "blue" => Surf("cloth", new Color(.2f, .42f, .62f), .8f), "yellow" => Surf("cloth", new Color(.95f, .7f, .2f), .8f), "linen" => Surf("cloth", new Color(.93f, .87f, .74f), .8f), "rosy" => Surf("white", Palette.Rose, 1, .1f, 20), "leaf_flat" => Surf("white", new Color(.24f, .46f, .2f), 1, .1f, 20), "lantern" => Surf("cloth", Palette.Glass, .8f, 0, 8, 0, 1.5f), "flame" => Surf("white", new Color(1, .56f, .16f), 1, 0, 8, 0, 1.5f), "crystal" => Surf("white", new Color(.42f, .66f, 1), 1, .6f, 60, 0, 1.1f), "barley" => Surf("blades", new Color(1.9f, 1.25f, .5f)), "rose" => Surf("flower", new Color(1, .45f, .5f)),
            "leaf" => Surf("leaf", w), "needle" => Surf("needle", w), "blades" => Surf("blades", w), "flower" => Surf("flower", w), "window" => Surf("window", w, 1, .1f, 30, 0, .9f), "glass" => Surf("white", Palette.Glass, 1, .1f, 30, 0, 1.8f), "ruby" => Surf("white", new Color(.8f, .1f, .12f), 1, .3f, 40, 0, .75f), "azure" => Surf("white", new Color(.12f, .3f, .85f), 1, .3f, 40, 0, .75f), "amber" => Surf("white", new Color(.95f, .55f, .12f), 1, .3f, 40, 0, .8f), "iron" => Surf("metal", new Color(.23f, .24f, .28f), 1.2f, .4f, 34, .6f), "coals" => Surf("rock", Palette.Ember, 1.6f, .03f, 14, 0, 2.6f), "ivory" => Surf("stone", new Color(1.95f, 2, 2.12f), .12f, .08f, 24), "plinth" => Surf("stone", new Color(1.15f, 1.25f, 1.5f), .11f, .06f, 20), "marble" => Surf("plaster", new Color(1.42f, 1.42f, 1.5f), .22f, .2f, 40), "crag" => Surf("rock", new Color(1.05f, 1.1f, 1.3f), .03f, .02f), "snow" => Surf("white", new Color(.93f, .95f, 1), 1, .1f, 12), "hedge" => Surf("leaf", new Color(.55f, .8f, .45f), .5f, .02f), "meadow" => Surf("plaster", new Color(.46f, .66f, .27f), .09f, .02f), "pine" => Surf("white", new Color(.13f, .27f, .13f), 1, .02f), "street" => Surf("slab", new Color(.95f, .85f, .7f), .2f, .04f), "river" => Surf("white", new Color(.2f, .42f, .58f), 1, .5f, 60, 0, .1f), "glass_dark" => Surf("white", new Color(.1f, .16f, .2f), 1, .5f, 60), "ward" => Surf("cloth", Palette.ShadeLight, .5f, .1f, 20, 0, 1.6f), _ => Surf("white", w),
        };
        if (name is "leaf" or "needle" or "blades" or "flower" or "barley" or "rose") { m.SetFloat("_Trans", .9f); m.SetFloat("_Soft", 1); m.SetFloat("_Wind", name is "leaf" or "needle" ? .1f : .16f); }
        if (name is "keep" or "pale" or "slate" or "ruby" or "azure" or "amber" or "leaf" or "needle" or "bark" or "column" or "roof" or "plaster" or "beam" or "stone" or "wood" or "window" or "brass" or "glass" or "iron") m.SetFloat("_See", 1); if (name is "rock" or "red" or "linen" or "blue" or "yellow" or "lantern" or "beam") m.SetFloat("_See", 1);
        return mats[name] = m;
    }
    public static Material Shade(string tex, float scale) { if (!shade) shade = Resources.Load<Shader>("Shade"); var m = new Material(shade); m.SetTexture("_MainTex", Tex(tex).tex); m.SetFloat("_Scale", scale); m.SetFloat("_Cut", Cuts(tex)); return m; }

    // ---- 5x7 font, five columns per character from space to '~' ----
    const string Font =
        "0000000000 00005F0000 0007000700 147F147F14 242A7F2A12 2313086462 3649562050 0008070300 001C224100 0041221C00 2A1C7F1C2A 08083E0808 " +
        "0080703000 0808080808 0000606000 2010080402 3E5149453E 00427F4000 7249494946 2141494D33 1814127F10 2745454539 3C4A494931 4121110907 " +
        "3649494936 464949291E 0000140000 0040340000 0008142241 1414141414 0041221408 0201590906 3E415D594E 7C1211127C 7F49494936 3E41414122 " +
        "7F4141413E 7F49494941 7F09090901 3E41415173 7F0808087F 00417F4100 2040413F01 7F08142241 7F40404040 7F021C027F 7F0408107F 3E4141413E " +
        "7F09090906 3E4151215E 7F09192946 2649494932 03017F0103 3F4040403F 1F2040201F 3F4038403F 6314081463 0304780403 6159494D43 007F414141 " +
        "0204081020 004141417F 0402010204 4040404040 0003070800 2054547840 7F28444438 3844444428 384444287F 3854545418 00087E0902 18A4A49C78 " +
        "7F08040478 00447D4000 2040403D00 7F10284400 00417F4000 7C04780478 7C08040478 3844444438 FC18242418 18242418FC 7C08040408 4854545424 " +
        "04043F4424 3C4040207C 1C2040201C 3C4030403C 4428102844 4C9090907C 4464544C44 0008364100 0000770000 0041360800 0201020402";
    static string[] glyphs;

    /// Draws text into a texture, one pixel of soft shadow included. 6 pixels per character, 10 per line.
    public static Texture2D Text(string s, Color shadow)
    {
        glyphs ??= Font.Split(' ');
        var lines = s.Split('\n'); int w = 1;
        foreach (var l in lines) w = Mathf.Max(w, l.Length * 6);
        int H = lines.Length * 10, W = w + 1;
        var px = new Color[W * H];
        var white = new Color(1, 1, 1, 1);
        for (int pass = 0; pass < 2; pass++)
            for (int ln = 0; ln < lines.Length; ln++)
                for (int i = 0; i < lines[ln].Length; i++)
                {
                    int g = lines[ln][i] - 32; if (g < 0 || g >= glyphs.Length) continue;
                    for (int cx = 0; cx < 5; cx++)
                    {
                        int bits = System.Convert.ToInt32(glyphs[g].Substring(cx * 2, 2), 16);
                        for (int b = 0; b < 8; b++)
                            if ((bits >> b & 1) != 0)
                            {
                                int x = i * 6 + cx + (pass == 0 ? 1 : 0), y = H - 1 - ln * 10 - b - (pass == 0 ? 1 : 0);
                                if (y >= 0) px[y * W + x] = pass == 0 ? shadow : white;
                            }
                    }
                }
        var t = New(W, H); t.SetPixels(px); t.Apply(); return t;
    }
}
