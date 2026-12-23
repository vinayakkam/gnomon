using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// Everything Skycleaver can do away from the hand: fly out and back, stand guard where it is planted, and come when it is called.
public partial class Player
{
    static readonly Color Bolt = new(1, .72f, .25f);
    GameObject axe; bool back, planted; Lamp shine; float pulse;
    public bool Flying { get; private set; } public bool Planted => planted && axe;

    void Axe()
    {
        if (!Arms.Contains(4) || busy) return;
        if (In.Throw) { if (Flying) back = true; else if (Planted || Arm != 4) Call(); else StartCoroutine(Fly()); }
        else if (In.Plant && Arm == 4 && !Flying) StartCoroutine(Stand());
        else if (In.Road && Arm == 4 && !Flying) Game.I.OpenRoad();
        if (Planted) Guarding();
    }
    /// The axe as a thing in the world, turning about the middle of its haft.
    void Loose(Vector3 at)
    {
        if (axe) Destroy(axe); axe = new GameObject("Skycleaver"); var p = body.Piece("blade4"); p.transform.SetParent(axe.transform, false); p.transform.localPosition = Vector3.back * .6f; axe.transform.position = at; body.Away = true;
        if (shine != null) World.I.Lamps.Remove(shine); shine = new Lamp { Pos = at, Col = Bolt * 1.6f, Range = 6, Flicker = .15f }; World.I.Lamps.Add(shine);
    }
    void Home() { if (axe) Destroy(axe); axe = null; if (shine != null) World.I.Lamps.Remove(shine); shine = null; planted = Flying = false; body.Away = false; }
    void Strikes(Vector3 at, float r, float mult, HashSet<Enemy> struck, Vector3 push)
    {
        foreach (var e in Game.I.Enemies.ToArray()) { if (!e || struck != null && struck.Contains(e)) continue; var d = e.transform.position - at; d.y = 0; if (d.magnitude > r + e.Radius) continue; struck?.Add(e); var to = e.transform.position; e.Hurt(Force(mult), push, 1.5f); Storm.Bolt(to + new Vector3(Random.Range(-1f, 1), 9, Random.Range(-1f, 1)), to + Vector3.up * .8f, .6f); Fx.Burst(to + Vector3.up, 14, 5, Bolt, Palette.GoldLight); Fx.Shake = Mathf.Max(Fx.Shake, .3f); Sfx.Play("strike", .8f); }
        foreach (var o in Game.I.Orbs.ToArray()) if (o && new Vector2(o.transform.position.x - at.x, o.transform.position.z - at.z).magnitude < r + .4f) o.Pop();
    }
    public void Smite(Vector3 at, float r, float mult) => Strikes(at, r, mult, null, Vector3.zero);
    static bool Live => Game.I.State is GameState.Playing or GameState.Paused or GameState.Leveling;

    IEnumerator Fly()
    {
        Flying = true; back = false; var me = transform.position; Enemy near = null; float best = 11; foreach (var e in Game.I.Enemies) if (e) { float d = (e.transform.position - me).magnitude; if (d < best) { best = d; near = e; } }
        var aim = near ? near.transform.position - me : Quaternion.Euler(0, Game.I.Yaw, 0) * Vector3.forward; aim.y = 0; aim.Normalize(); body.Facing = aim; strike = .3f; body.Swing(1, .34f); Sfx.Play("swing"); for (float t = 0; t < .13f; t += Time.deltaTime) yield return null;
        Loose(me + Vector3.up * 1.1f + aim * .6f); var struck = new HashSet<Enemy>(); float gone = 0, spin = 0, late = 0; bool home = false; const float far = 10;
        while (Live && axe)
        {
            float dt = Time.deltaTime; spin += dt * 1250; var at = axe.transform.position;
            if (!home) { float v = Mathf.Lerp(20, 5, gone / far) * dt; at += aim * v; gone += v; if (gone >= far - .2f || back || World.I.Solid(at.x, at.z)) { home = true; struck.Clear(); Sfx.Play("dash", .6f); } }
            else { late += dt; var to = transform.position + Vector3.up * 1.1f; at = Vector3.MoveTowards(at, to, (12 + late * 26) * dt); if ((at - to).magnitude < .5f) break; }
            axe.transform.SetPositionAndRotation(at, Quaternion.Euler(0, spin, 0) * Quaternion.Euler(0, 0, 90)); shine.Pos = at; Fx.Bit(at + Random.insideUnitSphere * .5f, Bolt, 1.4f, .06f); if (dt > 0) Strikes(at, .95f, home ? 1.4f : 1.8f, struck, home ? Vector3.zero : aim * 5); yield return null;
        }
        Catch();
    }
    void Catch() { Home(); body.Armed = .8f; wait = Mathf.Min(wait, .12f); Fx.Burst(transform.position + Vector3.up * 1.1f, 12, 3, Bolt, Palette.GoldLight); Sfx.Play("anvil", .5f); Fx.Shake = Mathf.Max(Fx.Shake, .15f); }

    /// Drives it into the ground and leaves it there. It looks after the place.
    IEnumerator Stand()
    {
        Flying = true; body.Swing(2, .55f); strike = .4f; for (float t = 0; t < .3f; t += Time.deltaTime) yield return null; if (!Live) { Flying = false; yield break; }
        var at = transform.position + body.Facing * .95f; Loose(new(at.x, World.I.Height(at.x, at.z) + .62f, at.z)); axe.transform.rotation = Quaternion.LookRotation(body.Facing) * Quaternion.Euler(78, 0, 0); shine.Pos = axe.transform.position + Vector3.up; planted = true; Flying = false; pulse = 1; body.Away = false; Equip(Arms.Find(a => a != 4));
        Sfx.Play("slam"); Sfx.Play("thunder", .6f); Fx.Shake = .5f; Storm.Ring(at, 4.5f, Bolt); Storm.Bolt(at + Vector3.up * 16, at + Vector3.up * 1.4f, 1.3f); Fx.Burst(at + Vector3.up * .2f, 30, 5, Palette.PathDark, Bolt); Smite(at, 3, 1.3f); Hud.I.Banner("G  CALLS IT BACK", Palette.Gold);
    }
    void Guarding()
    {
        var at = axe.transform.position; if (Random.value < .15f) Fx.Bit(at + Random.insideUnitSphere, Bolt, 1.3f, .06f); pulse -= Time.deltaTime; if (pulse > 0) return; pulse = 1.5f; int n = 0;
        foreach (var e in Game.I.Enemies.ToArray()) if (e && n < 3 && (e.transform.position - at).magnitude < 6) { n++; var to = e.transform.position; Storm.Bolt(at + Vector3.up * .9f, to + Vector3.up * .8f, .55f); e.Hurt(Force(.8f), Vector3.zero, 1); Fx.Burst(to + Vector3.up, 10, 4, Bolt, Palette.GoldLight); } if (n > 0) { Sfx.Play("thunder", .4f); Storm.Ring(at + Vector3.down * .5f, 3, Bolt); }
    }
    /// Out of the hand, head first and dead straight, back to the place it chose.
    public void SendHome(Vector3 window, System.Action there) => StartCoroutine(Leaving(window, there));
    IEnumerator Leaving(Vector3 window, System.Action there)
    {
        Flying = true; body.Act("hail", .9f); Loose(transform.position + Vector3.up * 2.4f); Equip(Mathf.Max(0, Arms.Find(a => a != 4))); Storm.Ring(transform.position, 3, Bolt); Sfx.Play("charge", .6f); float t = 0, spark = 0;
        while (Live && axe) { float dt = Time.deltaTime; t += dt; spark -= dt; var at = Vector3.MoveTowards(axe.transform.position, window, (10 + t * 30) * dt); var on = window - at; if (on.magnitude < .5f) break; axe.transform.SetPositionAndRotation(at, Quaternion.LookRotation(on)); shine.Pos = at; if (spark <= 0 && dt > 0) { spark = .06f; Storm.Beam(at - on.normalized * 4, at, Bolt, .05f); } yield return null; }
        Home(); there();
    }
    /// Wherever it is, it comes. If it is nowhere, it comes out of the sky.
    void Call() => StartCoroutine(Answer());
    IEnumerator Answer()
    {
        bool stood = Planted; Flying = true; planted = false; Equip(4); body.Away = true; body.Act("hail", .9f); Sfx.Play("charge", .6f); var from = transform.position + new Vector3(Random.Range(-6f, 6), 17, Random.Range(-6f, 6)); if (!stood) { Storm.Dark(1); Loose(Game.I.Calling(from)); }
        float spin = 0, t = 0, way = (axe.transform.position - transform.position).magnitude; if (stood) { Storm.Ring(axe.transform.position, 3, Bolt); Fx.Burst(axe.transform.position, 20, 5, Palette.PathDark, Bolt); if (way > 26) axe.transform.position = transform.position + (axe.transform.position - transform.position).normalized * 26 + Vector3.up * 7; } var struck = new HashSet<Enemy>();
        while (Live && axe) { float dt = Time.deltaTime; t += dt; spin += dt * 1400; var to = transform.position + Vector3.up * 1.9f; var at = Vector3.MoveTowards(axe.transform.position, to, (16 + t * 42) * dt); if ((at - to).magnitude < .45f) break; axe.transform.SetPositionAndRotation(at, Quaternion.Euler(0, spin, 0) * Quaternion.Euler(0, 0, 90)); shine.Pos = at; Fx.Bit(at, Bolt, 1.4f, .07f); if (dt > 0 && at.y < 3) Strikes(at, .95f, 1.1f, struck, Vector3.zero); yield return null; }
        Catch(); body.Armed = 1.4f; var me = transform.position; Storm.Bolt(me + Vector3.up * 17, me + Vector3.up * 2.5f, 1.3f); Storm.Ring(me, 3.5f, Bolt); Sfx.Play("thunder", .7f);
    }
}
