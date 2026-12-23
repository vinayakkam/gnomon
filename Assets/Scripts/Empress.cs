using System.Collections.Generic;
using UnityEngine;

/// How the Empress of Noon fights. She has six things she can do, and she does not do the same one twice running.
public partial class Enemy
{
    float rest, high, clock, breath = 1.6f, noonAt = 14; int step; string doing, last; Vector3 aim = Vector3.back, spot;
    public bool Down => rest > 0; int Hour => Hp > MaxHp * .68f ? 1 : Hp > MaxHp * .34f ? 2 : 3;
    /// The engines have her for a moment: she goes down on one knee, and everything hurts more.
    public void Stagger(float time) { rest = time; doing = null; breath = .8f; body.Act("kneel", 1, true); }
    void Do(string what) { doing = last = what; clock = 0; step = 0; }
    static Vector3 Inside(Vector3 p, float r = 7.4f) { var d = Vector2.ClampMagnitude(new(p.x - World.Dial.x, p.z - World.Dial.y), r); return new(World.Dial.x + d.x, 0, World.Dial.y + d.y); }
    bool When(int n, float at) { if (step != n || clock < at) return false; step++; return true; }

    Vector3 Reign(float dt, Vector3 to, float dist)
    {
        s = S.Chase; clock += dt; noonAt -= dt; var me = transform.position; var hero = Game.I.P.transform.position; int hour = Hour; float hurry = hour == 3 ? .82f : 1;
        if (rest > 0) { rest -= dt; high = Mathf.MoveTowards(high, 0, dt * 24); if (rest <= 0) { body.Act("roar", 1.1f); Sfx.Play("roar", .7f); Fx.Shake = .5f; Storm.Ring(me, 7, Palette.Gold); } return Vector3.zero; }
        if (doing == null)
        {
            // Between blows she walks, and she is never in a hurry.
            high = Mathf.MoveTowards(high, 0, dt * 8); breath -= dt; if (breath > 0) return dist > 3.4f ? to.normalized * speed * (hour == 3 ? 1.5f : 1.1f) : Vector3.Cross(Vector3.up, to.normalized) * speed * .5f;
            var can = new List<string> { "combo", "lances", "leap" }; if (dist < 4.6f) { can.Add("crush"); can.Add("combo"); } if (hour >= 2) can.Add("spiral"); can.RemoveAll(x => x == last); if (hour >= 2 && noonAt <= 0) { noonAt = hour == 3 ? 19 : 25; Do("noon"); } else Do(can[Random.Range(0, can.Count)]); aim = to.normalized; body.Rest();
        }
        switch (doing)
        {
            case "combo":
                // Left, right, and then the one that breaks the floor.
                if (When(0, 0)) { aim = to.normalized; body.Act("slash1", .95f * hurry); Hazard.Arc(me, aim, 3.9f, 72, .62f * hurry, 28, () => Cleave(3.4f)); }
                if (When(1, .95f * hurry)) { aim = to.normalized; body.Act("slash2", .8f * hurry); Hazard.Arc(me, aim, 3.9f, 72, .5f * hurry, 28, () => Cleave(3.4f)); }
                if (When(2, 1.75f * hurry)) { aim = to.normalized; var at = me; var d = aim; body.Act("slash3", 1.25f * hurry); Hazard.Arc(at, d, 6, 34, .78f * hurry, 38, () => { Cleave(5.6f); Fx.Shake = .7f; Sfx.Play("slam"); if (Hour >= 2) Hazard.Wave(at + d * 2, 7.5f, 8, 21); }); }
                if (clock > 3.1f * hurry) Done(hour); return clock > .66f * hurry && clock < .94f * hurry || clock > 1.5f * hurry && clock < 1.74f * hurry ? to.normalized * Mathf.Min(9, dist * 4) : Vector3.zero;
            case "crush":
                if (When(0, 0)) { var at = me; body.Act("slash3", 1.6f * hurry); Sfx.Play("charge", .6f); Hazard.Circle(at, 4.5f, 1.15f * hurry, 42, () => { Fx.Shake = .9f; Sfx.Play("slam"); Fx.Burst(at + Vector3.up * .3f, 60, 8, Palette.Ember, Palette.Gold); Hazard.Wave(at, 7.5f, 9, 22); if (Hour == 3) Hazard.Wave(at, 7.5f, 9, 22, .65f); }); }
                if (clock > 2.1f * hurry) Done(hour); return Vector3.zero;
            case "leap":
                // Up out of sight, and her shadow is the only thing that says where.
                if (When(0, 0)) { body.Act("brace", .4f, true); Sfx.Play("charge", .5f); } if (When(1, .4f)) { body.Act("soar", 1, false, true); Sfx.Play("dash"); Storm.Ring(me, 5, Palette.Gold); Fx.Burst(me + Vector3.up * .2f, 40, 6, Palette.PathDark, Palette.Gold); }
                if (step == 2) high = Mathf.MoveTowards(high, 15, dt * 34); if (When(2, 1.15f)) { spot = Inside(hero + Game.I.P.Drift * .35f); var at = spot; Hazard.Circle(at, 3.3f, .85f, 44, () => { Fx.Shake = 1; Sfx.Play("slam"); Sfx.Play("stomp"); Fx.Burst(at + Vector3.up * .2f, 70, 8, Palette.PathDark, Palette.Ember, Palette.Gold); Hazard.Wave(at, 8, 8.5f, 22); }); }
                if (step == 3) { if (clock > 1.75f) { if (clock - dt <= 1.75f) body.Act("touchdown", .9f, true); high = Mathf.Lerp(15, 0, Mathf.Clamp01((clock - 1.75f) / .25f)); } if (clock > 2.45f && hour == 3 && Random.value < .6f && last != "again") { last = "again"; step = 1; clock = .4f; return Vector3.zero; } if (clock > 2.7f) { last = "leap"; Done(hour); } return (spot - me) * 14; } return Vector3.zero;
            case "lances":
                if (When(0, 0)) { body.Act("cast", 1.5f, true); Sfx.Play("charge", .6f); aim = to.normalized; int n = hour; for (int a = -n; a <= n; a++) for (int i = 0; i < 4; i++) { var at = me + Quaternion.Euler(0, a * (hour == 1 ? 26 : 22), 0) * aim * (2.4f + i * 1.7f); if ((Inside(at, 8.4f) - at).magnitude < .1f) Hazard.Spear(at, .75f * hurry + i * .13f, 24); } }
                if (When(1, 1.35f) && hour >= 2) { for (int i = 0; i < 5; i++) Hazard.Spear(Inside(hero + Quaternion.Euler(0, i * 72, 0) * Vector3.forward * (i == 0 ? 0 : 1.9f)), .8f, 24); }
                if (clock > (hour >= 2 ? 2.5f : 1.9f)) Done(hour); return Vector3.zero;
            case "spiral":
                if (When(0, 0)) { body.Act("hail", .7f, true); Sfx.Play("charge"); Storm.Ring(me, 4, Palette.GoldLight); spot = aim; } high = Mathf.MoveTowards(high, clock < 3.4f ? 1.3f : 0, dt * 3);
                if (clock > .85f && clock < 3.5f && (int)(clock / .17f) != (int)((clock - dt) / .17f)) { int arms = hour + 1; for (int i = 0; i < arms; i++) Orb.Fire(me, Quaternion.Euler(0, clock * 105 + i * 360f / arms, 0) * spot, 17, 4.4f); Sfx.Play("click", .4f); }
                if (clock > 4) Done(hour); return Vector3.zero;
            case "noon":
                // The big one. The engines throw three shadows. Stand in one.
                if (When(0, 0)) { body.Act("hail", .8f, true); Sfx.Play("charge"); Sfx.Play("roar", .6f); Fx.Shake = .5f; float turn0 = Random.Range(0, 360f); var shade = new Vector3[hour == 3 ? 2 : 3]; for (int i = 0; i < shade.Length; i++) shade[i] = Of2(Quaternion.Euler(0, turn0 + i * 360f / shade.Length, 0) * Vector3.forward * 5.2f); Hud.I.Banner("FIND A SHADOW", new Color(.75f, .6f, 1)); Hazard.Noon(Of2(Vector3.zero), 9.2f, shade, 1.75f, 2.7f * hurry, 70, () => { Fx.Shake = 1; Sfx.Play("thunder"); Sfx.Play("slam"); for (int i = 0; i < 3; i++) Storm.Ring(Of2(Vector3.zero), 6 + i * 3, i == 1 ? Palette.GoldLight : Palette.Ember); for (int i = 0; i < 9; i++) { var q = Of2(Quaternion.Euler(0, i * 40, 0) * Vector3.forward * Random.Range(1.5f, 8)); if (!System.Array.Exists(shade, x => (x - q).magnitude < 2.3f)) Fx.Burst(q + Vector3.up * .2f, 22, 7, Palette.Ember, Palette.Gold); } }); }
                high = Mathf.MoveTowards(high, clock < 2.6f * hurry ? 3.2f : 0, dt * (clock < 2.6f * hurry ? 3 : 14)); if (clock > 3.5f * hurry) Done(hour); return (Of2(Vector3.zero) - me) * 2;
        }
        doing = null; return Vector3.zero;
    }
    static Vector3 Of2(Vector3 p) => new(World.Dial.x + p.x, 0, World.Dial.y + p.z);
    void Done(int hour) { doing = null; breath = hour == 1 ? 1.25f : hour == 2 ? .95f : .6f; body.Rest(); }
    /// The path her arm takes, left hanging in the air.
    void Cleave(float reach) { Sfx.Play("swing", .8f); Fx.Shake = Mathf.Max(Fx.Shake, .3f); var at = transform.position; Vector3 P(float a, float h) => at + Quaternion.Euler(0, a, 0) * aim * reach + Vector3.up * h; for (int i = -2; i < 2; i++) Storm.Beam(P(i * 28, 1.1f + i * .2f), P((i + 1) * 28, 1.3f + i * .2f), Palette.Gold, .035f); }
}

/// What the plaza becomes while she fights: a red sky, the noon hanging over it like a second sun, and fire all the way round.
public class Eclipse : MonoBehaviour
{
    readonly List<Transform> flames = new(); readonly List<Lamp> lamps = new(); Body ball; float size; public int Phase = 1;
    public static Eclipse Begin()
    {
        var g = new GameObject("Eclipse"); g.transform.position = new(World.Dial.x, 0, World.Dial.y); var o = g.AddComponent<Eclipse>(); const int n = 64;
        for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n, r = 9.3f + i % 3 * .22f; var f = Storm.Flame(g.transform, new(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r), i % 3 == 0 ? new Color(1, .5f, .1f) : new Color(1, .25f, .04f), .5f); f.localScale = Vector3.zero; o.flames.Add(f); }
        for (int i = 0; i < 5; i++) { float a = i * 1.2566f; var l = new Lamp { Pos = g.transform.position + new Vector3(Mathf.Cos(a) * 8.6f, 1.3f, Mathf.Sin(a) * 8.6f), Col = Color.black, Range = 6.5f, Flicker = .3f }; o.lamps.Add(l); World.I.Lamps.Add(l); }
        o.ball = Body.Make(new GameObject("The noon"), "orb"); o.ball.Grow(5); o.ball.transform.position = g.transform.position + new Vector3(0, 9, -9); return o;
    }
    void Update()
    {
        size = Mathf.MoveTowards(size, Phase == 1 ? .9f : Phase == 2 ? 1.5f : 2.3f, Time.deltaTime * .9f); float t = Time.time; for (int i = 0; i < flames.Count; i++) { float k = size * (.65f + .6f * Mathf.PerlinNoise(i * 3.1f, t * 3.4f)); flames[i].localScale = new(.8f + .25f * size, k, .8f + .25f * size); }
        foreach (var l in lamps) l.Col = Palette.Ember * (.55f + .5f * size); if (Random.value < .5f * size) { float a = Random.value * 6.28f; Fx.Bit(transform.position + new Vector3(Mathf.Cos(a) * 9.2f, Random.Range(.4f, 1.6f), Mathf.Sin(a) * 9.2f), Random.value < .5f ? Palette.Ember : Palette.Gold, 2.4f, .05f); }
    }
    void OnDestroy() { if (World.I) foreach (var l in lamps) World.I.Lamps.Remove(l); if (ball) Destroy(ball.gameObject); }
}
