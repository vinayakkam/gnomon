using System.Collections.Generic;
using UnityEngine;

/// The palace at the end of the story, and the kingdom round it. It stands a long way from the valley and is only built for the last scene.
/// The nave runs along z: the door is at -42, the steps begin at 26, and the throne stands on top of them.
public partial class World
{
    public static bool Grand; public const float Dais = 2.4f; public static Vector3 G(float x, float y, float z) => new(1000 + x, y, z); public Throng People; Transform wheel;
    public static float Stair(float z) => Mathf.Clamp(Mathf.Floor((z - 26) / .7f) + 1, 0, 12) * .2f;
    void NoShade(GameObject g) { foreach (var r in g.GetComponentsInChildren<MeshRenderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }

    public void BuildGrand()
    {
        if (Grand) return; Grand = true;
        // ---------- the shell: walls, glass and roof. It throws no shadow, so the evening comes right in. ----------
        NoShade(Raise("Grand shell", () =>
        {
            foreach (int s in new[] { -1, 1 })
            {
                S("keep").Box(G(Mathf.Min(s * 15, s * 16.2f), -1, -42), G(Mathf.Max(s * 15, s * 16.2f), 17, 45)); S("stone").Box(G(Mathf.Min(s * 14.8f, s * 16.6f), -1, -42), G(Mathf.Max(s * 14.8f, s * 16.6f), 1.1f, 45)); S("pale").Box(G(Mathf.Min(s * 14.7f, s * 16.6f), 16.4f, -42), G(Mathf.Max(s * 14.7f, s * 16.6f), 17.1f, 45));
                for (int i = 0; i < 9; i++) { float z = -35.5f + i * 8.5f; foreach (int f in new[] { -1, 1 }) { Vector3 W(float u, float y, float d) => G(s * (15.6f + f * (.6f + d)), y, z + u); Lancet(W, 0, 3, 3.4f, 11.6f, i); foreach (int q in new[] { -1, 1 }) Lancet(W, q * 2.55f, 3, 1.1f, 7.6f, i + 3); } Vector3 O(float u, float y, float d) => G(s * (16.2f + d), y, z + 4.25f + u); if (i < 8) Buttress(O, 0, 15, 2.4f); }
                S("slate").Hex(G(s * 17, 16.6f, -42.6f), G(0, 31, -42.6f), G(0, 31, 45.6f), G(s * 17, 16.6f, 45.6f), G(s * 17, 17.3f, -42.6f), G(0, 31.8f, -42.6f), G(0, 31.8f, 45.6f), G(s * 17, 17.3f, 45.6f));
                // The front, each side of the door, and its gable.
                S("keep").Box(G(Mathf.Min(s * 4.6f, s * 16.2f), -1, -43.2f), G(Mathf.Max(s * 4.6f, s * 16.2f), 17, -42)); foreach (float z in new[] { -43.2f, 44 }) S("keep").Hex(G(s * 16.2f, 17, z), G(0, 17, z), G(0, 17, z + 1.2f), G(s * 16.2f, 17, z + 1.2f), G(s * 16, 17.1f, z), G(0, 31, z), G(0, 31, z + 1.2f), G(s * 16, 17.1f, z + 1.2f)); Bar("pale", G(s * 17, 16.9f, -43.2f), G(0, 31.6f, -43.2f), Vector3.back, 0, .5f, .4f);
                const int n = 12; for (int k = 0; k < 3; k++) { float w = 9.2f + k * 1.1f, sp = 4.4f; for (int i = 0; i < n; i++) { Vector3 P(float a, float d) => G(s * (-w / 2 + w * Mathf.Cos(a)), sp + w * Mathf.Sin(a), -43.2f - d); float a0 = i * Mathf.PI / 3 / n, a1 = (i + 1) * Mathf.PI / 3 / n; Bar(k == 1 ? "brass" : "pale", P(a0, 0), P(a1, 0), Vector3.back, -.2f, .3f + k * .35f, .3f); if (k > 0) continue; Vector3 A = P(a0, 0), B = P(a1, 0), C = V(1000 + s * 4.7f, A.y, A.z), D = V(1000 + s * 4.7f, B.y, B.z), back = Vector3.forward * 1.2f; S("keep").Hex(A, C, C + back, A + back, B, D, D + back, B + back); } S(k == 1 ? "brass" : "pale").Tube(8, (G(s * w / 2, 0, -43.6f - k * .3f), .34f, .34f), (G(s * w / 2, 4.5f, -43.6f - k * .3f), .3f, .3f)); }
                Vector3 F(float u, float y, float d) => G(u, y, -43.2f - d); Lancet(F, s * 8, 2.6f, 3, 11, 2); Lancet(F, s * 12.4f, 2.6f, 2.4f, 9.4f, 4); Lancet(F, s * 3.4f, 18.4f, 2, 6.4f, 5);
            }
            S("keep").Box(G(-4.7f, 12.2f, -43.2f), G(4.7f, 17, -42)); { Vector3 F(float u, float y, float d) => G(u, y, -43.2f - d); Lancet(F, 0, 18.4f, 3, 9.4f, 1); }
            S("keep").Box(G(-16, -1, 44), G(16, 17, 45.2f)); S("brass").Box(G(-.15f, 31.7f, -42.6f), G(.15f, 32.1f, 45.6f));
            // The rose window over the throne.
            string[] stain = { "ruby", "amber", "azure", "window" }; Vector3 Q(float a, float r, float z = 43.9f) => G(Mathf.Sin(a) * r, 19.5f + Mathf.Cos(a) * r, z); float[] ring = { 0, 1.6f, 3.6f, 5.8f, 7.4f }; const int m = 24;
            for (int r = 0; r < 4; r++) for (int i = 0; i < m; i++) { float a = i * Mathf.PI * 2 / m, b = (i + 1) * Mathf.PI * 2 / m; S(stain[(i / (r == 1 ? 2 : 1) + r) % (r == 3 ? 2 : 4)]).Face(Q(a, ring[r]), Q(b, ring[r]), Q(b, ring[r + 1]), Q(a, ring[r + 1]), 0, true); Bar("pale", Q(a, ring[r + 1], 43.8f), Q(b, ring[r + 1], 43.8f), Vector3.back, -.1f, .16f, r == 3 ? .3f : .1f); if (i % 2 == 0 && r > 0) Bar("pale", Q(a, ring[r], 43.8f), Q(a, ring[r + 1], 43.8f), Vector3.back, -.1f, .1f, .06f); }
            // Stars, painted on the ceiling by somebody with a very long ladder.
            for (int i = 0; i < 260; i++) { float x = R(-14, 14), z = R(-41, 43), y = 31 - Mathf.Abs(x) * .847f - .35f; S("glass").Blob(G(x, y, z), Vector3.one * R(.05f, .11f), 5); }
        }));
        // ---------- inside ----------
        NoShade(Raise("Grand hall", () =>
        {
            S("slab").Face(G(-15, .03f, -43), G(15, .03f, -43), G(15, .03f, 44), G(-15, .03f, 44)); for (float x = -13.5f; x < 14; x += 3) for (float z = -41; z < 25; z += 3) S("pale").Face(G(x, .036f, z - .95f), G(x + .95f, .036f, z), G(x, .036f, z + .95f), G(x - .95f, .036f, z));
            S("brass").Face(G(-2.25f, .045f, -110), G(2.25f, .045f, -110), G(2.25f, .045f, 26), G(-2.25f, .045f, 26)); S("red").Face(G(-2, .052f, -110), G(2, .052f, -110), G(2, .052f, 26), G(-2, .052f, 26));
            for (int i = 0; i < 12; i++) { float z = 26 + i * .7f, w = 11.5f - i * .32f, y = (i + 1) * .2f; S("keep").Box(G(-w, 0, z), G(w, y - .02f, 44)); S("slab").Box(G(-w, y - .03f, z), G(w, y, 44)); S("brass").Box(G(-w - .02f, y - .05f, z - .03f), G(w + .02f, y + .01f, z + .04f)); S("red").Box(G(-2, y - .2f, z - .02f), G(2, y + .02f, z + .7f)); } S("red").Box(G(-2, Dais, 34), G(2, Dais + .025f, 36.6f));
            for (int i = 0; i < 8; i++)
            {
                float z = -39.5f + i * 8.5f; foreach (int s in new[] { -1, 1 })
                {
                    float x = s * 9.4f; S("pale").Tube(8, (G(x, 0, z), 1.25f, 1.25f), (G(x, 1, z), 1.2f, 1.2f), (G(x, 1.25f, z), .72f, .72f), (G(x, 14, z), .68f, .68f), (G(x, 15.2f, z), 1.25f, 1.25f), (G(x, 15.8f, z), 1.3f, 1.3f)); S("brass").Tube(12, (G(x, 1.2f, z), .92f, .92f), (G(x, 1.45f, z), .92f, .92f)).Tube(12, (G(x, 13.8f, z), .9f, .9f), (G(x, 14.05f, z), .9f, .9f)); for (int q = 0; q < 4; q++) { float a = q * Mathf.PI / 2 + Mathf.PI / 4; S("pale").Tube(8, (G(x + Mathf.Cos(a) * .72f, 1, z + Mathf.Sin(a) * .72f), .24f, .24f), (G(x + Mathf.Cos(a) * .72f, 14.6f, z + Mathf.Sin(a) * .72f), .24f, .24f)); }
                    // A long banner on every column, red and blue by turns, with a gold wheel on it.
                    string cloth = (i + (s > 0 ? 1 : 0)) % 2 == 0 ? "red" : "blue"; float f = z - 1.02f; S("brass").Tube(6, (G(x - 1.3f, 12.9f, f), .06f, .06f), (G(x + 1.3f, 12.9f, f), .06f, .06f)); S(cloth).Hex(G(x - 1.05f, 6.6f, f - .03f), G(x + 1.05f, 6.6f, f - .03f), G(x + 1.05f, 6.6f, f + .03f), G(x - 1.05f, 6.6f, f + .03f), G(x - 1.05f, 12.9f, f - .03f), G(x + 1.05f, 12.9f, f - .03f), G(x + 1.05f, 12.9f, f + .03f), G(x - 1.05f, 12.9f, f + .03f)).Hex(G(x - 1.05f, 6.6f, f - .03f), G(x, 5.4f, f - .03f), G(x, 5.4f, f + .03f), G(x - 1.05f, 6.6f, f + .03f), G(x - .1f, 6.6f, f - .03f), G(x, 6.6f, f - .03f), G(x, 6.6f, f + .03f), G(x - .1f, 6.6f, f + .03f)).Hex(G(x, 5.4f, f - .03f), G(x + 1.05f, 6.6f, f - .03f), G(x + 1.05f, 6.6f, f + .03f), G(x, 5.4f, f + .03f), G(x, 6.6f, f - .03f), G(x + .1f, 6.6f, f - .03f), G(x + .1f, 6.6f, f + .03f), G(x, 6.6f, f + .03f)); Gear(G(x, 10, f - .06f), Quaternion.Euler(90, 0, 0), .62f, .03f);
                    Rib(G(x, 15.8f, z), G(s * 15, 15.8f, z), 1.8f, .2f); if (i < 7) { Rib(G(x, 15.8f, z), G(x, 15.8f, z + 8.5f), 3, .22f); Rib(G(x, 15.8f, z), G(-x, 15.8f, z + 8.5f), 10.4f, .16f); }
                }
                Rib(G(-9.4f, 15.8f, z), G(9.4f, 15.8f, z), 10.4f, .32f);
                // Wheels of candles.
                if (i == 7) continue; float cz = z + 4.25f; S("iron").Tube(4, (G(0, 13.4f, cz), .05f, .05f), (G(0, 26, cz), .05f, .05f)); for (int k = 0; k < 20; k++) { float a = k * Mathf.PI / 10, b = a + Mathf.PI / 10; Vector3 P(float q, float r, float y) => G(Mathf.Cos(q) * r, y, cz + Mathf.Sin(q) * r); S("brass").Tube(5, (P(a, 2.3f, 11.6f), .11f, .11f), (P(b, 2.3f, 11.6f), .11f, .11f)); if (k % 5 == 0) S("iron").Tube(4, (P(a, 2.3f, 11.6f), .04f, .04f), (G(0, 13.6f, cz), .04f, .04f)); S("linen").Tube(6, (P(a, 2.3f, 11.7f), .07f, .07f), (P(a, 2.3f, 12.1f), .06f, .06f)); S("flame").Blob(P(a, 2.3f, 12.24f), V(.06f, .14f, .06f), 6); } Lamps.Add(new Lamp { Pos = G(0, 10.6f, cz), Col = Palette.GoldLight * 1.1f, Range = 16, Flicker = .06f });
            }
        }));
        Raise("Grand throne", () =>
        {
            // Everything is measured from where the ruler sits.
            const float z0 = 37.4f; Vector3 T(float x, float y, float z) => G(x, Dais + y, z0 + z); void B(string m, float x0, float y0, float a, float x1, float y1, float b) => S(m).Box(T(x0, y0, a), T(x1, y1, b));
             B("keep", -.78f, 0, -.35f, .78f, .34f, 1.1f); B("brass", -.8f, .28f, -.39f, .8f, .36f, -.3f); B("red", -.66f, .34f, -.36f, .66f, .48f, .8f);
            foreach (int s in new[] { -1, 1 })
            {
                B("brass", s * .74f - .13f, .78f, -.46f, s * .74f + .13f, .88f, .8f); B("red", s * .74f - .09f, .88f, -.3f, s * .74f + .09f, .92f, .75f); B("keep", s * .74f - .1f, .1f, -.4f, s * .74f + .1f, .78f, -.18f); S("glass").Blob(T(s * .74f, .84f, -.52f), V(.1f, .1f, .07f), 9);
                // Two stone hounds, asleep at its feet, and two tall lights.
                S("pale").Blob(T(s * 2.1f, .5f, -.2f), V(.42f, .36f, .85f), 12).Blob(T(s * 2.1f, .5f, -1.1f), V(.3f, .26f, .34f), 10).Blob(T(s * 2.1f, .38f, -1.45f), V(.15f, .13f, .22f), 8); foreach (int q in new[] { -1, 1 }) { S("pale").Tube(4, (T(s * 2.1f + q * .19f, .66f, -1.0f), .1f, .06f), (T(s * 2.1f + q * .27f, .98f, -.94f), .01f, .01f)).Blob(T(s * 2.1f + q * .24f, .13f, -1.3f), V(.13f, .13f, .42f), 8).Blob(T(s * 2.1f + q * .34f, .26f, .35f), V(.18f, .26f, .32f), 9); } B("brass", s * 2.1f - .33f, .42f, -.92f, s * 2.1f + .33f, .56f, -.82f); for (int k = 0; k < 2; k++) { float x = s * (4.4f + k * 3), h = 3.4f - k * .6f; S("brass").Tube(10, (T(x, 0, 0), .5f, .5f), (T(x, .2f, 0), .16f, .16f), (T(x, h, 0), .1f, .1f), (T(x, h + .3f, 0), .55f, .55f), (T(x, h + .42f, 0), .55f, .55f)); for (int q = 0; q < 5; q++) S("flame").Tube(6, (T(x + Mathf.Cos(q * 1.257f) * .28f, h + .4f, Mathf.Sin(q * 1.257f) * .28f), .13f, .13f), (T(x + Mathf.Cos(q * 1.257f) * .2f, h + 1 + q % 2 * .3f, Mathf.Sin(q * 1.257f) * .2f), .01f, .01f)); Lamps.Add(new Lamp { Pos = T(x, h + 1.2f, -.6f), Col = Palette.Ember * .8f, Range = 8, Flicker = .2f }); }
                for (int k = 0; k < 2; k++) { float x = 1000 + s * (1.42f + k * .85f), h = 4.6f - k * 1.5f, z = z0 + 1.15f + k * .35f; S("keep").Tube(8, (V(x, Dais, z), .34f, .34f), (V(x, Dais + .4f, z), .3f, .3f), (V(x, Dais + .5f, z), .2f, .2f), (V(x, Dais + h, z), .18f, .18f)); foreach (float y in new[] { .55f, h * .5f, h }) S("brass").Tube(8, (V(x, Dais + y - .07f, z), .25f, .25f), (V(x, Dais + y + .07f, z), .25f, .25f)); S("slate").Tube(8, (V(x, Dais + h + .05f, z), .27f, .27f), (V(x, Dais + h + 1.9f, z), .02f, .02f)); S("glass").Blob(V(x, Dais + h + 2, z), V(.09f, .12f, .09f), 8); } Gear(T(s * 4.2f, 3.4f, 3.2f), Quaternion.Euler(90, 0, 0), 2.1f, .14f);
                for (int k = 0; k < 14; k++) S(k % 7 == 6 ? "blue" : "red").Tube(6, (T(s * (4.6f + k * .42f), 0, 5.2f + k % 2 * .14f), .27f, .27f), (T(s * (4.6f + k * .42f), 9.5f, 5.2f + k % 2 * .14f), .22f, .22f)); S("brass").Tube(8, (T(s * 4.2f, 9.6f, 5.2f), .12f, .12f), (T(s * 10.4f, 9.6f, 5.2f), .12f, .12f));
            }
            // The back of it: as tall as a house, velvet inside gold.
            (float w, float y)[] back = { (.74f, .4f), (.9f, 3), (.95f, 4.4f), (.78f, 5.8f), (.42f, 6.9f), (.03f, 7.8f) }; for (int i = 0; i < 5; i++) { var (w0, y0) = back[i]; var (w1, y1) = back[i + 1]; S("brass").Hex(T(-w0 - .2f, y0, .84f), T(w0 + .2f, y0, .84f), T(w0 + .2f, y0, 1.4f), T(-w0 - .2f, y0, 1.4f), T(-w1 - .2f, y1, .84f), T(w1 + .2f, y1, .84f), T(w1 + .2f, y1, 1.4f), T(-w1 - .2f, y1, 1.4f)); if (i < 4) S("red").Hex(T(-w0 + .06f, y0, .76f), T(w0 - .06f, y0, .76f), T(w0 - .06f, y0, .9f), T(-w0 + .06f, y0, .9f), T(-w1 + .06f, y1, .76f), T(w1 - .06f, y1, .76f), T(w1 - .06f, y1, .9f), T(-w1 + .06f, y1, .9f)); }
            for (int i = 0; i < 24; i++) S("brass").Blob(T((i % 3 - 1) * .42f, 2.9f + i / 3 * .44f, .75f), V(.05f, .05f, .035f), 6); S("glass").Blob(T(0, 6.7f, .74f), V(.2f, .3f, .1f), 12);
            // A sunrise behind it, half night and half noon.
            for (int i = -8; i <= 8; i++) { float a = i * .2f, len = i % 2 == 0 ? 7.6f : 5.7f; Vector3 P(float r, float o) => T(Mathf.Sin(a) * r + Mathf.Cos(a) * o, 3.6f + Mathf.Cos(a) * r - Mathf.Sin(a) * o, 2.4f); var d = Vector3.forward * .16f; float w = i % 2 == 0 ? .34f : .24f; S(i % 2 == 0 ? "brass" : "slate").Hex(P(2.4f, -w * .6f) - d, P(2.4f, w * .6f) - d, P(2.4f, w * .6f) + d, P(2.4f, -w * .6f) + d, P(len * .7f, -w) - d, P(len * .7f, w) - d, P(len * .7f, w) + d, P(len * .7f, -w) + d).Hex(P(len * .7f, -w) - d, P(len * .7f, w) - d, P(len * .7f, w) + d, P(len * .7f, -w) + d, P(len, -.02f) - d, P(len, .02f) - d, P(len, .02f) + d, P(len, -.02f) + d); if (i % 2 == 0) S("glass").Blob(P(len + .1f, 0), V(.13f, .13f, .13f), 8); } Gear(T(0, 3.9f, 2.8f), Quaternion.Euler(90, 0, 0), 3.3f, .16f);
            Lamps.Add(new Lamp { Pos = T(0, 3.2f, -3), Col = new Color(1, .85f, .62f) * .8f, Range = 10 });
        });
        // ---------- the palace from outside ----------
        Raise("Grand palace", () =>
        {
            S("slab").Face(G(-62, .02f, -74), G(62, .02f, -74), G(62, .02f, 62), G(-62, .02f, 62));
            foreach (int s in new[] { -1, 1 })
            {
                void Wing(float x0, float x1, float z0, float z1, float h) { float a = Mathf.Min(s * x0, s * x1), b = Mathf.Max(s * x0, s * x1), mx = (a + b) / 2; S("keep").Box(G(a, -1, z0), G(b, h, z1)); S("stone").Box(G(a - .3f, -1, z0 - .3f), G(b + .3f, 1.4f, z1 + .3f)); S("pale").Box(G(a - .3f, h, z0 - .3f), G(b + .3f, h + .5f, z1 + .3f)); foreach (int q in new[] { -1, 1 }) S("slate").Hex(G(mx + q * (b - a + .6f) / 2, h + .4f, z0 - .4f), G(mx, h + 7, z0 - .4f), G(mx, h + 7, z1 + .4f), G(mx + q * (b - a + .6f) / 2, h + .4f, z1 + .4f), G(mx + q * (b - a + .6f) / 2, h + .9f, z0 - .4f), G(mx, h + 7.6f, z0 - .4f), G(mx, h + 7.6f, z1 + .4f), G(mx + q * (b - a + .6f) / 2, h + .9f, z1 + .4f)); foreach (float z in new[] { z0, z1 - .4f }) S("keep").Hex(G(a, h, z), G(b, h, z), G(b, h, z + .4f), G(a, h, z + .4f), G(mx - .05f, h + 7, z), G(mx + .05f, h + 7, z), G(mx + .05f, h + 7, z + .4f), G(mx - .05f, h + 7, z + .4f)); Vector3 F(float u, float y, float d) => G(mx + u, y, z0 - d); int n = Mathf.FloorToInt((b - a) / 3.6f); for (int i = 0; i < n; i++) Lancet(F, (i - (n - 1) / 2f) * 3.6f, 2.6f, 1.7f, h - 4.6f, i); Vector3 E(float u, float y, float d) => G(s * (x1 + d), y, u); for (float z = z0 + 3; z < z1 - 2; z += 5) Lancet(E, z, 2.6f, 1.7f, h - 4.6f, (int)z & 7); }
                Wing(18, 34, -34, 34, 12); Wing(34, 50, -24, 24, 9);
                Spire(1000 + s * 18.5f, -44, 3.6f, -1, 37, false); Spire(1000 + s * 35, -35, 2.8f, -1, 24, false); Spire(1000 + s * 51, -25, 2.6f, -1, 20, false); Spire(1000 + s * 51, 25, 2.6f, -1, 22, false); Spire(1000 + s * 35, 35, 3, -1, 30, false); Spire(1000 + s * 17, 47, 4, -1, 46, false); Spire(1000 + s * 9, -44.5f, 1.3f, 17, 27, false);
            }
            Spire(1000, 56, 7, -1, 58, false); Spire(1008.5f, 56, 1.9f, 30, 62, false); Spire(991.5f, 56, 1.9f, 30, 62, false);
            // The wall round it, eight towers, and a gate that is never shut.
            var ring = new List<Vector2>(); for (int i = 0; i < 8; i++) { float a = (i + .5f) * Mathf.PI / 4; ring.Add(new(1000 + Mathf.Sin(a) * 92, 4 + Mathf.Cos(a) * 92)); } for (int i = 0; i < 8; i++) { var a = ring[i]; var b = ring[(i + 1) % 8]; Spire(a.x, a.y, 3.2f, -1, 15, false); if (i == 3) { var mid = (a + b) / 2; Rampart(a, mid + new Vector2(6, 0), 8); Rampart(mid - new Vector2(6, 0), b, 8); foreach (int s in new[] { -1, 1 }) Spire(mid.x + s * 7.5f, mid.y, 2.6f, -1, 17, false); } else Rampart(a, b, 8); }
        });
        // ---------- the kingdom ----------
        NoShade(Raise("Grand land", () =>
        {
            const int n = 96; float[] rings = { 0, 60, 120, 180, 230, 270, 310, 350, 395, 445, 500, 560, 630, 710, 800 }; float Lie(float x, float z) { float d = new Vector2(x, z).magnitude; return Step(230, 380, d) * N(x, z, .012f, 4) * 16 + Step(380, 640, d) * (20 + 150 * Mathf.Pow(N(x, z, .0075f, 9), 1.5f)) - 2.5f * (1 - Step(5, 13, Mathf.Abs(River(z) - x))); } Vector3 L(int r, int i) { float a = i * Mathf.PI * 2 / n, x = Mathf.Sin(a) * rings[r], z = Mathf.Cos(a) * rings[r]; return G(x, Lie(x, z) - .06f, z); }
            for (int r = 0; r < rings.Length - 1; r++) for (int i = 0; i < n; i++) { Vector3 a = L(r, i), b = L(r, i + 1), c = L(r + 1, i + 1), d = L(r + 1, i); float h = (a.y + c.y) / 2; string m = h > 74 ? "linen" : h > 40 ? "rock" : "meadow"; var s = S(m); float k = R(.86f, 1.12f); s.Col = m == "meadow" ? new Color(k, k * R(.94f, 1.05f), k * .9f, 0) : new Color(k, k, k, 0); s.Face(a, b, c, d); s.Col = Color.white; }
            // Fields, in strips.
            for (int i = 0; i < 150; i++) { float a = R(0, 6.283f), r = R(238, 345), x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r, w = R(9, 17), d = R(12, 26), t = a + R(-.2f, .2f); if (Mathf.Abs(River(z) - x) < 26) continue; Vector3 P(float u, float v, float up = .5f) { float X = x + Mathf.Cos(t) * u + Mathf.Sin(t) * v, Z = z - Mathf.Sin(t) * u + Mathf.Cos(t) * v; return G(X, Lie(X, Z) + up, Z); } var s = S("meadow"); s.Col = (i % 4) switch { 0 => new Color(2.1f, 1.35f, .9f, 0), 1 => new Color(.75f, .95f, .7f, 0), 2 => new Color(1.5f, 1.25f, .8f, 0), _ => new Color(1.1f, 1.3f, .8f, 0) }; for (int k = 0; k < 4; k++) s.Face(P(-w, -d + k * d / 2), P(w, -d + k * d / 2), P(w, -d + (k + 1) * d / 2), P(-w, -d + (k + 1) * d / 2)); s.Col = Color.white; }
            for (float z = -640; z < 640; z += 10) S("river").Face(G(River(z) - 9, -.5f, z), G(River(z) + 9, -.5f, z), G(River(z + 10) + 9, -.5f, z + 10), G(River(z + 10) - 9, -.5f, z + 10));
            S("street").Face(G(-7, .03f, -330), G(7, .03f, -330), G(7, .03f, -72), G(-7, .03f, -72)); for (int i = 0; i < 48; i++) { float a = i * Mathf.PI / 24, b = a + Mathf.PI / 24; foreach (float r in new[] { 104f, 142, 182, 222 }) S("street").Face(G(Mathf.Sin(a) * r, .02f, Mathf.Cos(a) * r), G(Mathf.Sin(b) * r, .02f, Mathf.Cos(b) * r), G(Mathf.Sin(b) * (r + 6), .02f, Mathf.Cos(b) * (r + 6)), G(Mathf.Sin(a) * (r + 6), .02f, Mathf.Cos(a) * (r + 6))); }
            // Woods.
            for (int i = 0; i < 900; i++) { float a = R(0, 6.283f), r = R(248, 520), x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r; if (N(x, z, .02f, 7) < .5f || Mathf.Abs(River(z) - x) < 16) continue; float y = Lie(x, z), h = R(5, 11); var s = S("pine"); float k = R(.7f, 1.25f); s.Col = new Color(k, k, k, 0); s.Tube(6, (G(x, y - 1, z), h * .3f, h * .3f), (G(x, y + h * .4f, z), h * .16f, h * .16f), (G(x, y + h * .4f, z), h * .23f, h * .23f), (G(x, y + h, z), .05f, .05f)); s.Col = Color.white; }
        }));
        Raise("Grand city", () =>
        {
            void Home(float x, float z, float w, float d, float h, float t)
            {
                Vector3 P(float u, float y, float v) => G(x + Mathf.Cos(t) * u + Mathf.Sin(t) * v, y, z - Mathf.Sin(t) * u + Mathf.Cos(t) * v); void Block_(string m, float a, float y0, float b, float y1) => S(m).Hex(P(-a, y0, -b), P(a, y0, -b), P(a, y0, b), P(-a, y0, b), P(-a, y1, -b), P(a, y1, -b), P(a, y1, b), P(-a, y1, b)); float top = h + d * .95f;
                var s = S("plaster"); float k = R(.82f, 1.1f); s.Col = new Color(k, k * R(.92f, 1), k * R(.8f, 1), 0); Block_("plaster", w, 0, d, h); s.Face(P(-w, h, -d), P(-w, h, d), P(-w, top, 0), P(-w, top, 0)).Face(P(w, h, -d), P(w, h, d), P(w, top, 0), P(w, top, 0)); s.Col = Color.white; Block_("stone", w + .15f, -.5f, d + .15f, .8f);
                string tile = R(0, 1) < .8f ? "roof" : "slate"; foreach (int q in new[] { -1, 1 }) S(tile).Hex(P(-w - .4f, h - .35f, q * (d + .4f)), P(w + .4f, h - .35f, q * (d + .4f)), P(w + .4f, top, 0), P(-w - .4f, top, 0), P(-w - .4f, h, q * (d + .5f)), P(w + .4f, h, q * (d + .5f)), P(w + .4f, top + .35f, 0), P(-w - .4f, top + .35f, 0));
                for (float u = -w + 1; u < w - .5f; u += 1.7f) for (float y = 1.2f; y < h - 1.1f; y += 2.3f) foreach (int q in new[] { -1, 1 }) S("window").Face(P(u, y, q * (d + .04f)), P(u + .8f, y, q * (d + .04f)), P(u + .8f, y + 1.1f, q * (d + .04f)), P(u, y + 1.1f, q * (d + .04f)), 0, true); S("stone").Hex(P(w * .5f, top - 1.6f, -.4f), P(w * .5f + .8f, top - 1.6f, -.4f), P(w * .5f + .8f, top - 1.6f, .4f), P(w * .5f, top - 1.6f, .4f), P(w * .5f, top + .9f, -.4f), P(w * .5f + .8f, top + .9f, -.4f), P(w * .5f + .8f, top + .9f, .4f), P(w * .5f, top + .9f, .4f));
            }
            foreach (float r in new[] { 115.5f, 128, 137.5f, 153.5f, 167, 177, 193.5f, 207, 217, 233 }) { float len = 2 * Mathf.PI * r; int n = Mathf.FloorToInt(len / 10.5f); for (int i = 0; i < n; i++) { float a = (i + R(-.12f, .12f)) * Mathf.PI * 2 / n, x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r; if (Mathf.Abs(x) < 13 && z < 0 || Mathf.Abs(River(z) - x) < 17 || R(0, 1) < .07f) continue; Home(x, z, R(3, 4.5f), R(2.4f, 3.5f), R(3.4f, 7.4f), a); } }
            foreach (var (a, r, h) in new[] { (.7f, 148f, 26f), (2.2f, 160, 30), (4, 146, 24), (5.3f, 188, 28), (2.75f, 200, 24), (3.6f, 186, 27) }) { float x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r; if (Mathf.Abs(River(z) - x) < 20) continue; Spire(1000 + x, z, 2.5f, -1, h, false); Home(x + 9, z, 7, 4.5f, 10, 0); }
            // A bridge, and lamps down the long road.
            for (float z = -320; z < -76; z += 13) foreach (int s in new[] { -1, 1 }) { S("iron").Tube(6, (G(s * 7.6f, 0, z), .14f, .14f), (G(s * 7.6f, 4, z), .1f, .1f)); S("glass").Blob(G(s * 7.6f, 4.3f, z), V(.3f, .38f, .3f), 7); }
        });
        // The great wheel, high over the roof. It turns, now.
        var w_ = Raise("Grand wheel", () => { Gear(Vector3.zero, Quaternion.identity, 13, .7f); Gear(Vector3.zero, Quaternion.identity, 5.5f, 1.1f); for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6; S("glass").Blob(V(Mathf.Cos(a) * 11.2f, -.9f, Mathf.Sin(a) * 11.2f), V(.8f, .5f, .8f), 8).Blob(V(Mathf.Cos(a) * 11.2f, .9f, Mathf.Sin(a) * 11.2f), V(.8f, .5f, .8f), 8); } }); NoShade(w_); wheel = w_.transform; wheel.position = G(0, 74, 34); wheel.rotation = Quaternion.Euler(90, 0, 0); wheel.gameObject.AddComponent<Spin>().Axis = Vector3.up * 7;
        People = Throng.Gather(transform);
    }
    /// Takes the palace down again and gives the valley back its own air.
    public void LeaveGrand() { if (!Grand) return; Grand = false; People = null; Lamps.RemoveAll(l => l.Pos.x > 500); var gone = new List<GameObject>(); foreach (Transform t in transform) if (t.name.StartsWith("Grand ") || t.name == "Throng") gone.Add(t.gameObject); foreach (var g in gone) Destroy(g); if (wheel) Destroy(wheel.gameObject); }
    static float River(float z) => 262 + Mathf.Sin(z * .011f) * 38 - Mathf.Clamp01((z + 420) / 300) * 0;
}

public class Spin : MonoBehaviour { public Vector3 Axis; void Update() => transform.Rotate(Axis * Time.deltaTime, Space.Self); }

/// Hundreds of people. Each is one simple block figure with three poses, and they start to cheer as the ruler passes them.
public class Throng : MonoBehaviour
{
    class One { public Transform t; public MeshFilter[] f; public int kind; public float seed, z, loud; public Vector3 home; public int pose = -1; }
    readonly List<One> all = new(); static readonly Dictionary<(int, int, bool), List<(Voxel.Mat mat, Mesh mesh)>> sculpted = new(); public int Count => all.Count;
    /// Everybody south of this is cheering. Below -900 nobody is.
    public float Front = -999;
    static Color C(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255); static Vector2 W(float x, float z) => new(x, z);
    static List<(Voxel.Mat mat, Mesh mesh)> Sculpt(int kind, int pose, bool fine)
    {
        if (sculpted.TryGetValue((kind, pose, fine), out var made) && made[0].mesh) return made; int[] coats = { 0x7A3B2E, 0x3F5F7A, 0x55703A, 0x8A6A32, 0x6A4078, 0xA8542C, 0x2F6A64, 0x84343F, 0xB89A5A, 0x4A5068 }, hairs = { 0x2E201A, 0x6B4226, 0xB98A3E, 0x8C8A88, 0x7A2F1C }, skins = { 0xE0AC86, 0xB07A54, 0x7C5238, 0xF0C6A2 };
        Color coat = C(coats[kind % 10]), hair = C(hairs[kind % 5]), skin = C(skins[kind * 3 % 4]), dark = coat * .55f; dark.a = 1; bool gown = kind % 3 == 0, hat = kind % 4 == 1; var v = new Voxel(fine ? .032f : .062f, kind * 77 + 5) { Vary = .08f };
        foreach (int s in new[] { -1, 1 }) v.Limb(new(s * .11f, 0, 0), new(s * .1f, .8f, 0), W(.095f, .11f), W(.11f, .12f), C(0x3A302A)); if (gown) v.Limb(new(0, .06f, 0), new(0, .95f, 0), W(.33f, .3f), W(.2f, .16f), coat); else v.Limb(new(0, .55f, 0), new(0, .95f, 0), W(.26f, .21f), W(.22f, .17f), dark);
        v.Limb(new(0, .9f, 0), new(0, 1.38f, 0), W(.21f, .16f), W(.27f, .17f), coat).Limb(new(0, .92f, 0), new(0, .99f, 0), W(.235f, .18f), W(.235f, .18f), C(0x4A3020)); v.Ball(new(0, 1.6f, .01f), new(.145f, .17f, .15f), skin).Limb(new(0, 1.36f, 0), new(0, 1.5f, 0), W(.08f, .08f), W(.08f, .08f), skin).Fill(new(-.18f, 1.45f, -.2f), new(.18f, 1.82f, .2f), hair, p => { var d = p - new Vector3(0, 1.62f, -.015f); return d.sqrMagnitude < .032f && (d.y > .06f || d.z < -.04f); });
        if (hat) v.Limb(new(0, 1.68f, 0), new(0, 1.73f, 0), W(.27f, .27f), W(.26f, .26f), C(0xB8923E)).Limb(new(0, 1.72f, 0), new(0, 1.86f, 0), W(.16f, .16f), W(.12f, .12f), C(0xB8923E)); if (fine) foreach (int s in new[] { -1, 1 }) v.Box(new(s * .055f, 1.62f, .15f), new(.035f, .035f, .04f), C(0x1A1512));
        foreach (int s in new[] { -1, 1 })
        {
            Vector3 sh = new(s * .29f, 1.3f, 0), el, ha; bool up = pose == 1 || pose == 2 && (s > 0) == (kind % 2 == 0); if (up) { el = new(s * .42f, 1.62f, .04f); ha = new(s * (pose == 1 ? .36f : .5f), 1.98f, .06f); } else if (pose == 2) { el = new(s * .42f, 1.12f, .1f); ha = new(s * .3f, 1.42f, .24f); } else { el = new(s * .35f, 1.02f, 0); ha = new(s * .33f, .76f, .06f); }
            v.Limb(sh, el, W(.095f, .095f), W(.085f, .085f), coat).Limb(el, ha, W(.085f, .085f), W(.07f, .07f), coat).Ball(ha, new(.08f, .09f, .08f), skin);
        }
        return sculpted[(kind, pose, fine)] = made = v.Build();
    }
    public static Throng Gather(Transform on)
    {
        var g = new GameObject("Throng"); g.transform.SetParent(on, false); var o = g.AddComponent<Throng>(); var skin = Art.Surf("white", Color.white, 1, .025f, 12); var rnd = new System.Random(5); float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);
        void Add(float x, float z, Vector3 to, bool fine) { int kind = rnd.Next(12); var t = new GameObject("One").transform; t.SetParent(g.transform, false); t.localPosition = World.G(x, 0, z); to -= t.localPosition; to.y = 0; t.localRotation = Quaternion.LookRotation(to); t.localScale = Vector3.one * R(.9f, 1.08f); var made = Sculpt(kind, 0, fine); var one = new One { t = t, kind = fine ? kind + 100 : kind, seed = R(0, 10), z = z, home = t.localPosition, f = new MeshFilter[1] }; one.f[0] = Shape.Put("skin", made[0].mesh, skin, t, fine).GetComponent<MeshFilter>(); o.all.Add(one); }
        // In the hall: seven deep on both sides of the carpet, and more behind the columns.
        for (float z = -40; z < 24.6f; z += 1.12f) foreach (int s in new[] { -1, 1 }) { for (int k = 0; k < 5; k++) { if (rnd.NextDouble() < .06) continue; float x = s * (3 + k * 1.02f + R(-.16f, .16f)); Add(x, z + R(-.2f, .2f), World.G(0, 0, z + 7), k < 2); } if (rnd.NextDouble() < .75) Add(s * R(11.4f, 14), z, World.G(0, 0, z + 9), false); }
        // Outside: along the road, all the way to the gate.
        for (float z = -48; z > -84; z -= 1.3f) foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 6; k++) { if (rnd.NextDouble() < .15) continue; Add(s * (3.3f + k * 1.2f + R(-.2f, .2f)), z + R(-.3f, .3f), World.G(0, 0, z + 9), false); } return o;
    }
    void Update()
    {
        float t = Time.time; foreach (var a in all)
        {
            a.loud = Mathf.MoveTowards(a.loud, a.z < Front ? 1 : 0, Time.deltaTime * 1.6f); float beat = Mathf.Repeat(t * 1.9f + a.seed, 1); a.t.localPosition = a.home + Vector3.up * (Mathf.Sin(beat * Mathf.PI) * .16f * a.loud); int want = a.loud < .4f ? 0 : Mathf.Repeat(t * .95f + a.seed * .5f, 1) < .62f ? 1 : 2; if (want == a.pose) continue; a.pose = want; a.f[0].sharedMesh = Sculpt(a.kind % 100, want, a.kind >= 100)[0].mesh;
        }
    }
}
