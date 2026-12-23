using System.Collections.Generic;
using UnityEngine;

/// The Noon King's mind. Four phases; every blow is marked on the ground before it lands, and a full stagger bar brings him to his knees.
public class King : MonoBehaviour
{
    static readonly string[] Roars = { "", "I have held up the sky. You are not heavy.", "Not yet. Please. Not yet.", "Then let there be no light at all." };
    const float Frame = -1;
    public int Phase { get; private set; } = 1; public float Stagger { get; private set; } public bool Open { get; private set; }
    Enemy me; Body body; IEnumerator<float> script; float wait, calm; Vector3 vel; bool track = true, changing; string lastMove = ""; Player P => Game.I.P; bool fallen;
    float Pace => Phase == 1 ? 1 : Phase == 2 ? .88f : Phase == 3 ? .78f : .7f;
    /// How high above the ground he is, while he leaps. Dark: he has put himself out, and only the lantern makes a shadow.
    public float High { get; private set; } public bool Dark => Phase == 4 && !changing && !fallen;
    readonly List<Body> doubles = new();

    public void Take(Enemy e, Body b) { me = e; body = b; body.Act("guard", 1, true); Say(Begin()); }
    void Say(IEnumerator<float> s) { script = s; wait = 0; vel = Vector3.zero; track = true; }
    Vector3 To { get { var d = P.transform.position - transform.position; d.y = 0; return d; } }

    /// One step of the fight. Returns how he wants to move.
    public Vector3 Think(float dt)
    {
        if (fallen) return Vector3.zero; calm += dt; if (!Open && calm > 3) Stagger = Mathf.Max(0, Stagger - dt * 5); wait -= dt; int guard = 0;
        while (wait <= 0 && guard++ < 50) { if (!script.MoveNext()) { Say(Choose()); continue; } if (script.Current == Frame) { wait = 0; break; } wait += script.Current; }
        if (track && To.sqrMagnitude > .1f) body.Facing = To; return vel;
    }

    /// Takes a blow: weaker against his guard, much stronger when he is down.
    public float Wounded(float damage, float power)
    {
        if (changing || fallen || High > 1) return 0; calm = 0; if (Open) return damage * 1.7f;
        Shaken((2.6f + power * 3) * (Phase >= 3 ? .8f : 1)); return damage * .62f;
    }
    /// Wears down his guard. Blows do it slowly; dodging at the last moment does it fast.
    public void Shaken(float by) { if (changing || fallen || Open) return; calm = 0; Stagger += by * (Game.I.Known ? 1.3f : 1); if (Stagger >= 100) { Clean(); Say(Fall()); } }
    void Clean() { Hazard.Clear(); High = 0; foreach (var d in doubles) if (d) { Fx.Burst(d.transform.position + Vector3.up * 2, 20, 4, Palette.Gold, Palette.GoldLight); Destroy(d.gameObject); } doubles.Clear(); }
    void OnDestroy() => Clean();
    /// Stops his health at the end of each phase so that no phase can be skipped.
    public float Floor => me.MaxHp * (1 - Phase * .25f);
    public void Checked() { if (Phase < 4 && !changing && me.Hp <= Floor + .01f) { Clean(); Say(Change()); } }
    public void End() { fallen = true; Clean(); }

    // ---------- choosing ----------
    IEnumerator<float> Begin() { yield return .7f; }
    IEnumerator<float> Choose()
    {
        // Walk up to a fighting distance first; circle a little while thinking.
        body.Act("guard", 1, true); float think = (Phase == 1 ? .85f : Phase == 2 ? .55f : Phase == 3 ? .35f : .25f), side = Random.value < .5f ? -1 : 1;
        while (think > 0) { float d = To.magnitude; var f = To.normalized; vel = d > 3.4f ? f * 3.1f : d < 2 ? f * -1.4f : Vector3.Cross(Vector3.up, f) * side * 1.3f; think -= Time.deltaTime * (d > 4.5f ? .5f : 1); yield return Frame; }
        vel = Vector3.zero; float far = To.magnitude; var bag = new List<string>(); void Add(string n, int times) { if (n != lastMove) for (int i = 0; i < times; i++) bag.Add(n); }
        Add("combo", far < 4.5f ? 4 : 1); Add("slam", far < 6 ? 3 : 1); Add("volley", far > 4 ? 3 : 1); Add("leap", far > 4 ? 3 : 1); Add("halves", 2); if (Phase >= 3) { Add("doubles", 3); Add("trail", 2); } if (Phase >= 2) { Add("charge", far > 4 ? 4 : 1); Add("hands", 2); Add("spears", 3); }
        lastMove = bag[Random.Range(0, bag.Count)]; var s = lastMove switch { "combo" => Combo(), "slam" => Slam(), "volley" => Volley(), "charge" => Charge(), "hands" => Hands(), "leap" => Leap(), "halves" => Halves(), "doubles" => Doubles(), "trail" => Trail(), _ => Spears() }; while (s.MoveNext()) yield return s.Current;
    }

    // ---------- his moves ----------
    IEnumerator<float> Combo()
    {
        // Left, right, overhead. In the last phase the overhead cut throws a wave.
        for (int i = 1; i <= 3; i++)
        {
            float len = (i == 3 ? 1.35f : 1.05f) * Pace, hit = len * (i == 2 ? .54f : .58f); body.Act("slash" + i, len); track = true; var d = To; vel = d.magnitude > 2.6f ? d.normalized * (i == 1 ? 3.6f : 2.6f) : Vector3.zero; yield return hit * .3f;
            track = false; var dir = To.normalized; body.Facing = dir; vel = Vector3.zero; var at = transform.position; bool last = i == 3;
            if (last) { Hazard.Arc(at, dir, 5.2f, 20, hit * .7f, 22, () => { Land(at + dir * 3.4f, .4f); if (Phase >= 3) Hazard.Wave(at + dir * 3, 8, 7, 14); }); } else Hazard.Arc(at, dir, 4.1f, 72, hit * .7f, 15, () => { Sfx.Play("swing"); Fx.Shake = Mathf.Max(Fx.Shake, .15f); });
            yield return hit * .7f + (last ? len * .42f : len * .3f);
        }
        track = true; if (Phase == 4 && Random.value < .6f) { var more = Slam(); while (more.MoveNext()) yield return more.Current; } yield return Phase == 1 ? .8f : .45f;
    }
    /// Jumps out of sight and comes down where the player is standing.
    IEnumerator<float> Leap()
    {
        int times = Phase >= 3 ? 3 : Phase; body.Act("slam", .5f); yield return .4f * Pace;
        for (int i = 0; i < times; i++)
        {
            track = false; Sfx.Play("dash"); Land(transform.position, .2f); body.Act("aim", .4f, true); for (float t = 0; t < .28f; t += Time.deltaTime) { High = 15 * t / .28f; yield return Frame; } High = 15; yield return .25f;
            var at = Inside(P.transform.position, 8); float ready = (i == 0 ? 1.05f : .85f) * Mathf.Lerp(1, Pace, .6f); Hazard.Circle(at, 3, ready, 24, () => { Land(at, .9f); Hazard.Wave(at, 8.5f, 8, 13); }); transform.position = at; yield return ready - .2f; body.Act("slam", .9f);
            for (float t = 0; t < .2f; t += Time.deltaTime) { High = 15 * (1 - t / .2f); yield return Frame; } High = 0; yield return .5f * Pace;
        }
        track = true; yield return Phase == 1 ? 1.3f : .8f;
    }
    static Vector3 Inside(Vector3 p, float r) { var d = new Vector2(p.x - World.Dial.x, p.z - World.Dial.y); d = Vector2.ClampMagnitude(d, r); return new(World.Dial.x + d.x, 0, World.Dial.y + d.y); }
    /// One half of the dial burns, then the other. Later it is quarters.
    IEnumerator<float> Halves()
    {
        var c = new Vector3(World.Dial.x, 0, World.Dial.y); int rounds = Phase == 1 ? 2 : Phase == 2 ? 3 : 4; body.Act("plant", rounds * 1.25f * Pace + .8f); Sfx.Play("charge"); float a = Random.Range(0, 360f); bool four = Phase >= 3;
        for (int i = 0; i < rounds; i++) { float ready = (i == 0 ? 1.7f : 1.25f) * Pace; for (int k = 0; k < (four ? 2 : 1); k++) Hazard.Arc(c, Quaternion.Euler(0, a + k * 180, 0) * Vector3.forward, 8.9f, four ? 45 : 90, ready, 20, () => { Sfx.Play("beam", .7f); Fx.Shake = Mathf.Max(Fx.Shake, .5f); for (int q = 0; q < 24; q++) { var r = Random.insideUnitCircle * 8; Fx.Bit(c + new Vector3(r.x, .2f, r.y), Palette.GoldLight, 4, .09f); } }); a += four ? 90 : 180; yield return ready + .05f; }
        yield return .8f;
    }
    /// Two more of him, made of light. All three charge through the same spot.
    IEnumerator<float> Doubles()
    {
        for (int i = 0; i < 2; i++) { var g = new GameObject("Double"); float a = Random.Range(0, 6.28f) + i * 2.6f; g.transform.position = new(World.Dial.x + Mathf.Cos(a) * 7.4f, 0, World.Dial.y + Mathf.Sin(a) * 7.4f); var b = Body.Make(g, "king"); b.Tint = new Color(1.5f, 1.1f, .5f); b.Glow = 1.1f; b.CastsShadow = false; b.Act("guard", 1, true); doubles.Add(b); Fx.Burst(g.transform.position + Vector3.up * 2, 26, 5, Palette.Gold, Palette.GoldLight); }
        Sfx.Play("roar", .5f); yield return .5f; int rounds = Phase == 3 ? 2 : 3;
        for (int r = 0; r < rounds; r++)
        {
            var all = new List<Body> { body }; all.AddRange(doubles);
            foreach (var b in all)
            {
                var from = b.transform.position; var d = P.transform.position - from; d.y = 0; d.Normalize(); track = b == body ? false : track; b.Facing = d; b.Act("aim", .6f, true); float ready = .95f * Pace, len = 13; Hazard.Lane(from, d, len, .95f, ready); Sfx.Play("charge", .5f); yield return ready; b.Act("thrust", 1); Sfx.Play("swing"); bool hit = false; vel = b == body ? d * 19 : Vector3.zero;
                for (float t = 0; t < len / 19; t += Time.deltaTime) { if (b != body) b.transform.position = Inside(b.transform.position + d * 19 * Time.deltaTime, 8.6f); var q = P.transform.position - b.transform.position; q.y = 0; if (!hit && q.magnitude < 1.5f) { if (P.Dashing) { hit = true; P.Perfect(); } else if (!P.Invulnerable) { hit = true; P.Hurt(17, d * 11); } } yield return Frame; } vel = Vector3.zero;
            }
        }
        track = true; foreach (var b in doubles) if (b) { Fx.Burst(b.transform.position + Vector3.up * 2, 26, 5, Palette.Gold, Palette.GoldLight); Destroy(b.gameObject); } doubles.Clear(); yield return 1.1f;
    }
    /// The light of a burning glass runs after the player.
    IEnumerator<float> Trail()
    {
        int n = Phase == 3 ? 12 : 16; body.Act("cast", 1 + n * .26f); Sfx.Play("charge", .7f); yield return .5f; for (int i = 0; i < n; i++) { var at = Inside(P.transform.position, 8.6f); Hazard.Circle(at, 1.35f, .62f, 13, () => { Sfx.Play("spear", .4f); Fx.Burst(at + Vector3.up * .2f, 8, 4, Palette.Gold, Palette.Ember); }); yield return .24f; } yield return .9f;
    }
    IEnumerator<float> Slam()
    {
        int times = Phase >= 3 ? 2 : 1; for (int i = 0; i < times; i++)
        {
            float len = 1.9f * Pace, hit = len * .72f; body.Act("slam", len); yield return hit * .35f; track = false; var dir = To.normalized; body.Facing = dir; var at = transform.position + dir * Mathf.Min(2.4f, To.magnitude); Hazard.Circle(at, 2.5f, hit * .65f, 24, () => { Land(at, .7f); Hazard.Wave(at, Phase == 1 ? 6.5f : 8, 10, 14); if (Phase >= 2) Hazard.Wave(at, Phase == 2 ? 6 : 8, 10, 14, .55f); });
            yield return hit * .65f + len * .3f; track = true;
        }
        yield return Phase == 1 ? 1.2f : .7f;
    }
    IEnumerator<float> Volley()
    {
        int rounds = Phase == 1 ? 2 : 3; body.Act("cast", .8f + rounds * .55f); Sfx.Play("charge", .6f); body.Glow = .5f; yield return .7f * Pace;
        for (int r = 0; r < rounds; r++) { int n = Phase == 1 ? 11 : 14; for (int i = 0; i < n; i++) { float a = (i + r * .5f) / n * Mathf.PI * 2; Orb.Fire(transform.position, new(Mathf.Cos(a), 0, Mathf.Sin(a)), 9, 4.2f + r * .3f); } Fx.Shake = Mathf.Max(Fx.Shake, .2f); yield return .55f; }
        yield return .5f;
    }
    IEnumerator<float> Charge()
    {
        int times = Phase >= 3 ? 3 : 2; for (int i = 0; i < times; i++)
        {
            float ready = (i == 0 ? 1.05f : .75f) * Pace; body.Act("aim", ready * .8f, true); Sfx.Play("charge", .7f); yield return ready * .4f; track = false; var dir = To.normalized; body.Facing = dir; float len = Mathf.Min(13, To.magnitude + 3.5f); Hazard.Lane(transform.position, dir, len, 1.1f, ready * .6f); yield return ready * .6f;
            const float speed = 17; float time = len / speed; bool hit = false; body.Act("thrust", time + .5f); Sfx.Play("swing"); vel = dir * speed;
            for (float t = 0; t < time; t += Time.deltaTime) { if (!hit && !P.Invulnerable && To.magnitude < 1.7f) { hit = true; P.Hurt(20, dir * 13); } if (Random.value < .7f) Fx.Bit(transform.position + Vector3.up * Random.Range(.1f, 2), Palette.Gold, 2); yield return Frame; }
            vel = Vector3.zero; Fx.Shake = Mathf.Max(Fx.Shake, .3f); yield return .35f * Pace; track = true; yield return .15f;
        }
        yield return .9f;
    }
    IEnumerator<float> Hands()
    {
        // Back to the middle of the dial, sword down, and the clock begins to turn.
        var mid = new Vector3(World.Dial.x, 0, World.Dial.y); for (float t = 0; t < 2.2f; t += Time.deltaTime) { var d = mid - transform.position; d.y = 0; if (d.magnitude < .4f) break; vel = d.normalized * 7; yield return Frame; }
        vel = Vector3.zero; int n = Phase == 2 ? 2 : 3; float life = Phase == 2 ? 5.5f : 7, ready = 1.3f; body.Act("plant", life + ready + .4f); Sfx.Play("charge"); Hazard.Hands(transform, n, (Random.value < .5f ? -1 : 1) * (Phase == 2 ? 62 : 74), ready, life, 14); yield return ready;
        for (float t = 0; t < life - .6f;) { yield return 1.4f; t += 1.4f; if (Phase >= 3) Hazard.Spear(P.transform.position, 1.1f, 14); } yield return 1.1f;
    }
    IEnumerator<float> Spears()
    {
        int n = Phase == 2 ? 7 : 11; body.Act("cast", 1 + n * .3f); Sfx.Play("charge", .7f); yield return .6f;
        for (int i = 0; i < n; i++)
        {
            // Every other one goes where the player is, the rest close the ways out.
            Vector3 at = P.transform.position; if (i % 2 == 1) { var r = Random.insideUnitCircle.normalized * Random.Range(1.8f, 3.6f); at += new Vector3(r.x, 0, r.y); } var off = new Vector2(at.x - World.Dial.x, at.z - World.Dial.y); if (off.magnitude < 9) Hazard.Spear(new(at.x, 0, at.z), 1.05f * Mathf.Lerp(1, Pace, .5f), 15); yield return .3f * Pace;
        }
        yield return 1.2f;
    }
    void Land(Vector3 at, float shake) { Sfx.Play("slam"); Fx.Shake = Mathf.Max(Fx.Shake, shake); Fx.Burst(at + Vector3.up * .2f, 26, 6, Palette.Gold, Palette.Stone, Palette.GoldLight); }

    // ---------- turning points ----------
    IEnumerator<float> Fall()
    {
        Open = true; track = false; body.Act("stagger", 4.6f); Sfx.Play("break"); Fx.Shake = .6f; Fx.Stop(.12f); Fx.Burst(transform.position + Vector3.up * 2, 40, 6, Palette.Gold, Palette.GoldLight); Hud.I.Banner("STAGGERED", Palette.ShadeLight);
        for (float t = 0; t < 4.2f; t += Time.deltaTime) { Stagger = 100 * (1 - t / 4.2f); yield return Frame; } Open = false; Stagger = 0; track = true; yield return .4f;
    }
    IEnumerator<float> Change()
    {
        changing = true; Open = false; Stagger = 0; foreach (var o in Game.I.Orbs.ToArray()) o.Pop(); body.Act("roar", 2.6f); yield return .55f;
        Phase++; Sfx.Phase = Mathf.Min(3, Phase); Sfx.Play("roar"); Fx.Shake = .9f; Fx.Burst(transform.position + Vector3.up * 2, 60, 8, Palette.Gold, Palette.Ember, Palette.GoldLight); Game.I.Sun.Gloom = Phase == 4 ? .82f : Phase == 3 ? .5f : .18f; Hud.I.Shout("NOON KING", Roars[Phase - 1]); Hazard.Wave(transform.position, 9, 11, 8); if (Phase == 4) Hud.I.Banner("SET DOWN YOUR LANTERN", Palette.ShadeLight); yield return 2.1f;
        foreach (float x in new[] { -5f, 5f }) { var e = Enemy.Spawn(Kind.Wisp, World.Dial + new Vector2(x, 1), 9); Fx.Burst(e.transform.position + Vector3.up, 14, 3, Palette.ShadeLight, Palette.Hollow); } changing = false; yield return .3f;
    }
}
