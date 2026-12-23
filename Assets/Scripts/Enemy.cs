using UnityEngine;

public enum Kind { Wisp, Hound, Moth, Stag, King }

/// The Hollows. Each one warns you with a flash before it attacks. The King thinks for himself, in King.cs.
public partial class Enemy : MonoBehaviour
{
    enum S { Idle, Chase, Wind, Lunge, Rest }
    public Kind Kind; public float Hp, MaxHp, Radius; public int Site;
    Body body; S s; float t, anim, shoot = 1.5f; Vector3 home, dir, knock; int xp; float speed, dmg; Lamp halo; public King Brain { get; private set; } public Body Figure => body;
    /// The great ones have a name, more moves, and do not flinch.
    public string Title; public bool Elite => Title != null; string figure; int chain; bool called;
    public bool Awake_ => s != S.Idle;
    float Near => Kind switch { Kind.Stag => 5.5f, Kind.Hound => 3.4f, _ => 1.9f }; float Ready => Kind switch { Kind.Stag => .8f, Kind.Hound => .5f, _ => .42f };

    public static Enemy Spawn(Kind k, Vector2 at, int site, string figure = null, float hp = 0, float grow = 1, string title = null)
    {
        var g = new GameObject(k.ToString()); var e = g.AddComponent<Enemy>(); e.Kind = k; e.Site = site;
        var p = new Vector3(at.x, 0, at.y);
        for (int i = 0; i < 40 && World.I.Solid(p.x, p.z); i++) { var r = Random.insideUnitCircle * (1 + i * .1f); p = new(at.x + r.x, 0, at.y + r.y); }
        g.transform.position = e.home = p;
        (e.MaxHp, e.speed, e.dmg, e.Radius, e.xp) = k switch
        {
            Kind.Wisp => (22f, 2.3f, 9f, .38f, 7), Kind.Hound => (32f, 3.3f, 13f, .5f, 11), Kind.Moth => (18f, 2.5f, 8f, .45f, 9), Kind.Stag => (110f, 2.7f, 20f, .75f, 30), _ => (5200f, 3f, 18f, 1.15f, 0),
        };
        if (hp > 0) e.MaxHp = hp; e.figure = figure; e.Title = title; if (e.Elite) { e.xp = 45; e.dmg *= 1.25f; e.speed *= 1.12f; } e.Radius *= grow; e.Hp = e.MaxHp; e.body = Body.Make(g, figure ?? k.ToString().ToLower()); if (grow != 1) e.body.Grow(grow);
        e.turn = Random.value < .5f ? 1 : -1; e.dodge = Random.Range(.5f, 2.5f); e.anim = Random.value * 9; Game.I.Enemies.Add(e);
        if (k == Kind.King) { e.halo = new Lamp { Col = Palette.Gold * 1.5f, Range = 12, Flicker = .1f }; World.I.Lamps.Add(e.halo); e.s = S.Rest; e.Brain = g.AddComponent<King>(); e.Brain.Take(e, e.body); }
        return e;
    }

    // ---------- thinking ----------
    float dodge = 1, slip, guard; Vector3 slipDir; int turn; bool Knight => figure == "knight" && !Elite;
    /// Only two at a time come at you; the others go round to the sides and wait for their turn.
    int Busy { get { int n = 0; foreach (var o in Game.I.Enemies) if (o && o != this && !o.Brain && !o.Elite && o.s is S.Wind or S.Lunge) n++; return n; } }
    /// Walks round rocks and walls instead of into them.
    Vector3 Steer(Vector3 want) { if (want.sqrMagnitude < .01f) return want; foreach (float a in new[] { 0f, 35, -35, 70, -70, 110, -110 }) { var d = Quaternion.Euler(0, a * turn, 0) * want; var p = transform.position + d.normalized * (Radius + .55f); if (!World.I.Solid(p.x, p.z)) return d; } return want; }
    /// Puts everybody on their feet at once, wherever they are.
    public void Rouse() => Wake();

    void Update()
    {
        if (halo != null) halo.Pos = transform.position + new Vector3(0, 3 + body.Lift, -.5f);
        if (Game.I.State != GameState.Playing || Fx.Stopped) return;
        float dt = Time.deltaTime; var P = Game.I.P; var to = P.transform.position - transform.position; to.y = 0; float dist = to.magnitude; if (!Brain && dist > 34 && Site < 20) return;
        t -= dt; anim += dt; var move = Brain ? Brain.Think(dt) : Site == 22 ? Reign(dt, to, dist) : Hunt(dt, to, dist);
        foreach (var o in Game.I.Enemies)
            if (o && o != this && !Brain) { var d = transform.position - o.transform.position; d.y = 0; float m = Radius + o.Radius; if (d.magnitude < m) move += d.normalized * (m - d.magnitude) * 6; }
        var p = transform.position; World.I.Move(ref p, (move + knock) * dt, Mathf.Min(.4f, Radius)); p.y = Mathf.Max(0, World.I.Height(p.x, p.z)); transform.position = p;
        knock = Vector3.Lerp(knock, Vector3.zero, 1 - Mathf.Exp(-8 * dt));

        // In your shadow it turns violet: strike now. Just before an attack it glows gold.
        bool warn = s == S.Wind && (int)(anim * 14) % 2 == 0, inShade = P.Touches(transform.position, Radius);
        if (Brain) { body.Lift = Brain.High; body.Tint = inShade ? new Color(.8f, .6f, 1.25f) : new Color(1, 1, 1, 1); body.Glow = Brain.Open ? .25f + .2f * Mathf.Sin(anim * 9) : inShade ? .12f : 0; return; }
        if (s != S.Wind) body.Shake = 0; body.Windup = Mathf.MoveTowards(body.Windup, s == S.Wind ? 1 : 0, dt * 4);
        body.Speed = Mathf.Lerp(body.Speed, s == S.Lunge ? 1.4f : s == S.Rest ? 0 : Mathf.Clamp01(move.magnitude / speed), 1 - Mathf.Exp(-10 * dt)); body.Facing = s == S.Lunge ? dir : s == S.Idle ? move : to;
        body.Lift = Kind switch { Kind.Hound => s == S.Lunge ? Mathf.Sin(Mathf.Clamp01(t / .34f) * Mathf.PI) * .45f : 0, Kind.Wisp when figure == "knight" => 0, Kind.Wisp => .16f + Mathf.Sin(anim * 2.4f) * .07f, Kind.Moth => .25f + Mathf.Sin(anim * 3) * .14f, _ => 0 };
        if (Site == 22) { body.Lift = high; body.Speed = high > .5f || doing != null ? 0 : body.Speed; if (doing != null) body.Facing = aim; }
        body.Tint = warn ? new Color(1.6f, 1.15f, .5f) : inShade && Site == 22 ? new Color(.9f, .78f, 1.15f) : inShade ? new Color(.85f, .5f, 1.5f) : new Color(1, 1, 1, 1); body.Glow = warn ? .5f : Site == 22 ? (Down ? .16f + .12f * Mathf.Sin(anim * 9) : 0) : inShade ? .28f : 0;
    }

    Vector3 Hunt(float dt, Vector3 to, float dist)
    {
        var move = Vector3.zero;
        switch (s)
        {
            case S.Idle:
                move = new Vector3(Mathf.Cos(anim * .7f), 0, Mathf.Sin(anim * .9f)) * .4f;
                if (dist < 6.5f || Elite) Wake();
                break;
            case S.Chase:
                if (dist > (Site == 9 ? 30 : Site >= 20 ? 70 : Elite ? 24 : 13)) { s = S.Idle; break; }
                var want = to.normalized; var hero = Game.I.P; dodge -= dt; guard -= dt;
                // They can read a shadow too: caught in it, some leap aside before the blow comes.
                if (slip > 0) { slip -= dt; return slipDir * 8.5f; }
                if (dodge <= 0 && Kind != Kind.Stag && !Knight && hero.Touches(transform.position, Radius)) { dodge = Random.Range(2.2f, 4.2f); if (Random.value < (Kind == Kind.Wisp ? .35f : .6f)) { slip = .2f; slipDir = Vector3.Cross(Vector3.up, hero.Dir) * (Vector3.Dot(Vector3.Cross(Vector3.up, hero.Dir), transform.position - hero.transform.position) > 0 ? 1 : -1); body.Squash = new(1.12f, .86f); Fx.Burst(transform.position + Vector3.up * .3f, 5, 1.6f, Palette.ShadeLight); return slipDir * 8.5f; } }
                // Guards keep their shield side to you until they strike.
                if (Knight) guard = .2f;
                // Badly hurt and alone against you, the small ones back off to the nearest friend and return together.
                if (!Elite && Hp < MaxHp * .35f && Kind is Kind.Wisp or Kind.Hound && !called) { Enemy pal = null; float bd = 14; foreach (var o in Game.I.Enemies) if (o && o != this && !o.Brain) { float m = (o.transform.position - transform.position).magnitude; if (m > 3.5f && m < bd) { bd = m; pal = o; } } if (pal) { move = Steer((pal.transform.position - transform.position).normalized) * speed * 1.35f; if (bd < 4.2f || dist > 11) { called = true; if (pal.s == S.Idle) pal.Wake(); } return move; } }
                if (Kind != Kind.Moth && !Elite && dist < Near + 2.2f && Busy >= 2) { t = Mathf.Max(t, .15f); want = (Vector3.Cross(Vector3.up, want) * turn + want * Mathf.Clamp(dist - Near - 1.1f, -1, 1)).normalized * .8f; }
                else if (Kind == Kind.Hound && dist > Near && dist < 9) want = (want + Vector3.Cross(Vector3.up, want) * turn * .65f).normalized;       // hounds come in from the side
                if (Kind == Kind.Moth) { want = dist < 3.5f ? -want : dist > 5.5f ? want : Vector3.Cross(want, Vector3.up) * Mathf.Sign(Mathf.Sin(anim * .5f)); }
                move = Steer(want) * speed; shoot -= dt;
                if (Kind == Kind.Moth) { if (shoot <= 0 && dist < 8) { Begin(S.Wind, .5f); dir = to.normalized; } }
                else if (t <= 0 && dist < Near) { Begin(S.Wind, Ready); if (Marks) Hazard.Lane(transform.position, dir = to.normalized, Kind == Kind.Stag ? 7.5f : 5, Radius, Ready); }
                break;
            case S.Wind:
                body.Shake = 1; if (t > .15f && !Marks) dir = to.normalized; if (t > 0) break;
                if (Kind == Kind.Moth) { dir = (to + Game.I.P.Drift * Mathf.Min(1, to.magnitude / 4.6f) * .75f).normalized; int fan = Elite ? 3 : 0; for (int i = -fan; i <= fan; i++) Orb.Fire(transform.position, Quaternion.Euler(0, i * 17, 0) * dir, dmg, 4.6f); if (Elite && ++chain % 3 == 0) for (int i = 0; i < 12; i++) Orb.Fire(transform.position, Quaternion.Euler(0, i * 30 + 15, 0) * dir, dmg, 3.4f); shoot = Elite ? 1.5f : 2.3f; Begin(S.Rest, .4f); }
                else { Begin(S.Lunge, Kind switch { Kind.Stag => .55f, Kind.Hound => .34f, _ => .22f }); Sfx.Play("dash", .5f); }
                break;
            case S.Lunge:
                move = dir * (Kind switch { Kind.Stag => 13, Kind.Hound => 12, _ => 8.5f });
                if (dist < Radius + .4f) Game.I.P.Hurt(dmg, dir * 9);
                if (t <= 0 && Elite && Kind == Kind.Stag) { Fx.Shake = .5f; Sfx.Play("slam"); Hazard.Wave(transform.position, 8, 6.5f, dmg * .6f); if (Site == 22 && ++chain % 2 == 0) for (int i = 0; i < 14; i++) Orb.Fire(transform.position, Quaternion.Euler(0, i * 25.7f, 0) * dir, dmg * .6f, 4); if (Site == 22 && Hp < MaxHp * .6f && chain % 3 != 0) { Begin(S.Wind, .6f); Hazard.Lane(transform.position, dir = to.normalized, 7.5f, Radius, .6f); return move; } }
                if (t <= 0 && Elite && Kind == Kind.Hound && ++chain % 3 != 0) { Begin(S.Wind, .42f); Hazard.Lane(transform.position, dir = to.normalized, 5, Radius, .42f); }
                else if (t <= 0) Begin(S.Rest, Kind switch { Kind.Stag => 1.3f, Kind.Hound => .8f, _ => .6f });
                break;
            case S.Rest: if (t <= 0) { s = S.Chase; t = .3f; } break;
        }
        return move;
    }
    bool Marks => Kind == Kind.Stag || Elite && Kind == Kind.Hound;
    void Begin(S n, float time) { s = n; t = time; if (n == S.Wind) body.Squash = new(1.06f, .92f); if (n == S.Lunge) { body.Squash = new(.94f, 1.08f); body.Strike = 1; } }
    void Wake()
    {
        s = S.Chase; t = .3f; body.Squash = new(.9f, 1.15f); Hud.Float(transform.position + Vector3.up * (body.Height + .2f), "!", Palette.Gold);
        foreach (var o in Game.I.Enemies) if (o && o.s == S.Idle && (o.transform.position - transform.position).magnitude < 4) { o.s = S.Chase; o.t = .5f; }
    }

    public void Hurt(float d, Vector3 push, float power)
    {
        if (Hp <= 0) return;
        if (s == S.Idle) Wake(); if (Down) d *= 1.6f;
        if (Knight && guard > 0 && Vector3.Dot(push, Game.I.P.transform.position - transform.position) < 0 && s == S.Chase && power < 1.9f) { d *= .4f; push *= .3f; Sfx.Play("anvil", .5f); Hud.Float(transform.position + Vector3.up * (body.Height + .5f), "GUARD", Palette.Plaster); Fx.Burst(transform.position + Vector3.up, 6, 3, Palette.GoldLight); }
        if (Brain) { d = Brain.Wounded(d, power); if (d <= 0) return; Hp = Mathf.Max(Hp - d, Brain.Floor); } else Hp -= d;
        if (Elite && !called && Hp < MaxHp * .5f && Hp > 0) { called = true; Sfx.Play("roar", .5f); foreach (float x in new[] { -2.5f, 2.5f }) Spawn(Kind.Wisp, new(transform.position.x + x, transform.position.z), Site).Wake(); }
        knock = push * (Brain ? 0 : Elite ? .2f : Kind == Kind.Stag ? .35f : 1); if (Elite) body.Flash(.035f, new Color(1, .62f, .36f, .4f)); else body.Flash(.07f); body.Hit(push, (.5f + power * .4f) * (Brain ? .3f : 1)); Sfx.Play("hit", .8f);
        if (s == S.Wind && !Brain && !Elite && Kind != Kind.Stag && power > 1.2f) Begin(S.Rest, .5f);       // a strong shadow breaks the attack
        Hud.Float(transform.position + Vector3.up * (Brain ? 2.6f : body.Height + .15f), Mathf.CeilToInt(d).ToString(), power > 1.4f || Brain && Brain.Open ? Palette.Gold : Palette.GoldLight);
        Fx.Burst(transform.position + Vector3.up * (Brain ? 1.6f : .7f), 6, 3, Brain ? Palette.Gold : Palette.Hollow, Palette.ShadeLight);
        if (Hp <= 0) Die(); else if (Brain) Brain.Checked();
    }
    void Die()
    {
        Game.I.Enemies.Remove(this);
        if (Brain) { Brain.End(); Hp = 0; Sfx.Play("break"); Fx.Shake = .8f; Fx.Stop(.25f); Fx.Burst(transform.position + Vector3.up * 2, 60, 7, Palette.Gold, Palette.GoldLight, Palette.Ember); Game.I.Killed(this); return; }   // he kneels; the rest is story
        Sfx.Play("kill"); Fx.Burst(transform.position + Vector3.up * .7f, 9, 4, Palette.Hollow, Palette.ShadeLight, Palette.HollowDark);
        if (Site == 9 || Random.value < (Kind == Kind.Stag ? 1 : .3f)) Pickup.Drop("heart", transform.position, 0);
        for (int i = 0; i < (Elite ? 8 : Kind == Kind.Stag ? 5 : Kind == Kind.Hound ? 2 : 1); i++) if (Site != 9) { var r = Random.insideUnitCircle * .5f; Pickup.Drop("shard", transform.position + new Vector3(r.x, 0, r.y), 0); }
        body.Shake = 0; body.Die(knock); Destroy(this); Game.I.Killed(this); Game.I.P.Gain(Site == 9 ? 0 : xp);
    }
    void OnDestroy() { if (halo != null && World.I) World.I.Lamps.Remove(halo); }
}

/// A ball of light thrown by moths and by the King. Your shadow can put it out.
public class Orb : MonoBehaviour
{
    Vector3 v; float dmg, life = 4; Lamp l;
    public static void Fire(Vector3 at, Vector3 dir, float dmg, float speed)
    {
        var g = new GameObject("Orb"); g.transform.position = at + dir * .5f; var o = g.AddComponent<Orb>(); o.v = dir * speed; o.dmg = dmg;
        Body.Make(g, "orb").Lift = .8f; o.l = new Lamp { Col = Palette.Ember * .6f, Range = 2 }; World.I.Lamps.Add(o.l); Game.I.Orbs.Add(o); Sfx.Play("orb", .35f);
    }
    void Update()
    {
        if (Game.I.State != GameState.Playing || Fx.Stopped) return;
        life -= Time.deltaTime; transform.position += v * Time.deltaTime; l.Pos = transform.position + Vector3.up * .7f;
        var d = Game.I.P.transform.position - transform.position; d.y = 0;
        if (d.magnitude < .45f && !Game.I.P.Invulnerable) { Game.I.P.Hurt(dmg, v.normalized * 5); Pop(); }
        else if (life < 0 || World.I.Solid(transform.position.x, transform.position.z)) Pop();
    }
    public void Pop() { Fx.Burst(transform.position + Vector3.up * .5f, 6, 2, Palette.Gold, Palette.Ember); Destroy(gameObject); }
    void OnDestroy() { if (World.I) World.I.Lamps.Remove(l); if (Game.I) Game.I.Orbs.Remove(this); }
}

/// Hearts and Hours lying on the ground.
public class Pickup : MonoBehaviour
{
    string kind; int id; Body b; float t; Lamp l;
    public static void Drop(string kind, Vector3 at, int id)
    {
        var g = new GameObject(kind); g.transform.position = at; var p = g.AddComponent<Pickup>(); p.kind = kind; p.id = id; p.b = Body.Make(g, kind); p.b.Squash = new(.2f, 2);
        if (kind == "hour") { p.l = new Lamp { Pos = at + Vector3.up, Col = Palette.Gold, Range = 4, Flicker = .2f }; World.I.Lamps.Add(p.l); }
    }
    void Update()
    {
        t += Time.deltaTime; b.Lift = (kind == "hour" ? .95f : .3f) + Mathf.Sin(t * 3) * .08f;
        if (kind == "hour" && Random.value < Time.deltaTime * 8) Fx.Bit(transform.position + Vector3.up * .7f, Palette.Gold, 1.5f, .08f);
        var d = Game.I.P.transform.position - transform.position; d.y = 0; if (Game.I.State != GameState.Playing || t < .4f) return;
        if (kind == "shard" && d.magnitude < 3.2f || kind == "heart" && d.magnitude < 2.2f && Game.I.P.Hp < Game.I.P.MaxHp) transform.position += d.normalized * Time.deltaTime * (kind == "shard" ? 8 : 5);
        if (d.magnitude > .8f || kind == "heart" && Game.I.P.Hp >= Game.I.P.MaxHp) return;
        Fx.Burst(transform.position + Vector3.up * .7f, 12, 3, kind == "heart" ? Palette.Rose : Palette.Gold, Palette.GoldLight);
        if (kind == "heart") { Game.I.P.Heal(18); Sfx.Play("pickup"); Hud.Float(transform.position + Vector3.up, "+18", Palette.Rose); }
        else if (kind == "shard") Game.I.TakeShard(1);
        else Game.I.TakeHour(id);
        if (l != null) World.I.Lamps.Remove(l); Destroy(gameObject);
    }
}
