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
        if (People) return; ivory = true; posts.Clear();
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
                for (int k = 0; k < 2; k++) { float x = 1000 + s * (1.42f + k * .85f), h = 4.6f - k * 1.5f, z = z0 + 1.15f + k * .35f; S("pale").Tube(8, (V(x, Dais, z), .34f, .34f), (V(x, Dais + .4f, z), .3f, .3f), (V(x, Dais + .5f, z), .2f, .2f), (V(x, Dais + h, z), .18f, .18f)); foreach (float y in new[] { .55f, h * .5f, h }) S("brass").Tube(8, (V(x, Dais + y - .07f, z), .25f, .25f), (V(x, Dais + y + .07f, z), .25f, .25f)); S("slate").Tube(8, (V(x, Dais + h + .05f, z), .27f, .27f), (V(x, Dais + h + 1.9f, z), .02f, .02f)); S("glass").Blob(V(x, Dais + h + 2, z), V(.09f, .12f, .09f), 8); } Gear(T(s * 4.2f, 3.4f, 3.2f), Quaternion.Euler(90, 0, 0), 2.1f, .14f);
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
            void Tower(float x, float z, float rad, float high) { Spire(1000 + x, z, rad, -1, high, false); Post(x, z, rad * 1.3f + .3f); }
            foreach (int s in new[] { -1, 1 })
            {
                for (int i = 0; i < 10; i++) { Pinnacle(1000 + s * 16.4f, 17.2f, -39 + i * 8.5f, 1.9f); if (i < 9) Flyer(G(s * 13, 22.5f, -35.5f + i * 8.5f), G(s * 19.5f, 13.6f, -35.5f + i * 8.5f)); }
                for (int i = 0; i < 7; i++) { Pinnacle(1000 + s * 34.2f, 12.6f, -33 + i * 11, 1.6f); if (i < 5) Pinnacle(1000 + s * 50.2f, 9.6f, -23 + i * 11.5f, 1.5f); }
                void Wing(float x0, float x1, float z0, float z1, float h) { float a = Mathf.Min(s * x0, s * x1), b = Mathf.Max(s * x0, s * x1), mx = (a + b) / 2; S("keep").Box(G(a, -1, z0), G(b, h, z1)); S("stone").Box(G(a - .3f, -1, z0 - .3f), G(b + .3f, 1.4f, z1 + .3f)); S("pale").Box(G(a - .3f, h, z0 - .3f), G(b + .3f, h + .5f, z1 + .3f)); foreach (int q in new[] { -1, 1 }) S("slate").Hex(G(mx + q * (b - a + .6f) / 2, h + .4f, z0 - .4f), G(mx, h + 7, z0 - .4f), G(mx, h + 7, z1 + .4f), G(mx + q * (b - a + .6f) / 2, h + .4f, z1 + .4f), G(mx + q * (b - a + .6f) / 2, h + .9f, z0 - .4f), G(mx, h + 7.6f, z0 - .4f), G(mx, h + 7.6f, z1 + .4f), G(mx + q * (b - a + .6f) / 2, h + .9f, z1 + .4f)); foreach (float z in new[] { z0, z1 - .4f }) S("keep").Hex(G(a, h, z), G(b, h, z), G(b, h, z + .4f), G(a, h, z + .4f), G(mx - .05f, h + 7, z), G(mx + .05f, h + 7, z), G(mx + .05f, h + 7, z + .4f), G(mx - .05f, h + 7, z + .4f)); Vector3 F(float u, float y, float d) => G(mx + u, y, z0 - d); int n = Mathf.FloorToInt((b - a) / 3.6f); for (int i = 0; i < n; i++) Lancet(F, (i - (n - 1) / 2f) * 3.6f, 2.6f, 1.7f, h - 4.6f, i); Vector3 E(float u, float y, float d) => G(s * (x1 + d), y, u); for (float z = z0 + 3; z < z1 - 2; z += 5) Lancet(E, z, 2.6f, 1.7f, h - 4.6f, (int)z & 7); }
                Wing(18, 34, -34, 34, 12); Wing(34, 50, -24, 24, 9);
                Tower(s * 19, -44, 4.3f, 50); Tower(s * 35, -35, 3, 30); Tower(s * 51, -25, 2.8f, 24); Tower(s * 51, 25, 2.8f, 27); Tower(s * 35, 35, 3.4f, 40); Tower(s * 21, 47, 4.2f, 62); Tower(s * 21, 80, 4.2f, 54); Tower(s * 11.5f, 47, 1.8f, 66); Tower(s * 27, 60, 2.2f, 44); Spire(1000 + s * 9, -44.5f, 1.3f, 17, 27, false);
            }
            // The great keep, in three steps, and the tower that the whole kingdom sets its clocks by.
            void Tier(float w, float z0, float z1, float y0, float y1) { S("keep").Box(G(-w, y0, z0), G(w, y1, z1)); S("pale").Box(G(-w - .5f, y1 - .5f, z0 - .5f), G(w + .5f, y1 + .4f, z1 + .5f)); S("brass").Box(G(-w - .55f, y1 - .05f, z0 - .55f), G(w + .55f, y1 + .1f, z1 + .55f)); for (float x = -w; x <= w + .1f; x += w / 5) { Pinnacle(1000 + x, y1 + .4f, z0, 1.7f); Pinnacle(1000 + x, y1 + .4f, z1, 1.7f); } Vector3 F(float u, float y, float d) => G(u, y, z0 - d); int n = Mathf.FloorToInt(w / 2.6f); for (int i = 0; i < n; i++) { float u = (i - (n - 1) / 2f) * 4.6f; Lancet(F, u, Mathf.Max(y0 + 2, 33 * (y0 < 5 ? 1 : 0)), 2.4f, Mathf.Min(8.5f, y1 - Mathf.Max(y0, y0 < 5 ? 31 : 0) - 3), i); } foreach (int s in new[] { -1, 1 }) { Vector3 E(float u, float y, float d) => G(s * (w + d), y, u); for (float z = z0 + 4; z < z1 - 2; z += 5.4f) for (float y = Mathf.Max(3, y0 + 2); y < y1 - 9; y += 11) Lancet(E, z, y, 2.4f, 8.5f, (int)(z + y) & 7); } }
            Tier(20, 46, 80, -1, 43); Tier(13, 50, 76, 43, 58); Tower(0, 63, 8.2f, 88); foreach (int s in new[] { -1, 1 }) { Spire(1000 + s * 10.5f, 54, 1.9f, 43, 78, false); Spire(1000 + s * 10.5f, 72, 1.9f, 43, 74, false); Spire(1000 + s * 6.4f, 57, 1.1f, 58, 96, false); Flyer(G(s * 8, 74, 63), G(s * 13, 60, 63)); Flyer(G(s * 13, 55, 63), G(s * 20, 44.5f, 63)); }
            // The wall round it, eight towers, and a gate that is never shut.
            var ring = new List<Vector2>(); for (int i = 0; i < 8; i++) { float a = (i + .5f) * Mathf.PI / 4; ring.Add(new(1000 + Mathf.Sin(a) * 92, 4 + Mathf.Cos(a) * 92)); } for (int i = 0; i < 8; i++) { var a = ring[i]; var b = ring[(i + 1) % 8]; Spire(a.x, a.y, 4.2f, -1, 21, false); Post(a.x - 1000, a.y, 5.4f); if (i == 3) { var mid = (a + b) / 2; Rampart(a, mid + new Vector2(6, 0), 11); Rampart(mid - new Vector2(6, 0), b, 11); foreach (int s in new[] { -1, 1 }) { Spire(mid.x + s * 8.4f, mid.y, 3.4f, -1, 27, false); Post(mid.x - 1000 + s * 8.4f, mid.y, 4.2f); } S("keep").Box(V(mid.x - 6, 13, mid.y - 1.2f), V(mid.x + 6, 18, mid.y + 1.2f)); S("brass").Box(V(mid.x - 6.1f, 17.9f, mid.y - 1.4f), V(mid.x + 6.1f, 18.3f, mid.y + 1.4f)); for (int k = -2; k <= 2; k++) Pinnacle(mid.x + k * 2.4f, 18.2f, mid.y, 1.6f); Gear(V(mid.x, 15.5f, mid.y - 1.4f), Quaternion.Euler(90, 0, 0), 1.7f, .2f); } else Rampart(a, b, 11); }
        });
        Raise("Grand gardens", () =>
        {
            foreach (int s in new[] { -1, 1 })
            {
                void Lawn(float x0, float x1, float z0, float z1) { float a = Mathf.Min(s * x0, s * x1), b = Mathf.Max(s * x0, s * x1); S("meadow").Face(G(a, .07f, z0), G(b, .07f, z0), G(b, .07f, z1), G(a, .07f, z1)); foreach (var (p, q) in new[] { (G(a, 0, z0), G(b, .7f, z0 + .6f)), (G(a, 0, z1 - .6f), G(b, .7f, z1)), (G(a, 0, z0), G(a + .6f, .7f, z1)), (G(b - .6f, 0, z0), G(b, .7f, z1)) }) S("hedge").Box(p, q); }
                Lawn(12.5f, 30, -78, -66); Lawn(12.5f, 30, -61, -51); Lawn(36, 54, -61, -42);
                // Cypresses down both sides, and roses under them.
                for (int i = 0; i < 6; i++) { float x = s * (i < 3 ? 14.6f : 27.8f), z = -75.6f + i % 3 * 10.8f; Post(x, z, .8f); float h = R(6.4f, 8); S("bark").Tube(6, (G(x, 0, z), .16f, .16f), (G(x, 1, z), .14f, .14f)); S("hedge").Tube(9, (G(x, .7f, z), .5f, .5f), (G(x, 1.8f, z), .95f, .95f), (G(x, h * .6f, z), .72f, .72f), (G(x, h, z), .04f, .04f)); for (int q = 0; q < 14; q++) { float a = q * .449f; S(q % 3 == 0 ? "yellow" : "red").Blob(G(x + Mathf.Cos(a) * 1.5f, .28f + q % 2 * .12f, z + Mathf.Sin(a) * 1.5f), Vector3.one * .16f, 5); } }
                // A fountain in three basins.
                { float x = s * 21.2f, z = -63.5f; Post(x, z, 3.6f); S("pale").Tube(16, (G(x, 0, z), 3.4f, 3.4f), (G(x, .8f, z), 3.3f, 3.3f), (G(x, .85f, z), 3.6f, 3.6f), (G(x, 1, z), 3.6f, 3.6f), (G(x, 1, z), 3, 3)).Tube(10, (G(x, .4f, z), .5f, .5f), (G(x, 2.3f, z), .3f, .3f), (G(x, 2.6f, z), 1.7f, 1.7f), (G(x, 2.8f, z), 1.7f, 1.7f), (G(x, 2.8f, z), .3f, .3f), (G(x, 4, z), .2f, .2f), (G(x, 4.2f, z), .8f, .8f), (G(x, 4.35f, z), .8f, .8f)); S("river").Tube(16, (G(x, .9f, z), 3.1f, 3.1f), (G(x, .92f, z), 0, 0)).Tube(12, (G(x, 2.74f, z), 1.5f, 1.5f), (G(x, 2.9f, z), 0, 0)); for (int q = 0; q < 10; q++) { float a = q * .628f; S("glass").Tube(4, (G(x + Mathf.Cos(a) * 1.65f, 2.7f, z + Mathf.Sin(a) * 1.65f), .05f, .05f), (G(x + Mathf.Cos(a) * 2, 1.9f, z + Mathf.Sin(a) * 2), .06f, .06f), (G(x + Mathf.Cos(a) * 2.15f, .9f, z + Mathf.Sin(a) * 2.15f), .08f, .08f)); } S("brass").Blob(G(x, 4.8f, z), V(.35f, .5f, .35f), 10); }
                // Four tall gold lights and four banners by the door.
                for (int i = 0; i < 4; i++) { float x = s * 11, z = -80 + i * 9.6f; Post(x, z, .7f); S("pale").Tube(8, (G(x, 0, z), .6f, .6f), (G(x, .9f, z), .5f, .5f), (G(x, .95f, z), .2f, .2f)); S("brass").Tube(8, (G(x, .9f, z), .14f, .14f), (G(x, 4.6f, z), .1f, .1f), (G(x, 4.7f, z), .42f, .42f), (G(x, 4.85f, z), .42f, .42f)); S("flame").Tube(7, (G(x, 4.8f, z), .3f, .3f), (G(x, 5.3f, z), .26f, .26f), (G(x, 6.1f, z), .02f, .02f)); Lamps.Add(new Lamp { Pos = G(x, 5.4f, z), Col = Palette.Ember * .9f, Range = 9, Flicker = .2f }); }
            }
        });
        // ---------- the kingdom ----------
        NoShade(Raise("Grand land", () =>
        {
            const int n = 220; const int R0 = 46; float Ring(int r) => r < 4 ? r * 58 : 232 + Mathf.Pow((r - 4) / (float)(R0 - 4), 1.25f) * 640;
            float Lie(float x, float z) { float d = new Vector2(x, z).magnitude, ridge = 1 - Mathf.Abs(N(x, z, .0062f, 4) * 2 - 1), fine = 1 - Mathf.Abs(N(x, z, .021f, 6) * 2 - 1); return Step(225, 380, d) * N(x, z, .012f, 4) * 15 + Step(350, 640, d) * (10 + 175 * Mathf.Pow(ridge, 2.2f) * (.55f + .6f * fine) + 14 * N(x, z, .06f, 2)) - 2.5f * (1 - Step(5, 13, Mathf.Abs(River(z) - x))); }
            var lie = new Vector3[R0 + 1, n + 1]; for (int r = 0; r <= R0; r++) for (int i = 0; i <= n; i++) { float a = i % n * Mathf.PI * 2 / n, x = Mathf.Sin(a) * Ring(r), z = Mathf.Cos(a) * Ring(r); lie[r, i] = G(x, Lie(x, z) - .06f, z); }
            for (int r = 0; r < R0; r++) for (int i = 0; i < n; i++) { Vector3 a = lie[r, i], b = lie[r, i + 1], c = lie[r + 1, i + 1], d = lie[r + 1, i]; float h = (a.y + c.y) / 2, steep = Vector3.Cross(d - a, b - a).normalized.y; steep = Mathf.Abs(steep); string m = h > 88 + 16 * N(a.x, a.z, .05f, 3) && steep > .5f ? "snow" : h > 34 && steep < .86f || h > 66 ? "crag" : "meadow"; var s = S(m); float k = R(.9f, 1.08f) * (m == "meadow" ? .82f + .36f * N(a.x, a.z, .02f, 8) : 1); s.Col = m == "meadow" ? new Color(k, k, k * .88f, 0) : new Color(k, k, k, 0); s.Face(a, b, c, d); s.Col = Color.white; }
            // Fields, in strips.
            for (int i = 0; i < 150; i++) { float a = R(0, 6.283f), r = R(238, 345), x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r, w = R(9, 17), d = R(12, 26), t = a + R(-.2f, .2f); if (Mathf.Abs(River(z) - x) < 26) continue; Vector3 P(float u, float v, float up = .5f) { float X = x + Mathf.Cos(t) * u + Mathf.Sin(t) * v, Z = z - Mathf.Sin(t) * u + Mathf.Cos(t) * v; return G(X, Lie(X, Z) + up, Z); } var s = S("meadow"); s.Col = (i % 4) switch { 0 => new Color(2.1f, 1.35f, .9f, 0), 1 => new Color(.75f, .95f, .7f, 0), 2 => new Color(1.5f, 1.25f, .8f, 0), _ => new Color(1.1f, 1.3f, .8f, 0) }; for (int k = 0; k < 4; k++) s.Face(P(-w, -d + k * d / 2), P(w, -d + k * d / 2), P(w, -d + (k + 1) * d / 2), P(-w, -d + (k + 1) * d / 2)); s.Col = Color.white; }
            for (float z = -640; z < 640; z += 10) S("river").Face(G(River(z) - 9, -.5f, z), G(River(z) + 9, -.5f, z), G(River(z + 10) + 9, -.5f, z + 10), G(River(z + 10) - 9, -.5f, z + 10));
            S("street").Face(G(-7, .03f, -330), G(7, .03f, -330), G(7, .03f, -72), G(-7, .03f, -72)); for (int i = 0; i < 48; i++) { float a = i * Mathf.PI / 24, b = a + Mathf.PI / 24; foreach (float r in new[] { 104f, 142, 182, 222 }) S("street").Face(G(Mathf.Sin(a) * r, .02f, Mathf.Cos(a) * r), G(Mathf.Sin(b) * r, .02f, Mathf.Cos(b) * r), G(Mathf.Sin(b) * (r + 6), .02f, Mathf.Cos(b) * (r + 6)), G(Mathf.Sin(a) * (r + 6), .02f, Mathf.Cos(a) * (r + 6))); }
            // Woods.
            for (int i = 0; i < 2600; i++) { float a = R(0, 6.283f), r = R(246, 520), x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r; if (N(x, z, .02f, 7) < .5f || Mathf.Abs(River(z) - x) < 16) continue; float y = Lie(x, z), h = R(5, 11); var s = S("pine"); float k = R(.7f, 1.25f); s.Col = new Color(k, k, k, 0); s.Tube(6, (G(x, y - 1, z), h * .3f, h * .3f), (G(x, y + h * .4f, z), h * .16f, h * .16f), (G(x, y + h * .4f, z), h * .23f, h * .23f), (G(x, y + h, z), .05f, .05f)); s.Col = Color.white; }
        }));
        Raise("Grand city", () =>
        {
            void Home(float x, float z, float w, float d, float h, float t)
            {
                Vector3 P(float u, float y, float v) => G(x + Mathf.Cos(t) * u + Mathf.Sin(t) * v, y, z - Mathf.Sin(t) * u + Mathf.Cos(t) * v); void Block_(string m, float a, float y0, float b, float y1) => S(m).Hex(P(-a, y0, -b), P(a, y0, -b), P(a, y0, b), P(-a, y0, b), P(-a, y1, -b), P(a, y1, -b), P(a, y1, b), P(-a, y1, b)); float top = h + d * .95f;
                var s = S("plaster"); float k = R(1.15f, 1.5f); s.Col = new Color(k, k * R(.94f, 1), k * R(.84f, 1), 0); Block_("plaster", w, 0, d, h); s.Face(P(-w, h, -d), P(-w, h, d), P(-w, top, 0), P(-w, top, 0)).Face(P(w, h, -d), P(w, h, d), P(w, top, 0), P(w, top, 0)); s.Col = Color.white; Block_("stone", w + .15f, -.5f, d + .15f, .8f);
                string tile = R(0, 1) < .8f ? "roof" : "slate"; foreach (int q in new[] { -1, 1 }) S(tile).Hex(P(-w - .4f, h - .35f, q * (d + .4f)), P(w + .4f, h - .35f, q * (d + .4f)), P(w + .4f, top, 0), P(-w - .4f, top, 0), P(-w - .4f, h, q * (d + .5f)), P(w + .4f, h, q * (d + .5f)), P(w + .4f, top + .35f, 0), P(-w - .4f, top + .35f, 0));
                for (float u = -w + 1; u < w - .5f; u += 1.7f) for (float y = 1.2f; y < h - 1.1f; y += 2.3f) foreach (int q in new[] { -1, 1 }) S("window").Face(P(u, y, q * (d + .04f)), P(u + .8f, y, q * (d + .04f)), P(u + .8f, y + 1.1f, q * (d + .04f)), P(u, y + 1.1f, q * (d + .04f)), 0, true); S("stone").Hex(P(w * .5f, top - 1.6f, -.4f), P(w * .5f + .8f, top - 1.6f, -.4f), P(w * .5f + .8f, top - 1.6f, .4f), P(w * .5f, top - 1.6f, .4f), P(w * .5f, top + .9f, -.4f), P(w * .5f + .8f, top + .9f, -.4f), P(w * .5f + .8f, top + .9f, .4f), P(w * .5f, top + .9f, .4f));
            }
foreach (float r0 in new[] { 113f, 122, 134, 146, 156, 168, 180, 191, 203, 214, 226 }) { int n = Mathf.FloorToInt(2 * Mathf.PI * r0 / 10.2f); for (int i = 0; i < n; i++) { float a = (i + R(-.22f, .22f)) * Mathf.PI * 2 / n, r = r0 + R(-2.6f, 2.6f) + 5 * (N(Mathf.Sin(a) * 60, Mathf.Cos(a) * 60, .05f, 5) - .5f), x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r; float av = Mathf.Abs(Mathf.Repeat(a / (Mathf.PI / 4) + .5f, 1) - .5f) * Mathf.PI / 4 * r; if (Mathf.Abs(x) < 13 && z < 0 || av < 6.5f || Mathf.Abs(River(z) - x) < 17) continue; if (N(x, z, .035f, 12) < .33f) { if (R(0, 1) < .75f) { float h = R(4, 8); S("hedge").Blob(G(x, h * .62f, z), V(h * .34f, h * .38f, h * .34f), 8); S("bark").Tube(5, (G(x, 0, z), .25f, .25f), (G(x, h * .5f, z), .2f, .2f)); } continue; } Home(x, z, R(2.9f, 4.4f), R(2.4f, 3.4f), R(3.2f, 5) + (R(0, 1) < .3f ? 2.6f : 0) + (r0 < 130 ? 1.6f : 0), a + R(-.12f, .12f) + (R(0, 1) < .2f ? Mathf.PI / 2 : 0)); } }
            for (int q = 0; q < 8; q++) { float a = q * Mathf.PI / 4; if (q == 4) continue; Vector3 P(float r, float w) => G(Mathf.Sin(a) * r + Mathf.Cos(a) * w, .025f, Mathf.Cos(a) * r - Mathf.Sin(a) * w); S("street").Face(P(98, -3.4f), P(98, 3.4f), P(236, 3.4f), P(236, -3.4f)); }
            foreach (var (a, r, h) in new[] { (.7f, 148f, 26f), (2.2f, 160, 30), (4, 146, 24), (5.3f, 188, 28), (2.75f, 200, 24), (3.6f, 186, 27) }) { float x = Mathf.Sin(a) * r, z = Mathf.Cos(a) * r; if (Mathf.Abs(River(z) - x) < 20) continue; Spire(1000 + x, z, 2.5f, -1, h, false); Home(x + 9, z, 7, 4.5f, 10, 0); }
            // A bridge, and lamps down the long road.
            for (float z = -320; z < -76; z += 13) foreach (int s in new[] { -1, 1 }) { S("iron").Tube(6, (G(s * 7.6f, 0, z), .14f, .14f), (G(s * 7.6f, 4, z), .1f, .1f)); S("glass").Blob(G(s * 7.6f, 4.3f, z), V(.3f, .38f, .3f), 7); }
        });
        // The great wheel, high over the roof. It turns, now.
        var w_ = Raise("Grand wheel", () => { Gear(Vector3.zero, Quaternion.identity, 13, .7f); Gear(Vector3.zero, Quaternion.identity, 5.5f, 1.1f); for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6; S("glass").Blob(V(Mathf.Cos(a) * 11.2f, -.9f, Mathf.Sin(a) * 11.2f), V(.8f, .5f, .8f), 8).Blob(V(Mathf.Cos(a) * 11.2f, .9f, Mathf.Sin(a) * 11.2f), V(.8f, .5f, .8f), 8); } }); NoShade(w_); wheel = w_.transform; wheel.position = G(0, 74, 53.2f); wheel.rotation = Quaternion.Euler(90, 0, 0); wheel.gameObject.AddComponent<Spin>().Axis = Vector3.up * 7;
        ivory = false; People = Throng.Gather(transform);
    }
    readonly List<Vector3> posts = new(); void Post(float x, float z, float rad) => posts.Add(new(x, z, rad));
    /// Where nobody can walk in the palace and its grounds. x is measured from the middle of the carpet.
    bool Walled(float x, float z)
    {
        float a = Mathf.Abs(x); foreach (var p in posts) if ((x - p.x) * (x - p.x) + (z - p.y) * (z - p.y) < p.z * p.z) return true;
        if (z > -43.4f && z < 45.4f && a < 16.8f) { if (z < -41.8f) return a > 4.3f; if (a > 14.5f || z > 43 || z > 38.2f || z > 35.6f && a > .95f && a < 3.1f || z > 36.7f && a < 1) return true; float q = Mathf.Repeat(z + 39.5f + 4.25f, 8.5f) - 4.25f; return z < 24 && Mathf.Abs(a - 9.4f) < 1.35f && Mathf.Abs(q) < 1.35f; }
        if (a < 34.6f && Mathf.Abs(z) < 34.8f || a < 50.8f && Mathf.Abs(z) < 24.8f || a < 21.5f && z > 45 && z < 81) return true;
        if (a < 5 && z < 0 && z > -300) return false; return new Vector2(x, z - 4).magnitude > 84;
    }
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
    public void Everybody() { foreach (var a in all) a.t.gameObject.SetActive(true); }
    /// Most of them go home to their suppers. The rest stay by the columns.
    public void Thin() { foreach (var a in all) a.t.gameObject.SetActive(Mathf.Abs(a.home.x - 1000) > 6.9f && (a.home.z > -44 || a.seed < 4)); Front = -999; }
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
        float t = Time.time; var g = Game.I; var hero = g && g.State == GameState.Playing ? g.P.transform.position : Vector3.one * 9999; foreach (var a in all)
        {
            a.loud = Mathf.MoveTowards(a.loud, a.z < Front || (a.home - hero).sqrMagnitude < 60 ? 1 : 0, Time.deltaTime * 1.6f); float beat = Mathf.Repeat(t * 1.9f + a.seed, 1); a.t.localPosition = a.home + Vector3.up * (Mathf.Sin(beat * Mathf.PI) * .16f * a.loud); int want = a.loud < .4f ? 0 : Mathf.Repeat(t * .95f + a.seed * .5f, 1) < .62f ? 1 : 2; if (want == a.pose) continue; a.pose = want; a.f[0].sharedMesh = Sculpt(a.kind % 100, want, a.kind >= 100)[0].mesh;
        }
    }
}
