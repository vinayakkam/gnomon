using UnityEngine;

/// What gets built after the crowning: the castle round the old summer palace, and the works the new ruler pays for.
public partial class World
{
    static float Hash(float x) => Mathf.Abs(Mathf.Sin(x * 12.9898f) * 43758.5f) % 1;
    void Close(float x, float z, float r) { for (int a = Mathf.FloorToInt(x - r); a <= Mathf.FloorToInt(x + r); a++) for (int b = Mathf.FloorToInt(z - r); b <= Mathf.FloorToInt(z + r); b++) if (a >= 0 && b >= 0 && a < W && b < H && new Vector2(a + .5f - x, b + .5f - z).magnitude < r + .3f) solid[a, b] = true; }
    void Spire(float x, float z, float r, float low, float high, bool ground = true)
    {
        S("column").Tube(16, (V(x, low, z), r * 1.14f, r * 1.14f), (V(x, low + 1.1f, z), r, r), (V(x, high - 1, z), r * .97f, r * .97f), (V(x, high - .5f, z), r * 1.2f, r * 1.2f), (V(x, high + .15f, z), r * 1.2f, r * 1.2f), (V(x, high + .15f, z), 0, 0));
        for (int i = 0; i < 9; i++) { float a = i * .698f; S("column").Mid(V(x + Mathf.Cos(a) * r * 1.08f, high + .38f, z + Mathf.Sin(a) * r * 1.08f), V(.42f, .5f, .42f)); }
        S("roof").Tube(14, (V(x, high + .1f, z), r * 1.02f, r * 1.02f), (V(x, high + r * 1.1f, z), r * .55f, r * .55f), (V(x, high + r * 2.5f, z), .03f, .03f)); float top = high + r * 2.5f; S("iron").Tube(5, (V(x, top - .2f, z), .035f, .035f), (V(x, top + 1.3f, z), .025f, .025f)); S("red").Hex(V(x, top + .65f, z - .015f), V(x + 1.1f, top + .85f, z - .015f), V(x + 1.1f, top + .85f, z + .015f), V(x, top + .65f, z + .015f), V(x, top + 1.25f, z - .015f), V(x + 1.1f, top + 1.05f, z - .015f), V(x + 1.1f, top + 1.05f, z + .015f), V(x, top + 1.25f, z + .015f));
        for (float y = low + 2.6f; y < high - 1.4f; y += 2.7f) for (int i = 0; i < 3; i++) { float a = -Mathf.PI / 2 + (i - 1) * 1.15f + Hash(y + x) * .3f; var at = V(x + Mathf.Cos(a) * r * .97f, y, z + Mathf.Sin(a) * r * .97f); S("window").Mid(at, V(.3f, .8f, .3f)); }
        if (ground) Close(x, z, r);
    }
    void Rampart(Vector2 a, Vector2 b, float h)
    {
        var d = (b - a).normalized; var n = new Vector2(-d.y, d.x) * .42f; float len = (b - a).magnitude; Vector3 P(Vector2 p, float y) => V(p.x, y, p.y);
        void Slab(string m, float s, float e, float y0, float y1, float k) { Vector2 p = a + d * s, q = a + d * e, o = n * k; S(m).Hex(P(p - o, y0), P(q - o, y0), P(q + o, y0), P(p + o, y0), P(p - o, y1), P(q - o, y1), P(q + o, y1), P(p + o, y1)); }
        Slab("column", 0, len, -1, h, 1); Slab("stone", 0, len, -1, .5f, 1.25f); Slab("slab", 0, len, h - .02f, h + .1f, 1.2f); for (float s = .2f; s < len - .4f; s += 1.05f) Slab("column", s, s + .55f, h + .1f, h + .62f, 1.05f); for (float s = 0; s < len; s += .4f) Close(a.x + d.x * s, a.y + d.y * s, .3f);
    }
    GameObject Raise(string name, System.Action build) { parts.Clear(); build(); var g = new GameObject(name); g.transform.SetParent(transform, false); foreach (var (m, s) in parts) s.Put(m, Art.Scene(m), g.transform); parts.Clear(); return g; }
    GameObject low;
    /// The castle as it stands on the day of the crowning.
    public void Castle() => low = Raise("Castle", () =>
    {
        float x = Palace.x, z = Palace.y; foreach (Transform t in transform) if (t.name == "Tree" && new Vector2(t.position.x - x, t.position.z - z).magnitude < 13.5f) t.gameObject.SetActive(false);
        // The keep: two great towers and a hall that spans the road between them, with a third tower standing on its back.
        foreach (int s in new[] { -1, 1 }) Spire(x + s * 4.9f, z + 11, 2.1f, -1, 12); S("column").Box(V(x - 4, 5.2f, z + 9.5f), V(x + 4, 10.6f, z + 12.6f)); S("slab").Box(V(x - 4.2f, 10.6f, z + 9.3f), V(x + 4.2f, 10.9f, z + 12.8f)).Box(V(x - 4, 5, z + 9.4f), V(x + 4, 5.25f, z + 12.7f)); for (int i = 0; i < 7; i++) S("column").Mid(V(x - 3.6f + i * 1.2f, 11.2f, z + 9.45f), V(.6f, .7f, .4f)); Spire(x, z + 11.2f, 1.9f, 10.6f, 17.5f, false);
        for (int i = 0; i < 5; i++) { float w = 2.9f - i * .28f, y = 5 - i * .28f; foreach (int s in new[] { -1, 1 }) S("column").Box(V(x + (s < 0 ? -3.1f : w), y - .3f, z + 9.7f), V(x + (s < 0 ? -w : 3.1f), y, z + 12.4f)); }
        // A round window with the dial in it, so that the hour can be read from the road.
        S("brass").Tube(24, (V(x, 8, z + 9.32f), 0, 0)); for (int i = 0; i < 24; i++) { float a = i * .2618f, b = a + .2618f; Vector3 P(float r, float q, float dz) => V(x + Mathf.Sin(q) * r, 8 + Mathf.Cos(q) * r, z + 9.42f + dz); S("window").Face(P(0, a, 0), P(1.7f, a, 0), P(1.7f, b, 0), P(0, b, 0)); S("brass").Hex(P(1.65f, a, 0), P(1.65f, b, 0), P(1.65f, b, -.2f), P(1.65f, a, -.2f), P(1.95f, a, 0), P(1.95f, b, 0), P(1.95f, b, -.2f), P(1.95f, a, -.2f)); if (i % 2 == 0) S("brass").Hex(P(1.35f, a - .03f, -.02f), P(1.35f, a + .03f, -.02f), P(1.35f, a + .03f, -.1f), P(1.35f, a - .03f, -.1f), P(1.6f, a - .03f, -.02f), P(1.6f, a + .03f, -.02f), P(1.6f, a + .03f, -.1f), P(1.6f, a - .03f, -.1f)); } S("brass").Box(V(x - .05f, 8, z + 9.28f), V(x + .05f, 9.3f, z + 9.34f)).Box(V(x, 7.95f, z + 9.28f), V(x + .9f, 8.05f, z + 9.34f));
        foreach (int s in new[] { -1, 1 }) { S("red").Box(V(x + s * 2.95f - .5f, 5.6f, z + 9.36f), V(x + s * 2.95f + .5f, 9.9f, z + 9.42f)); S("brass").Mid(V(x + s * 2.95f, 8.6f, z + 9.33f), V(.5f, .5f, .05f)).Mid(V(x + s * 2.95f, 9.95f, z + 9.36f), V(1.2f, .1f, .1f)); }
        // The south gate, and the wall round the court. The road from the west comes in through a gap.
        foreach (int s in new[] { -1, 1 }) { Spire(x + s * 3.1f, z - 9.3f, 1.15f, -1, 6.4f); Rampart(new(x + s * 4, z - 8.8f), new(x + s * 8.8f, z - 5.4f), 3); Rampart(new(x + s * 8.8f, z + 5.4f), new(x + s * 6.4f, z + 9.6f), 3); } S("column").Box(V(x - 2.2f, 4, z - 9.8f), V(x + 2.2f, 5.7f, z - 8.8f)); for (int i = 0; i < 4; i++) S("column").Mid(V(x - 1.6f + i * 1.07f, 6, z - 9.3f), V(.55f, .6f, 1)); S("iron").Box(V(x - 2, 3.3f, z - 9.36f), V(x + 2, 4, z - 9.24f)); for (int i = 0; i < 7; i++) S("iron").Tube(4, (V(x - 1.8f + i * .6f, 2.8f, z - 9.3f), .01f, .01f), (V(x - 1.8f + i * .6f, 3.1f, z - 9.3f), .05f, .05f), (V(x - 1.8f + i * .6f, 4, z - 9.3f), .05f, .05f));
        Rampart(new(x + 8.8f, z - 5.4f), new(x + 8.8f, z + 5.4f), 3); Rampart(new(x - 8.8f, z + 2.6f), new(x - 8.8f, z + 5.4f), 3); Rampart(new(x - 8.8f, z - 5.4f), new(x - 8.8f, z - 4), 3);
        // A drawing table for the mason, and braziers along the carpet.
        float tx = x - 3.1f, tz = z + 3; S("wood").Box(V(tx - .7f, .78f, tz - .4f), V(tx + .7f, .88f, tz + .4f)); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) S("wood").Box(V(tx + a * .6f - .05f, 0, tz + b * .32f - .05f), V(tx + a * .6f + .05f, .8f, tz + b * .32f + .05f)); S("linen").Box(V(tx - .5f, .88f, tz - .28f), V(tx + .45f, .9f, tz + .28f)); S("brass").Box(V(tx + .5f, .88f, tz), V(tx + .6f, 1.1f, tz + .1f)); Block(tx - .5f, tz - .3f, tx + .5f, tz + .3f);
        foreach (int s in new[] { -1, 1 }) foreach (float q in new[] { -7.4f, -1.2f }) { S("iron").Tube(8, (V(x + s * 1.9f, 0, z + q), .2f, .2f), (V(x + s * 1.9f, 1, z + q), .05f, .05f), (V(x + s * 1.9f, 1.2f, z + q), .24f, .24f)); S("coals").Blob(V(x + s * 1.9f, 1.22f, z + q), V(.2f, .12f, .2f), 8, .3f, 3); Lamps.Add(new Lamp { Pos = V(x + s * 1.9f, 1.7f, z + q), Col = Palette.Ember * 1.6f, Range = 6, Flicker = .3f }); }
    });
    /// 0 high walls, 1 houses at the crossroads, 2 the school, 3 lamps on the roads, 4 the house of healing.
    public void Work(int id)
    {
        float x = Palace.x, z = Palace.y; if (id == 0) Raise("High walls", () => { foreach (int s in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 }) Spire(x + s * 8.9f, z + q * 5.5f, 1.35f, -1, 8.6f); foreach (int s in new[] { -1, 1 }) { Rampart(new(x + s * 4, z - 8.8f), new(x + s * 8.8f, z - 5.4f), 4.6f); Rampart(new(x + s * 8.8f, z + 5.4f), new(x + s * 6.4f, z + 9.6f), 4.6f); } Rampart(new(x + 8.8f, z - 5.4f), new(x + 8.8f, z + 5.4f), 4.6f); });
        if (id == 1) Raise("New houses", () => { House(32, 22.6f, 3.8f, 3.4f); House(24, 23, 3.8f, 3.4f); House(32.6f, 32.6f, 4, 3.4f); });
        if (id == 2) Raise("School", () => { House(Ruins.x + 1.9f, Ruins.y + 1.8f, 4.6f, 3.6f); S("brass").Tube(10, (V(Ruins.x + 1.2f, 1.4f, Ruins.y + 1.4f), .24f, .24f), (V(Ruins.x + 1.2f, 1.7f, Ruins.y + 1.4f), .12f, .12f)); S("wood").Box(V(Ruins.x + 1.14f, 0, Ruins.y + 1.7f), V(Ruins.x + 1.26f, 2, Ruins.y + 1.82f)).Box(V(Ruins.x + 1.14f, 1.9f, Ruins.y + 1.2f), V(Ruins.x + 1.26f, 2, Ruins.y + 1.8f)); });
        if (id == 3) Raise("Road lamps", () => { foreach (var (a, b) in new[] { (Village, Cross), (Cross, Pond), (Pond, Palace), (Cross, Ruins), (Palace, Marsh), (Cross, Grove) }) { var d = (b - a).normalized; for (float s = 7; s < (b - a).magnitude - 6; s += 6.5f) { var p = a + d * s + new Vector2(-d.y, d.x) * 1.9f; if (!Solid(p.x, p.y)) LampPost(p.x, p.y); } } });
        if (id == 4) Raise("House of healing", () => { House(Garden.x + 1.9f, Garden.y + 2.2f, 4.4f, 3.4f); S("linen").Box(V(Garden.x + 3.4f, 2.2f, Garden.y + 2.02f), V(Garden.x + 4.8f, 3.1f, Garden.y + 2.1f)); S("red").Box(V(Garden.x + 4, 2.3f, Garden.y + 1.98f), V(Garden.x + 4.2f, 3, Garden.y + 2.03f)).Box(V(Garden.x + 3.75f, 2.55f, Garden.y + 1.98f), V(Garden.x + 4.45f, 2.75f, Garden.y + 2.03f)); });
    }
}
