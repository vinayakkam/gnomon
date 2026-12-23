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
        Hud.I.Fade(); Crowds(false); World.I.BuildGrand(); cam.farClipPlane = 1100; Sfx.Tune("memory"); Sun.Held = true; Sun.Night = Sun.Gloom = 0; Sun.Day = .83f; Sun.Snap(); var all = World.I.People; var me = P.Figure; me.Rest(); Settle(me, G_(0, 0, -56), Vector3.forward); me.Away = true; float top = World.Dais; const float seat = 37.4f;
        // The people who were there from the start stand nearest.
        Body Near(string kind, float x, float z) { var b = Person(kind, new Vector2(1000 + x, z)); b.Chatty = false; b.transform.position = G_(x, World.Stair(z), z); b.Facing = At(-x, 0, 3).normalized; crowd.Add(b); return b; } foreach (var b in crowd) if (b) Destroy(b.gameObject); crowd.Clear();
        Settle(child, G_(3.1f, top, 35.6f), At(-1, 0, -.6f)); Settle(elder, G_(-3.2f, top, 35.6f), At(1, 0, -.6f)); Settle(vesper, G_(-4.3f, top, 36), At(1, 0, -.7f)); child.Rest(); elder.Rest(); vesper.Rest(); child.Visible = elder.Visible = vesper.Visible = true; var her = Near("empress", 5, 34.7f); her.Facing = At(-1, 0, -.7f); foreach (var (k, x, z) in new[] { ("smith", -3.3f, 25), ("farmer", 3.3f, 25), ("miller", -4.4f, 25.2f), ("weaver", 4.4f, 25.2f), ("dwarf", -2.9f, 23.8f), ("dwarf", 2.9f, 23.8f), ("dwarf", 4, 23.9f), ("knight", -5.6f, 25), ("knight", 5.6f, 25) }) Near(k, x, z);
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
        for (float t = 0; t < 1.7f && !skip; t += Time.deltaTime) { float a = Mathf.SmoothStep(0, 180, t / 1.5f) * Mathf.Deg2Rad; me.Facing = At(Mathf.Sin(a), 0, Mathf.Cos(a)); Aim(G_(-1.7f, top + 1.5f, 32), G_(0, top + 1.6f, 35.4f), 46); yield return null; } me.Facing = Vector3.back; Shot(G_(2.6f, top + 2.2f, 38.6f), G_(-1.6f, 2.6f, 12), G_(2.3f, top + 2.6f, 38.8f), G_(-1.6f, 3, 6), 6); yield return Pause(3.4f);
        all.Front = -999; CloseUp(child, .5f, 2); yield return Line("PIP", "Is it heavy?"); CloseUp(me, -.45f, 2.6f, 30); yield return Line("", "It is. But there are a great many hands."); Shot(G_(-3, top + 1.6f, 33.6f), G_(0, top + 1.5f, 36.6f), G_(-2.4f, top + 1.4f, 33.2f), G_(0, top + 1.4f, 37), 3.4f);
        me.SitTime = 1.5f; me.Act("sitdown", 1.7f, true); for (float t = 0; t < 1.5f && !skip; t += Time.deltaTime) { me.transform.position = G_(0, top, Mathf.Lerp(35.9f, seat - .02f, Mathf.SmoothStep(0, 1, t / 1.5f))); yield return null; } me.transform.position = G_(0, top, seat - .02f); me.Facing = Vector3.back; Sfx.Play("slam"); Sfx.Play("thunder"); Fx.Shake = .6f; Storm.Ring(G_(0, top + .1f, 36.4f), 9, Palette.GoldLight); Storm.Ring(G_(0, top + .1f, 36.4f), 14, Palette.ShadeLight); yield return Pause(1.2f);
        // The axe comes home by itself.
        yield return Homing(all);
        // And the roof very nearly comes off.
        all.Front = 60; foreach (var b in crowd) if (b) b.Act("wave", 2, false, true); child.Act("wave", 1.6f, false, true); bool petals = true; StartCoroutine(Petals()); IEnumerator Petals() { while (petals) { var v = cam.transform; for (int i = 0; i < 3; i++) Fx.Bit(v.position + v.forward * Random.Range(4f, 14) + v.right * Random.Range(-7f, 7) + Vector3.up * Random.Range(0f, 5), i == 0 ? Palette.Gold : i == 1 ? Palette.Rose : Palette.GoldLight, 1.2f, .1f); yield return null; } }
        Shot(G_(0, top + .6f, 30.4f), G_(0, top + 2.6f, 37.6f), G_(0, top + 1.3f, 27.5f), G_(0, top + 3.6f, 37.6f), 5); Hud.I.Card("THE KING OF ALL HOURS", ""); yield return Pause(4); Hud.I.Card("", ""); Shot(G_(-7.6f, 2.9f, 8), G_(3, 1.8f, 16), G_(-6.8f, 3, 3), G_(3, 1.8f, 14), 4); yield return Pause(3.2f); CloseUp(me, .4f, 2.7f, 28); yield return Line("", "It fits. This time, that is the best thing about it.");
        // Back down the hall, out of the door, and up, until the whole kingdom is in one picture.
        Vector3[] way = { G_(0, top + 1.9f, 33.6f), G_(0, 4.6f, 22), G_(0, 5.4f, -8), G_(0, 5, -36), G_(0, 6.5f, -56), G_(0, 16, -92), G_(-10, 40, -150), G_(-40, 74, -225), G_(-72, 96, -285) }, aim = { G_(0, top + 1.6f, 37.4f), G_(0, 4.4f, 37.4f), G_(0, 6, 37.4f), G_(0, 7, 37.4f), G_(0, 11, 0), G_(0, 22, 0), G_(0, 30, 0), G_(4, 30, 10), G_(16, 34, 40) }; float long_ = 21; float drawn = 0;
        for (float t = 0; t < long_ && !skip; t += Time.deltaTime) { drawn = t / long_; float k = drawn * drawn * (3 - 2 * drawn) * .55f + drawn * .45f; Aim(Curve(way, k), Curve(aim, k), Mathf.Lerp(46, 56, k)); if (drawn > .62f) petals = false; if (k > .5f) Sun.Day = Mathf.Lerp(.83f, .86f, (k - .5f) * 2); if (drawn > .74f && Hud.I) Hud.I.Caption("", "And every evening, on time, the sun goes down, and nobody minds."); yield return null; }
        Aim(way[^1], aim[^1], 56); yield return Pause(2.5f); Ended = true; Today = 7; Keep(); Finish("THE END", "Long live the King of All Hours.");
    }
    /// In at the great door, head first and dead straight, down the whole hall, and into the round window on the diagonal.
    IEnumerator Homing(Throng all)
    {
        var axe = new GameObject("homing axe"); var p = P.Figure.Piece("blade4"); foreach (var r in p.GetComponentsInChildren<MeshRenderer>()) r.enabled = true; p.transform.SetParent(axe.transform, false); p.transform.localScale = Vector3.one; p.transform.localPosition = new Vector3(0, .1f, -.55f);
        Vector3 rose = G_(0, 19.5f, 43.35f); var slant = Quaternion.LookRotation(At(.7071f, .7071f, 0), At(-.7071f, .7071f, 0)); var glow = new Lamp { Pos = G_(0, 9, -120), Col = Palette.GoldLight * 1.8f, Range = 14, Flicker = .2f }; World.I.Lamps.Add(glow);
        Vector3 A = G_(0, 7, -150), B = G_(0, 7, 15); Vector3 tail = A; float spark = 0; all.Front = -999; Sfx.Play("charge");
        // Somebody hears it first.
        Body hob = crowd[5], kettle = crowd[6]; foreach (var b in new[] { hob, kettle }) b.Facing = At(b.transform.position.x < 1000 ? 1 : -1, 0, -.5f).normalized; int said = 0; void Say(int n, string who, string text) { if (said >= n) return; said = n; Hud.I.Caption(who, text); if (who != "") Sfx.Play("talk"); }
        Fx.Shake = .3f; Sfx.Play("thunder", .6f); CloseUp(hob, .5f, 2); hob.Act("wave", 1, false, true); yield return Line("HOB", "That was thunder. There isn't a cloud in the kingdom."); Fx.Shake = .4f; Sfx.Play("thunder", .8f); CloseUp(kettle, -.5f, 2); yield return Line("OLD KETTLE", "That's no thunder. That's my grandmother's axe. Heads down, all of you!"); CloseUp(child, -.5f, 2); child.Act("wave", 1.4f, false, true); yield return Line("PIP", "It's coming in the FRONT DOOR!");
        const float fly = 8.4f, rise = 1.7f; for (float t = 0; t < fly + rise && !skip; t += Time.deltaTime)
        {
            // Straight as a ruled line to the foot of the steps, then one clean climb to the glass.
            Vector3 at; Quaternion turn; float size; if (t < fly) { at = Vector3.Lerp(A, B, t / fly); turn = Quaternion.LookRotation(Vector3.forward, Vector3.up); size = 1.9f; } else { float k = (t - fly) / rise, q = k * k * (3 - 2 * k); at = Vector3.Lerp(B, rose, .35f * k + .65f * k * k); turn = Quaternion.Slerp(Quaternion.LookRotation(Vector3.Lerp(Vector3.forward, (rose - B).normalized, Mathf.Clamp01(k * 4)), Vector3.up), slant, Mathf.Clamp01((k - .62f) / .38f)); size = Mathf.Lerp(1.9f, 5.2f, q); }
            axe.transform.SetPositionAndRotation(at, turn); axe.transform.localScale = Vector3.one * size; glow.Pos = at + At(0, -.5f, -1.5f); float z = at.z; if (z > -44) all.Front = z;
            // Lightning streams off it, and jumps to the columns as it goes by.
            spark -= Time.deltaTime; if (spark <= 0) { spark = .045f; var back = at - turn * Vector3.forward * size; Storm.Bolt(back, back + (tail - back).normalized * 7 + Random.insideUnitSphere * 1.6f, .55f); if (Random.value < .5f) Storm.Bolt(at, G_((Random.value < .5f ? -1 : 1) * 9.2f, Random.Range(5f, 13), Mathf.Clamp(z + Random.Range(-4f, 5), -80, 40)), .6f); if (Random.value < .12f) Sfx.Play("thunder", .4f); } tail = Vector3.Lerp(tail, at, Time.deltaTime * 6);
            if (z > -128) Say(1, "THE GUARD AT THE GATE", "Let it through! LET IT THROUGH!"); if (z > -44) Say(2, "MAUDE", "It knows the way. Look at it. It isn't even slowing down."); if (z > -8) Say(3, "HOB", "Nobody called it. Nobody threw it. It just... came."); if (t > fly) Say(4, "PIP", "Where is it GOING?"); for (int i = 0; i < 2; i++) Fx.Bit(at - turn * Vector3.forward * size + Random.insideUnitSphere * .5f, i == 0 ? Palette.Gold : Palette.GoldLight, 1.4f, .09f); Fx.Shake = Mathf.Max(Fx.Shake, .12f);
            if (z < -62) Aim(G_(2.6f, 2.6f, -49), at, 50); else if (z < -30) Aim(G_(3.4f, 4.2f, -12), at, 48); else if (z < -8) Aim(G_(6.6f, 5.2f, z + 5.5f), at + At(0, .1f, -.4f), 46); else if (t < fly) Aim(G_(5.2f, 9.4f, z - 10), G_(0, 7.2f, z + 4), 56); else Aim(G_(0, 7.5f, 13), Vector3.Lerp(G_(0, 9.5f, 36), G_(0, 16.5f, 43), Mathf.SmoothStep(0, 1, (t - fly) / rise)), 60); yield return null;
        }
        axe.transform.SetPositionAndRotation(rose, slant); axe.transform.localScale = Vector3.one * 5.2f; glow.Pos = rose + At(0, 0, -3); glow.Range = 20; Fx.Shake = 1; Sfx.Play("slam"); Sfx.Play("break"); Sfx.Play("thunder"); Fx.Burst(rose + At(0, 0, -.6f), 120, 9, Palette.Gold, Palette.GoldLight, Palette.Rose);
        // The engraving: a bright line round the axe and two rings of runes in the glass, burned in by one bolt after another.
        var line = Instantiate(axe); line.name = "engraving"; foreach (var r in line.GetComponentsInChildren<MeshRenderer>()) { var m = new Material[r.sharedMaterials.Length]; for (int i = 0; i < m.Length; i++) m[i] = Art.Scene("flame"); r.sharedMaterials = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; } line.transform.position = rose + At(0, 0, .22f); line.transform.localScale = Vector3.zero;
        var inner = Runes(rose, 4.6f, Palette.GoldLight, 0); var outer = Runes(rose, 7.1f, Palette.Gold, 0); foreach (var g in new[] { inner, outer }) { g.transform.position = rose + At(0, 0, .1f); g.transform.rotation = Quaternion.Euler(-90, 0, 0) * g.transform.rotation; g.transform.localScale = Vector3.zero; } var full = Vector3.one;
        said = 0; float hit = 0; for (float t = 0; t < 8.2f && !skip; t += Time.deltaTime)
        {
            if (t > .5f) Say(1, "OLD KETTLE", "She said it wanted a storm. She never told us it wanted a window."); if (t > 4.4f) Say(2, "THE EMPRESS OF NOON", "It is writing itself into the light."); float k = Mathf.SmoothStep(0, 1, t / 6.6f); axe.transform.localScale = new Vector3(Mathf.Lerp(5.2f, 1.7f, k), 5.2f, 5.2f); line.transform.localScale = new Vector3(1.2f, 5.2f * (1 + .075f * k), 5.2f * (1 + .045f * k)); inner.transform.localScale = full * Mathf.Clamp01(t / 2); outer.transform.localScale = full * Mathf.Clamp01((t - 2) / 2);
            hit -= Time.deltaTime; if (hit <= 0 && t < 7) { hit = Mathf.Lerp(.2f, .1f, k); float a = Random.value * 6.28f; var on = rose + slant * At(0, Random.Range(-2.6f, 1), Random.Range(-4f, 4)) + At(0, 0, -.5f); Storm.Bolt(rose + At(Mathf.Cos(a) * 9, Mathf.Abs(Mathf.Sin(a)) * 7 + 1, -5), on, 1.3f); Storm.Bolt(rose + slant * At(0, 0, -4.6f) + At(0, 0, -.6f), rose + slant * At(0, Random.Range(-3f, 0), 4) + At(0, 0, -.6f), .7f); if (Random.value < .5f) { float b = a + Random.Range(1f, 2.4f); Storm.Beam(on, rose + At(Mathf.Cos(b) * 7, Mathf.Sin(b) * 7, -.4f), Palette.GoldLight, .05f); } Fx.Burst(on, 12, 5, Palette.Gold, Palette.GoldLight); Fx.Shake = Mathf.Max(Fx.Shake, .3f); Sfx.Play(Random.value < .4f ? "thunder" : "anvil", .5f); }
            glow.Col = Palette.GoldLight * (1.6f + Random.value * (1 - k)); float o = Mathf.SmoothStep(0, 1, t / 8.2f); Aim(G_(-1.5f + o * 1.5f, 8.5f + o * 3, 13 + o * 8), G_(0, 17.6f + o * 1.4f, 43), Mathf.Lerp(56, 46, o)); yield return null;
        }
        axe.transform.localScale = new Vector3(1.7f, 5.2f, 5.2f); line.transform.localScale = new Vector3(1.2f, 5.2f * 1.075f, 5.2f * 1.045f); inner.transform.localScale = outer.transform.localScale = full; glow.Col = Palette.GoldLight * 1.5f; Sfx.Play("hour"); foreach (var g in new[] { axe, line, inner, outer }) g.transform.SetParent(World.I.People.transform, true);
        Shot(G_(0, 4.6f, 14), G_(0, 10.5f, 41), G_(0, 4.2f, 10), G_(0, 10.5f, 41), 6); zoom = 62; Hud.I.Caption("", ""); yield return Line("", "From now on, whoever sits here sits in the light that comes through it."); CloseUp(child, -.5f, 2); yield return Line("PIP", "...Can we get it down again?"); CloseUp(P.Figure, -.4f, 2.7f, 30); yield return Line("", "Any time you call.");
    }

    /// True once the story has been finished. The reign carries on after it for as long as anybody likes.
    public bool Ended { get; private set; }
    /// Back to the valley castle in the last armour, with nothing left that has to be done.
    public void After()
    {
        Hazard.Clear(); foreach (var o in Orbs.ToArray()) o.Pop(); foreach (var e in Enemies.ToArray()) if (e) Destroy(e.gameObject); Enemies.Clear(); Guard = null; Boss = null; World.I.LeaveGrand(); foreach (var b in crowd) if (b) Destroy(b.gameObject); crowd.Clear(); cam.farClipPlane = 320;
        Ended = true; Crowned = true; straight = false; filming = false; Today = 7; wave = 0; if (Body.Regal != 4) { P.Dress(4); P.Figure.Grow(1.15f); } P.Figure.Rest(); P.Figure.Away = false; P.Figure.HoldLamp(false); if (P.Arm == 4) foreach (int a in P.Arms) if (a != 4) { P.Equip(a); break; }
        Settle(child, In_(2.4f, 0, 2.2f), At(-1, 0, -.4f)); Settle(elder, In_(2.6f, 0, 3.4f), At(-1, 0, -.3f)); Settle(vesper, At(World.VesperPos.x, 0, World.VesperPos.y), Vector3.back); child.Rest(); elder.Rest(); vesper.Rest(); Crowds(true);
        P.Revive(In_(0, 0, 1.4f)); P.Look(Vector3.back); Yaw = 180; pitch = 12; look = P.transform.position + Vector3.up; Morning(); Hud.I.Fade(); Cut(); Set(GameState.Playing); Sfx.Tune("valley"); Hud.I.Banner("THE REIGN GOES ON", Palette.Gold);
    }
    void Morning() { hour = Hour_.After; wave = 0; Sun.Held = true; Sun.Night = Sun.Gloom = 0; Sun.Day = .22f; Sun.Snap(); P.Heal(999); Gold += 5 + Folk / 9; Keep(); }
    void Free(Vector2 p, bool seat, int left)
    {
        if (wave > 0) { if (left == 0 && (p - World.Dial).magnitude > 24) { wave = 0; Hud.I.Banner("THE CROWD GOES HOME", Palette.Gold); return; } Trying(left); return; }
        Sun.Day = Mathf.MoveTowards(Sun.Day, .86f, Time.deltaTime / 420); goal = Sun.Day > .8f ? "The kingdom is at peace. Rest at the throne when you like" : "The kingdom is at peace. Go where you like";
        if (seat) { Hud.I.Prompt = "E  REST UNTIL MORNING"; if (In.Use) { Hud.I.Fade(); Morning(); } } else if ((p - World.Dial).magnitude < 4) { Hud.I.Prompt = "E  CALL FOR CHALLENGERS"; if (In.Use) { calmAt = Time.time + 1; wave = 0; Trying(0); if (wave == 0) { calmAt = 0; Trying(0); } } }
    }
    /// A smooth way through a row of points; k runs from 0 to 1.
    static Vector3 Curve(Vector3[] p, float k)
    {
        float f = Mathf.Clamp01(k) * (p.Length - 1); int i = Mathf.Min((int)f, p.Length - 2); f -= i; Vector3 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(p.Length - 1, i + 2)]; return .5f * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f * f * f);
    }

    /// The last scenes alone, to look at.
    public void TryFinale() { Practice = true; P.Level = 9; Reach(); Body.Regal = 0; P.Dress(3); hour = Hour_.Siege; for (int i = 0; i < 3; i++) Lit(i); Hud.I.Fade(); Scene(Noonfall()); }
    /// Three engines and an Empress: the way from the mask to the last battle, in one piece.
    IEnumerator Onward()
    {
        void Again() { skip = false; filming = true; Set(GameState.Scene); } P.Level = 9; P.MaxHp = 300; P.Edge += 4; P.Plate += 2; P.Darker += 2; for (int i = 1; i < Weapon.All.Length; i++) P.Take(i); P.Equip(4); Fed = 2;
        for (int i = 0; i < 3; i++) { Again(); Hud.I.Fade(); Sun.Night = 0; Sun.Day = .55f + i * .12f; Sun.Snap(); var top = World.WardTop(i); var a = Runes(new(top.x, .1f, top.z), 4, Palette.ShadeLight, 40); Shot(top + At(-8, -5.6f, -9), top + At(0, -3, 0), top + At(-6, -4, -9), top, 4); yield return Pause(.9f); Lit(i); Fx.Shake = .8f; Sfx.Play("slam"); Sfx.Play("thunder"); Storm.Bolt(top + At(1, 18, 2), top, 2); Storm.Ring(new(top.x, .2f, top.z), 9, Palette.ShadeLight); Fx.Burst(top + At(0, -4, 0), 70, 7, Palette.PathDark, Palette.ShadeLight, Palette.Brass); Hud.I.Card(new[] { "THE FIRST ENGINE", "THE SECOND ENGINE", "THE LAST ENGINE" }[i], ""); yield return Pause(2.4f); Hud.I.Card("", ""); Destroy(a); yield return Raised(i); }
        Again(); wave = 0; Hud.I.Banner("", Palette.Gold); yield return SheComes();
    }
}
