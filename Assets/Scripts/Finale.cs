using System.Collections;
using UnityEngine;

/// The end of the story: midnight and noon meet in one body, and a kingdom comes to see it sit down.
public partial class Game
{
    static Vector3 G_(float x, float y, float z) => World.G(x, y, z);
    /// Puts the camera exactly there for this frame, for shots that follow somebody.
    void Aim(Vector3 a, Vector3 la, float lens) { camA = camB = a; lookA = lookB = la; camT = 0; camLen = 1; zoom = lens; }

    IEnumerator Ascension(Vector2 c, Body ball, Lamp light, GameObject ring, Body e)
    {
        var me = P.Figure; Settle(child, Of(c, 3.4f, 0, 3.6f), At(-1, 0, -.7f));
        Shot(Of(c, -3.4f, .9f, 4.4f), Of(c, 0, 2.3f, 0), Of(c, -3, .8f, 3.6f), Of(c, 0, 2.5f, 0), 5); for (int i = 0; i < 3 && !skip; i++) { Fx.Shake = .3f + i * .15f; Sfx.Play("stomp", .6f); Storm.Ring(Of(c, 0, 2.7f, .1f), 3 + i, Palette.Ember); yield return Pause(.5f); }
        yield return Line("THE EMPRESS OF NOON", "It is going to fall. I am sorry. I cannot lift it again."); CloseUp(child, .5f, 2); child.Act("wave", 2, false, true); yield return Line("PIP", "Catch it! Use BOTH hands!"); CloseUp(me, -.5f, 2.2f, 30); yield return Line("", "You have midnight on your back. You have noon on your face. Nobody has ever stood exactly in between.");
        // Up, with the sun coming down to meet them.
        e.Visible = false; var at = me.transform.position; me.Facing = Vector3.back; me.Act("hail", 1, true); Sfx.Play("charge"); var low = Runes(at + At(0, .07f, 0), 4.6f, Palette.Gold, 36); var mid = Runes(at + At(0, 1.6f, 0), 2.6f, Palette.ShadeLight, -70); var high = Runes(at + At(0, 5.6f, 0), 3.2f, Palette.GoldLight, 52); var core = new Lamp { Pos = at + At(0, 3, -1.4f), Col = Palette.GoldLight * 1.5f, Range = 13, Flicker = .15f }; World.I.Lamps.Add(core); Sun.Gloom = .75f;
        StartCoroutine(Rise_(me, 2.4f, 3.4f)); float clock = 0, next = .4f; var from = ball.transform.position + Vector3.up * ball.Lift; float size = 1;
        while (clock < 4.4f && !skip)
        {
            clock += Time.deltaTime; float k = Mathf.SmoothStep(0, 1, clock / 4.2f), a = -1.2f + clock * .42f; var chest = me.transform.position + Vector3.up * (me.Lift + 1.45f); var to = Vector3.Lerp(from, chest + At(0, 1.9f * (1 - k), 0), k); ball.transform.position = new(to.x, 0, to.z); ball.Lift = to.y; float want = Mathf.Lerp(1, .22f, k * k); ball.Grow(want / size); size = want; light.Pos = to; core.Pos = chest + At(0, .2f, -1.6f);
            if (clock > 1.2f && me.Move is "hail") me.Act("float", 5, false, true); Aim(at + At(Mathf.Sin(a) * -5.4f, .8f + clock * .5f, -Mathf.Cos(a) * 5.4f), chest + At(0, -.1f + (1 - k) * .5f, 0), 54);
            if (clock > next) { next = clock + Mathf.Lerp(.55f, .12f, k); Storm.Beam(to, chest + Random.insideUnitSphere * .5f, Random.value < .6f ? Palette.GoldLight : Palette.ShadeLight, .04f); if (Random.value < .4f) { var w = World.WardTop(Random.Range(0, 3)); var d = (w - at).normalized; Storm.Bolt(at + d * 18 + Vector3.up * 13, chest, 1.2f); Sfx.Play("thunder", .6f); } Fx.Shake = Mathf.Max(Fx.Shake, .15f + k * .4f); }
            float q = Random.value * 6.28f; Fx.Bit(at + At(Mathf.Cos(q) * 3, Random.Range(0, 5f), Mathf.Sin(q) * 3), Random.value < .5f ? Palette.Gold : Palette.ShadeLight, 2, .07f); yield return null;
        }
        // It goes in, and the old plate comes off in pieces for the first time.
        at = me.transform.position; me.Lift = 2.4f; ball.Visible = false; Destroy(ring); Sfx.Play("break"); Sfx.Play("thunder"); Fx.Shake = 1; me.Flash(.4f, Palette.GoldLight); for (int i = 0; i < 4; i++) Storm.Ring(at + At(0, 3.7f, 0), 4 + i * 3, i % 2 == 0 ? Palette.GoldLight : Palette.ShadeLight); Fx.Burst(at + At(0, 3.8f, 0), 140, 9, Palette.Shade, Palette.ShadeLight, Palette.Gold);
        string[] order = { "shinL", "shinR", "legL", "legR", "chest", "foreL", "foreR", "armL", "armR", "head" }; int n = order.Length; var old = new GameObject[n]; for (int i = 0; i < n; i++) { old[i] = me.Piece(order[i]); old[i].transform.SetPositionAndRotation(me.Joint(order[i]).position, me.Joint(order[i]).rotation); } int was = Body.Regal; Body.Regal = 4; var form = Body.Make(new GameObject("ultimate"), "gnomon"); Body.Regal = was; form.transform.position = at + At(0, -30, 0); form.enabled = false; var part = new GameObject[n]; for (int i = 0; i < n; i++) part[i] = form.Piece(order[i]); foreach (var m in form.GetComponentsInChildren<MeshRenderer>()) m.enabled = false;
        // For a moment there is only light, in the shape of somebody.
        me.Tint = new Color(5, 3.6f, 1.6f); me.Glow = .8f; var locked = new bool[n]; clock = 0; const float first = 1.9f, gap = .36f, fly = .55f; me.Act("float", 5, false, true);
        while (clock < first + gap * n + .5f && !skip)
        {
            clock += Time.deltaTime; me.Flash(.1f, Palette.GoldLight); var mid_ = at + At(0, 3.75f, 0); float spin = .6f + clock * .62f; Aim(at + At(Mathf.Sin(spin) * 4.7f, 2.6f + Mathf.Sin(clock * .6f) * .9f, -Mathf.Cos(spin) * 4.7f), mid_, clock < first ? 52 : 46);
            for (int i = 0; i < n; i++)
            {
                if (old[i]) { var d = (old[i].transform.position - mid_).normalized + At(Mathf.Cos(i * 2.4f), .3f, Mathf.Sin(i * 2.4f)) * .6f; old[i].transform.position += d * (5 * Time.deltaTime * (.4f + clock)); old[i].transform.Rotate(new Vector3(130, 210, 90) * Time.deltaTime); old[i].transform.localScale *= 1 - .9f * Time.deltaTime; if (Random.value < .2f) Fx.Bit(old[i].transform.position, Palette.ShadeLight, 1, .06f); if (clock > 1.7f) Destroy(old[i]); }
                if (locked[i]) continue; var to = me.Joint(order[i]); float k = Mathf.Clamp01((clock - first - i * gap) / fly), a = clock * 1.6f + i * 6.283f / n, far = 3.2f - Mathf.Min(1, clock * .4f); var wait = mid_ + At(Mathf.Cos(a) * far, Mathf.Sin(a * 2 + i) * 1.1f + 7 * Mathf.Pow(1 - Mathf.Clamp01(clock / 1.6f), 2), Mathf.Sin(a) * far); k = k * k * k;
                part[i].transform.SetPositionAndRotation(Vector3.Lerp(wait, to.position, k), Quaternion.Slerp(Quaternion.Euler(clock * 70 + i * 50, clock * 90, i * 45), to.rotation, k)); if (Random.value < .15f) Fx.Bit(part[i].transform.position, Palette.Gold, 1, .06f); if (k < 1) continue;
                locked[i] = true; foreach (Transform t in to) if (t.GetComponent<MeshRenderer>()) t.GetComponent<MeshRenderer>().enabled = false; part[i].transform.SetParent(to, true); part[i].transform.localPosition = Vector3.zero; part[i].transform.localRotation = Quaternion.identity; Sfx.Play("anvil"); Fx.Shake = .35f + i * .04f; Fx.Burst(to.position, 24, 5, Palette.GoldLight, Palette.Gold, Palette.ShadeLight); Storm.Ring(mid_, 2 + i * .2f, i % 2 == 0 ? Palette.Gold : Palette.ShadeLight); Storm.Bolt(at + At(Mathf.Cos(i * 2) * 5, 17, Mathf.Sin(i * 2) * 5), to.position, .9f);
            }
            yield return null;
        }
        foreach (var g in part) Destroy(g); foreach (var g in old) if (g) Destroy(g); Destroy(form.gameObject);
        // Everything at once, and then the wheel opens behind them.
        P.Dress(4); me = P.Figure; me.Grow(1.15f); Settle(me, at, Vector3.back); me.Lift = 2.4f; me.Act("float", 5, false, true); me.HoldLamp(false); var halo = me.Joint("halo"); halo.localScale = Vector3.zero; Destroy(mid); Sfx.Play("thunder"); Sfx.Play("roar", .6f); Sfx.Play("hour"); Fx.Shake = 1; for (int i = 0; i < 7; i++) { float a = i * .8976f; Storm.Bolt(at + At(Mathf.Cos(a) * 7, 19, Mathf.Sin(a) * 7), at + At(Mathf.Cos(a) * 4, 0, Mathf.Sin(a) * 4), 1.6f); } for (int i = 0; i < 4; i++) Storm.Ring(at + At(0, .2f, 0), 6 + i * 4, i % 2 == 0 ? Palette.GoldLight : Palette.ShadeLight); Fx.Burst(at + At(0, 3.8f, 0), 150, 10, Palette.Gold, Palette.GoldLight, Palette.ShadeLight); Sun.Gloom = .15f;
        Shot(at + At(1.1f, .7f, -5), at + At(0, 4.1f, 0), at + At(-.9f, 1, -5.6f), at + At(0, 4, 0), 4.4f); for (float t = 0; t < 1.1f && !skip; t += Time.deltaTime) { float k = t / 1.1f, u = k - 1; halo.localScale = Vector3.one * Mathf.Max(0, 1 + 2.7f * u * u * u + 1.7f * u * u); yield return null; } halo.localScale = Vector3.one; Hud.I.Card("THE KING OF ALL HOURS", "midnight behind, noon in front, and somebody in between"); yield return Pause(3); Hud.I.Card("", "");
        CloseUp(me, .4f, 2.5f, 27); camA.y = camB.y = at.y + 5; lookA.y = lookB.y = at.y + 4.55f; yield return Pause(2); Shot(at + At(-3.2f, 5.2f, 4.4f), at + At(0, 4, 0), at + At(-1.6f, 4.6f, 5), at + At(0, 4, -3), 3); yield return Pause(2.4f);
        // Down, and the whole valley feels it.
        me.Act("slam", .9f); Shot(at + At(-2.2f, .5f, -5), at + At(0, 1.6f, 0), at + At(-1.4f, .7f, -4.4f), at + At(0, 1.3f, 0), 2.6f); for (float t = 0; t < .3f && !skip; t += Time.deltaTime) { me.Lift = Mathf.Lerp(2.4f, 0, t / .3f * (t / .3f)); yield return null; } me.Lift = 0; Sfx.Play("slam"); Sfx.Play("stomp"); Fx.Shake = 1; for (int i = 0; i < 5; i++) Storm.Ring(at, 4 + i * 4, i % 2 == 0 ? Palette.Gold : Palette.ShadeLight); Fx.Burst(at + At(0, .2f, 0), 90, 8, Palette.PathDark, Palette.GoldLight, Palette.ShadeLight); me.Act("kneel", 1, true); yield return Pause(1.6f); me.Rest();
        Destroy(ball.gameObject); World.I.Lamps.Remove(light); Sun.Gloom = 0; Sun.Day = .8f; e.Visible = true; e.Rest(); e.transform.position = Of(c, -2.6f, 0, -.6f); e.Facing = (at - e.transform.position).normalized; CloseUp(e, .6f, 2.4f); yield return Line("THE EMPRESS OF NOON", "It isn't burning you."); CloseUp(me, -.5f, 2.6f, 30); yield return Line("", "It wanted somebody who already had the other half. Behind the mask, for the first time in a week, you can remember everybody's name."); CloseUp(child, .5f, 2); yield return Line("PIP", "You got BIGGER."); Destroy(low); Destroy(high); World.I.Lamps.Remove(core);
        yield return Pause(.6f); Destroy(e.gameObject);
    }

    IEnumerator Eternal()
    {
        Hud.I.Fade(); Crowds(false); World.I.BuildGrand(); Air(true); World.I.People.Everybody(); Sfx.Tune("memory"); Sun.Held = true; Sun.Night = Sun.Gloom = 0; Sun.Day = .8f; Sun.Snap(); var all = World.I.People; var me = P.Figure; me.Rest(); Settle(me, G_(0, 0, -56), Vector3.forward); me.Away = true; float top = World.Dais; const float seat = 37.4f;
        Guests();
        // The whole length of the hall, on foot.
        bool there = false; StartCoroutine(Stride()); IEnumerator Stride()
        {
            float step = 0; for (float z = -56; z < 35.4f && !skip; z += (z < 25.6f ? 3.5f : 1.7f) * Time.deltaTime)
            {
                float y = World.Stair(z + .2f), was = me.transform.position.y; me.transform.position = G_(0, Mathf.MoveTowards(was, y, 1.4f * Time.deltaTime), z); me.Facing = Vector3.forward; all.Front = z < -44 ? z - 4 : z + 1.5f; if (z > step) { step = z + 1.7f; Sfx.Play("stomp", .3f); }
                if (z > -43) for (int i = 0; i < 2; i++) Fx.Bit(G_(Random.Range(-3f, 3), Random.Range(2.5f, 6), z + Random.Range(-3f, 9)), i == 0 ? Palette.Gold : Palette.Rose, 1, .08f);
                if (z < -41) Aim(G_(1.5f, 1.1f, z - 5.2f), G_(0, 5.4f, z + 18), 62); else if (z < -26) Aim(G_(-1.3f, 1.7f, z + 6.2f), G_(0, 1.75f, z), 42); else if (z < -11) Aim(G_(-7.2f, 2.5f, z + 1.6f), G_(0, 1.7f, z + .6f), 44); else if (z < 8) { float k = Mathf.SmoothStep(0, 1, (z + 11) / 19); Aim(G_(4.5f - k * 4.5f, 4 + k * 8, z - 9 - k * 5), G_(0, 2.5f, z + 9), 62); } else if (z < 25.6f) Aim(G_(.9f, .8f, z - 3.8f), G_(0, 5.6f, 37), 58); else Aim(G_(2.4f, top + 2.6f, 37.6f), G_(0, me.transform.position.y + 1.6f, z - .5f), 56); yield return null;
            }
            me.transform.position = G_(0, top, 35.4f); all.Front = 60; there = true;
        }
        yield return Line("", "They built it together, from the first evening to the last. Nobody told them to."); yield return Pause(4); yield return Line("", "It is a very long hall. You walk all of it."); while (!there) yield return null;
        // Turn round. There they all are.
        for (float t = 0; t < 1.7f && !skip; t += Time.deltaTime) { float a = Mathf.SmoothStep(0, 180, t / 1.5f) * Mathf.Deg2Rad; me.Facing = At(Mathf.Sin(a), 0, Mathf.Cos(a)); Aim(G_(-1.7f, top + 1.5f, 32), G_(0, top + 1.6f, 35.4f), 46); yield return null; } me.Facing = Vector3.back; Shot(G_(-1.9f, top + 2.3f, 34.6f), G_(.6f, 2.4f, 8), G_(-1.4f, top + 2.8f, 34.4f), G_(.3f, 3.4f, 0), 6); yield return Pause(3.4f);
        all.Front = -999; CloseUp(child, .5f, 2); yield return Line("PIP", "Is it heavy?"); CloseUp(me, -.45f, 2.6f, 30); yield return Line("", "It is. But there are a great many hands."); Shot(G_(-3, top + 1.6f, 33.6f), G_(0, top + 1.5f, 36.6f), G_(-2.4f, top + 1.4f, 33.2f), G_(0, top + 1.4f, 37), 3.4f);
        me.SitTime = 1.5f; me.Act("sitdown", 1.7f, true); for (float t = 0; t < 1.5f && !skip; t += Time.deltaTime) { me.transform.position = G_(0, top, Mathf.Lerp(35.9f, seat - .02f, Mathf.SmoothStep(0, 1, t / 1.5f))); yield return null; } me.transform.position = G_(0, top, seat - .02f); me.Facing = Vector3.back; Sfx.Play("slam"); Sfx.Play("thunder"); Fx.Shake = .6f; Fx.Burst(G_(0, top + .2f, 36.2f), 26, 4, Palette.Gold, Palette.ShadeLight); yield return Pause(1.2f);
        // The axe comes home by itself.
        yield return Homing(all);
        // And the roof very nearly comes off.
        all.Front = 60; foreach (var b in crowd) if (b) b.Act("wave", 2, false, true); child.Act("wave", 1.6f, false, true); bool petals = true; StartCoroutine(Petals()); IEnumerator Petals() { while (petals) { var v = cam.transform; for (int i = 0; i < 3; i++) Fx.Bit(v.position + v.forward * Random.Range(4f, 14) + v.right * Random.Range(-7f, 7) + Vector3.up * Random.Range(0f, 5), i == 0 ? Palette.Gold : i == 1 ? Palette.Rose : Palette.GoldLight, 1.2f, .1f); yield return null; } }
        Shot(G_(0, top + .6f, 30.4f), G_(0, top + 2.6f, 37.6f), G_(0, top + 1.3f, 27.5f), G_(0, top + 3.6f, 37.6f), 5); Hud.I.Card("THE KING OF ALL HOURS", ""); yield return Pause(4); Hud.I.Card("", ""); Shot(G_(-7.6f, 2.9f, 8), G_(3, 1.8f, 16), G_(-6.8f, 3, 3), G_(3, 1.8f, 14), 4); yield return Pause(3.2f); CloseUp(me, .4f, 2.7f, 28); yield return Line("", "It fits. This time, that is the best thing about it.");
        // Back down the hall, out of the door, and up, until the whole kingdom is in one picture.
Vector3[] way = { G_(0, top + 1.9f, 33.6f), G_(0, 4.6f, 22), G_(0, 5.4f, -8), G_(0, 5, -36), G_(0, 7, -56), G_(0, 25, -72), G_(-6, 56, -104), G_(-54, 84, -152), G_(-116, 108, -186), G_(-160, 126, -214) }, aim = { G_(0, top + 1.6f, 37.4f), G_(0, 6, 40), G_(0, 9, 43), G_(0, 8, 37.4f), G_(0, 18, -10), G_(0, 34, 10), G_(0, 44, 30), G_(0, 44, 34), G_(0, 40, 34), G_(6, 40, 36) }; float long_ = 25; float drawn = 0;
        for (float t = 0; t < long_ && !skip; t += Time.deltaTime) { drawn = t / long_; float k = drawn * drawn * (3 - 2 * drawn) * .55f + drawn * .45f; Aim(Curve(way, k), Curve(aim, k), Mathf.Lerp(46, 56, k)); if (drawn > .62f) petals = false; if (k > .5f) Sun.Day = Mathf.Lerp(.8f, .845f, (k - .5f) * 2); if (drawn > .74f && Hud.I) Hud.I.Caption("", "And every evening, on time, the sun goes down, and nobody minds."); yield return null; }
        Aim(way[^1], aim[^1], 56); yield return Pause(2.5f); Ended = true; Today = 7; Keep(); Finish("THE END", "Long live the King of All Hours.");
    }
    /// The people who were there from the start stand nearest.
    void Guests()
    {
        foreach (var b in crowd) if (b) Destroy(b.gameObject); crowd.Clear(); Body Near(string kind, float x, float z) { var b = Person(kind, new Vector2(1000 + x, z)); b.Chatty = false; b.transform.position = G_(x, World.Stair(z), z); b.Facing = At(-x, 0, 3).normalized; crowd.Add(b); return b; }
        Companions(true); Near("empress", -5.8f, 35.2f).Facing = At(1, 0, -.5f); foreach (var (k, x, z) in new[] { ("smith", -3.3f, 25), ("farmer", 3.3f, 25), ("miller", -4.4f, 25.2f), ("weaver", 4.4f, 25.2f), ("dwarf", -2.1f, 24.4f), ("dwarf", 2.1f, 24.4f), ("dwarf", 2.7f, 25.6f), ("knight", -5.6f, 25), ("knight", 5.6f, 25) }) Near(k, x, z);
    }
    /// Pip, the old king and Vesper go wherever the ruler is at home.
    void Companions(bool grand)
    {
        float top = World.Dais; if (grand) { Settle(child, G_(3.1f, top, 35.6f), At(-1, 0, -.6f)); Settle(elder, G_(-3.2f, top, 35.6f), At(1, 0, -.6f)); Settle(vesper, G_(-4.3f, top, 36), At(1, 0, -.7f)); } else { Settle(child, In_(2.4f, 0, 2.2f), At(-1, 0, -.4f)); Settle(elder, In_(2.6f, 0, 3.4f), At(-1, 0, -.3f)); Settle(vesper, At(World.VesperPos.x, 0, World.VesperPos.y), Vector3.back); }
        foreach (var b in new[] { child, elder, vesper }) { b.Rest(); b.Visible = true; } foreach (var n in people) if (n.Name is "PIP" or "THE OLD KING") { var p = (n.Name == "PIP" ? child : elder).transform.position; n.At = new(p.x, p.z); }
    }
    /// The palace has bigger air than the valley. This changes from one to the other.
    void Air(bool grand) { World.Grand = grand; cam.farClipPlane = grand ? 1300 : 320; if (World.I.People) World.I.People.enabled = grand; }

    static readonly Quaternion Slant = Quaternion.LookRotation(new Vector3(.7071f, .7071f, 0), new Vector3(-.7071f, .7071f, 0)); static Vector3 Rose => World.G(0, 19.5f, 43.35f); GameObject enshrined;
    GameObject AxeThing() { var axe = new GameObject("homing axe"); var p = P.Figure.Piece("blade4"); foreach (var r in p.GetComponentsInChildren<MeshRenderer>()) r.enabled = true; p.transform.SetParent(axe.transform, false); p.transform.localScale = Vector3.one; p.transform.localPosition = new Vector3(0, .1f, -.55f); return axe; }
    GameObject Outline(GameObject axe) { var line = Instantiate(axe); line.name = "engraving"; foreach (var r in line.GetComponentsInChildren<MeshRenderer>()) { var m = new Material[r.sharedMaterials.Length]; for (int i = 0; i < m.Length; i++) m[i] = Art.Scene("flame"); r.sharedMaterials = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; } line.transform.SetPositionAndRotation(Rose + At(0, 0, .22f), Slant); return line; }
    GameObject Written(float r, Color c) { var g = Runes(Rose + At(0, 0, .1f), r, c, 0); g.transform.rotation = Quaternion.Euler(-90, 0, 0); return g; }
    /// How the window looks when it is finished, now and for good.
    void Enshrine(GameObject axe, GameObject line, params GameObject[] runes)
    {
        axe.transform.SetPositionAndRotation(Rose, Slant); axe.transform.localScale = new Vector3(1.7f, 5.2f, 5.2f); line.transform.localScale = new Vector3(1.2f, 5.59f, 5.434f); var on = World.I.People.transform; axe.transform.SetParent(on, true); line.transform.SetParent(on, true); enshrined = axe;
        foreach (var g in runes) { var still = Instantiate(g, on, true); still.name = "written"; still.transform.localScale = Vector3.one; Destroy(g); } World.I.Lamps.Add(new Lamp { Pos = Rose + At(0, -3, -7), Col = Palette.GoldLight * .9f, Range = 16 });
    }
    /// Where the axe comes from when it is called: out of the window, if that is where it is.
    public Vector3 Calling(Vector3 sky) { if (!World.Grand || !enshrined || !enshrined.activeSelf) return sky; enshrined.SetActive(false); Storm.Ring(Rose + At(0, 0, -1), 6, Palette.GoldLight); Fx.Burst(Rose + At(0, 0, -1), 40, 6, Palette.Gold, Palette.GoldLight); Sfx.Play("break"); return Rose + At(0, 0, -2); }

    /// In at the great door, head first and dead straight, down the whole hall, and into the round window on the diagonal.
    IEnumerator Homing(Throng all)
    {
        Body hob = crowd[5], kettle = crowd[6], me = P.Figure; int said = 0; void Say(int n, string who, string text) { if (said >= n) return; said = n; Hud.I.Caption(who, text); if (who != "") Sfx.Play("talk"); }
        void Trail(Vector3 at, Vector3 tail, float size) { Storm.Beam(tail, at, Palette.GoldLight, .05f * size); }
        // The light goes, and somebody hears it first.
        all.Front = -999; foreach (var b in new[] { hob, kettle }) b.Facing = At(b.transform.position.x < 1000 ? .25f : -.25f, 0, -1).normalized; var near = new Lamp { Pos = G_(0, 2.4f, 22.2f), Col = Palette.GoldLight * 1.3f, Range = 7, Flicker = .05f }; World.I.Lamps.Add(near); Storm.Dark(26); Sun.Gloom = .55f;
        Fx.Shake = .3f; Sfx.Play("thunder", .6f); CloseUp(hob, .5f, 2); hob.Act("wave", 1, false, true); yield return Line("HOB", "That was thunder. There isn't a cloud in the kingdom."); Fx.Shake = .4f; Sfx.Play("thunder", .8f); CloseUp(kettle, -.5f, 2); yield return Line("OLD KETTLE", "That's no thunder. That's my grandmother's axe. Heads down, all of you!"); World.I.Lamps.Remove(near);
        var axe = AxeThing(); axe.transform.localScale = Vector3.one * 3; var glow = new Lamp { Pos = G_(0, 9, -260), Col = Palette.GoldLight * 2.2f, Range = 18, Flicker = .2f }; World.I.Lamps.Add(glow); var level = Quaternion.LookRotation(Vector3.forward, Vector3.up); Vector3 at = G_(0, 7, -300), tail = at; float spark = 0; int bay = 0, post = 0; bool looked = false; Sfx.Play("charge");
        for (float z = -300; z < 19.4f && !skip;)
        {
            // Fast down the avenue, slower through the door, and for a moment in the middle of the hall hardly moving at all.
            float v = z < -92 ? 58 : z < -46 ? 27 : z < -14 ? 15 : z < -5 ? 4.2f : 24; z += v * Time.deltaTime; tail = at; at = G_(0, 7, z); axe.transform.SetPositionAndRotation(at, level); glow.Pos = at + At(0, -.4f, 1.5f); if (z > -90) all.Front = z + 2; var back = at + At(0, 0, -3.6f); Trail(back, tail + At(0, 0, -3.6f - v * .05f), 1);
            // Every lamp in the avenue and every pair of columns answers it as it goes by.
            if (z < -80 && z > -290 + post * 13) { post++; foreach (int s in new[] { -1, 1 }) Storm.Bolt(at + At(0, 0, -2), G_(s * 7.6f, 4.3f, z - 2), .7f); Fx.Shake = Mathf.Max(Fx.Shake, .15f); if (post % 3 == 0) Sfx.Play("thunder", .4f); }
            if (bay < 8 && z > -39.5f + bay * 8.5f) { foreach (int s in new[] { -1, 1 }) { Storm.Bolt(at + At(0, .3f, -1.5f), G_(s * 8.8f, 13.6f, -39.5f + bay * 8.5f), .9f); Fx.Burst(G_(s * 8.8f, 13.4f, -39.5f + bay * 8.5f), 8, 4, Palette.Gold, Palette.GoldLight); } Storm.Ring(G_(0, .15f, -39.5f + bay * 8.5f), 7, Palette.GoldLight); Fx.Shake = Mathf.Max(Fx.Shake, .3f); Sfx.Play("thunder", .5f); bay++; }
            spark -= Time.deltaTime; if (spark <= 0) { spark = .07f; Storm.Bolt(back + At(0, 0, 2), back + At(Random.Range(-1.4f, 1.4f), Random.Range(-1.2f, 1.2f), -6), .45f); }
            if (z > -285) Say(1, "THE GUARD AT THE GATE", "Open the gate! Open it! LET IT THROUGH!"); if (z > -46) Say(2, "MAUDE", "It knows the way. Look at it."); if (z > -13) Say(3, "HOB", "Nobody called it. Nobody threw it. It just... came home.");
            if (z < -122) Aim(G_(4.4f, 3.4f, -108), Vector3.Lerp(at, G_(0, 6.4f, -150), .3f), 48); else if (z < -74) Aim(G_(3.6f, 2, -70), at, 54); else if (z < -40) Aim(G_(-3.8f, 5.6f, -27), at, 46); else if (z < -14) Aim(G_(6.6f, 6.6f, z + 7.5f), at + At(0, -.2f, -1.2f), 50); else if (z < -5) { float k = Mathf.InverseLerp(-14, -5, z), a = Mathf.Lerp(1.45f, .25f, k); Aim(at + At(Mathf.Sin(a) * 6.6f, .4f - k * 1.2f, Mathf.Cos(a) * 9 + .8f), at + At(0, -.4f, .2f), 48); } else Aim(G_(4.6f, 4.2f, 25), at + At(0, .2f, 0), 52);
            // The one it came for sees it coming.
            if (!looked && z > -5) { looked = true; axe.SetActive(false); var flash = new Lamp { Pos = G_(.8f, World.Dais + 2.4f, 34.8f), Col = Palette.GoldLight * 1.6f, Range = 7, Flicker = .5f }; World.I.Lamps.Add(flash); CloseUp(me, -.35f, 2.5f, 26); Say(4, "THE OLD KING", "It remembers who carried it."); yield return Pause(2.6f); World.I.Lamps.Remove(flash); axe.SetActive(true); Hud.I.Caption("", ""); } yield return null;
        }
        // Up to the glass, where it stops, and waits, and everything in the window leans towards it.
        var hang = Rose + At(0, 1, -4.6f); var upright = Quaternion.LookRotation(Vector3.up, At(-1, 0, 0)); var start = at; const float climb = 1.3f, wait = 2.2f; for (float t = 0; t < climb + wait && !skip; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0, 1, t / climb), w = Mathf.Clamp01((t - climb) / wait); tail = at; at = Vector3.Lerp(start, hang, k) + At(0, Mathf.Sin(t * 3) * .12f * w - w, -.4f * w); axe.transform.SetPositionAndRotation(at, Quaternion.Slerp(Quaternion.Slerp(level, upright, Mathf.SmoothStep(0, 1, (k - .3f) / .7f)), Slant, Mathf.SmoothStep(0, 1, (w - .35f) / .5f))); { float s = Mathf.Lerp(3, 5.2f, k); axe.transform.localScale = new Vector3(Mathf.Lerp(3, 2.6f, k), s, s); } glow.Pos = at + At(0, 0, -2.5f); if (t < climb) Trail(at, tail, 1.4f); else Say(5, "PIP", "Oh. It's CHOOSING."); spark -= Time.deltaTime; if (spark <= 0) { spark = Mathf.Lerp(.16f, .05f, w); float a = Random.value * 6.28f; Storm.Beam(Rose + At(Mathf.Cos(a) * 7.2f, Mathf.Sin(a) * 7.2f, -.3f), at, Random.value < .75f ? Palette.GoldLight : Palette.ShadeLight, .05f); Fx.Shake = Mathf.Max(Fx.Shake, .1f + w * .3f); } Aim(G_(-3 + k * 3, 7 + k * 6, 19.6f + w * 2), Vector3.Lerp(at, Rose, .5f), Mathf.Lerp(62, 50, w)); yield return null;
        }
        // In.
        start = at; for (float t = 0; t < .16f && !skip; t += Time.deltaTime) { axe.transform.SetPositionAndRotation(Vector3.Lerp(start, Rose, t / .16f), Slant); yield return null; } axe.transform.SetPositionAndRotation(Rose, Slant); axe.transform.localScale = new Vector3(2.6f, 5.2f, 5.2f); glow.Pos = Rose + At(0, -2, -6); glow.Range = 16; Hud.I.Caption("", ""); Fx.Shake = 1; Sfx.Play("slam"); Sfx.Play("break"); Sfx.Play("thunder"); Fx.Burst(Rose + At(0, 0, -.6f), 150, 11, Palette.Gold, Palette.GoldLight, Palette.Rose); for (int i = 0; i < 12; i++) { float a = i * .5236f; Storm.Beam(Rose + At(0, 0, -.5f), Rose + At(Mathf.Cos(a) * 9, Mathf.Sin(a) * 9, -.5f), Palette.GoldLight, .09f); if (i % 3 == 0) Storm.Bolt(Rose + At(Mathf.Cos(a) * 9, 8, -6), Rose + At(0, 0, -.5f), 1.6f); } Aim(G_(0, 13, 20), Rose, 50); yield return Pause(.9f);
        // The engraving, from close enough to feel the heat: down the edge, along the haft, and then all of it.
        var line = Outline(axe); line.transform.localScale = Vector3.zero; GameObject outer = null; said = 0; float hit = 0; const float all_ = 14; for (float t = 0; t < all_ && !skip; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0, 1, t / 11); axe.transform.localScale = new Vector3(Mathf.Lerp(2.6f, 1.7f, k), 5.2f, 5.2f); line.transform.localScale = new Vector3(1.2f, 5.2f * (1 + .075f * k), 5.2f * (1 + .045f * k)); Vector3 On(float along, float across) => Rose + Slant * At(0, across, along) + At(0, 0, -.5f);
            float s0 = Mathf.Clamp01(t / 4.4f), s1 = Mathf.Clamp01((t - 4.4f) / 4); var spot = t < 4.4f ? On(2.4f + s0 * 1.4f, -3.4f + s0 * 1.2f) : t < 8.4f ? On(Mathf.Lerp(-4.4f, 2.2f, s1), 0) : On(Random.Range(-4f, 4), Random.Range(-3f, 1));
            if (t > .3f) Say(1, "OLD KETTLE", "She said it wanted a storm. She never told us it wanted a window."); if (t > 4.4f) Say(2, "HOB", "Those are my hammer marks. They'll be up there when we're all stories."); if (t > 8.6f) Say(3, "THE EMPRESS OF NOON", "It is writing itself into the light."); if (t > 8.6f && !outer) { outer = Written(7.1f, Palette.Gold); Sfx.Play("hour"); }
            hit -= Time.deltaTime; if (hit <= 0 && t < 12.6f) { hit = t < 8.4f ? .13f : .1f; float a = Random.value * 6.28f; Storm.Bolt(Rose + At(Mathf.Cos(a) * 9, Mathf.Abs(Mathf.Sin(a)) * 7 + 2, -2.5f), spot + Random.insideUnitSphere * .3f, t < 8.4f ? .6f : 1); Storm.Beam(spot, spot + Slant * At(0, Random.Range(-1f, 1), Random.Range(-2f, 2)), Palette.GoldLight, .02f); for (int i = 0; i < 6; i++) Fx.Bit(spot + Random.insideUnitSphere * .25f, i % 2 == 0 ? Palette.Gold : Palette.GoldLight, 3, .07f); Fx.Shake = Mathf.Max(Fx.Shake, .14f); Sfx.Play(Random.value < .3f ? "thunder" : "anvil", .5f); }
            glow.Col = Palette.GoldLight * (.55f + Random.value * .4f * (1 - k)); if (t < 4.4f) Aim(On(1.6f + s0 * 1.2f, -2.2f) + At(1.2f - s0 * 2, -1.4f + s0, -8.4f), On(1.6f, -1.6f), 52); else if (t < 8.4f) Aim(On(Mathf.Lerp(-3.4f, 2.4f, s1), .4f) + At(-1.2f, -1, -8), On(Mathf.Lerp(-2.6f, 2.6f, s1), -.3f), 50); else { float o = Mathf.SmoothStep(0, 1, (t - 8.4f) / 5.4f); Aim(G_(-2 + o * 2, 15.5f + o, 33 - o * 11), Rose + At(0, -.6f * o, 0), 48); } yield return null;
        }
        // And then it is quiet, and there is only the window.
        if (!outer) outer = Written(7.1f, Palette.Gold); Hud.I.Caption("", ""); World.I.Lamps.Remove(glow); Enshrine(axe, line, outer); Sun.Gloom = 0; Storm.Ring(G_(0, World.Dais + .1f, 36), 12, Palette.GoldLight); Sfx.Play("hour");
        Shot(G_(-1.6f, 16.5f, 24), Rose, G_(1.6f, 17.5f, 28), Rose, 16); zoom = 50; yield return Line("VESPER", "Storm, and noon, and midnight. All three, in one piece of glass."); yield return Line("", "From now on, whoever sits here sits in the light that comes through it."); CloseUp(child, -.5f, 2); yield return Line("PIP", "It looks like it's asleep. ...Can we get it down again?"); CloseUp(me, -.4f, 2.7f, 30); yield return Line("", "Any time you call."); Shot(G_(0, 4.6f, 14), G_(0, 11, 41), G_(0, 4.2f, 10), G_(0, 11, 41), 4); zoom = 64; yield return Pause(2);
    }

    /// True once the story has been finished. The reign carries on after it for as long as anybody likes.
    public bool Ended { get; private set; }
    /// The story is over, and the throne is still warm. Everything from here is free.
    public void After()
    {
        Hazard.Clear(); foreach (var o in Orbs.ToArray()) o.Pop(); foreach (var e in Enemies.ToArray()) if (e) Destroy(e.gameObject); Enemies.Clear(); Guard = null; Boss = null; Ended = true; Crowned = true; straight = false; filming = false; Today = 7; wave = 0; if (Body.Regal != 4) { P.Dress(4); P.Figure.Grow(1.15f); }
        World.I.BuildGrand(); if (!enshrined) { var axe = AxeThing(); Enshrine(axe, Outline(axe), Written(7.1f, Palette.Gold)); } Crowds(true); if (crowd.Count == 0) Guests(); else { crowd[0].Rest(); Companions(true); } foreach (var b in crowd) if (b) b.Rest(); World.I.People.Thin();
        P.Figure.Rest(); P.Figure.Away = false; P.Figure.HoldLamp(false); if (P.Arm == 4) foreach (int a in P.Arms) if (a != 4) { P.Equip(a); break; } Air(true); P.Revive(G_(0, World.Stair(27), 27)); P.Look(Vector3.back); Yaw = 180; pitch = 14; look = P.transform.position + Vector3.up; Morning(); Sun.Day = .8f; Sun.Snap(); Hud.I.Fade(); Cut(); Set(GameState.Playing); Sfx.Tune("valley"); Hud.I.Banner("THE REIGN GOES ON", Palette.Gold);
    }
    void Morning() { hour = Hour_.After; wave = 0; Sun.Held = true; Sun.Night = Sun.Gloom = 0; Sun.Day = .22f; Sun.Snap(); P.Heal(999); Gold += 5 + Folk / 9; Keep(); }
    /// Along the evening road between the palace and the valley, either way, as often as anybody likes.
    IEnumerator Between(bool grand, Vector2 to)
    {
        P.TakeLamp(); if (World.Grand && P.transform.position.z > -44) { Hud.I.Fade(); P.transform.position = G_(0, 0, -62); } var from = P.transform.position; var back = Quaternion.Euler(0, Yaw, 0) * Vector3.back; var land = grand ? G_(0, 0, -62) : World.Free(to); World.I.Height(land.x, land.z); var view = grand ? Vector3.back : back;
        yield return Crossing(from, land, back, view, false, () => { Air(grand); Companions(grand); }); P.Look(-view); Yaw = Quaternion.LookRotation(-view).eulerAngles.y; look = land + Vector3.up; Cut(); Set(GameState.Playing); Hud.I.Banner(grand ? "THE GRAND PALACE" : "THE VALLEY KINGDOM", Palette.Gold);
        // Coming back to the palace, the axe goes back to its window until it is called again.
        if (grand && P.Arm == 4) { yield return Pause(.5f); P.SendHome(Rose, () => { if (!World.Grand || !enshrined) return; enshrined.SetActive(true); Storm.Ring(Rose + At(0, 0, -1), 7, Palette.GoldLight); Fx.Burst(Rose + At(0, 0, -1), 40, 6, Palette.Gold, Palette.GoldLight); Sfx.Play("thunder", .6f); }); }
    }
    void Free(Vector2 p, bool seat, int left)
    {
        if (enshrined && World.Grand) enshrined.SetActive(P.Arm != 4 && !P.Flying && !P.Planted); if (wave > 0) { if (left == 0 && (p - World.Dial).magnitude > 24) { wave = 0; Hud.I.Banner("THE CROWD GOES HOME", Palette.Gold); return; } Trying(left); return; }
        Sun.Day = Mathf.MoveTowards(Sun.Day, .86f, Time.deltaTime / 420); goal = World.Grand ? enshrined && enshrined.activeSelf ? "The kingdom is at peace.  G: call the axe" : "The kingdom is at peace.  B: the rainbow road to your valley" : "The valley is at peace.  B: the rainbow road to the palace"; if (World.Grand) seat = Mathf.Abs(p.x - 1000) < 1.5f && p.y > 34.6f;
        if (seat) { Hud.I.Prompt = "E  REST UNTIL MORNING"; if (In.Use) { Hud.I.Fade(); Morning(); } } else if ((p - World.Dial).magnitude < 4) { Hud.I.Prompt = "E  CALL FOR CHALLENGERS"; if (In.Use) { calmAt = 0; Trying(0); } }
    }
    /// A smooth way through a row of points; k runs from 0 to 1.
    static Vector3 Curve(Vector3[] p, float k)
    {
        float f = Mathf.Clamp01(k) * (p.Length - 1); int i = Mathf.Min((int)f, p.Length - 2); f -= i; Vector3 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(p.Length - 1, i + 2)]; return .5f * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f * f * f);
    }

    /// The last scenes alone, to look at.
    public void TryFinale() { Practice = true; P.Level = 9; P.MaxHp = 300; for (int i = 1; i < Weapon.All.Length; i++) P.Take(i); P.Equip(4); Reach(); Body.Regal = 0; P.Dress(3); hour = Hour_.Siege; for (int i = 0; i < 3; i++) Lit(i); Hud.I.Fade(); Scene(Noonfall()); }
    /// Three engines and an Empress: the way from the mask to the last battle, in one piece.
    IEnumerator Onward()
    {
        void Again() { skip = false; filming = true; Set(GameState.Scene); } P.Level = 9; P.MaxHp = 300; P.Edge += 4; P.Plate += 2; P.Darker += 2; for (int i = 1; i < Weapon.All.Length; i++) P.Take(i); P.Equip(4); Fed = 2;
        for (int i = 0; i < 3; i++) { Again(); Hud.I.Fade(); Sun.Night = 0; Sun.Day = .55f + i * .12f; Sun.Snap(); var top = World.WardTop(i); var a = Runes(new(top.x, .1f, top.z), 4, Palette.ShadeLight, 40); Shot(top + At(-8, -5.6f, -9), top + At(0, -3, 0), top + At(-6, -4, -9), top, 4); yield return Pause(.9f); Lit(i); Fx.Shake = .8f; Sfx.Play("slam"); Sfx.Play("thunder"); Storm.Bolt(top + At(1, 18, 2), top, 2); Storm.Ring(new(top.x, .2f, top.z), 9, Palette.ShadeLight); Fx.Burst(top + At(0, -4, 0), 70, 7, Palette.PathDark, Palette.ShadeLight, Palette.Brass); Hud.I.Card(new[] { "THE FIRST ENGINE", "THE SECOND ENGINE", "THE LAST ENGINE" }[i], ""); yield return Pause(2.4f); Hud.I.Card("", ""); Destroy(a); yield return Raised(i); }
        Again(); wave = 0; Hud.I.Banner("", Palette.Gold); yield return SheComes();
    }
}
