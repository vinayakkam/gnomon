using System.Collections.Generic;
using UnityEngine;

/// The seven places beyond the first valley, the roads to them, and the small life that moves in all of them.
public partial class World
{
    static float Roads(Vector2 p)
    {
        float d = Mathf.Min(Seg(p, Field, new(23, 7.8f)), Seg(p, Mill, new(33, 12.6f))); d = Mathf.Min(d, Mathf.Min(Seg(p, Grove, Garden), Seg(p, Garden, Ruins))); d = Mathf.Min(d, Mathf.Min(Seg(p, Ruins, Quarry), Seg(p, new(45.4f, 37), Quarry)));
        d = Mathf.Min(d, Mathf.Min(Seg(p, new(54, 29.6f), Palace), Seg(p, Mill, Marsh))); return Mathf.Min(d, Mathf.Min(Mathf.Min(Seg(p, Marsh, Palace), Seg(p, Palace, Tower)), Seg(p, Quarry, Tower)));
    }
    static bool Open(Vector2 p) => (p - Field).magnitude < 7 || (p - Garden).magnitude < 6 || (p - Quarry).magnitude < 5.5f || (p - Palace).magnitude < 8 || (p - Tower).magnitude < 7 || (p - Mill).magnitude < 5;
    static bool Paved(Vector2 p, float cl) => (p - Palace).magnitude < 5.4f + cl * 3 || (p - Tower).magnitude < 4 + cl * 3 || (p - Garden).magnitude < 2 + cl || (p - Quarry).magnitude < 3.6f + cl * 3 || InBarley(p.x, p.y);
    static bool InBarley(float x, float z) => Mathf.Abs(x - Field.x + .5f) < 4.6f && Mathf.Abs(z - Field.y - 1.6f) < 3.2f && Mathf.Repeat(z, 1.6f) < 1.05f;
    /// The nearest spot to p where somebody can stand.
    public static Vector3 Free(Vector2 at)
    {
        var p = new Vector3(at.x, 0, at.y); for (int i = 0; i < 90 && (I.Solid(p.x, p.z) || I.Hits(p.x, p.z, .3f)); i++) { float a = i * 2.4f, r = .4f * Mathf.Sqrt(i) * 1.3f; p = new(at.x + Mathf.Cos(a) * r, 0, at.y + Mathf.Sin(a) * r); }
        p.y = Mathf.Max(0, I.Height(p.x, p.z)); return p;
    }

    void FarPlaces()
    {
        FieldOf(); MillOf(); GardenOf(); QuarryOf(); PalaceOf(); MarshOf(); TowerOf(); Bunting(); gameObject.AddComponent<Life>();
    }
    void Barrow(Vector3 at, float r) { S("straw").Tube(14, (at + V(-.5f, r, 0), r, r), (at + V(-.46f, r, 0), r * 1.04f, r * 1.04f), (at + V(.46f, r, 0), r * 1.04f, r * 1.04f), (at + V(.5f, r, 0), r, r)); for (int i = 0; i < 90; i++) { float a = R(0, 6.28f), u = R(-.48f, .48f); var d = V(0, Mathf.Cos(a), Mathf.Sin(a)); S("barley").Card(at + V(u, r, 0) + d * r * .96f, V(.1f, 0, 0), d * R(.05f, .13f) + V(R(-.06f, .06f), 0, 0), d, d, new(.8f, .8f, .7f, 0), new(1, .95f, .8f, 0)); } Block(at.x - .4f, at.z - .4f, at.x + .4f, at.z + .4f); }
    void Bush(Vector3 at, Vector3 r, int n)
    {
        for (int i = 0; i < n; i++) { var d = new Vector3(R(-1, 1), R(-.2f, 1), R(-1, 1)).normalized; var side = Vector3.Cross(d, V(R(-1, 1), R(-1, 1), R(-1, 1))).normalized; var up = Vector3.Cross(side, d).normalized; float s = R(.24f, .38f), k = R(.7f, 1.05f) * (.65f + d.y * .4f); var c = new Color(k * .9f, k, k * .85f, .25f); S("leaf").Card(at + Vector3.Scale(d, r) * R(.75f, 1) - up * s, side * s, up * 2 * s, d, d, c, c); }
    }

    void FieldOf()
    {
        // Rows of ripe barley that nobody has cut for a hundred years.
        for (int i = 0; i < 3400; i++) { float x = Field.x + R(-5.2f, 4.2f), z = Field.y + R(-1.7f, 4.9f); if (!InBarley(x, z) || Edge(x, z) > .2f) continue; float a = R(0, 3.14f), t = R(.6f, .95f), k = R(.8f, 1.15f), y = Height(x, z) - .03f; for (int q = 0; q < 2; q++) S("barley").Card(V(x, y, z), V(Mathf.Cos(a + q * 1.57f), 0, Mathf.Sin(a + q * 1.57f)) * R(.16f, .26f), V(R(-.1f, .1f), t, R(-.1f, .1f)), Vector3.up, Vector3.up, new(.5f * k, .5f * k, .45f * k, 0), new(1.1f * k, k, k * .9f, 1)); }
        Barrow(V(Field.x + 4.6f, 0, Field.y - 3.4f), .55f); Barrow(V(Field.x + 3.4f, 0, Field.y - 4.4f), .55f); Barrow(V(Field.x - 5, 0, Field.y - 3), .55f);
        // The scarecrow has Osric's second-best hat.
        float sx = Field.x - .5f, sz = Field.y + 1.4f; S("beam").Tube(6, (V(sx, -.1f, sz), .06f, .06f), (V(sx, 1.9f, sz), .05f, .05f)).Tube(6, (V(sx - .75f, 1.42f, sz), .045f, .045f), (V(sx + .75f, 1.46f, sz), .045f, .045f)); S("red").Tube(9, (V(sx, .75f, sz), .3f, .2f), (V(sx, 1.15f, sz), .22f, .15f), (V(sx, 1.52f, sz), .27f, .16f)).Tube(7, (V(sx - .7f, 1.42f, sz), .1f, .1f), (V(sx - .2f, 1.45f, sz), .12f, .12f)).Tube(7, (V(sx + .2f, 1.45f, sz), .12f, .12f), (V(sx + .7f, 1.46f, sz), .1f, .1f)); S("straw").Blob(V(sx, 1.76f, sz), V(.17f, .19f, .17f), 9, .2f, 2).Tube(12, (V(sx, 1.88f, sz), .36f, .36f), (V(sx, 1.92f, sz), .17f, .17f), (V(sx, 2.1f, sz), .13f, .13f)); Block(sx - .2f, sz - .2f, sx + .2f, sz + .2f);
        for (int i = 0; i < 9; i++) { float x = Field.x - 4.5f + i, z = Field.y - 1.9f; if (i is 4 or 5) continue; S("beam").Tube(6, (V(x, -.1f, z), .055f, .055f), (V(x, R(.85f, 1), z), .045f, .045f)).Tube(5, (V(x - .5f, .7f, z), .03f, .03f), (V(x + .5f, .66f, z), .03f, .03f)); }
    }
    void MillOf()
    {
        float x = Mill.x + 1.5f, z = Mill.y + 2.5f; S("stone").Tube(18, (V(x, -.2f, z), 2.05f, 2.05f), (V(x, .7f, z), 1.9f, 1.9f)); S("plaster").Tube(18, (V(x, .7f, z), 1.8f, 1.8f), (V(x, 5.4f, z), 1.25f, 1.25f)); S("roof").Tube(18, (V(x, 5.3f, z), 1.6f, 1.6f), (V(x, 6, z), 1.1f, 1.1f), (V(x, 7.1f, z), .06f, .06f)); foreach (float y in new[] { 1.9f, 3.6f }) S("beam").Tube(18, (V(x, y, z), 1.86f - y * .11f, 1.86f - y * .11f), (V(x, y + .14f, z), 1.86f - y * .11f, 1.86f - y * .11f));
        S("wood").Box(V(x - .45f, 0, z - 2.02f), V(x + .45f, 1.95f, z - 1.7f)); S("window").Face(V(x - .3f, 2.8f, z - 1.56f), V(x + .3f, 2.8f, z - 1.56f), V(x + .3f, 3.4f, z - 1.5f), V(x - .3f, 3.4f, z - 1.5f), 0, true); Lamps.Add(new Lamp { Pos = V(x, 2.2f, z - 2.6f), Col = Palette.Ember, Range = 5, Flicker = .15f }); Block(x - 1.6f, z - 1.6f, x + 1.6f, z + 1.6f);
        // The sails: they stand still until the miller comes home.
        var wood = new Shape(); var sail = new Shape(); wood.Tube(8, (V(0, 0, -.1f), .16f, .16f), (V(0, 0, .9f), .13f, .13f)); for (int i = 0; i < 4; i++) { var q = Quaternion.Euler(0, 0, i * 90 + 20); Vector3 P(float a, float b, float c) => q * V(a, b, c); wood.Tube(5, (P(0, 0, -.05f), .06f, .06f), (P(0, 3.1f, -.05f), .035f, .035f)); for (int k = 0; k < 6; k++) wood.Tube(4, (P(0, .7f + k * .46f, -.06f), .02f, .02f), (P(.72f, .7f + k * .46f, -.06f), .02f, .02f)); sail.Hex(P(.04f, .65f, -.04f), P(.74f, .65f, -.04f), P(.74f, .65f, -.02f), P(.04f, .65f, -.02f), P(.04f, 3.05f, -.04f), P(.74f, 3.05f, -.04f), P(.74f, 3.05f, -.02f), P(.04f, 3.05f, -.02f)); }
        sails = new GameObject("Sails").transform; sails.SetParent(transform, false); sails.position = V(x, 4.9f, z - 1.75f); wood.Put("Frame", Art.Scene("beam"), sails); sail.Put("Cloth", Art.Scene("linen"), sails);
        for (int i = 0; i < 6; i++) { float a = R(0, 6.3f), d = R(2.6f, 4.4f); var p = V(x + Mathf.Cos(a) * d, 0, z - 1.5f - Mathf.Abs(Mathf.Sin(a)) * d * .6f); S("linen").Blob(p + V(0, .22f, 0), V(.3f, .28f, .24f), 9, .2f, i); } Barrow(V(x - 4.6f, 0, z - 1), .5f);
    }
    Transform sails; public static bool Wind;

    void GardenOf()
    {
        // A fountain with the Queen's grave behind it, inside rings of hedge and roses.
        float x = Garden.x, z = Garden.y; S("column").Tube(20, (V(x, -.1f, z), 1.35f, 1.35f), (V(x, .45f, z), 1.3f, 1.3f), (V(x, .5f, z), 1.42f, 1.42f)).Tube(12, (V(x, .4f, z), .3f, .3f), (V(x, 1.15f, z), .16f, .16f), (V(x, 1.3f, z), .55f, .55f), (V(x, 1.36f, z), .55f, .55f)).Tube(9, (V(x, 1.36f, z), .1f, .1f), (V(x, 1.9f, z), .05f, .05f)); S("glass_dark").Tube(20, (V(x, .5f, z), 1.2f, 1.2f), (V(x, .515f, z), 1.2f, 1.2f)); S("brass").Blob(V(x, 1.98f, z), V(.12f, .12f, .12f), 10); Block(x - 1, z - 1, x + 1, z + 1);
        for (int i = 0; i < 40; i++) { float a = i / 40f * Mathf.PI * 2; if (Mathf.Abs(Mathf.Sin(a * 2)) < .34f) continue; float px = x + Mathf.Cos(a) * 4.3f, pz = z + Mathf.Sin(a) * 4.3f; Bush(V(px, .35f, pz), V(.42f, .55f, .42f), 26); S("beam").Mid(V(px, .3f, pz), V(.35f, .6f, .35f)); Block(px - .15f, pz - .15f, px + .15f, pz + .15f); }
        for (int i = 0; i < 420; i++) { float a = R(0, 6.3f), d = R(2.3f, 3.7f) + (i % 3 == 0 ? 2.7f : 0), px = x + Mathf.Cos(a) * d, pz = z + Mathf.Sin(a) * d; if (Mathf.Abs(Mathf.Sin(a * 2)) < .3f || Edge(px, pz) > .3f) continue; float b = R(0, 3.14f), k = R(.85f, 1.2f); for (int q = 0; q < 2; q++) S(i % 2 == 0 ? "rose" : "flower").Card(V(px, -.03f, pz), V(Mathf.Cos(b + q * 1.57f), 0, Mathf.Sin(b + q * 1.57f)) * .2f, V(0, R(.35f, .6f), 0), Vector3.up, Vector3.up, new(.5f, .5f, .5f, 0), new(k, k, k, .8f)); }
        float gz = z + 5.7f; S("slab").Mid(V(x, .1f, gz - .5f), V(1.1f, .22f, 1.7f)); S("column").Hex(V(x - .5f, 0, gz + .4f), V(x + .5f, 0, gz + .4f), V(x + .5f, 0, gz + .65f), V(x - .5f, 0, gz + .65f), V(x - .42f, 1.5f, gz + .4f), V(x + .42f, 1.5f, gz + .4f), V(x + .42f, 1.5f, gz + .65f), V(x - .42f, 1.5f, gz + .65f)); S("brass").Tube(14, (V(x, 1.05f, gz + .385f), .2f, .2f), (V(x, 1.05f, gz + .4f), .2f, .2f)); Lamps.Add(new Lamp { Pos = V(x, .8f, gz - .4f), Col = Palette.Gold, Range = 4, Flicker = .2f }); Block(x - .5f, gz - 1, x + .5f, gz + .7f);
    }
    void Gear(Vector3 at, Quaternion q, float r, float w)
    {
        int n = Mathf.RoundToInt(r * 9); var s = S("brass"); Vector3 P(float a, float d, float h) => at + q * V(Mathf.Cos(a) * d, h, Mathf.Sin(a) * d);
        for (int i = 0; i < 28; i++) { float a = i / 28f * Mathf.PI * 2, b = (i + 1) / 28f * Mathf.PI * 2; s.Hex(P(a, r * .72f, -w), P(b, r * .72f, -w), P(b, r, -w), P(a, r, -w), P(a, r * .72f, w), P(b, r * .72f, w), P(b, r, w), P(a, r, w)); }
        for (int i = 0; i < n; i++) { float a = i / (float)n * Mathf.PI * 2, h = Mathf.PI / n * .55f; s.Hex(P(a - h, r * .98f, -w), P(a + h, r * .98f, -w), P(a + h * .7f, r * 1.14f, -w), P(a - h * .7f, r * 1.14f, -w), P(a - h, r * .98f, w), P(a + h, r * .98f, w), P(a + h * .7f, r * 1.14f, w), P(a - h * .7f, r * 1.14f, w)); }
        for (int i = 0; i < 5; i++) { float a = i / 5f * Mathf.PI * 2, h = .1f * r; var side = q * V(-Mathf.Sin(a), 0, Mathf.Cos(a)) * h; Vector3 a0 = P(a, r * .1f, -w * .7f), a1 = P(a, r * .75f, -w * .7f), u = q * V(0, w * 1.4f, 0); s.Hex(a0 - side, a1 - side, a1 + side, a0 + side, a0 - side + u, a1 - side + u, a1 + side + u, a0 + side + u); } s.Tube(12, (P(0, 0, -w * 1.4f), r * .2f, r * .2f), (P(0, 0, w * 1.4f), r * .2f, r * .2f));
    }
    void Crystal(Vector3 at, float h) { for (int i = 0; i < 4; i++) { float a = i * 1.7f + at.x; var top = at + V(Mathf.Cos(a) * h * .35f, h * (1 - i * .17f), Mathf.Sin(a) * h * .35f); S("crystal").Tube(6, (at + V(Mathf.Cos(a) * .08f, -.2f, Mathf.Sin(a) * .08f), h * .1f, h * .1f), (Vector3.Lerp(at, top, .75f), h * .13f, h * .13f), (top, .01f, .01f)); } Lamps.Add(new Lamp { Pos = at + V(0, h * .6f, 0), Col = new Color(.45f, .7f, 1) * 1.2f, Range = 4.5f, Flicker = .1f }); Block(at.x - .2f, at.z - .2f, at.x + .2f, at.z + .2f); }
    void QuarryOf()
    {
        float x = Quarry.x, z = Quarry.y; Gear(V(x + 3.6f, 1.2f, z + 3.9f), Quaternion.Euler(74, 24, 0), 2.6f, .2f); Block(x + 2, z + 3.4f, x + 5.2f, z + 4.6f); Gear(V(x - 4.2f, .5f, z + 3.4f), Quaternion.Euler(62, -40, 0), 1.6f, .15f); Block(x - 5, z + 2.9f, x - 3.4f, z + 3.9f); Gear(V(x + .3f, .07f, z - .3f), Quaternion.Euler(0, 12, 0), 1.9f, .06f); Gear(V(x + 4.6f, .35f, z - 3), Quaternion.Euler(24, 60, 10), 1.1f, .12f); Block(x + 4, z - 3.6f, x + 5.2f, z - 2.4f);
        Crystal(V(x - 3.4f, 0, z - 3.6f), 1.5f); Crystal(V(x + 5.4f, 0, z + .8f), 1.9f); Crystal(V(x - 1.6f, 0, z + 5), 1.2f);
        // A crane that was lifting something when the day stopped.
        S("beam").Tube(6, (V(x - 5, 0, z), .13f, .13f), (V(x - 4.8f, 4.4f, z), .1f, .1f)).Tube(6, (V(x - 5, 3.7f, z), .1f, .1f), (V(x - 2.3f, 4.9f, z), .07f, .07f)).Tube(5, (V(x - 5.7f, 0, z + .8f), .08f, .08f), (V(x - 4.85f, 3.2f, z), .07f, .07f)); S("iron").Tube(5, (V(x - 2.4f, 4.85f, z), .025f, .025f), (V(x - 2.4f, 2.7f, z), .025f, .025f)); S("column").Mid(V(x - 2.4f, 2.3f, z), V(.9f, .8f, .9f)); Block(x - 5.2f, z - .2f, x - 4.7f, z + .2f);
    }
    void Throne(float x, float z)
    {
        S("column").Box(V(x - 2.6f, 0, z + 5), V(x + 2.6f, .22f, z + 7.6f)).Box(V(x - 2, .22f, z + 5.6f), V(x + 2, .44f, z + 7.6f)); S("wood").Box(V(x - .6f, .44f, z + 6.2f), V(x + .6f, 1.05f, z + 7.1f)).Box(V(x - .6f, 1.05f, z + 6.9f), V(x + .6f, 2.9f, z + 7.15f)).Box(V(x + .95f, .44f, z + 6.4f), V(x + 1.5f, .8f, z + 6.95f)).Box(V(x + .95f, .8f, z + 6.85f), V(x + 1.5f, 1.5f, z + 6.95f)); S("red").Box(V(x - .45f, 1.05f, z + 6.2f), V(x + .45f, 1.12f, z + 6.9f)).Box(V(x - .42f, 1.2f, z + 6.86f), V(x + .42f, 2.6f, z + 6.91f)); for (int i = 0; i < 9; i++) { float a = (i - 4) * .3f; S("brass").Tube(5, (V(x + Mathf.Sin(a) * .4f, 2.9f + Mathf.Cos(a) * .25f, z + 7), .035f, .035f), (V(x + Mathf.Sin(a) * .85f, 2.9f + Mathf.Cos(a) * .8f, z + 7), .008f, .008f)); } Block(x - 2.6f, z + 5, x + 2.6f, z + 7.6f);
    }
    void PalaceOf()
    {
        float x = Palace.x, z = Palace.y; S("slab").Face(V(x - 4.2f, .025f, z - 6), V(x + 4.2f, .025f, z - 6), V(x + 4.2f, .025f, z + 6.6f), V(x - 4.2f, .025f, z + 6.6f)); S("red").Face(V(x - .9f, .035f, z - 6), V(x + .9f, .035f, z - 6), V(x + .9f, .035f, z + 5), V(x - .9f, .035f, z + 5)); foreach (int s in new[] { -1, 1 }) S("brass").Face(V(x + s * .9f - .05f, .04f, z - 6), V(x + s * .9f + .05f, .04f, z - 6), V(x + s * .9f + .05f, .04f, z + 5), V(x + s * .9f - .05f, .04f, z + 5));
        for (int i = 0; i < 5; i++) foreach (int s in new[] { -1, 1 })
        {
            float pz = Mathf.Floor(z - 5 + i * 2.5f) + .5f, px = Mathf.Floor(x + s * 4) + .5f; bool whole = !(i == 1 && s > 0) && !(i == 3 && s < 0); Pillar(px, pz, whole ? 4.6f : 1.6f, .4f, whole); Block(px - .4f, pz - .4f, px + .4f, pz + .4f); if (!whole) continue;
            // Long banners with the sun on them, faded at the hem.
            S("red").Hex(V(px - s * .5f, 1.5f, pz - .42f), V(px - s * .5f, 1.5f, pz + .42f), V(px - s * .46f, 1.5f, pz + .42f), V(px - s * .46f, 1.5f, pz - .42f), V(px - s * .5f, 4.2f, pz - .42f), V(px - s * .5f, 4.2f, pz + .42f), V(px - s * .46f, 4.2f, pz + .42f), V(px - s * .46f, 4.2f, pz - .42f)); S("brass").Mid(V(px - s * .52f, 3.2f, pz), V(.03f, .36f, .36f)).Mid(V(px - s * .5f, 4.22f, pz), V(.09f, .09f, 1.05f));
        }
        for (int i = 0; i < 4; i++) if (i != 0) S("column").Mid(V(Mathf.Floor(x - 4) + .5f, 5.25f, Mathf.Floor(z - 5 + i * 2.5f) + 1.75f - (i == 3 ? 100 : 0)), V(.8f, .45f, 2.9f));
        // Steps, a throne, and a small chair next to it.
        Throne(x, z);
        foreach (int s in new[] { -1, 1 }) { S("iron").Tube(8, (V(x + s * 2.2f, 0, z + 4.4f), .2f, .2f), (V(x + s * 2.2f, 1, z + 4.4f), .05f, .05f), (V(x + s * 2.2f, 1.2f, z + 4.4f), .24f, .24f)); S("coals").Blob(V(x + s * 2.2f, 1.22f, z + 4.4f), V(.2f, .12f, .2f), 8, .3f, 3); Lamps.Add(new Lamp { Pos = V(x + s * 2.2f, 1.7f, z + 4.4f), Col = Palette.Ember * 1.6f, Range = 6, Flicker = .3f }); }
    }
    void MarshOf()
    {
        float x = Marsh.x, z = Marsh.y; for (int i = 0; i < 700; i++) { float px = x + R(-7.5f, 7.5f), pz = z + R(-7.5f, 7.5f), d = Pool(px, pz); if (d < .82f || d > 1.32f) continue; float a = R(0, 3.14f), k = R(.7f, 1.1f), y = Height(px, pz) - .05f; for (int q = 0; q < 2; q++) S("blades").Card(V(px, y, pz), V(Mathf.Cos(a + q * 1.57f), 0, Mathf.Sin(a + q * 1.57f)) * .2f, V(R(-.1f, .1f), R(.8f, 1.4f), R(-.1f, .1f)), Vector3.up, Vector3.up, new(.5f * k, .5f * k, .4f * k, 0), new(.95f * k, .95f * k, .6f * k, 1)); }
        // Drowned trees with candles on their branches.
        foreach (var (tx, tz) in new[] { (-5.6f, -2.4f), (0f, 5.2f), (6.2f, 1f), (-1.4f, -5.4f), (-6.2f, 4.6f) })
        {
            var b = V(x + tx, Height(x + tx, z + tz) - .2f, z + tz); float h = R(3, 4.2f); var top = b + V(R(-.5f, .5f), h, R(-.5f, .5f)); S("bark").Tube(8, (b, .4f, .4f), (b + V(0, .5f, 0), .2f, .2f), (Vector3.Lerp(b, top, .6f), .13f, .13f), (top, .03f, .03f)); Block(b.x - .3f, b.z - .3f, b.x + .3f, b.z + .3f);
            for (int i = 0; i < 5; i++) { float a = i * 1.35f + tx, y = R(.45f, .9f); var o = Vector3.Lerp(b, top, y); var e = o + V(Mathf.Cos(a) * 1.1f, R(.2f, .7f), Mathf.Sin(a) * 1.1f); S("bark").Tube(5, (o, .06f, .06f), (Vector3.Lerp(o, e, .6f) + V(0, -.1f, 0), .04f, .04f), (e, .015f, .015f)); if (i % 2 == 0) { S("linen").Tube(6, (e, .04f, .04f), (e + V(0, .16f, 0), .035f, .035f)); S("flame").Blob(e + V(0, .23f, 0), V(.03f, .07f, .03f), 6); } } Lamps.Add(new Lamp { Pos = b + V(.4f, 2.4f, -.3f), Col = Palette.Gold * 1.1f, Range = 5, Flicker = .35f });
        }
        for (int i = 0; i < 26; i++) { float px = x + R(-6, 6), pz = z + R(-6, 6), d = Pool(px, pz); if (d > .8f) continue; S("leaf_flat").Tube(9, (V(px, -.265f, pz), .26f, .26f), (V(px, -.255f, pz), .26f, .26f)); if (i % 3 == 0) S("rosy").Blob(V(px, -.2f, pz), V(.08f, .07f, .08f), 7, .3f, i); }
    }
    void TowerOf()
    {
        float x = Tower.x, z = Tower.y + 2.6f; S("slab").Tube(24, (V(x, -.1f, z), 3.5f, 3.5f), (V(x, .14f, z), 3.4f, 3.4f)); S("stone").Tube(20, (V(x, 0, z), 2.7f, 2.7f), (V(x, 4.4f, z), 2.45f, 2.45f)); S("column").Tube(20, (V(x, 4.3f, z), 2.75f, 2.75f), (V(x, 4.7f, z), 2.75f, 2.75f)); for (int i = 0; i < 10; i++) { float a = i / 10f * Mathf.PI * 2; S("column").Tube(8, (V(x + Mathf.Cos(a) * 2.7f, 0, z + Mathf.Sin(a) * 2.7f), .16f, .16f), (V(x + Mathf.Cos(a) * 2.6f, 4.4f, z + Mathf.Sin(a) * 2.6f), .13f, .13f)); if (i % 2 == 0) S("window").Face(V(x + Mathf.Cos(a + .22f) * 2.66f, 1.7f, z + Mathf.Sin(a + .22f) * 2.66f), V(x + Mathf.Cos(a + .42f) * 2.66f, 1.7f, z + Mathf.Sin(a + .42f) * 2.66f), V(x + Mathf.Cos(a + .42f) * 2.6f, 2.9f, z + Mathf.Sin(a + .42f) * 2.6f), V(x + Mathf.Cos(a + .22f) * 2.6f, 2.9f, z + Mathf.Sin(a + .22f) * 2.6f), 0, true); }
        S("brass").Blob(V(x, 4.6f, z), V(2.5f, 2.3f, 2.5f), 20).Tube(12, (V(x - .5f, 5.6f, z - .6f), .34f, .34f), (V(x - 1.7f, 8.1f, z - 2.3f), .26f, .26f), (V(x - 1.75f, 8.2f, z - 2.4f), .33f, .33f), (V(x - 1.95f, 8.6f, z - 2.7f), .33f, .33f)); S("wood").Box(V(x - .55f, .1f, z - 2.85f), V(x + .55f, 2.2f, z - 2.5f)); Lamps.Add(new Lamp { Pos = V(x, 2.4f, z - 3.4f), Col = Palette.Gold * 1.2f, Range = 6, Flicker = .1f }); Block(x - 2.2f, z - 2.2f, x + 2.2f, z + 2.2f); Block(x - 1.5f, z - 2.8f, x + 1.5f, z + 2.8f); Block(x - 2.8f, z - 1.5f, x + 2.8f, z + 1.5f);
        // A model of the heavens. It ought to turn.
        float mx = Tower.x - 4, mz = Tower.y - 2.6f; S("column").Tube(10, (V(mx, -.1f, mz), .6f, .6f), (V(mx, .3f, mz), .45f, .45f), (V(mx, 1, mz), .3f, .3f)); S("crystal").Blob(V(mx, 1.9f, mz), V(.2f, .2f, .2f), 12); Lamps.Add(new Lamp { Pos = V(mx, 1.9f, mz), Col = new Color(.6f, .75f, 1), Range = 4, Flicker = .05f }); Block(mx - .4f, mz - .4f, mx + .4f, mz + .4f);
        for (int k = 0; k < 3; k++) { var ring = new Shape(); for (int i = 0; i < 32; i++) { float a = i / 32f * Mathf.PI * 2, b = (i + 1.05f) / 32f * Mathf.PI * 2, r = .5f + k * .22f; ring.Tube(4, (V(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0), .025f, .025f), (V(Mathf.Cos(b) * r, Mathf.Sin(b) * r, 0), .025f, .025f)); } ring.Blob(V(.5f + k * .22f, 0, 0), Vector3.one * .07f, 8); var t = new GameObject("Ring").transform; t.SetParent(transform, false); t.position = V(mx, 1.9f, mz); t.localRotation = Quaternion.Euler(k * 37, k * 60, 0); ring.Put("Brass", Art.Scene("brass"), t); rings.Add(t); }
    }
    readonly List<Transform> rings = new();

    /// Strings of flags and paper lanterns between the houses.
    void Bunting()
    {
        void Line(Vector3 a, Vector3 b, int n)
        {
            Vector3 P(float t) => Vector3.Lerp(a, b, t) + Vector3.down * Mathf.Sin(t * Mathf.PI) * .7f; for (int i = 0; i < 12; i++) S("beam").Tube(4, (P(i / 12f), .012f, .012f), (P((i + 1) / 12f), .012f, .012f)); string[] c = { "red", "blue", "linen", "yellow" }; var r = (b - a).normalized;
            for (int i = 1; i < n; i++) { var p = P(i / (float)n); if (i % 4 == 0) { S("lantern").Blob(p + V(0, -.2f, 0), V(.13f, .16f, .13f), 8); Lamps.Add(new Lamp { Pos = p + V(0, -.3f, 0), Col = Palette.Gold * .8f, Range = 4, Flicker = .1f }); } else { var n1 = Vector3.Cross(r, Vector3.up) * .012f; S(c[i % 4]).Hex(p - r * .15f - n1, p + r * .15f - n1, p + r * .15f + n1, p - r * .15f + n1, p + V(0, -.36f, 0) - r * .01f - n1, p + V(0, -.36f, 0) + r * .01f - n1, p + V(0, -.36f, 0) + r * .01f + n1, p + V(0, -.36f, 0) - r * .01f + n1); } }
        }
        Line(V(25.2f, 4.8f, 16), V(35, 4.8f, 17), 17); Line(V(25.2f, 4.8f, 16), V(35, 4.8f, 8), 17);
        // A market stall and a well.
        float x = 27.2f, z = 17.2f; foreach (float px in new[] { -.9f, .9f }) foreach (float pz in new[] { -.5f, .5f }) S("beam").Tube(5, (V(x + px, 0, z + pz), .05f, .05f), (V(x + px, pz < 0 ? 1.9f : 2.2f, z + pz), .045f, .045f)); for (int i = 0; i < 6; i++) { float a = x - 1.1f + i * .37f; S(i % 2 == 0 ? "red" : "linen").Hex(V(a, 1.8f, z - .8f), V(a + .37f, 1.8f, z - .8f), V(a + .37f, 2.3f, z + .7f), V(a, 2.3f, z + .7f), V(a, 1.84f, z - .8f), V(a + .37f, 1.84f, z - .8f), V(a + .37f, 2.34f, z + .7f), V(a, 2.34f, z + .7f)); } S("wood").Box(V(x - .95f, .55f, z - .5f), V(x + .95f, .68f, z + .3f)).Box(V(x - .85f, 0, z - .4f), V(x + .85f, .55f, z + .2f)); for (int i = 0; i < 16; i++) S(i % 3 == 0 ? "rosy" : i % 3 == 1 ? "yellow" : "leaf_flat").Blob(V(x - .8f + i % 8 * .22f, .75f, z - .3f + i / 8 * .25f), Vector3.one * .085f, 7, .15f, i); Block(x - .9f, z - .5f, x + .9f, z + .3f);
        float wx = 33.4f, wz = 12; S("stone").Tube(14, (V(wx, -.1f, wz), .72f, .72f), (V(wx, .75f, wz), .7f, .7f)); S("glass_dark").Tube(14, (V(wx, .755f, wz), .54f, .54f), (V(wx, .76f, wz), .54f, .54f)); foreach (int s in new[] { -1, 1 }) S("beam").Tube(5, (V(wx + s * .62f, .5f, wz), .05f, .05f), (V(wx + s * .62f, 1.9f, wz), .05f, .05f)); S("beam").Tube(6, (V(wx - .66f, 1.55f, wz), .06f, .06f), (V(wx + .66f, 1.55f, wz), .06f, .06f)); foreach (int s in new[] { -1, 1 }) S("roof").Hex(V(wx - .85f, 1.75f, wz + s * .65f), V(wx + .85f, 1.75f, wz + s * .65f), V(wx + .85f, 2.2f, wz), V(wx - .85f, 2.2f, wz), V(wx - .85f, 1.83f, wz + s * .65f), V(wx + .85f, 1.83f, wz + s * .65f), V(wx + .85f, 2.28f, wz), V(wx - .85f, 2.28f, wz)); Block(wx - .4f, wz - .4f, wx + .4f, wz + .4f);
    }
    public void Turn(float dt) { if (sails && Wind) sails.Rotate(0, 0, dt * 34, Space.Self); for (int i = 0; i < rings.Count; i++) rings[i].Rotate(0, dt * (12 + i * 9), 0, Space.Self); }

    /// A little picture of the whole valley, one pixel for each metre.
    Texture2D chart;
    public Texture2D Chart()
    {
        if (chart) Destroy(chart); var t = chart = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        for (int x = 0; x < W; x++) for (int z = 0; z < H; z++) { var p = new Vector2(x + .5f, z + .5f); float e = Edge(p.x, p.y); Color c = Pool(p.x, p.y) < 1 ? Palette.Water : e > .4f ? (e < 1.6f ? Palette.SoilDark : Palette.Ink) : PathDist(p) < 1.6f || Paved(p, .2f) ? Palette.Path : solid[x, z] ? Palette.LeafDark : Palette.Grass; c.a = e > 1.6f ? .0f : 1; t.SetPixel(x, z, c); } t.Apply(); return t;
    }
}

/// Butterflies, drifting seeds, fireflies at dusk and birds high up. Only for beauty.
public class Life : MonoBehaviour
{
    class Fly { public Transform t, l, r; public Vector3 home; public float seed; } readonly List<Fly> flies = new(); readonly List<(Transform t, Transform l, Transform r, float seed)> birds = new(); Transform[] motes; Vector3[] at; Material dust, spark;
    void Start()
    {
        var wing = new Shape().Face(new(0, 0, -.07f), new(.13f, 0, -.09f), new(.12f, 0, .08f), new(0, 0, .06f)).Face(new(0, -.002f, .06f), new(.12f, -.002f, .08f), new(.13f, -.002f, -.09f), new(0, -.002f, -.07f)).Mesh(); var far = new Shape().Hex(new(0, 0, -.2f), new(1, 0, -.35f), new(1, 0, -.2f), new(0, 0, .2f), new(0, .03f, -.2f), new(1, .03f, -.35f), new(1, .03f, -.2f), new(0, .03f, .2f)).Mesh(); Color[] c = { Palette.Gold, Palette.Rose, new(.45f, .7f, 1, 1), Palette.GoldLight };
        (Transform, Transform, Transform) Pair(string n, Mesh m, Material mat) { var b = new GameObject(n).transform; b.SetParent(transform); var l = Shape.Put("L", m, mat, b, false).transform; var r = Shape.Put("R", m, mat, b, false).transform; l.localScale = new(-1, 1, 1); return (b, l, r); }
        for (int i = 0; i < 34; i++) { var w = World.Places[i % World.Places.Length]; if (w.c == World.Dial) continue; var (t, l, r) = Pair("Butterfly", wing, Art.Surf("white", c[i % 4], 1, 0, 8, 0, .5f)); var p = Random.insideUnitCircle * w.r; flies.Add(new Fly { t = t, l = l, r = r, home = new(w.c.x + p.x, .8f, w.c.y + p.y), seed = i * 7.3f }); }
        for (int i = 0; i < 9; i++) { var (t, l, r) = Pair("Bird", far, Art.Surf("white", new Color(.1f, .1f, .14f), 1)); birds.Add((t, l, r, i * 2.1f)); }
        dust = Art.Surf("white", new Color(1, .93f, .72f), 1, 0, 8, 0, .9f); spark = Art.Surf("white", new Color(.85f, 1, .45f), 1, 0, 8, 0, 4); var bit = new Shape().Mid(Vector3.zero, Vector3.one).Mesh(); motes = new Transform[70]; at = new Vector3[70]; for (int i = 0; i < 70; i++) { motes[i] = Shape.Put("Mote", bit, dust, transform, false).transform; at[i] = new(Random.Range(-11f, 11), Random.Range(.2f, 4), Random.Range(-11f, 11)); }
    }
    void Update()
    {
        var g = Game.I; if (!g || !g.P) return; float T = Time.time; World.I.Turn(Time.deltaTime); var eye = g.Cam.transform.position; bool dusk = g.Sun.Day > .74f || g.Sun.Night > 0;
        foreach (var f in flies) { var p = f.home + new Vector3(Mathf.Sin(T * .5f + f.seed) * 1.8f, Mathf.Sin(T * 1.9f + f.seed) * .35f + .3f, Mathf.Cos(T * .37f + f.seed * 2) * 1.8f); var d = p - f.t.position; if (d.sqrMagnitude > 1e-6f) f.t.rotation = Quaternion.LookRotation(new(d.x, 0, d.z + 1e-4f)); f.t.position = p; float a = Mathf.Sin(T * 19 + f.seed) * 62; f.l.localRotation = Quaternion.Euler(0, 0, -a); f.r.localRotation = Quaternion.Euler(0, 0, a); }
        foreach (var (t, l, r, s) in birds) { float a = T * .11f + s * .09f + (s > 9 ? 3 : 0), R = 26 + s * .8f; var p = new Vector3(46 + Mathf.Cos(a) * R, 22 + Mathf.Sin(T * .3f + s) * 1.5f, 38 + Mathf.Sin(a) * R); t.SetPositionAndRotation(p, Quaternion.LookRotation(new(-Mathf.Sin(a), 0, Mathf.Cos(a)))); float w = Mathf.Sin(T * 5 + s) * (Mathf.Sin(T * .6f + s) > 0 ? 34 : 6) + 8; l.localRotation = Quaternion.Euler(0, 0, -w); r.localRotation = Quaternion.Euler(0, 0, w); }
        // Seeds and dust float past wherever the camera is; at dusk they are fireflies.
        for (int i = 0; i < motes.Length; i++) { var o = at[i] + new Vector3(T * .35f + Mathf.Sin(T * .7f + i) * .4f, Mathf.Sin(T * .5f + i * 1.7f) * .35f, Mathf.Cos(T * .4f + i) * .5f); var p = new Vector3(eye.x + Mathf.Repeat(o.x - eye.x + 11, 22) - 11, 0, eye.z + Mathf.Repeat(o.z - eye.z + 11, 22) - 11); p.y = Mathf.Max(0, World.I.Height(p.x, p.z)) + at[i].y * (dusk ? .5f : 1); motes[i].position = p; motes[i].localScale = Vector3.one * (dusk ? .05f * Mathf.Clamp01(Mathf.Sin(T * 1.6f + i * 2.3f) * 2) : .022f); motes[i].GetComponent<MeshRenderer>().sharedMaterial = dusk ? spark : dust; }
    }
}
