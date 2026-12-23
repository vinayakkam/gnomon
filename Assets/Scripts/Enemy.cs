using UnityEngine;

public enum Kind { Wisp, Hound, Moth, Stag, King }

/// The Hollows. Each one warns you with a flash before it attacks. The King thinks for himself, in King.cs.
public class Enemy : MonoBehaviour
{
    enum S { Idle, Chase, Wind, Lunge, Rest }
    public Kind Kind; public float Hp, MaxHp, Radius; public int Site;
    Body body; S s; float t, anim, shoot = 1.5f; Vector3 home, dir, knock; int xp; float speed, dmg; Lamp halo; public King Brain { get; private set; } public Body Figure => body;
    public bool Awake_ => s != S.Idle;
    float Near => Kind switch { Kind.Stag => 5.5f, Kind.Hound => 3.4f, _ => 1.9f }; float Ready => Kind switch { Kind.Stag => .8f, Kind.Hound => .5f, _ => .42f };

    public static Enemy Spawn(Kind k, Vector2 at, int site)
    {
        var g = new GameObject(k.ToString()); var e = g.AddComponent<Enemy>(); e.Kind = k; e.Site = site;
        var p = new Vector3(at.x, 0, at.y);
        for (int i = 0; i < 40 && World.I.Solid(p.x, p.z); i++) { var r = Random.insideUnitCircle * (1 + i * .1f); p = new(at.x + r.x, 0, at.y + r.y); }
        g.transform.position = e.home = p;
        (e.MaxHp, e.speed, e.dmg, e.Radius, e.xp) = k switch
        {
            Kind.Wisp => (22f, 2.3f, 9f, .38f, 7), Kind.Hound => (32f, 3.3f, 13f, .5f, 11), Kind.Moth => (18f, 2.5f, 8f, .45f, 9), Kind.Stag => (110f, 2.7f, 20f, .75f, 30), _ => (3600f, 3f, 18f, 1.15f, 0),
        };
        e.Hp = e.MaxHp; e.body = Body.Make(g, k.ToString().ToLower());
        e.anim = Random.value * 9; Game.I.Enemies.Add(e);
        if (k == Kind.King) { e.halo = new Lamp { Col = Palette.Gold * 1.5f, Range = 12, Flicker = .1f }; World.I.Lamps.Add(e.halo); e.s = S.Rest; e.Brain = g.AddComponent<King>(); e.Brain.Take(e, e.body); }
        return e;
    }

    void Update()
    {
        if (halo != null) halo.Pos = transform.position + new Vector3(0, 3 + body.Lift, -.5f);
        if (Game.I.State != GameState.Playing || Fx.Stopped) return;
        float dt = Time.deltaTime; var P = Game.I.P; var to = P.transform.position - transform.position; to.y = 0; float dist = to.magnitude;
        t -= dt; anim += dt; var move = Brain ? Brain.Think(dt) : Hunt(dt, to, dist);
        foreach (var o in Game.I.Enemies)
            if (o && o != this && !Brain) { var d = transform.position - o.transform.position; d.y = 0; float m = Radius + o.Radius; if (d.magnitude < m) move += d.normalized * (m - d.magnitude) * 6; }
        var p = transform.position; World.I.Move(ref p, (move + knock) * dt, Mathf.Min(.4f, Radius)); p.y = Mathf.Max(0, World.I.Height(p.x, p.z)); transform.position = p;
        knock = Vector3.Lerp(knock, Vector3.zero, 1 - Mathf.Exp(-8 * dt));

        // In your shadow it turns violet: strike now. Just before an attack it glows gold.
        bool warn = s == S.Wind && (int)(anim * 14) % 2 == 0, inShade = P.Touches(transform.position, Radius);
        if (Brain) { body.Lift = 0; body.Tint = inShade ? new Color(.8f, .6f, 1.25f) : new Color(1, 1, 1, 1); body.Glow = Brain.Open ? .25f + .2f * Mathf.Sin(anim * 9) : inShade ? .12f : 0; return; }
        if (s != S.Wind) body.Shake = 0; body.Windup = Mathf.MoveTowards(body.Windup, s == S.Wind ? 1 : 0, dt * 4);
        body.Speed = Mathf.Lerp(body.Speed, s == S.Lunge ? 1.4f : s == S.Rest ? 0 : Mathf.Clamp01(move.magnitude / speed), 1 - Mathf.Exp(-10 * dt)); body.Facing = s == S.Lunge ? dir : s == S.Idle ? move : to;
        body.Lift = Kind switch { Kind.Hound => s == S.Lunge ? Mathf.Sin(Mathf.Clamp01(t / .34f) * Mathf.PI) * .45f : 0, Kind.Wisp => .16f + Mathf.Sin(anim * 2.4f) * .07f, Kind.Moth => .25f + Mathf.Sin(anim * 3) * .14f, _ => 0 };
        body.Tint = warn ? new Color(1.6f, 1.15f, .5f) : inShade ? new Color(.85f, .5f, 1.5f) : new Color(1, 1, 1, 1); body.Glow = warn ? .5f : inShade ? .28f : 0;
    }

    Vector3 Hunt(float dt, Vector3 to, float dist)
    {
        var move = Vector3.zero;
        switch (s)
        {
            case S.Idle:
                move = new Vector3(Mathf.Cos(anim * .7f), 0, Mathf.Sin(anim * .9f)) * .4f;
                if (dist < 6.5f) Wake();
                break;
            case S.Chase:
                if (dist > (Site == 9 ? 30 : 13)) { s = S.Idle; break; }
                var want = to.normalized;
                if (Kind == Kind.Moth) { want = dist < 3.5f ? -want : dist > 5.5f ? want : Vector3.Cross(want, Vector3.up) * Mathf.Sign(Mathf.Sin(anim * .5f)); }
                move = want * speed; shoot -= dt;
                if (Kind == Kind.Moth) { if (shoot <= 0 && dist < 8) { Begin(S.Wind, .5f); dir = to.normalized; } }
                else if (t <= 0 && dist < Near) { Begin(S.Wind, Ready); if (Kind == Kind.Stag) Hazard.Lane(transform.position, dir = to.normalized, 7.5f, .75f, Ready); }
                break;
            case S.Wind:
                body.Shake = 1; if (t > .15f && Kind != Kind.Stag) dir = to.normalized; if (t > 0) break;
                if (Kind == Kind.Moth) { Orb.Fire(transform.position, dir, dmg, 4.6f); shoot = 2.3f; Begin(S.Rest, .4f); }
                else { Begin(S.Lunge, Kind switch { Kind.Stag => .55f, Kind.Hound => .34f, _ => .22f }); Sfx.Play("dash", .5f); }
                break;
            case S.Lunge:
                move = dir * (Kind switch { Kind.Stag => 13, Kind.Hound => 12, _ => 8.5f });
                if (dist < Radius + .4f) Game.I.P.Hurt(dmg, dir * 9);
                if (t <= 0) Begin(S.Rest, Kind switch { Kind.Stag => 1.3f, Kind.Hound => .8f, _ => .6f });
                break;
            case S.Rest: if (t <= 0) { s = S.Chase; t = .3f; } break;
        }
        return move;
    }
    void Begin(S n, float time) { s = n; t = time; if (n == S.Wind) body.Squash = new(1.06f, .92f); if (n == S.Lunge) { body.Squash = new(.94f, 1.08f); body.Strike = 1; } }
    void Wake()
    {
        s = S.Chase; t = .3f; body.Squash = new(.9f, 1.15f); Hud.Float(transform.position + Vector3.up * (body.Height + .2f), "!", Palette.Gold);
        foreach (var o in Game.I.Enemies) if (o && o.s == S.Idle && (o.transform.position - transform.position).magnitude < 4) { o.s = S.Chase; o.t = .5f; }
    }

    public void Hurt(float d, Vector3 push, float power)
    {
        if (Hp <= 0) return;
        if (s == S.Idle) Wake();
        if (Brain) { d = Brain.Wounded(d, power); if (d <= 0) return; Hp = Mathf.Max(Hp - d, Brain.Floor); } else Hp -= d;
        knock = push * (Brain ? 0 : Kind == Kind.Stag ? .35f : 1); body.Flash(.07f); body.Hit(push, (.5f + power * .4f) * (Brain ? .3f : 1)); Sfx.Play("hit", .8f);
        if (s == S.Wind && !Brain && Kind != Kind.Stag && power > 1.2f) Begin(S.Rest, .5f);       // a strong shadow breaks the attack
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
        for (int i = 0; i < (Kind == Kind.Stag ? 5 : Kind == Kind.Hound ? 2 : 1); i++) if (Site != 9) { var r = Random.insideUnitCircle * .5f; Pickup.Drop("shard", transform.position + new Vector3(r.x, 0, r.y), 0); }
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
