using UnityEngine;

public enum Kind { Wisp, Hound, Moth, King }

/// The Hollows. Each one warns you with a flash before it attacks.
public class Enemy : MonoBehaviour
{
    enum S { Idle, Chase, Wind, Lunge, Rest }
    public Kind Kind; public float Hp, MaxHp, Radius; public int Site;
    Body body; S s; float t, anim, shoot = 1.5f; Vector3 home, dir, knock; int xp; float speed, dmg; Lamp halo; int volley;
    public bool Awake_ => s != S.Idle;

    public static Enemy Spawn(Kind k, Vector2 at, int site)
    {
        var g = new GameObject(k.ToString()); var e = g.AddComponent<Enemy>(); e.Kind = k; e.Site = site;
        var p = new Vector3(at.x, 0, at.y);
        for (int i = 0; i < 40 && World.I.Solid(p.x, p.z); i++) { var r = Random.insideUnitCircle * (1 + i * .1f); p = new(at.x + r.x, 0, at.y + r.y); }
        g.transform.position = e.home = p;
        (e.MaxHp, e.speed, e.dmg, e.Radius, e.xp) = k switch
        {
            Kind.Wisp => (22, 2.3f, 9, .38f, 7), Kind.Hound => (32, 3.3f, 13, .5f, 11), Kind.Moth => (18, 2.5f, 8, .45f, 9), _ => (330f, 2.2f, 18f, 1f, 0),
        };
        e.Hp = e.MaxHp; e.body = Body.Make(g, k.ToString().ToLower());
        e.anim = Random.value * 9; Game.I.Enemies.Add(e);
        if (k == Kind.King) { e.halo = new Lamp { Col = Palette.GoldLight * 2.4f, Range = 11, Flicker = .1f }; World.I.Lamps.Add(e.halo); e.s = S.Rest; e.t = 1.4f; }
        return e;
    }

    void Update()
    {
        if (Game.I.State != GameState.Playing || Fx.Stopped) return;
        float dt = Time.deltaTime; var P = Game.I.P; var to = P.transform.position - transform.position; to.y = 0; float dist = to.magnitude;
        t -= dt; anim += dt; var move = Vector3.zero; bool king = Kind == Kind.King; bool rage = king && Hp < MaxHp * .5f;
        switch (s)
        {
            case S.Idle:
                move = new Vector3(Mathf.Cos(anim * .7f), 0, Mathf.Sin(anim * .9f)) * .4f;
                if (dist < 6.5f) Wake();
                break;
            case S.Chase:
                if (!king && dist > 13) { s = S.Idle; break; }
                var want = to.normalized;
                if (Kind == Kind.Moth) { want = dist < 3.5f ? -want : dist > 5.5f ? want : Vector3.Cross(want, Vector3.up) * Mathf.Sign(Mathf.Sin(anim * .5f)); }
                move = want * speed * (rage ? 1.35f : 1);
                shoot -= dt;
                if (Kind == Kind.Moth && shoot <= 0 && dist < 8) { Begin(S.Wind, .5f); dir = to.normalized; }
                else if (king && shoot <= 0) { Begin(S.Wind, .7f); volley = rage ? 2 : 1; }
                else if (Kind != Kind.Moth && t <= 0 && dist < (king ? 3.2f : Kind == Kind.Hound ? 3.4f : 1.9f)) { Begin(S.Wind, king ? .6f : Kind == Kind.Hound ? .5f : .42f); volley = 0; }
                break;
            case S.Wind:
                body.Shake = 1;
                if (t > .15f) dir = to.normalized;
                if (t > 0) break;
                if (Kind == Kind.Moth) { Orb.Fire(transform.position, dir, dmg, 4.6f); shoot = 2.3f; Begin(S.Rest, .4f); }
                else if (king && volley > 0)
                {
                    int n = rage ? 14 : 10; float off = Random.value;
                    for (int i = 0; i < n; i++) { float a = (i + off) / n * Mathf.PI * 2; Orb.Fire(transform.position, new(Mathf.Cos(a), 0, Mathf.Sin(a)), 9, 4); }
                    Fx.Shake = .25f; if (--volley > 0) Begin(S.Wind, .4f); else { shoot = rage ? 3 : 4.2f; Begin(S.Rest, .8f); }
                }
                else { Begin(S.Lunge, king ? .38f : Kind == Kind.Hound ? .34f : .22f); Sfx.Play("dash", .5f); }
                break;
            case S.Lunge:
                move = dir * (king ? 11 : Kind == Kind.Hound ? 12 : 8.5f);
                if (dist < Radius + .4f) P.Hurt(dmg, dir * 9);
                if (t <= 0) Begin(S.Rest, king ? 1.1f : Kind == Kind.Hound ? .8f : .6f);
                break;
            case S.Rest: if (t <= 0) { s = S.Chase; t = .3f; } break;
        }
        foreach (var o in Game.I.Enemies)
            if (o && o != this) { var d = transform.position - o.transform.position; d.y = 0; float m = Radius + o.Radius; if (d.magnitude < m) move += d.normalized * (m - d.magnitude) * 6; }
        var p = transform.position; World.I.Move(ref p, (move + knock) * dt, Mathf.Min(.4f, Radius)); p.y = Mathf.Max(0, World.I.Height(p.x, p.z)); transform.position = p;
        knock = Vector3.Lerp(knock, Vector3.zero, 1 - Mathf.Exp(-8 * dt));

        if (s != S.Wind) body.Shake = 0; body.Windup = Mathf.MoveTowards(body.Windup, s == S.Wind ? 1 : 0, dt * 4);
        body.Speed = Mathf.Lerp(body.Speed, s == S.Lunge ? 1.4f : s == S.Rest ? 0 : Mathf.Clamp01(move.magnitude / speed), 1 - Mathf.Exp(-10 * dt)); body.Facing = s == S.Lunge ? dir : s == S.Idle ? move : to;
        body.Lift = Kind switch { Kind.Hound => s == S.Lunge ? Mathf.Sin(Mathf.Clamp01(t / .34f) * Mathf.PI) * .45f : 0, Kind.Wisp => .16f + Mathf.Sin(anim * 2.4f) * .07f, Kind.Moth => .25f + Mathf.Sin(anim * 3) * .14f, _ => 0 };
        // It glows gold just before an attack. In your shadow it turns violet: strike now.
        bool warn = s == S.Wind && (int)(anim * 14) % 2 == 0, inShade = P.Touches(transform.position, Radius);
        body.Tint = warn ? new Color(1.6f, 1.15f, .5f) : inShade ? new Color(.85f, .5f, 1.5f) : new Color(1, 1, 1, 1); body.Glow = warn ? .5f : inShade ? .28f : 0;
        if (halo != null) halo.Pos = transform.position + new Vector3(0, 2, -.5f);
    }
    void Begin(S n, float time) { s = n; t = time; if (n == S.Wind) body.Squash = new(1.06f, .92f); if (n == S.Lunge) { body.Squash = new(.94f, 1.08f); body.Strike = 1; }; }
    void Wake()
    {
        s = S.Chase; t = .3f; body.Squash = new(.9f, 1.15f); Hud.Float(transform.position + Vector3.up * (body.Height + .2f), "!", Palette.Gold);
        foreach (var o in Game.I.Enemies) if (o && o.s == S.Idle && (o.transform.position - transform.position).magnitude < 4) { o.s = S.Chase; o.t = .5f; }
    }

    public void Hurt(float d, Vector3 push, float power)
    {
        if (Hp <= 0) return;
        if (s == S.Idle) Wake();
        Hp -= d; knock = push * (Kind == Kind.King ? .15f : 1); body.Flash(.07f); body.Hit(push, .5f + power * .4f); Sfx.Play("hit", .8f);
        if (s == S.Wind && Kind != Kind.King && power > 1.2f) Begin(S.Rest, .5f);       // a strong shadow breaks the attack
        Hud.Float(transform.position + Vector3.up * (body.Height + .15f), Mathf.CeilToInt(d).ToString(), power > 1.4f ? Palette.Gold : Palette.GoldLight);
        Fx.Burst(transform.position + Vector3.up * .7f, 6, 3, Palette.Hollow, Palette.ShadeLight);
        if (Hp <= 0) Die();
    }
    void Die()
    {
        Sfx.Play("kill"); Fx.Burst(transform.position + Vector3.up * .7f, Kind == Kind.King ? 60 : 9, Kind == Kind.King ? 7 : 4, Palette.Hollow, Palette.ShadeLight, Palette.HollowDark);
        Game.I.Enemies.Remove(this); if (halo != null) World.I.Lamps.Remove(halo);
        if (Kind != Kind.King && Random.value < .3f) Pickup.Drop("heart", transform.position, 0);
        body.Shake = 0; body.Die(knock); Destroy(this); Game.I.Killed(this); Game.I.P.Gain(xp);
    }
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
        if (kind == "heart" && d.magnitude < 2.2f && Game.I.P.Hp < Game.I.P.MaxHp) transform.position += d.normalized * Time.deltaTime * 5;
        if (d.magnitude > .8f || kind == "heart" && Game.I.P.Hp >= Game.I.P.MaxHp) return;
        Fx.Burst(transform.position + Vector3.up * .7f, 12, 3, kind == "heart" ? Palette.Rose : Palette.Gold, Palette.GoldLight);
        if (kind == "heart") { Game.I.P.Heal(18); Sfx.Play("pickup"); Hud.Float(transform.position + Vector3.up, "+18", Palette.Rose); }
        else Game.I.TakeHour(id);
        if (l != null) World.I.Lamps.Remove(l); Destroy(gameObject);
    }
}
