using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// What Skycleaver does when nobody is holding it back: a beam, a leap that ends in an earthquake, a shockwave, and the last storm.
public partial class Player
{
    float blastAt, fallAt, stormAt; bool aloft, busy; const float BlastRest = 3, FallRest = 4.5f, StormRest = 20;
    static string Left(string name, float at) => Time.time >= at ? name : name + " " + Mathf.CeilToInt(at - Time.time);
    /// The keys for the axe, each with the seconds until it is ready again.
    public string Keys => Arm != 4 ? "G calls the axe  C power  F lantern  R weapon" : $"{Left("X blast", blastAt)}  {Left("Z skyfall", fallAt)}  {Left("T last storm", stormAt)}  G throw  H plant  B road";

    void Wrath()
    {
        if (Arm != 4 || Flying || busy || dash > 0) return;
        if (In.Blast && Time.time >= blastAt) { blastAt = Time.time + BlastRest; StartCoroutine(Blast()); }
        else if (In.Skyfall && Time.time >= fallAt) { fallAt = Time.time + FallRest; StartCoroutine(Skyfall()); }
        else if (In.LastStorm && Time.time >= stormAt) { stormAt = Time.time + StormRest; StartCoroutine(LastStorm()); }
    }
    /// The nearest enemy; the ones the camera is looking at count as nearer.
    Enemy Nearest(float far) { Enemy near = null; float best = 1e9f; var ahead = Quaternion.Euler(0, Game.I.Yaw, 0) * Vector3.forward; foreach (var e in Game.I.Enemies) if (e) { var to = e.transform.position - transform.position; if (to.magnitude > far) continue; float d = to.magnitude * (2 - Vector3.Dot(to.normalized, ahead)); if (d < best) { best = d; near = e; } } return near; }
    /// Towards the nearest enemy, or wherever the camera looks.
    Vector3 Aimed(float far) { var e = Nearest(far); var d = e ? e.transform.position - transform.position : Quaternion.Euler(0, Game.I.Yaw, 0) * Vector3.forward; d.y = 0; return d.sqrMagnitude > .01f ? d.normalized : face; }
    /// Bosses feel less than half of it, or there would be no fight.
    void Wound(Enemy e, float mult, Vector3 push) => e.Hurt(Force(mult * (e.Brain ? .45f : 1) * Mathf.Max(1, 1.3f / Power)), push, 1.9f);
    void Blow(Vector3 at, float r, float mult, float push, HashSet<Enemy> once = null)
    {
        foreach (var e in Game.I.Enemies.ToArray()) if (e) { var d = e.transform.position - at; d.y = 0; if (d.magnitude < r + e.Radius && (once == null || once.Add(e))) Wound(e, mult, d.normalized * push); }
        foreach (var o in Game.I.Orbs.ToArray()) if (o && new Vector2(o.transform.position.x - at.x, o.transform.position.z - at.z).magnitude < r + .4f) o.Pop();
    }
    Vector3 Ground(Vector3 p) => new(p.x, World.I.Height(p.x, p.z), p.z);
    static WaitForSeconds For(float t) => new(t);

    /// X. A beam as thick as a tree, straight through everything, with an explosion at the far end.
    IEnumerator Blast()
    {
        busy = true; var foe = Nearest(16); var aim = Aimed(16); body.Facing = aim; strike = wait = .95f; body.Armed = 1.4f; body.Act("cast", .95f); Hud.Float(transform.position + Vector3.up * 2.2f, "THUNDER BLAST", Bolt); Sfx.Play("charge");
        for (int i = 0; i < 4 && Live; i++) { var h = transform.position + Vector3.up * 1.4f + aim * .7f; Storm.Beam(h + Random.onUnitSphere * 1.6f, h, Bolt, .04f); yield return For(.06f); }
        var end = transform.position; for (int n = 0; n < 6 && Live; n++)
        {
            if (!foe || foe.Hp <= 0) foe = Nearest(16); if (foe) { var to = foe.transform.position - transform.position; to.y = 0; if (to.sqrMagnitude > .01f) aim = n == 0 ? to.normalized : Vector3.RotateTowards(aim, to.normalized, .5f, 0); } var from = transform.position; float len = 1; while (len < 15 && !World.I.Solid(from.x + aim.x * len, from.z + aim.z * len)) len += .5f; end = Ground(from + aim * len); var hand = from + Vector3.up * 2.1f + aim * .9f + Vector3.Cross(Vector3.up, aim) * .75f; var far = end + Vector3.up * .7f;
            Storm.Beam(hand, far, Palette.GoldLight, .3f); Storm.Beam(hand, far, Bolt, .16f); if (n == 0) { Sfx.Play("beam"); Sfx.Play("thunder"); } Fx.Shake = Mathf.Max(Fx.Shake, .4f); { var by = Ground(from + aim * Mathf.Min(len, 2.5f + n * 2.3f) + Vector3.Cross(Vector3.up, aim) * (n % 2 == 0 ? .9f : -.9f)); Storm.Bolt(by + Vector3.up * 12, by, .8f); if (n % 2 == 0) Storm.Ring(by, 2.4f, Bolt); } knock -= aim * 1.1f; body.Facing = aim;
            foreach (var e in Game.I.Enemies.ToArray()) if (e) { var d = e.transform.position - from; d.y = 0; float a = Vector3.Dot(d, aim); if (a > -.3f && a < len + 1 && (d - aim * a).magnitude < 1.1f + e.Radius) { Wound(e, .85f, aim * 3); Fx.Burst(e.transform.position + Vector3.up, 6, 5, Bolt, Palette.GoldLight); } }
            foreach (var o in Game.I.Orbs.ToArray()) if (o) { var d = o.transform.position - from; d.y = 0; float a = Vector3.Dot(d, aim); if (a > 0 && a < len && (d - aim * a).magnitude < 1.5f) o.Pop(); }
            yield return For(.085f);
        }
        if (Live) { Storm.Ring(end, 5, Bolt); Storm.Bolt(end + Vector3.up * 15, end, 1.6f); Fx.Burst(end + Vector3.up * .4f, 50, 9, Bolt, Palette.GoldLight, Palette.PathDark); Fx.Shake = .7f; Sfx.Play("slam"); Blow(end, 4.4f, 2.4f, 12); }
        busy = false;
    }

    /// Z. Up, over their heads, and down on them with the whole sky behind it. Nothing can touch him on the way.
    IEnumerator Skyfall()
    {
        busy = aloft = true; var aim = Aimed(11); var near = Nearest(11); float way = near ? Mathf.Max(0, (near.transform.position - transform.position).magnitude - .9f) : 5; const float time = .62f; body.Facing = aim; strike = wait = time + .35f; body.Armed = 1.6f; body.Act("hail", time); Hud.Float(transform.position + Vector3.up * 2.2f, "SKYFALL", Bolt); Sfx.Play("dash"); Storm.Ring(transform.position, 2.4f, Bolt); Fx.Burst(transform.position + Vector3.up * .1f, 18, 4, Palette.PathDark, Bolt);
        bool down = false; for (float t = 0; t < time && Live; t += Time.deltaTime)
        {
            float k = t / time; body.Lift = 4.2f * (k < .55f ? Mathf.Sin(k / .55f * Mathf.PI / 2) : 1 - Mathf.Pow((k - .55f) / .45f, 2)); var p = transform.position; World.I.Move(ref p, aim * (way / time * Time.deltaTime), .28f); p.y = World.I.Height(p.x, p.z); transform.position = p; body.Facing = aim;
            if (!down && k > .5f) { down = true; body.Act("slam", .8f); var top = p + Vector3.up * (body.Lift + 2.4f); Storm.Bolt(top + Vector3.up * 14, top, 1.5f); Sfx.Play("thunder"); } if (Time.deltaTime > 0) Fx.Bit(p + Vector3.up * (body.Lift + 1), Bolt, 1.5f, .08f); yield return null;
        }
        body.Lift = 0; if (Live)
        {
            var at = transform.position; Sfx.Play("slam"); Sfx.Play("break", .6f); Fx.Shake = .95f; Fx.Stop(.07f); Fx.Burst(at + Vector3.up * .2f, 70, 9, Palette.PathDark, Bolt, Palette.GoldLight); var first = new HashSet<Enemy>(); Blow(at, 4, 3.4f, 13, first); Storm.Ring(at, 4, Palette.GoldLight);
            for (int i = 1; i <= 3 && Live; i++) { yield return For(.09f); float r = 3 + i * 1.9f; Storm.Ring(at, r + 1.5f, Bolt); for (int q = 0; q < 4; q++) { float a = (q + i * .33f) * Mathf.PI / 2; var to = Ground(at + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * r); Storm.Bolt(to + Vector3.up * 13, to, .9f); } Blow(at, r + 1.5f, 1.9f, 10, first); }
        }
        aloft = busy = false;
    }

    /// The third blow of the axe runs on along the ground without him.
    IEnumerator Shockwave(Vector3 aim)
    {
        var at = transform.position; var once = new HashSet<Enemy>(); for (int i = 1; i <= 6 && Live; i++) { var to = at + aim * (i * 1.75f); if (World.I.Solid(to.x, to.z)) yield break; to = Ground(to); Storm.Bolt(to + Vector3.up * 11, to, .8f); Fx.Burst(to + Vector3.up * .2f, 16, 6, Palette.PathDark, Bolt); if (i % 2 == 0) Storm.Ring(to, 2.2f, Bolt); if (i == 1) Sfx.Play("thunder", .6f); Fx.Shake = Mathf.Max(Fx.Shake, .3f); Blow(to, 1.8f, 1.5f, 8, once); yield return For(.055f); }
    }

    /// T. Five seconds in which the weather belongs to him. He walks through it untouched, and it mends him.
    IEnumerator LastStorm()
    {
        aloft = true; const float time = 5; Storm.Dark(time + .6f); body.Armed = time; body.Act("hail", .9f); Hud.I.Banner("THE LAST STORM", Bolt); Sfx.Play("charge"); Sfx.Play("roar", .5f); Fx.Shake = .5f; var halo = new Lamp { Pos = transform.position, Col = Bolt * 2, Range = 11, Flicker = .3f }; World.I.Lamps.Add(halo); float t = 0, turn = 0; int n = 0;
        while (t < time && Live)
        {
            const float beat = .1f; yield return For(beat); t += beat; n++; turn += .62f; var me = transform.position; halo.Pos = me + Vector3.up * 2.5f;
            // Two arms of lightning walk round him, and the rest goes looking for people.
            if (n % 2 == 0) { float r = 2.6f + 2 * Mathf.PingPong(t, 1.4f); for (int s = 0; s < 2; s++) { float a = turn + s * Mathf.PI; var to = Ground(me + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * r); Storm.Bolt(to + Vector3.up * 14, to, .8f); Blow(to, 1.7f, .9f, 6); } Heal(3); }
            else { var near = Game.I.Enemies.FindAll(e => e && (e.transform.position - me).magnitude < 17); if (near.Count > 0) { var to = near[Random.Range(0, near.Count)].transform.position; Storm.Bolt(to + new Vector3(Random.Range(-3f, 3), 16, Random.Range(-3f, 3)), to, 1.2f); Blow(to, 2, 1.7f, 3); } }
            if (n % 5 == 0) { Storm.Ring(me, 6.5f, Bolt); Sfx.Play("thunder", .7f); } Fx.Shake = Mathf.Max(Fx.Shake, .3f);
        }
        World.I.Lamps.Remove(halo); if (Live)
        {
            var me = transform.position; body.Act("slam", .8f); foreach (var e in Game.I.Enemies.ToArray()) if (e && (e.transform.position - me).magnitude < 17) Storm.Bolt(e.transform.position + Vector3.up * 17, e.transform.position, 1.7f); Storm.Ring(me, 9, Palette.GoldLight); Storm.Ring(me, 16, Bolt); Fx.Burst(me + Vector3.up * .3f, 90, 12, Bolt, Palette.GoldLight, Palette.Gold); Fx.Shake = 1; Sfx.Play("slam"); Sfx.Play("thunder"); Blow(me, 17, 4.5f, 14);
        }
        aloft = false;
    }
}
