using UnityEngine;

/// The three heroes, the weapons they carry, the guard, bear and raven, and the small things that lie about.
public partial class Body
{
    /// 0 travelling clothes, 1 the night plate, 2 the night plate and the crown, 3 the gold mask, 4 midnight and noon in one.
    public static int Regal;
    /// Armour forged out of night-iron: black plates with gold edges, a closed mask with two violet eyes, a high collar and a long cloak.
    void NightPlate()
    {
        bool all = Regal == 4; Color iron = all ? C(0x343A5C) : C(0x7E8596), dull = all ? C(0x1E2138) : C(0x4B5060), pit = C(0x14151D), gold = all ? C(0xD0912C) : C(0xC78A32), leather = C(0x3E2C22), cloth = all ? C(0x27357E) : Regal == 3 ? C(0x4A2A66) : Hero == 1 ? C(0x8A2430) : Hero == 2 ? C(0x2C3F86) : C(0x1D5F4C), eye = Regal >= 3 ? C(0xFFD98A) : C(0xB892FF);
        Person(new Look { Coat = cloth * .62f, CoatDark = cloth * .4f, Trim = leather, Shirt = pit, Trousers = C(0x23232E), Boot = dull, Skin = pit, Hair = pit, Metal = gold, Gloves = true, Shoulder = Hero == 1 ? .27f : .3f, Bulk = Hero == 1 ? 1 : 1.12f, Hem = -.52f, Flare = .31f }); var chest = j["chest"]; var head = J("head", chest, V(0, .5f, .015f));
        // A breastplate in clean sheets: chest, three bands over the belly, dark seams, and one gold line round the edge.
        Vox(chest, .024f, v => { v.Limb(V(0, .03f, .01f), V(0, .2f, .015f), W(.2f, .165f), W(.24f, .19f), dull, 3.6f, .05f, Metal).Limb(V(0, .18f, .02f), V(0, .43f, .01f), W(.275f, .205f), W(.25f, .175f), iron, 3.4f, .05f, Metal); foreach (int s in new[] { -1, 1 }) v.Ball(V(s * .115f, .3f, .135f), V(.13f, .1f, .1f), iron, 2.8f, Metal);
            v.Paint(pit, p => p.y < .19f && Mathf.Repeat(p.y + .002f, .058f) < .013f || p.z > .1f && Mathf.Abs(p.x) < .012f && p.y > .2f).Paint(gold, p => p.y > .183f && p.y < .208f || p.y > .405f, Metal).Tone(p => .82f + .3f * Mathf.Clamp01((p.y - .05f) / .35f) - (p.z < 0 ? .12f : 0)); });
        Vox(chest, .02f, v => v.Ball(V(0, .315f, .235f), V(.062f, .062f, .035f), gold, 2, Metal).Ball(V(0, .315f, .262f), V(.034f, .034f, .025f), eye, 2, Glows));
        // The cowl: cloth over the shoulders, held by two gold discs.
        Vox(chest, .026f, v => v.Limb(V(0, .3f, -.02f), V(0, .53f, -.015f), W(.37f, .255f), W(.185f, .19f), cloth, 2.4f, .04f, Cloth, p => !(p.z > .06f && Mathf.Abs(p.x) < .1f + (.53f - p.y) * .25f)).Tone(p => .74f + .36f * Mathf.Abs(Mathf.Sin(Mathf.Atan2(p.x, p.z) * 7 + p.y * 5))).Paint(gold, p => p.y < .325f, Metal)); foreach (int s in new[] { -1, 1 }) Vox(chest, .02f, v => v.Ball(V(s * .185f, .385f, .185f), V(.055f, .055f, .035f), gold, 2, Metal).Ball(V(s * .185f, .385f, .21f), V(.024f, .024f, .02f), pit, 2));
        foreach (int s in new[] { -1, 1 })
        {
            string e = s < 0 ? "L" : "R"; Vox(j["arm" + e], .024f, v => v.Limb(V(s * .02f, -.02f, 0), V(s * .02f, -.2f, 0), W(.115f, .12f), W(.095f, .1f), dull, 3, 0, Metal).Paint(pit, p => Mathf.Abs(p.y + .075f) < .012f || Mathf.Abs(p.y + .14f) < .012f).Ball(V(s * .035f, .02f, 0), V(.165f, .115f, .17f), iron, 2.5f, Metal).Cut(p => p.y < -.03f && Mathf.Abs(p.x - s * .02f) > .118f).Paint(gold, p => p.y > -.04f && p.y < -.012f && (Mathf.Abs(p.x - s * .02f) > .1f || Mathf.Abs(p.z) > .11f), Metal).Tone(p => .84f + .26f * Mathf.Clamp01((p.y + .1f) / .2f)).Box(V(s * .05f, .04f, .16f), V(.026f, .026f, .03f), gold, Metal).Box(V(s * .05f, .04f, -.16f), V(.026f, .026f, .03f), gold, Metal));
            Vox(j["fore" + e], .024f, v => v.Limb(V(0, -.03f, 0), V(0, -.24f, 0), W(.108f, .112f), W(.082f, .086f), iron, 3.2f, 0, Metal).Paint(gold, p => p.y > -.055f || p.y < -.222f, Metal).Paint(pit, p => Mathf.Abs(p.y + .14f) < .011f).Box(V(s * .1f, -.09f, 0), V(.03f, .1f, .05f), iron * 1.1f, Metal));
            Vox(j["leg" + e], .026f, v => v.Limb(V(s * .01f, -.1f, .01f), V(s * .01f, -.34f, .01f), W(.112f, .122f), W(.092f, .1f), dull, 3.4f, 0, Metal).Paint(pit, p => Mathf.Abs(p.y + .2f) < .012f));
            Vox(j["shin" + e], .026f, v => v.Limb(V(0, -.03f, .01f), V(0, -.35f, .01f), W(.098f, .106f), W(.086f, .096f), iron, 3.4f, 0, Metal).Ball(V(0, .02f, .075f), V(.08f, .09f, .065f), iron * 1.12f, 2.6f, Metal).Paint(gold, p => p.y < -.325f || p.y > -.075f && p.y < -.052f, Metal).Paint(pit, p => p.z > .08f && Mathf.Abs(p.x) < .01f && p.y < -.09f));
        }
        // The face is a mask: heavy brow, deep eyes, hard cheeks, a mouth that is only a line. Night-iron first; later, the last of the sun.
        Color face = all ? C(0xB57A26) : Regal == 3 ? C(0xBC8230) : iron, line = all ? C(0x3A2030) : Regal == 3 ? C(0x4A2510) : pit; Vox(head, .022f, v => v.Limb(V(0, -.09f, -.02f), V(0, .27f, -.02f), W(.12f, .13f), W(.12f, .13f), pit, 3)); int bare = head.childCount; Vox(head, .0155f, v =>
        {
            float Wide(float y) => y < -.04f ? Mathf.Lerp(.052f, .1f, (y + .115f) / .075f) : y < .09f ? Mathf.Lerp(.1f, .128f, (y + .04f) / .13f) : Mathf.Lerp(.128f, .116f, (y - .09f) / .17f);
            float Deep(float x, float y)
            {
                float a = Mathf.Abs(x), w = Wide(y), z = .172f - a * a / (w * w) * .055f - Mathf.Max(0, y - .19f) * .35f; if (y > .16f && y < .196f) z += .02f * (1 - a / .16f); if (a > .022f && a < .1f && y > .115f && y < .156f - a * .06f) z -= .036f;
                float nose = .013f + (.15f - y) * .13f; if (y > .035f && y < .165f && a < nose) z += .012f + (.165f - y) * .2f * (1 - a / nose * .5f); float cx = (a - .078f) / .036f, cy = (y - .078f) / .034f; z += .014f * Mathf.Max(0, 1 - cx * cx - cy * cy); if (y < -.05f && a < .042f) z += .013f; if (Mathf.Abs(y + .008f) < .008f && a < .05f) z -= .02f; return z;
            }
            v.Fill(V(-.14f, -.115f, .05f), V(.14f, .27f, .26f), face, p => Mathf.Abs(p.x) < Wide(p.y) && p.z < Deep(p.x, p.y), Metal).Tone(p => .7f + .42f * Mathf.Clamp01((p.z - .09f) / .1f) + (p.y > .16f && p.y < .2f ? .1f : 0));
            v.Paint(line, p => { float a = Mathf.Abs(p.x); return p.z > .08f && (a > .024f && a < .098f && p.y > .115f && p.y < .154f - a * .06f || Mathf.Abs(p.y + .008f) < .009f && a < .05f || p.y < .115f && p.y > -.085f && Mathf.Abs(a - .108f + (.1f - p.y) * .22f) < .006f); });
            if (Regal == 3) v.Paint(line, p => p.y > .2f && p.z > .06f && Mathf.Abs(Mathf.Repeat(Mathf.Atan2(p.x, p.y - .13f) / .32f + .5f, 1) - .5f) < .07f).Paint(line, p => p.z > .08f && Mathf.Abs(Mathf.Abs(p.x) - .06f) < .006f && p.y < .112f && p.y > .015f); else v.Paint(gold, p => p.z > .06f && (new Vector2(Mathf.Abs(p.x) - .098f, p.y - .22f).magnitude < .012f || new Vector2(Mathf.Abs(p.x) - .062f, p.y + .06f).magnitude < .011f), Metal);
            foreach (int s in new[] { -1, 1 }) v.Fill(V(-.1f, .118f, .1f), V(.1f, .15f, .2f), eye, p => p.x * s > .036f && p.x * s < .082f && p.y > .122f + p.x * s * .05f && p.y < .138f + p.x * s * .05f && p.z < Deep(p.x, p.y) + .014f && p.z > .1f, Glows);
        });
        for (int i = bare; i < head.childCount; i++) head.GetChild(i).name = "face";
        // The hood of the cloak, drawn up over the head, with a gold hem round the face.
        float Gap(float y) => y < .06f ? .138f : .138f * Mathf.Sqrt(Mathf.Max(0, 1 - (y - .06f) * (y - .06f) / (.2f * .2f)));
        Vox(head, .022f, v => v.Limb(V(0, -.15f, -.02f), V(0, .16f, -.01f), W(.2f, .205f), W(.19f, .215f), cloth, 2.5f, .038f, Cloth, p => !(p.z > .02f && Mathf.Abs(p.x) < Gap(p.y))).Limb(V(0, .16f, -.01f), V(0, .3f, -.025f), W(.19f, .215f), W(.135f, .165f), cloth, 2.5f, .038f, Cloth, p => !(p.z > .02f && Mathf.Abs(p.x) < Gap(p.y))).Limb(V(0, .3f, -.025f), V(0, .37f, -.06f), W(.135f, .165f), W(.05f, .07f), cloth, 2.3f)
            .Tone(p => .72f + .34f * Mathf.Abs(Mathf.Sin(p.z * 21 + p.y * 9))).Paint(gold, p => p.z > .03f && Mathf.Abs(p.x) < Gap(p.y) + .024f && p.y < .285f, Metal));
        // The crown goes on over the hood: a plain band, eight points, and one stone.
        if (Regal >= 2) Vox(head, .02f, v =>
        {
            var g = C(0xDDA03C); v.Limb(V(0, .225f, -.015f), V(0, .275f, -.018f), W(.2f, .222f), W(.198f, .22f), g, 2.4f, .03f, Metal).Tone(p => p.y < .24f || p.y > .262f ? 1.1f : .7f);
            for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4, x = Mathf.Sin(a), z = Mathf.Cos(a), h = i == 0 ? .21f : i % 2 == 0 ? .15f : .1f; v.Limb(V(x * .186f, .265f, z * .207f - .015f), V(x * .2f, .27f + h, z * .22f - .015f), W(.042f, .026f), W(.006f, .006f), g, 2.4f, 0, Metal); if (i % 2 == 0) v.Ball(V(x * .19f, .285f, z * .212f - .015f), V(.03f, .03f, .03f), g * 1.1f, 2, Metal); } v.Ball(V(0, .262f, .212f), V(.03f, .036f, .022f), eye, 2, Glows);
        });
        Vox(J("back", chest, V(0, 0, 0)), .03f, v => v.Box(V(0, .2f, -.23f), V(.1f, .1f, .04f), gold, Metal)); Cape(chest, cloth, cloth * .5f, gold, all ? 1.12f : Regal >= 2 ? 1.02f : .9f, all ? .56f : Regal >= 2 ? .42f : .36f, false); if (all) Ultimate(chest, iron, gold, eye); Weapons(leather, gold); var l = J("lamp", j["foreL"], V(0, -.33f, .02f)); Vox(l, .025f, v => Lantern(v, V(0, -.5f, 0), 1)); Height = Regal >= 2 ? 2.2f : 2.05f; size = 1.04f;
    }

    /// What midnight and noon add when they agree: winged shoulders, veins of light in the plate, a sun-crown, and the wheel of the hours behind the head.
    void Ultimate(Transform chest, Color iron, Color gold, Color light)
    {
        foreach (int s in new[] { -1, 1 })
        {
            string e = s < 0 ? "L" : "R"; Vox(j["arm" + e], .024f, v => { for (int i = 0; i < 4; i++) { float k = i * .055f; v.Limb(V(s * (.03f + k * .6f), .06f + k * .2f, .03f - k), V(s * (.2f + k * 1.5f), .3f - k * .9f, -.02f - k * 1.4f), W(.045f, .09f), W(.008f, .02f), i % 2 == 0 ? gold : iron, 2.6f, 0, Metal); } v.Limb(V(s * .03f, .05f, 0), V(s * .03f, .1f, 0), W(.13f, .14f), W(.08f, .09f), gold, 2.4f, 0, Metal).Ball(V(s * .06f, .02f, .165f), V(.045f, .045f, .03f), light, 2, Glows); });
            Vox(j["fore" + e], .022f, v => { for (int i = 0; i < 3; i++) v.Limb(V(s * .09f, -.06f - i * .06f, -.02f), V(s * .19f, .0f - i * .06f, -.09f), W(.025f, .045f), W(.006f, .01f), gold, 2.4f, 0, Metal); v.Fill(V(-.02f, -.21f, .05f), V(.02f, -.06f, .13f), light, p => Mathf.Abs(p.x + Mathf.Sin(p.y * 60) * .008f) < .011f && p.z > .088f, Glows); });
            Vox(j["shin" + e], .024f, v => v.Limb(V(0, .02f, .1f), V(0, .16f, .14f), W(.05f, .035f), W(.008f, .008f), gold, 2.4f, 0, Metal).Fill(V(-.02f, -.3f, .06f), V(.02f, -.1f, .13f), light, p => Mathf.Abs(p.x + Mathf.Sin(p.y * 50) * .008f) < .012f && p.z > .095f, Glows));
        }
        // Light runs out from the heart along the plate.
        Vox(chest, .02f, v => v.Fill(V(-.24f, .06f, .12f), V(.24f, .42f, .27f), light, p => { float a = Mathf.Abs(p.x), y = p.y - .315f, r = new Vector2(a, y).magnitude, q = Mathf.Repeat(Mathf.Atan2(a, y) / .785f + .5f, 1) - .5f; return r > .085f && r < .2f && Mathf.Abs(q) * r < .013f && p.z > .185f - a * a * 1.6f && p.z < .225f - a * a * 1.6f; }, Glows).Ball(V(0, .315f, .27f), V(.05f, .05f, .03f), light, 2, Glows));
        Vox(j["head"], .02f, v => { for (int i = 0; i < 7; i++) { float a = (i - 3) * .42f, x = Mathf.Sin(a), z = Mathf.Cos(a), h = i == 3 ? .4f : i % 2 == 1 ? .3f : .22f; v.Limb(V(x * .19f, .27f, z * .21f - .015f), V(x * .25f, .27f + h, z * .24f - .03f), W(.05f, .024f), W(.006f, .006f), gold, 2.4f, 0, Metal).Ball(V(x * .2f, .3f, z * .225f - .015f), V(.024f, .034f, .02f), light, 2, Glows); } });
        var halo = J("halo", chest, V(0, .62f, -.36f)); Vox(halo, .03f, v => { v.Fill(V(-1.15f, -1.15f, -.04f), V(1.15f, 1.15f, .04f), gold, p => { float r = new Vector2(p.x, p.y).magnitude, a = Mathf.Repeat(Mathf.Atan2(p.x, p.y) / Mathf.PI * 12 + .5f, 1) - .5f; int k = Mathf.RoundToInt(Mathf.Repeat(Mathf.Atan2(p.x, p.y) / Mathf.PI * 12 + 24, 24)) % 24; float far = k % 6 == 0 ? 1.12f : k % 2 == 0 ? .92f : .8f; return Mathf.Abs(r - .68f) < .036f || Mathf.Abs(r - .5f) < .018f || r > .7f && r < far && Mathf.Abs(a) < (far - r) * (k % 2 == 0 ? 1.1f : .8f) || r > .5f && r < .68f && k % 2 == 0 && Mathf.Abs(a) * r < .03f; }, Metal).Paint(light, p => { float r = new Vector2(p.x, p.y).magnitude; return Mathf.Abs(r - .68f) < .013f; }, Glows); for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6; v.Ball(V(Mathf.Sin(a) * .59f, Mathf.Cos(a) * .59f, 0), V(.032f, .032f, .05f), light, 2, Glows); } }); halo.gameObject.AddComponent<Spin>().Axis = Vector3.forward * 14;
    }

    void Gnomon()
    {
        if (Regal > 0) { NightPlate(); return; }
        Color leather = C(0x7A4B2C), brass = C(0xE6A02E); Color coat, dark; Look o;
        if (Hero == 1) { coat = C(0x9C2F35); dark = C(0x5E1C2A); o = new Look { Coat = C(0x4B5A46), CoatDark = C(0x323D32), Trim = leather, Shirt = C(0xD8C8A4), Trousers = C(0x4A3A34), Boot = C(0x5A3823), Skin = C(0xD9A080), Hair = C(0x7A3420), Metal = brass, Gloves = true, Shoulder = .225f, Bulk = .9f, Hem = -.26f, Flare = .25f }; }
        else if (Hero == 2) { coat = C(0x34406E); dark = C(0x1F2748); o = new Look { Coat = coat, CoatDark = dark, Trim = C(0x59463A), Shirt = C(0xAEB4C2), Trousers = C(0x2B2C38), Boot = C(0x3C3A44), Skin = Palette.Face, Hair = Palette.Hair, Metal = C(0xC9CED8), Pads = true, Gloves = true, Shoulder = .3f, Bulk = 1.16f, Hem = -.4f, Flare = .3f }; }
        else { coat = C(0x2C6A70); dark = C(0x1A4350); o = new Look { Coat = coat, CoatDark = dark, Trim = leather, Shirt = C(0xC9B58C), Trousers = C(0x39322F), Boot = C(0x4A2F20), Skin = Palette.Face, Hair = Palette.Hair, Metal = brass, Pads = true, Gloves = true, Shoulder = .285f, Bulk = 1.1f }; }
        Person(o); var chest = j["chest"]; var head = J("head", chest, V(0, .5f, .015f)); Color skin = o.Skin, hair = o.Hair, steel = C(0xB9C0CC);
        if (Hero != 2) Vox(chest, .03f, v => v.Limb(V(0, .36f, 0), V(0, .5f, .0f), W(.2f, .17f), W(.13f, .13f), Hero == 1 ? dark : C(0xB5532E), 3, .05f).Box(V(-.09f, .32f, .17f), V(.1f, .16f, .05f), Hero == 1 ? dark : C(0xB5532E)).Tone(p => .8f + .35f * Mathf.Abs(Mathf.Sin(p.y * 40))));   // scarf
        else Vox(chest, .03f, v => v.Limb(V(0, .06f, .01f), V(0, .3f, .02f), W(.225f, .185f), W(.31f, .215f), steel, 4, .05f, Metal).Limb(V(0, .28f, .02f), V(0, .44f, .01f), W(.31f, .215f), W(.17f, .15f), steel, 3.2f, .05f, Metal).Paint(brass, p => p.z > 0 && (Mathf.Abs(p.x) < .014f || p.y < .085f || Mathf.Abs(p.y - .3f - Mathf.Abs(p.x) * .2f) < .012f), Metal).Fill(V(-.08f, .17f, .18f), V(.08f, .33f, .27f), Palette.Gold, p => new Vector2(p.x, p.y - .24f).magnitude < .045f && p.z < .25f, Glows));
        // Straps across the chest and back, a pouch, and the broken hand of the great dial carried on the back.
        Vox(chest, .03f, v => { if (Hero != 2) v.Fill(V(-.27f, -.05f, -.2f), V(.27f, .45f, .22f), leather, p => { float d = Mathf.Abs(p.x + (p.y - .18f) * .85f); float depth = (.13f + Mathf.Clamp01(p.y / .3f) * .04f) * o.Bulk; return d < .042f && (p.z > depth - .02f && p.z < depth + .04f || p.z < -depth + .02f && p.z > -depth - .04f); }).Tone(p => Mathf.Repeat(p.y * 1.2f - p.x, .05f) < .012f ? 1.5f : 1).Box(V(0, .18f, .19f), V(.09f, .09f, .03f), brass, Metal); v.Box(V(.2f, -.07f, -.02f), V(.09f, .15f, .15f), leather * 1.15f).Box(V(.2f, -.02f, -.02f), V(.1f, .035f, .16f), leather * .8f).Box(V(.255f, -.05f, -.02f), V(.02f, .04f, .04f), brass, Metal); });
        Vox(J("back", chest, V(0, 0, 0)), .03f, v => v.Fill(V(-.6f, -.62f, -.36f), V(.6f, .8f, -.2f), brass, p =>
        {
            // Turned a quarter so it lies from the right shoulder to the left hip: ring, shaft, spade head.
            float a = p.x * .8f - (p.y - .12f) * .6f, b = p.x * .6f + (p.y - .12f) * .8f; if (p.z < -.33f || p.z > -.24f) return false; float r = new Vector2(a, b + .38f).magnitude;
            return Mathf.Abs(a) < .042f && b > -.27f && b < .32f || r < .15f && r > .07f || b >= .3f && b < .74f && Mathf.Abs(a) < (b < .42f ? .042f + (b - .3f) * 1.1f : (.74f - b) * .54f) && !(Mathf.Abs(a) < .035f && b > .42f && b < .52f);
        }, Metal).Tone(p => .7f + .4f * Mathf.Abs(Mathf.Sin(p.y * 13 + p.x * 9))).Box(V(.0f, .12f, -.24f), V(.12f, .12f, .15f), leather));
        if (Hero == 0) Vox(head, .022f, v => HairCap(Face(v, skin, hair), hair, .02f, .08f).Fill(V(-.13f, -.11f, .0f), V(.13f, .1f, .2f), hair, p => p.y < .085f - (.13f - Mathf.Abs(p.x)) * .22f && Mathf.Abs(p.x) < .122f - Mathf.Max(0, -p.y) * .55f && p.z < .158f + p.y * .12f && p.z > .02f && !(p.y > .026f && p.y < .05f && Mathf.Abs(p.x) < .036f)).Tone(p => p.y < .07f && p.z > .1f ? .82f + .36f * Mathf.Abs(Mathf.Sin(p.x * 70 + p.y * 12)) : 1));
        else if (Hero == 1)
        {
            Vox(head, .022f, v => HairCap(Face(v, skin, hair, .88f, false), hair, .02f, .05f).Fill(V(-.13f, .2f, .06f), V(.13f, .29f, .16f), hair, p => p.y > .205f + Mathf.Abs(p.x + .05f) * .5f && p.z < .148f && Mathf.Abs(p.x) < .12f).Tone(p => .88f + .2f * Mathf.Abs(Mathf.Sin(p.x * 55 + p.y * 20))));
            Vox(head, .024f, v => v.Limb(V(0, -.05f, -.02f), V(0, .2f, -.01f), W(.17f, .18f), W(.168f, .19f), coat, 2.7f, .04f, Cloth, p => !(p.z > .03f && Mathf.Abs(p.x) < .135f)).Limb(V(0, .19f, -.01f), V(0, .33f, -.04f), W(.168f, .19f), W(.08f, .1f), coat, 2.7f, .045f).Limb(V(0, .29f, -.05f), V(0, .3f, -.27f), W(.08f, .07f), W(.02f, .02f), coat * .85f, 2.6f).Tone(p => .82f + .3f * Mathf.Abs(Mathf.Sin(p.y * 24 + p.z * 14))).Wrap(brass, p => p.z > .09f && p.y > .2f && p.y < .26f && Mathf.Abs(p.x) > .1f, Metal));
            Vox(J("beard", head, V(.12f, .04f, .06f)), .022f, v => { for (int i = 0; i < 6; i++) v.Ball(V(.015f + i * .004f, -.04f - i * .068f, .05f + i * .006f), V(.042f - i * .003f, .045f, .04f - i * .003f), hair * (i % 2 == 0 ? 1.1f : .85f), 2.4f); v.Box(V(.038f, -.44f, .085f), V(.05f, .03f, .05f), brass, Metal).Limb(V(.038f, -.45f, .085f), V(.04f, -.53f, .09f), W(.03f, .03f), W(.01f, .01f), hair, 3); });
        }
        else
        {
            Vox(head, .024f, v => v.Limb(V(0, -.04f, .01f), V(0, .1f, .01f), W(.125f, .14f), W(.145f, .165f), steel, 3.6f, 0, Metal).Limb(V(0, .1f, .01f), V(0, .24f, .0f), W(.145f, .165f), W(.135f, .155f), steel, 3.4f, 0, Metal).Limb(V(0, .23f, .0f), V(0, .33f, -.01f), W(.135f, .155f), W(.06f, .075f), steel, 2.6f, 0, Metal)
                .Paint(C(0x11131C), p => p.z > .1f && (p.y > .125f && p.y < .16f && Mathf.Abs(p.x) < .105f || Mathf.Abs(p.x) < .014f && p.y < .125f && p.y > -.01f)).Paint(C(0x3A3F4C), p => p.z > .1f && p.y < .09f && Mathf.Abs(p.x) > .03f && Mathf.Repeat(p.x + .5f, .035f) < .013f).Fill(V(-.1f, .12f, .1f), V(.1f, .17f, .19f), Palette.ShadeLight, p => Mathf.Abs(Mathf.Abs(p.x) - .052f) < .02f && p.y > .134f && p.y < .152f && p.z < .165f, Glows).Wrap(brass, p => p.y > .18f && p.y < .205f || p.z > .05f && Mathf.Abs(p.x) < .016f && p.y > .2f, Metal));
            Vox(J("beard", head, V(0, .31f, -.02f)), .024f, v => { for (int i = 0; i < 9; i++) v.Ball(V(0, .05f + Mathf.Sin(i * .36f) * .09f, .1f - i * .058f), V(.034f, .075f, .05f), coat * (i % 2 == 0 ? 1.9f : 1.55f), 2.4f); });
        }
        if (Hero == 0)
        {
            var hat = J("hat", head, V(0, .22f, -.01f)); hat.localRotation = Quaternion.Euler(-6, 0, 3);
            Vox(hat, .026f, v => v.Limb(V(0, -.02f, 0), V(0, .025f, 0), W(.31f, .33f), W(.27f, .29f), dark, 2.3f).Cut(p => p.y < 0 && new Vector2(p.x, p.z).magnitude < .2f).Limb(V(0, .0f, 0), V(0, .13f, -.01f), W(.15f, .165f), W(.125f, .135f), coat * .8f, 2.8f).Limb(V(0, .12f, -.01f), V(.02f, .25f, -.07f), W(.115f, .12f), W(.07f, .07f), coat * .8f, 2.6f).Limb(V(.02f, .23f, -.06f), V(.05f, .29f, -.2f), W(.065f, .065f), W(.03f, .03f), coat * .75f, 2.6f).Tone(p => .86f + .22f * Mathf.Abs(Mathf.Sin(p.y * 38 + p.x * 9))).Wrap(brass, p => p.y > .03f && p.y < .078f, Metal).Wrap(coat, p => p.y < .012f && new Vector2(p.x, p.z).magnitude > .3f).Box(V(.1f, .06f, .15f), V(.06f, .09f, .04f), Palette.Gold, Glows).Limb(V(-.13f, .05f, .04f), V(-.2f, .27f, -.1f), W(.012f, .03f), W(.008f, .012f), C(0xE8E0CC), 3));
        }
        Cape(chest, coat * .85f, dark, Hero == 2 ? steel : brass, Hero == 0 ? .74f : .84f, Hero == 2 ? .34f : .3f, Hero == 0);
        Weapons(leather, brass); var l = J("lamp", j["foreL"], V(0, -.33f, .02f)); Vox(l, .025f, v => Lantern(v, V(0, -.5f, 0), 1)); Height = 2.05f;
    }

    /// All four weapons hang in the fist; only the chosen one shows, and only while he fights.
    void Weapons(Color leather, Color brass)
    {
        var fist = J("blade", j["foreR"], V(0, -.31f, .02f)); Color steel = C(0xC4CAD6);
        Vox(J("blade0", fist, V(0, 0, 0)), .028f, v => v.Box(V(0, 0, -.02f), V(.055f, .055f, .3f), leather).Fill(V(-.03f, -.24f, .1f), V(.03f, .24f, 1.2f), brass, p =>
        {
            float y = Mathf.Abs(p.y), z = p.z, w = z < .72f ? .042f : z < .84f ? .042f + (z - .72f) * 1.1f : (1.18f - z) * .52f; float r = new Vector2(p.y, z - .24f).magnitude; return r < .125f && r > .055f || z > .3f && y < w && !(y < .035f && z > .84f && z < .94f);
        }, Metal).Paint(Palette.ShadeLight, p => p.z > .72f && Mathf.Abs(p.y) > (p.z < .84f ? .02f + (p.z - .72f) * 1.1f : (1.18f - p.z) * .52f - .024f), Glows));
        // One half of a tailor's shears, bent like a sickle.
        Vox(J("blade1", fist, V(0, 0, 0)), .026f, v => v.Box(V(0, 0, .0f), V(.05f, .05f, .26f), leather).Fill(V(-.025f, -.1f, .1f), V(.025f, .62f, .9f), steel, p => { float r = new Vector2(p.y - .2f, p.z - .42f).magnitude, q = new Vector2(p.y - .27f, p.z - .36f).magnitude; return r < .36f && q > .31f; }, Metal).Paint(Palette.ShadeLight, p => p.z > .16f && new Vector2(p.y - .2f, p.z - .42f).magnitude > .335f, Glows));
        // The weight of a great clock on its rod.
        Vox(J("blade2", fist, V(0, 0, 0)), .028f, v => v.Box(V(0, 0, .3f), V(.05f, .05f, 1), C(0x5A3D28)).Fill(V(-.1f, -.24f, .7f), V(.1f, .24f, 1.2f), brass, p => new Vector2(p.y, p.z - .94f).magnitude < .23f && Mathf.Abs(p.x) < .085f, Metal).Paint(C(0x7A4B1C), p => Mathf.Abs(new Vector2(p.y, p.z - .94f).magnitude - .15f) < .014f, Metal).Fill(V(-.12f, -.1f, .84f), V(.12f, .1f, 1.04f), Palette.ShadeLight, p => new Vector2(p.y, p.z - .94f).magnitude < .07f && Mathf.Abs(p.x) < .105f, Glows));
        // A long spear with a leaf of sunlight.
        Vox(J("blade3", fist, V(0, 0, 0)), .026f, v => v.Box(V(0, 0, .4f), V(.045f, .045f, 1.9f), C(0x6A4A30)).Box(V(0, 0, 1.3f), V(.075f, .075f, .08f), brass, Metal).Fill(V(-.02f, -.12f, 1.32f), V(.02f, .12f, 1.8f), Palette.GoldLight, p => Mathf.Abs(p.y) < (p.z < 1.45f ? (p.z - 1.32f) * .75f : (1.78f - p.z) * .3f), Glows).Box(V(0, 0, -.55f), V(.06f, .06f, .08f), brass, Metal));
        // The Skycleaver: a great axe hammered round a piece of caught lightning, on a root-wood shaft.
        // Skycleaver: dark storm steel with a bright edge. A deep crescent in front, a ridged hammer behind, a haft like two roots twisted together, and the sky still lit in the cuts.
        Color sky = new(.5f, .82f, 1), storm = C(0x5E6067), pale = C(0xB9BCC2), edge = C(0xF4F6F8); Vox(J("blade4", fist, V(0, 0, 0)), .021f, v =>
        {
            const float mid = 1.02f; Color root = C(0x54392A);
            for (int q = 0; q < 2; q++) { float o = q * Mathf.PI; v.Fill(V(-.08f, -.08f, -.5f), V(.08f, .08f, 1.3f), q == 0 ? root : root * .72f, p => { float a = p.z * 9 + o; return new Vector2(p.x - Mathf.Sin(a) * .026f, p.y - Mathf.Cos(a) * .026f).magnitude < .032f + .005f * Mathf.Sin(p.z * 31 + o); }); }
            v.Limb(V(0, 0, -.14f), V(0, 0, .22f), W(.056f, .056f), W(.056f, .056f), C(0x2E2622), 2.4f).Paint(C(0x9A9690), p => p.z > -.15f && p.z < .23f && Mathf.Abs(Mathf.Repeat(p.z * 9 + Mathf.Atan2(p.y, p.x) / 6.283f, 1) - .5f) < .1f, Metal);
            foreach (float z in new[] { -.17f, .25f, .66f }) v.Limb(V(0, 0, z - .025f), V(0, 0, z + .025f), W(.075f, .075f), W(.075f, .075f), pale, 2.4f, 0, Metal);
            v.Limb(V(0, 0, -.46f), V(0, 0, -.54f), W(.05f, .05f), W(.085f, .085f), pale, 2.6f, 0, Metal).Limb(V(0, 0, -.54f), V(0, 0, -.68f), W(.085f, .085f), W(.01f, .01f), storm, 2.2f, 0, Metal).Ball(V(0, 0, -.54f), V(.1f, .05f, .05f), sky, 2, Glows);
            // The great bit: thin at the edge, thick at the eye, with a long beard and a window cut through the web.
            float Up(float y) => .13f + Mathf.Pow(Mathf.Clamp01(-y / .72f), 1.9f) * .5f; float Low(float y) => .13f + Mathf.Pow(Mathf.Clamp01(-y / .72f), 1.45f) * .66f; float R(Vector3 p) => new Vector2(p.y - .2f, (p.z - mid + .05f) * .78f).magnitude;
            bool Bit(Vector3 p) => p.y < -.03f && R(p) < .93f && p.z - mid < Up(p.y) && mid - p.z < Low(p.y); bool Gap(Vector3 p) => new Vector2((p.y + .3f) / .1f, (p.z - mid + .31f - p.y * -.12f) / .055f).magnitude < 1; float Rim(Vector3 p) => Mathf.Min(Up(p.y) - (p.z - mid), Low(p.y) - (mid - p.z));
            v.Fill(V(-.12f, -.76f, .2f), V(.12f, 0, 1.8f), storm, p => Bit(p) && !Gap(p) && Mathf.Abs(p.x) < Mathf.Lerp(.1f, .011f, Mathf.Clamp01((R(p) - .3f) / .62f)) + (Rim(p) < .05f && R(p) < .8f ? .018f : 0), Metal).Tone(p => .84f + .26f * Mathf.Abs(Mathf.Sin(p.z * 23 + p.y * 15)) * Mathf.Abs(Mathf.Sin(p.y * 9)));
            v.Paint(pale, p => p.y < -.05f && Rim(p) < .05f && R(p) < .8f, Metal).Paint(pale, p => p.y < -.1f && R(p) > .785f && R(p) < .815f, Metal).Paint(edge, p => p.y < -.1f && R(p) > .855f, Metal);
            // One bolt of the sky down each cheek, with its branches.
            v.Paint(sky, p => p.y < -.08f && R(p) < .76f && Rim(p) > .06f && (Mathf.Abs(p.z - mid - .03f - (Mathf.PingPong(-p.y * 2.6f + .06f, .22f) - .11f)) < .017f || p.y < -.27f && Mathf.Abs(p.z - mid - .06f - (-p.y - .27f) * .75f) < .013f || p.y < -.36f && Mathf.Abs(p.z - mid + .04f + (-p.y - .36f) * 1.1f) < .013f), Glows);
            // The eye, and the hammer: eight-sided, stepped, and banded.
            v.Box(V(0, 0, mid), V(.18f, .2f, .34f), storm * 1.15f, Metal).Box(V(0, 0, mid - .16f), V(.2f, .22f, .035f), pale, Metal).Box(V(0, 0, mid + .16f), V(.2f, .22f, .035f), pale, Metal);
            bool Oct(Vector3 p, float r) => Mathf.Abs(p.x) < r && Mathf.Abs(p.z - mid) < r * 1.35f && Mathf.Abs(p.x) + Mathf.Abs(p.z - mid) / 1.35f < r * 1.45f;
            v.Fill(V(-.16f, .08f, .75f), V(.16f, .46f, 1.29f), storm, p => Oct(p, p.y < .2f ? .075f : p.y < .4f ? .118f : .1f), Metal).Paint(pale, p => p.y > .2f && p.y < .225f || p.y > .335f && p.y < .36f, Metal).Paint(edge, p => p.y > .41f, Metal).Paint(sky, p => p.y > .255f && p.y < .305f && Mathf.Abs(p.x) > .09f && Mathf.Abs(p.z - mid) < .06f, Glows);
            // The horn, and a storm-blue ribbon that never hangs still.
            v.Limb(V(0, 0, mid + .17f), V(0, -.04f, mid + .4f), W(.075f, .075f), W(.04f, .045f), storm, 2.4f, 0, Metal).Limb(V(0, -.04f, mid + .39f), V(0, -.1f, mid + .66f), W(.04f, .045f), W(.006f, .006f), edge, 2.4f, 0, Metal).Ball(V(0, 0, mid), V(.125f, .07f, .07f), sky, 2, Glows).Fill(V(-.02f, .02f, -.44f), V(.02f, .3f, -.3f), C(0x2E5C8C), p => Mathf.Abs(p.x) < .014f && Mathf.Abs(p.z + .37f - Mathf.Sin(p.y * 22) * .025f) < .035f, Cloth);
        });
        Vox(J("blade5", fist, V(0, 0, 0)), .027f, v => v.Box(V(0, 0, -.08f), V(.05f, .05f, .36f), C(0x6A2028)).Box(V(0, 0, -.28f), V(.09f, .09f, .07f), brass, Metal).Fill(V(-.04f, -.26f, .08f), V(.04f, .26f, .2f), brass, p => Mathf.Abs(p.z - .13f - Mathf.Abs(p.y) * .15f) < .026f, Metal).Fill(V(-.03f, -.09f, .15f), V(.03f, .09f, 1.5f), steel, p => Mathf.Abs(p.y) < (p.z < 1.3f ? .072f : (1.5f - p.z) * .36f), Metal).Paint(C(0xFF6A5C), p => p.z > .2f && p.z < 1.2f && Mathf.Abs(p.y) < .014f, Glows)); fist.gameObject.SetActive(false);
    }

    // ---------- more Hollows ----------
    /// A palace guard with nobody left inside the armour.
    void Knight()
    {
        Color steel = C(0x8E93A8), dark = C(0x2A2638), red = C(0x7E2A33); Person(new Look { Coat = dark, CoatDark = dark * .7f, Trim = C(0x4A4458), Shirt = dark, Trousers = dark, Boot = steel * .8f, Skin = dark, Hair = dark, Metal = steel, Pads = true, Gloves = true, Shoulder = .3f, Bulk = 1.12f, Hem = -.34f, Flare = .29f });
        var chest = j["chest"]; Vox(chest, .03f, v => v.Limb(V(0, .05f, .01f), V(0, .3f, .02f), W(.225f, .185f), W(.32f, .22f), steel, 4, .05f, Metal).Limb(V(0, .28f, .02f), V(0, .45f, .01f), W(.32f, .22f), W(.16f, .15f), steel, 3, .05f, Metal).Cut(p => p.z > 0 && Mathf.Abs(p.x - .08f - (p.y - .2f) * .5f) < .02f && p.y > .1f && p.y < .34f).Tone(p => .75f + .35f * Mathf.Abs(Mathf.Sin(p.y * 17 + p.x * 11))).Paint(red, p => p.z > 0 && Mathf.Abs(p.x + .1f) < .03f));
        var head = J("head", chest, V(0, .5f, .015f)); Vox(head, .024f, v => { v.Limb(V(0, -.04f, .01f), V(0, .12f, .01f), W(.12f, .13f), W(.145f, .165f), steel, 3.4f, 0, Metal).Limb(V(0, .12f, .01f), V(0, .36f, -.01f), W(.145f, .165f), W(.05f, .06f), steel, 2.6f, 0, Metal).Paint(C(0x0C0B12), p => p.z > .08f && p.y > .09f && p.y < .15f && Mathf.Abs(p.x) < .11f); foreach (int s in new[] { -1, 1 }) v.Box(V(s * .05f, .12f, .14f), V(.036f, .026f, .04f), C(0x9FE3F0), Glows); v.Wrap(red, p => p.y > .3f && p.z < 0); });
        Cape(chest, red, red * .6f, steel, .9f, .32f, false, true);
        Vox(j["foreR"], .03f, v => v.Box(V(0, -.31f, .12f), V(.05f, .05f, 2.1f), C(0x3A302C)).Fill(V(-.03f, -.62f, .8f), V(.03f, -.0f, 1.4f), steel, p => { float y = Mathf.Abs(p.y + .31f); return p.z > 1.1f ? y < (1.4f - p.z) * .3f : p.y < -.31f && new Vector2(p.y + .31f, p.z - .95f).magnitude < .22f; }, Metal)); size = 1.05f; Height = 1.95f;
    }

    void Bear()
    {
        Color hide = C(0x4E4656), back = C(0x2B2536), bone = C(0xCFC7B4), pale = C(0x9FE3F0); var b = J("chest", root, V(0, .72f, 0));
        Vox(b, .036f, v => { v.Limb(V(0, .04f, -.56f), V(0, .06f, -.1f), W(.24f, .25f), W(.27f, .29f), hide, 2.7f).Limb(V(0, .06f, -.12f), V(0, .1f, .34f), W(.27f, .29f), W(.29f, .32f), hide, 2.7f).Ball(V(0, .28f, .18f), V(.24f, .2f, .26f), hide, 2.6f).Paint(back, p => p.y > .2f).Tone(p => .78f + .36f * Mathf.Abs(Mathf.Sin(p.z * 34 + p.y * 19 + p.x * 23))); for (int i = 0; i < 7; i++) v.Limb(V((i % 2 - .5f) * .16f, .3f, -.4f + i * .12f), V((i % 2 - .5f) * .24f, .52f, -.48f + i * .12f), W(.04f, .05f), W(.012f, .012f), i % 3 == 0 ? Palette.Brass : bone, 3); });
        var nk = J("neck", b, V(0, .14f, .42f)); Vox(nk, .034f, v => v.Limb(V(0, 0, -.12f), V(0, .06f, .2f), W(.22f, .23f), W(.17f, .18f), hide, 2.8f).Tone(p => .82f + .3f * Mathf.Abs(Mathf.Sin(p.z * 30 + p.x * 20))));
        var h = J("head", nk, V(0, .08f, .22f)); Vox(h, .028f, v => { v.Limb(V(0, .02f, -.1f), V(0, .02f, .14f), W(.17f, .16f), W(.15f, .135f), hide, 3).Limb(V(0, -.02f, .12f), V(0, -.03f, .33f), W(.085f, .08f), W(.065f, .06f), bone, 3.4f).Box(V(0, .0f, .33f), V(.08f, .05f, .05f), back); foreach (int s in new[] { -1, 1 }) { v.Ball(V(s * .13f, .16f, -.03f), V(.05f, .055f, .035f), back, 2.4f).Box(V(s * .085f, .05f, .135f), V(.04f, .034f, .05f), pale, Glows); for (int i = 0; i < 3; i++) v.Box(V(s * .055f, -.1f, .18f + i * .055f), V(.024f, .055f, .024f), bone); } });
        Vox(J("jaw", h, V(0, -.08f, .06f)), .026f, v => v.Limb(V(0, 0, 0), V(0, -.02f, .25f), W(.08f, .035f), W(.05f, .026f), bone * .85f, 4));
        foreach (int s in new[] { -1, 1 }) foreach (int f in new[] { -1, 1 })
        {
            string e = (f > 0 ? "f" : "b") + (s < 0 ? "L" : "R"); var leg = J("leg" + e, b, V(s * .19f, -.04f, f > 0 ? .27f : -.38f)); Vox(leg, .034f, v => v.Limb(V(0, .14f, 0), V(0, -.36f, f * -.05f), W(.13f, .16f), W(.095f, .105f), hide, 2.8f).Tone(p => .85f + .25f * Mathf.Abs(Mathf.Sin(p.y * 28))));
            Vox(J("shin" + e, leg, V(0, -.36f, f * -.05f)), .032f, v => { v.Limb(V(0, .05f, 0), V(0, -.28f, 0), W(.095f, .105f), W(.085f, .09f), hide * .85f, 3).Box(V(0, -.285f, .05f), V(.18f, .08f, .22f), back); foreach (int q in new[] { -1, 0, 1 }) v.Box(V(q * .055f, -.3f, .18f), V(.026f, .045f, .09f), bone); });
        }
        Vox(J("tail", b, V(0, .1f, -.56f)), .034f, v => v.Ball(V(0, 0, -.04f), V(.07f, .07f, .09f), back, 2.4f)); Height = 1.4f; size = 1.1f;
    }

    void Raven()
    {
        Color ink = C(0x2A2A40), sheen = C(0x4A4C78), bone = C(0xD8D0BC); var b = J("chest", root, V(0, 1.1f, 0));
        Vox(b, .03f, v => { v.Limb(V(0, -.02f, .24f), V(0, -.06f, -.2f), W(.13f, .14f), W(.1f, .1f), ink, 2.6f).Limb(V(0, -.06f, -.18f), V(0, -.12f, -.62f), W(.1f, .07f), W(.17f, .025f), ink * .8f, 3).Limb(V(0, .02f, .2f), V(0, .12f, .36f), W(.1f, .1f), W(.085f, .085f), ink, 2.6f).Ball(V(0, .15f, .4f), V(.1f, .1f, .12f), ink, 2.6f).Tone(p => .75f + .5f * Mathf.Abs(Mathf.Sin(p.z * 36 + p.y * 16))).Limb(V(0, .14f, .48f), V(0, .08f, .72f), W(.045f, .05f), W(.012f, .014f), bone, 3); foreach (int s in new[] { -1, 1 }) { v.Box(V(s * .08f, .18f, .46f), V(.04f, .036f, .04f), C(0x9FE3F0), Glows); v.Limb(V(s * .06f, -.14f, -.06f), V(s * .07f, -.32f, .0f), W(.02f, .02f), W(.016f, .016f), bone, 4); for (int q = -1; q <= 1; q++) v.Limb(V(s * .07f, -.32f, .0f), V(s * .07f + q * .04f, -.36f, .08f), W(.012f, .012f), W(.01f, .01f), bone, 4); } });
        foreach (int s in new[] { -1, 1 }) Vox(J(s < 0 ? "wingL" : "wingR", b, V(s * .09f, .04f, .06f)), .035f, v => v.Fill(V(-1.25f, -.8f, -.02f), V(1.25f, .3f, .03f), ink, p =>
        {
            // Long fingers of feather along the hand of the wing.
            float x = p.x * s; if (x < 0 || p.z < 0) return false; float top = .1f + .16f * Mathf.Sin(x * 2.4f), len = Mathf.Lerp(.42f, .62f, Mathf.Clamp01(x)) * (1 - Mathf.Pow(x / 1.25f, 4)); float notch = x > .35f ? .16f * Mathf.Abs(Mathf.Sin(x * 13)) : .05f * Mathf.Abs(Mathf.Sin(x * 13)); return p.y < top && p.y > top - len + notch;
        }).Tone(p => .7f + .5f * Mathf.Abs(Mathf.Sin(p.x * 26))).Paint(sheen, p => p.y > .06f + .16f * Mathf.Sin(Mathf.Abs(p.x) * 2.4f))); Height = 1.6f;
    }

    // ---------- things to find ----------
    void Trinket()
    {
        const float B = .026f; Color wood = C(0x9A6A3C), red = C(0xB8322E); Height = .5f; switch (kind)
        {
            case "lily": Vox(root, B, v => { v.Limb(V(0, 0, 0), V(.02f, .34f, 0), W(.014f, .014f), W(.012f, .012f), C(0x5E8A46), 3); for (int i = 0; i < 6; i++) { float a = i * 1.047f; v.Limb(V(.02f, .33f, 0), V(.02f + Mathf.Cos(a) * .15f, .45f, Mathf.Sin(a) * .15f), W(.02f, .02f), W(.035f, .02f), C(0xFFE9C0), 2.4f, 0, Glows); } v.Ball(V(.02f, .4f, 0), V(.03f, .05f, .03f), Palette.Ember, 2, Glows); for (int i = 0; i < 3; i++) { float a = i * 2.1f; v.Limb(V(0, .02f, 0), V(Mathf.Cos(a) * .15f, .14f, Mathf.Sin(a) * .15f), W(.03f, .012f), W(.01f, .01f), C(0x4C7A3C), 3); } }); break;
            case "horse": Vox(root, B, v => { v.Box(V(0, .22f, 0), V(.1f, .12f, .28f), wood).Limb(V(0, .26f, .1f), V(0, .42f, .17f), W(.04f, .05f), W(.035f, .045f), wood, 4).Box(V(0, .42f, .22f), V(.07f, .07f, .15f), wood).Box(V(0, .36f, .07f), V(.03f, .16f, .04f), red).Box(V(0, .29f, 0), V(.12f, .03f, .1f), red); foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) v.Box(V(x * .035f, .1f, z * .1f), V(.035f, .16f, .035f), wood * .8f); foreach (int x in new[] { -1, 1 }) v.Limb(V(x * .07f, .03f, -.2f), V(x * .07f, .03f, .22f), W(.018f, .018f), W(.018f, .018f), wood * .6f, 3); }); break;
            case "ribbon": Vox(root, B, v => { foreach (int s in new[] { -1, 1 }) v.Ball(V(s * .1f, .22f, 0), V(.09f, .07f, .035f), red, 2.4f).Limb(V(s * .02f, .2f, 0), V(s * .1f, .03f, .02f), W(.03f, .015f), W(.03f, .015f), red * .8f, 4); v.Box(V(0, .22f, 0), V(.06f, .07f, .06f), red * 1.2f); }); break;
            case "marble": Vox(root, B * .8f, v => v.Ball(V(0, .16f, 0), V(.12f, .12f, .12f), C(0x4FA8C8), 2, Glows).Tone(p => .6f + .6f * Mathf.Abs(Mathf.Sin(p.x * 26 + p.y * 34)))); break;
            case "kite": Vox(root, B, v => v.Fill(V(-.25f, .0f, -.02f), V(.25f, .75f, .02f), C(0xE0B040), p => Mathf.Abs(p.x) < (p.y > .48f ? (.74f - p.y) * .85f : (p.y - .06f) * .52f)).Paint(red, p => p.x * (p.y - .48f) > 0).Paint(wood, p => Mathf.Abs(p.x) < .012f || Mathf.Abs(p.y - .48f) < .012f).Limb(V(0, .07f, 0), V(.12f, .0f, .16f), W(.01f, .01f), W(.01f, .01f), C(0xEDE6DA), 3)); break;
            case "gear": Vox(root, B, v => v.Fill(V(-.26f, .0f, -.04f), V(.26f, .52f, .04f), Palette.Brass, p => { float x = p.x, y = p.y - .27f, r = new Vector2(x, y).magnitude, a = Mathf.Atan2(y, x); return r < (Mathf.Sin(a * 8) > 0 ? .245f : .195f) && r > .06f && !(r > .1f && r < .16f && Mathf.Sin(a * 4) > .2f); }, Metal)); break;
            case "thread": Vox(root, B, v => v.Fill(V(-.24f, .05f, -.05f), V(.24f, .5f, .05f), C(0xB8322E), p => Mathf.Abs(p.z - Mathf.Sin(p.x * 22) * .025f) < .016f && p.y > .1f + .07f * Mathf.Abs(Mathf.Sin(p.x * 19)) && p.y < .44f + .04f * Mathf.Sin(p.x * 31)).Paint(Palette.Gold, p => p.y > .4f, Metal)); break;
            case "bottle": Vox(root, B, v => v.Limb(V(0, .04f, 0), V(0, .3f, 0), W(.12f, .12f), W(.12f, .12f), C(0x9FD8E8), 2.6f).Limb(V(0, .3f, 0), V(0, .44f, 0), W(.1f, .1f), W(.045f, .045f), C(0x9FD8E8), 2.6f).Box(V(0, .47f, 0), V(.08f, .07f, .08f), wood).Paint(new Color(.6f, .9f, 1), p => Mathf.Abs(p.x - Mathf.PingPong(p.y * 4, .12f) + .06f) < .022f, Glows)); break;
            case "page": Vox(root, B * .8f, v => v.Fill(V(-.16f, .06f, -.03f), V(.16f, .48f, .03f), C(0xF0E2BE), p => Mathf.Abs(p.z - p.x * p.x * .9f) < .012f && p.x + p.y < .57f).Paint(C(0x6B4A34), p => Mathf.Abs(p.x) < .115f && p.y > .12f && p.y < .42f && Mathf.Repeat(p.y, .052f) < .016f)); break;
            case "waylamp": Vox(root, B, v => { v.Limb(V(0, 0, 0), V(0, .22f, 0), W(.26f, .26f), W(.18f, .18f), C(0x8E8674), 3.4f).Limb(V(0, .22f, 0), V(0, .95f, 0), W(.11f, .11f), W(.09f, .09f), C(0xA49B86), 3.4f).Limb(V(0, .94f, 0), V(0, 1.06f, 0), W(.1f, .1f), W(.24f, .24f), Palette.Brass, 2.6f, 0, Metal).Cut(p => p.y > 1.02f && new Vector2(p.x, p.z).magnitude < .18f).Tone(p => .82f + .25f * Mathf.Abs(Mathf.Sin(p.y * 13 + p.x * 21))).Paint(Palette.Brass, p => p.y > .5f && p.y < .56f, Metal); }); var fl = J("flame", root, V(0, 1.02f, 0)); Vox(fl, B, v => v.Limb(V(0, 0, 0), V(0, .16f, 0), W(.09f, .09f), W(.11f, .11f), Palette.Ember, 2.2f, 0, Glows).Limb(V(0, .14f, 0), V(.02f, .44f, 0), W(.1f, .1f), W(.01f, .01f), Palette.GoldLight, 2.2f, 0, Glows)); fl.gameObject.SetActive(false); Height = 1.5f; break;
        }
    }
    public void Light() { if (j.TryGetValue("flame", out var f)) f.gameObject.SetActive(true); }
}
