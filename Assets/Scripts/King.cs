using System.Collections.Generic;
using UnityEngine;

/// The Noon King's mind. Three phases; every blow is marked on the ground before it lands, and a full stagger bar brings him to his knees.
public class King : MonoBehaviour
{
    static readonly string[] Roars = { "", "I have held up the sky. You are not heavy.", "Not yet. Please. Not yet." };
    const float Frame = -1;
    public int Phase { get; private set; } = 1; public float Stagger { get; private set; } public bool Open { get; private set; }
    Enemy me; Body body; IEnumerator<float> script; float wait, calm; Vector3 vel; bool track = true, changing; string lastMove = ""; Player P => Game.I.P; bool fallen;
    float Pace => Phase == 1 ? 1 : Phase == 2 ? .86f : .74f;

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
        if (changing || fallen) return 0; calm = 0; if (Open) return damage * 1.8f;
        Stagger += (3.5f + power * 4.5f) * (Phase == 3 ? .85f : 1); if (Stagger >= 100) { Hazard.Clear(); Say(Fall()); } return damage;
    }
    /// Stops his health at the end of each phase so that no phase can be skipped.
    public float Floor => Phase == 1 ? me.MaxHp * .66f : Phase == 2 ? me.MaxHp * .33f : 0;
    public void Checked() { if (Phase < 3 && !changing && me.Hp <= Floor + .01f) { Hazard.Clear(); Say(Change()); } }
    public void End() { fallen = true; Hazard.Clear(); }

    // ---------- choosing ----------
    IEnumerator<float> Begin() { yield return .7f; }
    IEnumerator<float> Choose()
    {
        // Walk up to a fighting distance first; circle a little while thinking.
        body.Act("guard", 1, true); float think = (Phase == 1 ? .9f : Phase == 2 ? .6f : .4f), side = Random.value < .5f ? -1 : 1;
        while (think > 0) { float d = To.magnitude; var f = To.normalized; vel = d > 3.4f ? f * 3.1f : d < 2 ? f * -1.4f : Vector3.Cross(Vector3.up, f) * side * 1.3f; think -= Time.deltaTime * (d > 4.5f ? .5f : 1); yield return Frame; }
        vel = Vector3.zero; float far = To.magnitude; var bag = new List<string>(); void Add(string n, int times) { if (n != lastMove) for (int i = 0; i < times; i++) bag.Add(n); }
        Add("combo", far < 4.5f ? 4 : 1); Add("slam", far < 6 ? 3 : 1); Add("volley", far > 4 ? 3 : 1); if (Phase >= 2) { Add("charge", far > 4 ? 4 : 1); Add("hands", 2); Add("spears", 3); }
        lastMove = bag[Random.Range(0, bag.Count)]; var s = lastMove switch { "combo" => Combo(), "slam" => Slam(), "volley" => Volley(), "charge" => Charge(), "hands" => Hands(), _ => Spears() }; while (s.MoveNext()) yield return s.Current;
    }

    // ---------- his moves ----------
    IEnumerator<float> Combo()
    {
        // Left, right, overhead. In the last phase the overhead cut throws a wave.
        for (int i = 1; i <= 3; i++)
        {
            float len = (i == 3 ? 1.35f : 1.05f) * Pace, hit = len * (i == 2 ? .54f : .58f); body.Act("slash" + i, len); track = true; var d = To; vel = d.magnitude > 2.6f ? d.normalized * (i == 1 ? 3.6f : 2.6f) : Vector3.zero; yield return hit * .3f;
            track = false; var dir = To.normalized; body.Facing = dir; vel = Vector3.zero; var at = transform.position; bool last = i == 3;
            if (last) { Hazard.Arc(at, dir, 5.2f, 20, hit * .7f, 22, () => { Land(at + dir * 3.4f, .4f); if (Phase == 3) Hazard.Wave(at + dir * 3, 8, 7, 14); }); } else Hazard.Arc(at, dir, 4.1f, 72, hit * .7f, 15, () => { Sfx.Play("swing"); Fx.Shake = Mathf.Max(Fx.Shake, .15f); });
            yield return hit * .7f + (last ? len * .42f : len * .3f);
        }
        track = true; yield return Phase == 1 ? .8f : .45f;
    }
    IEnumerator<float> Slam()
    {
        int times = Phase == 3 ? 2 : 1; for (int i = 0; i < times; i++)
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
        int times = Phase == 3 ? 3 : 2; for (int i = 0; i < times; i++)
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
        for (float t = 0; t < life - .6f;) { yield return 1.4f; t += 1.4f; if (Phase == 3) Hazard.Spear(P.transform.position, 1.1f, 14); } yield return 1.1f;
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
        Phase++; Sfx.Phase = Phase; Sfx.Play("roar"); Fx.Shake = .9f; Fx.Burst(transform.position + Vector3.up * 2, 60, 8, Palette.Gold, Palette.Ember, Palette.GoldLight); Game.I.Sun.Gloom = Phase == 3 ? .62f : .18f; Hud.I.Shout("NOON KING", Roars[Phase - 1]); Hazard.Wave(transform.position, 9, 11, 8); yield return 2.1f;
        foreach (float x in new[] { -5f, 5f }) { var e = Enemy.Spawn(Kind.Wisp, World.Dial + new Vector2(x, 1), 9); Fx.Burst(e.transform.position + Vector3.up, 14, 3, Palette.ShadeLight, Palette.Hollow); } changing = false; yield return .3f;
    }
}
