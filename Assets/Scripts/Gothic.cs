using System;
using UnityEngine;

/// Pointed windows, buttresses, pinnacles and ribs: the parts that make the castle look like a cathedral somebody decided to live in.
/// A wall is described by a function that turns (along, up, out from the wall) into a place in the world.
public partial class World
{
    void Bar(string m, Vector3 a, Vector3 b, Vector3 out_, float d0, float d1, float t) { var y = Vector3.Cross((b - a).normalized, out_) * t; S(m).Hex(a + out_ * d0 - y, a + out_ * d1 - y, a + out_ * d1 + y, a + out_ * d0 + y, b + out_ * d0 - y, b + out_ * d1 - y, b + out_ * d1 + y, b + out_ * d0 + y); }
    void Pinnacle(float x, float y, float z, float s)
    {
        S("pale").Box(V(x - .26f * s, y, z - .26f * s), V(x + .26f * s, y + 1.1f * s, z + .26f * s)).Box(V(x - .34f * s, y + 1.1f * s, z - .34f * s), V(x + .34f * s, y + 1.24f * s, z + .34f * s)).Tube(4, (V(x, y + 1.24f * s, z), .36f * s, .36f * s), (V(x, y + 3.1f * s, z), .03f, .03f));
        for (int i = 0; i < 3; i++) for (int k = 0; k < 4; k++) { float a = k * Mathf.PI / 2, h = y + (1.55f + i * .45f) * s, r = (.32f - i * .085f) * s; S("pale").Mid(V(x + Mathf.Cos(a) * r, h, z + Mathf.Sin(a) * r), V(.1f, .1f, .1f) * s); } S("brass").Blob(V(x, y + 3.15f * s, z), V(.07f, .12f, .07f) * s, 7);
    }
    /// A pointed window: stone frame, lead, and glass that is lit from inside.
    void Lancet(Func<float, float, float, Vector3> W, float u, float y0, float w, float h, int seed = 0)
    {
        var o = (W(0, 0, 1) - W(0, 0, 0)).normalized; float half = w / 2, spring = y0 + h - w * .866f; string[] stained = { "window", "window", "ruby", "window", "azure", "window", "amber" }; string Glass(int n) => stained[(n * 5 + seed * 3) % 7];
        int rows = Mathf.Max(2, Mathf.RoundToInt((spring - y0) / .62f)); for (int r = 0; r < rows; r++) { float a = Mathf.Lerp(y0, spring, r / (float)rows), b = Mathf.Lerp(y0, spring, (r + 1f) / rows); for (int s = 0; s < 2; s++) S(Glass(r * 2 + s)).Face(W(u - half + s * half, a, .03f), W(u + s * half, a, .03f), W(u + s * half, b, .03f), W(u - half + s * half, b, .03f), 0, true); if (r > 0) Bar("iron", W(u - half, a, 0), W(u + half, a, 0), o, .02f, .07f, .022f); }
        const int n = 6; for (int i = 0; i < n; i++)
        {
            float q0 = i * Mathf.PI / 3 / n, q1 = (i + 1) * Mathf.PI / 3 / n, x0 = -half + w * Mathf.Cos(q0), x1 = -half + w * Mathf.Cos(q1), a = spring + w * Mathf.Sin(q0), b = spring + w * Mathf.Sin(q1); S(i < 2 ? "amber" : i < 4 ? "ruby" : "azure").Face(W(u - x0, a, .03f), W(u + x0, a, .03f), W(u + x1, b, .03f), W(u - x1, b, .03f), 0, true);
            foreach (int s in new[] { -1, 1 }) Bar("pale", W(u + s * x0, a, 0), W(u + s * x1, b, 0), o, -.04f, .2f, .09f);
        }
        foreach (int s in new[] { -1, 1 }) Bar("pale", W(u + s * half, y0, 0), W(u + s * half, spring, 0), o, -.04f, .2f, .09f); Bar("pale", W(u, y0, 0), W(u, spring + w * .5f, 0), o, 0, .12f, .045f); Bar("pale", W(u - half - .2f, y0 - .06f, 0), W(u + half + .2f, y0 - .06f, 0), o, -.04f, .3f, .09f);
    }
    /// A stepped pier against a wall, with a pinnacle on it.
    void Buttress(Func<float, float, float, Vector3> W, float u, float h, float deep = 1)
    {
        void Step(string m, float a, float y0, float y1, float d) => S(m).Hex(W(u - a, y0, 0), W(u + a, y0, 0), W(u + a, y0, d), W(u - a, y0, d), W(u - a, y1, 0), W(u + a, y1, 0), W(u + a, y1, d), W(u - a, y1, d));
        void Cap(float a, float y, float d0, float d1) => S("pale").Hex(W(u - a, y, 0), W(u + a, y, 0), W(u + a, y, d0 + .06f), W(u - a, y, d0 + .06f), W(u - a, y + .55f, 0), W(u + a, y + .55f, 0), W(u + a, y + .55f, d1), W(u - a, y + .55f, d1));
        Step("stone", .48f, -1, .7f, deep + .12f); Step("keep", .38f, .6f, h * .45f, deep); Cap(.44f, h * .45f, deep, deep * .66f); Step("keep", .34f, h * .45f, h * .82f, deep * .66f); Cap(.4f, h * .82f, deep * .66f, deep * .36f); Step("keep", .3f, h * .82f, h + .3f, deep * .4f); var top = W(u, h + .3f, deep * .22f); Pinnacle(top.x, top.y, top.z, Mathf.Clamp(h / 9, .55f, 1.1f));
    }
    /// Half a pointed arch in the air, from a wall to a pier.
    void Flyer(Vector3 high, Vector3 low)
    {
        var flat = low - high; flat.y = 0; var along = flat.normalized; var side = Vector3.Cross(Vector3.up, along); Vector3 At(float k) => new(Mathf.Lerp(low.x, high.x, k), Mathf.Lerp(low.y, high.y, Mathf.Sin(k * Mathf.PI / 2)), Mathf.Lerp(low.z, high.z, k)); Vector3 Top(float k) => new(Mathf.Lerp(low.x, high.x, k), Mathf.Lerp(low.y + 1.1f, high.y + .75f, k), Mathf.Lerp(low.z, high.z, k));
        for (int i = 0; i < 9; i++) { float a = i / 9f, b = (i + 1) / 9f; var w = side * .2f; S("pale").Hex(At(a) - w, At(a) + w, At(b) + w, At(b) - w, Top(a) - w, Top(a) + w, Top(b) + w, Top(b) - w); }
    }
    /// A stone rib over a room: up from one column, to a point, and down to the other.
    void Rib(Vector3 a, Vector3 b, float rise, float t)
    {
        var mid = (a + b) / 2; Vector3 P(float k) { float s = Mathf.Abs(k * 2 - 1), h = Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow(.2f + .8f * s, 2))) / .98f; return Vector3.Lerp(a, b, k) + Vector3.up * rise * h * (s > .999f ? 0 : 1); }
        var flat = Vector3.Cross(Vector3.up, (b - a).normalized); for (int i = 0; i < 16; i++) Bar("pale", P(i / 16f), P((i + 1) / 16f), flat, -t, t, t * 1.2f);
    }
}
