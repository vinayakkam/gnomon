using System.Collections.Generic;
using UnityEngine;

public class ShadeForm
{
    public string Name, Tex, Info; public float Damage, Width, Cooldown, Knock, Heal, Long = 1, Round, Guard;
    public static readonly ShadeForm[] All =
    {
        new() { Name = "SELF", Tex = "gnomon", Info = "Your own shadow. Balanced.", Damage = 10, Width = .62f, Cooldown = .42f, Knock = 5 },
        new() { Name = "HOUND", Tex = "hound", Info = "Bites twice as fast.", Damage = 6.5f, Width = .55f, Cooldown = .2f, Knock = 2 },
        new() { Name = "MOTH", Tex = "moth", Info = "Wide, and heals you a little.", Damage = 7.5f, Width = 1, Cooldown = .5f, Knock = 4, Heal = 2 },
        new() { Name = "STAG", Tex = "stag", Info = "Slow, heavy, throws them back.", Damage = 18, Width = .85f, Cooldown = .8f, Knock = 13 },
        new() { Name = "BEAR", Tex = "bear", Info = "Strikes everything close around you as well.", Damage = 13, Width = .9f, Cooldown = .72f, Knock = 10, Round = 2.6f },
        new() { Name = "RAVEN", Tex = "raven", Info = "Narrow, but flies half as far again.", Damage = 9, Width = .42f, Cooldown = .36f, Knock = 3, Long = 1.55f },
        new() { Name = "KNIGHT", Tex = "knight", Info = "While you wear it, blows hurt you a third less.", Damage = 11, Width = .7f, Cooldown = .52f, Knock = 6, Guard = .34f },
    };
}

/// What he strikes with. The weapon changes how the shadow moves: its speed, weight and reach.
public class Weapon
{
    public string Name, Power, Info; public float Damage, Cooldown, Long, Width, Knock, Rest = 8, Swing = .42f; public Color Trail = Palette.ShadeLight;
    public static readonly Weapon[] All =
    {
        new() { Name = "CLOCK HAND", Power = "FULL CIRCLE", Info = "Sweeps everything around you.", Damage = 1, Cooldown = 1, Long = 1, Width = 1, Knock = 1 },
        new() { Name = "HALF-SHEARS", Power = "SNIP", Info = "Cuts straight through a whole line of them.", Damage = .66f, Cooldown = .56f, Long = .88f, Width = 1.05f, Knock = .5f, Rest = 5, Swing = .28f },
        new() { Name = "PENDULUM", Power = "TOLL", Info = "Strikes the ground like a bell.", Damage = 1.8f, Cooldown = 1.65f, Long = .95f, Width = 1.35f, Knock = 2, Swing = .66f, Trail = Palette.Gold },
        new() { Name = "SUN SPEAR", Power = "DAYBREAK", Info = "Throws a line of sunlight eleven metres long.", Damage = 1.02f, Cooldown = 1.1f, Long = 1.4f, Width = .75f, Knock = 1.1f, Swing = .46f, Trail = Palette.GoldLight },
        new() { Name = "SKYCLEAVER", Power = "CALL THE STORM", Info = "Blasts, earthquakes and lightning for everything in sight.", Damage = 2.3f, Cooldown = .95f, Long = 1.25f, Width = 1.45f, Knock = 2, Rest = 7, Swing = .48f, Trail = new(1, .72f, .25f) },
        new() { Name = "OATHKEEPER", Power = "LAST WATCH", Info = "One wide blow that also mends you.", Damage = 1.4f, Cooldown = 1.28f, Long = 1.12f, Width = 1.6f, Knock = 1.5f, Rest = 9, Swing = .56f, Trail = new(1, .45f, .4f) },
    };
}

/// The Gnomon: walks, dashes, places the lantern, and strikes with the shadow.
public partial class Player : MonoBehaviour
{
    const float Tall = 1.35f, LampTop = 2.1f;
    public float Hp = 100, MaxHp = 100; public int Level = 1, Xp;
    public int NextXp => 14 + 10 * Level;
    public int Taller, Darker, Brighter, Edge, Plate, Spring, Swift, Quick, Thirst; public readonly List<int> Arms = new() { 0 }; public int Arm; public Weapon Held => Weapon.All[Arm];
    public static readonly (string name, string info)[] Heroes = { ("THE WANDERER", "Balanced in everything."), ("THE HUNTRESS", "Fast, and quick to strike. Less health."), ("THE SENTINEL", "Tough, and hits hard. Slower.") };
    public readonly List<ShadeForm> Forms = new() { ShadeForm.All[0] }; public int Form;
    public ShadeForm Shade => Forms[Form];

    public Vector3 Dir { get; private set; } = Vector3.forward;
    public float Length { get; private set; } = 2;
    public float Power { get; private set; } = 1;
    public string Source { get; private set; } = "SUN";
    public bool LampOut { get; private set; }
    public float LampRange => 5.5f + Brighter * 1.5f;
    public float Reach => Length * (1 + .18f * Taller) * Shade.Long * Held.Long;
    public bool Invulnerable => dash > 0 || hurt > 0 || aloft; public bool Dashing => dash > -.08f; float Wide => Shade.Width * Held.Width; float Pace => 4.6f + .7f * Swift + (Body.Hero == 1 ? .6f : Body.Hero == 2 ? -.35f : 0);

    Body body, lampBody; readonly List<Body> shades = new(); readonly Lamp glow = new() { Range = 0 };
    Vector3 face = Vector3.back, vel, knock; float dash, dashWait, wait, hurt, strike, rawLen = 2; Vector3 rawDir = Vector3.forward;
    Vector3 lampPos;

    void Awake()
    {
        if (Body.Hero == 1) { MaxHp = Hp = 80; Quick = 1; } else if (Body.Hero == 2) { MaxHp = Hp = 130; Plate = 1; Edge = 1; }
        Embody();
        foreach (var f in ShadeForm.All) { var s = Body.Make(new GameObject("Shadow of " + f.Name), f.Tex, true); s.Visible = f == Shade; shades.Add(s); }
        lampBody = Body.Make(new GameObject("Lantern"), "lantern"); lampBody.Visible = false;
        glow.Col = Palette.Gold * .7f; glow.Flicker = .06f; World.I.Lamps.Add(glow);
    }

    void Embody() { body = Body.Make(gameObject, "gnomon"); body.Weapon = Arm; body.Step = () => { Sfx.Play("step", .35f, .15f); for (int i = 0; i < 3; i++) Fx.Bit(transform.position + Vector3.up * .05f, Palette.PathDark, .9f, .04f); }; }
    /// Puts the mask on as well (3), or the night plate on (1), or the plate and the crown (2).
    public void Dress(int regal)
    {
        if (Body.Regal == regal) return; if (Body.Regal == 0 && regal > 0) { Plate += 2; MaxHp += 40; Hp = MaxHp; } Body.Regal = regal; var f = body.Facing; bool lamp = LampOut; body.Discard(); Embody(); body.Facing = f; body.HoldLamp(!lamp);
        Destroy(shades[0].gameObject); shades[0] = Body.Make(new GameObject("Shadow of SELF"), "gnomon", true); shades[0].Visible = Form == 0;
    }
    int combo; float comboAt, roll;
    void Update()
    {
        float dt = Time.deltaTime; var g = Game.I; Might = Mathf.Min(1, Might + (g.State == GameState.Playing ? dt / Held.Rest : 0));
        dash -= dt; dashWait -= dt; wait -= dt; hurt -= dt; strike -= dt;
        Cast(dt);
        if (g.State == GameState.Playing && !Fx.Stopped)
        {
            var want = In.Walk(g.Yaw);
            if (want.sqrMagnitude > .02f) face = want.normalized;
            if (In.Dash && dashWait <= 0) { dash = .25f; body.Rolling = 1; dashWait = .66f - .14f * Spring; knock = Vector3.zero; Sfx.Play("dash"); body.Squash = new(1.08f, .88f); body.Facing = face; strike = 0; Fx.Burst(transform.position + Vector3.up * .1f, 12, 1.6f, Palette.PathDark); }
            if (strike <= 0) body.Facing = face;
            vel = dash > 0 ? face * Mathf.Lerp(8, 13.5f, dash / .25f) : Vector3.Lerp(vel, want * Pace * (strike > 0 ? .5f : 1), 1 - Mathf.Exp(-16 * dt));
            var p = transform.position; World.I.Move(ref p, (vel + knock) * dt, .28f); p.y = Mathf.Max(0, World.I.Height(p.x, p.z)); transform.position = p; knock = Vector3.Lerp(knock, Vector3.zero, 1 - Mathf.Exp(-9 * dt));
            if (In.Lamp) ToggleLamp();
            if (In.Cycle && Forms.Count > 1) Wear((Form + 1) % Forms.Count);
            for (int i = 0; i < Forms.Count; i++) if (In.Num(i) && i != Form) Wear(i);
            Axe(); Wrath(); if (In.Swap && Arms.Count > 1 && !Flying && !busy) { int next = Arms[(Arms.IndexOf(Arm) + 1) % Arms.Count]; if (next == 4 && Planted) Call(); else Equip(next); }
            if (In.Attack) wants = .22f; wants -= dt; if (wants > 0 && wait <= 0 && dash <= 0) { wants = 0; if (Flying) back = true; else Strike(); }
            if (In.Might && Might >= 1 && dash <= 0 && !Flying && !busy) Unleash();
        }
        else vel = Vector3.zero;
        Animate(dt);
    }

    /// Works out which light is casting the shadow, and from that its direction, length and power.
    void Cast(float dt)
    {
        Vector3 me = transform.position, d; float len; var boss = Game.I.Boss;
        Vector3 fromLamp = me - lampPos; fromLamp.y = 0;
        if (LampOut && fromLamp.magnitude < LampRange)
        {
            Source = "LANTERN"; d = fromLamp.magnitude > .15f ? fromLamp.normalized : face;
            len = Mathf.Max(.9f, fromLamp.magnitude * Tall / (LampTop - Tall) * .8f);
        }
        else if (boss && !boss.Brain.Dark && (boss.transform.position - me).magnitude < 13 && Game.I.State != GameState.Scene)
        {
            Source = "NOON KING"; d = me - boss.transform.position; d.y = 0; len = .9f + d.magnitude * .35f; d.Normalize();
        }
        else { Source = "SUN"; d = Game.I.Sun.ShadowDir; len = Tall / Mathf.Tan(Game.I.Sun.Elevation * Mathf.Deg2Rad); }
        bool blind = boss && boss.Brain.Dark && Source == "SUN"; if (blind) { Source = "ALMOST NOTHING"; len = 1.3f; d = face; }
        len = Mathf.Clamp(len, .9f, 6.5f);
        float k = 1 - Mathf.Exp(-14 * dt);
        rawDir = Vector3.Slerp(rawDir, d, k); rawDir.y = 0; if (rawDir.sqrMagnitude < .01f) rawDir = d; rawDir.Normalize();
        rawLen = Mathf.Lerp(rawLen, len, k); Dir = rawDir; Length = rawLen;
        Power = Mathf.Clamp(2.4f / Mathf.Pow(rawLen, .85f), .5f, 2.4f) * (blind ? .35f : 1);
    }

    public bool Touches(Vector3 p, float radius, float slack = 0)
    {
        var d = p - transform.position; d.y = 0; if (Shade.Round > 0 && d.magnitude < Shade.Round + radius) return true; float along = Vector3.Dot(d, Dir);
        if (along < -radius * .5f || along > Reach + .25f + radius + slack) return false;
        return (d - Dir * along).magnitude < Wide + radius + slack;
    }

    void Strike()
    {
        wait = Shade.Cooldown * Held.Cooldown * Mathf.Pow(.9f, Quick); Sfx.Play("strike", .7f); combo = Time.time - comboAt < .75f + wait ? (combo + 1) % 3 : 0; comboAt = Time.time; bool last = combo == 2; body.Swing(combo, Held.Swing); strike = Mathf.Min(.34f, Held.Swing * .55f); body.Facing = Dir; if (Boss_ == null) knock += Dir * (last ? 3.4f : 1.9f); bool any = false; Vector3? spark = null;
        foreach (var e in Game.I.Enemies.ToArray())
            if (e && Touches(e.transform.position, e.Radius))
            {
                float dmg = Force(Held.Damage * (last ? 1.35f : .95f));
                e.Hurt(dmg, Dir * Shade.Knock * Held.Knock, Power * Mathf.Sqrt(Held.Damage)); any = true; spark ??= e.transform.position;
            }
        if (Arm == 4 && last) StartCoroutine(Shockwave(Aimed(12)));
        if (Arm == 4 && spark != null) { int n = 0; foreach (var e in Game.I.Enemies.ToArray()) if (e && n < 4 && !Touches(e.transform.position, e.Radius) && (e.transform.position - spark.Value).magnitude < 7.5f) { n++; Storm.Bolt(spark.Value + Vector3.up, e.transform.position + Vector3.up * .8f, .5f); e.Hurt(Force(1), Vector3.zero, .6f); } }
        foreach (var o in Game.I.Orbs.ToArray()) if (o && Touches(o.transform.position, .35f)) o.Pop();
        foreach (var l in Lost.Here.ToArray()) if (l && Game.I.State == GameState.Playing && Touches(l.transform.position, .5f)) l.Lift();
        for (int i = 0; i < 8; i++) Fx.Bit(transform.position + Dir * Random.Range(0, Reach) + Vector3.up * .1f, Palette.ShadeLight, 1.6f);
        if (any) { Fx.Shake = Mathf.Max(Fx.Shake, .1f + .08f * Power); Fx.Stop(.045f + .015f * Power); Heal(Shade.Heal + Thirst); }
    }

    float wants; static Enemy Boss_ => Game.I.Boss; float Force(float k) => Shade.Damage * k * Power * (1 + .22f * Darker + .15f * Edge) * (Body.Regal > 0 ? 1.25f : 1) * Random.Range(.9f, 1.1f);
    /// How full the weapon's power is, 0 to 1.
    public float Might { get; private set; } = 1;
    /// The power of the weapon in hand. Each one is different; none of them needs the shadow to point the right way.
    void Unleash()
    {
        Might = 0; if (Body.Regal > 0) { Hp = Mathf.Max(1, Hp - 5); Fx.Burst(transform.position + Vector3.up, 8, 2, Palette.ShadeLight, Palette.Rose); } wait = .5f; strike = .4f; var me = transform.position; Enemy near = null; float best = 12; foreach (var e in Game.I.Enemies) if (e) { float d = (e.transform.position - me).magnitude; if (d < best) { best = d; near = e; } }
        var aim = near ? near.transform.position - me : face; aim.y = 0; aim = aim.sqrMagnitude > .01f ? aim.normalized : face; body.Facing = aim; Hud.Float(me + Vector3.up * 2.2f, Held.Power, Held.Trail); Fx.Shake = Mathf.Max(Fx.Shake, .3f); float k = Mathf.Max(1, 1.3f / Power);
        void All(System.Func<Vector3, float, bool> hit, float mult, float push) { foreach (var e in Game.I.Enemies.ToArray()) if (e) { var d = e.transform.position - me; d.y = 0; if (hit(d, e.Radius)) e.Hurt(Force(mult * k), d.normalized * push, 1.6f); } foreach (var o in Game.I.Orbs.ToArray()) if (o) { var d = o.transform.position - me; d.y = 0; if (hit(d, .4f)) o.Pop(); } }
        bool Line(Vector3 d, float r, float len, float half) { float a = Vector3.Dot(d, aim); return a > -r && a < len + r && (d - aim * a).magnitude < half + r; }
        switch (Arm)
        {
            case 0: body.Swing(3, .55f); Sfx.Play("swing"); Storm.Ring(me, 3.6f, Held.Trail); All((d, r) => d.magnitude < 3.6f + r, 1.7f, 9); break;
            case 1: body.Swing(1, .3f); body.Rolling = 0; Sfx.Play("dash"); hurt = Mathf.Max(hurt, .001f); dash = .3f; face = aim; Storm.Beam(me + Vector3.up * .8f, me + aim * 5 + Vector3.up * .8f, Held.Trail, .1f); All((d, r) => Line(d, r, 5.2f, .8f), 1.9f, 2); break;
            case 2: body.Swing(2, .7f); Sfx.Play("slam"); Fx.Shake = .6f; Storm.Ring(me, 5, Held.Trail); Fx.Burst(me + Vector3.up * .2f, 30, 5, Palette.PathDark, Palette.Gold); All((d, r) => d.magnitude < 5 + r, 1.5f, 14); break;
            case 3: body.Swing(4, .5f); Sfx.Play("beam", .7f); Storm.Beam(me + Vector3.up * .9f, me + aim * 11 + Vector3.up * .9f, Palette.GoldLight, .22f); All((d, r) => Line(d, r, 11, .7f), 2.3f, 6); break;
            case 4: body.Act("cast", .9f); body.Armed = 1.2f; StartCoroutine(Tempest(k)); break;
            case 5: body.Swing(3, .7f); Sfx.Play("swing"); Storm.Ring(me, 4.4f, Held.Trail); Heal(25); All((d, r) => d.magnitude < 4.4f + r && Vector3.Dot(d.normalized, aim) > -.35f, 1.9f, 9); break;
        }
    }
    System.Collections.IEnumerator Tempest(float k)
    {
        Storm.Dark(1.6f); Sfx.Play("charge"); for (float t = 0; t < .35f; t += Time.deltaTime) yield return null; var top = transform.position + Vector3.up * 2.4f; Storm.Bolt(top + Vector3.up * 16, top, 1.4f); Sfx.Play("thunder"); Storm.Ring(transform.position, 4, Held.Trail);
        var all = Game.I.Enemies.FindAll(e => e && (e.transform.position - transform.position).magnitude < 16); for (int i = 0; i < Mathf.Min(16, Mathf.Max(all.Count, all.Count == 1 ? 3 : 0)); i++)
        {
            var e = all[i % all.Count]; if (!e || Game.I.State != GameState.Playing) continue; var at = e.transform.position; Storm.Bolt(at + new Vector3(Random.Range(-3f, 3), 17, Random.Range(-3f, 3)), at, 1.2f); Sfx.Play("thunder", .7f); Fx.Shake = Mathf.Max(Fx.Shake, .45f); Fx.Burst(at + Vector3.up * .3f, 16, 6, Held.Trail, Palette.GoldLight); e.Hurt(Force((e.Brain ? 1 : 2.4f) * k), Vector3.zero, 1.6f); for (float t = 0; t < .11f; t += Time.deltaTime) yield return null;
        }
    }

    void ToggleLamp()
    {
        LampOut = !LampOut; Sfx.Play("lamp");
        if (LampOut && Body.Regal >= 2 && lampBody.name != "star") { Destroy(lampBody.gameObject); lampBody = Body.Make(new GameObject("star"), "orb"); lampBody.name = "star"; lampBody.Lift = .9f; }
        if (LampOut) { lampPos = transform.position; lampBody.transform.position = lampPos; lampBody.Squash = new(1.4f, .6f); }
        Fx.Burst((LampOut ? lampPos : transform.position) + Vector3.up * .5f, 8, 2, Palette.Gold, Palette.GoldLight);
        lampBody.Visible = LampOut; body.HoldLamp(!LampOut);
    }

    public void TakeLamp() { if (LampOut) ToggleLamp(); }
    public Body Figure => body; /// Where he is heading, for those who aim ahead of him.
    public Vector3 Drift => vel;
    /// Stands up again where the story puts you.
    public void Revive(Vector3 at) { body.Revive(); transform.position = at; Hp = MaxHp; hurt = 1; dash = dashWait = wait = 0; knock = vel = Vector3.zero; face = Vector3.forward; body.Facing = face; TakeLamp(); }
    public void Look(Vector3 dir) { face = dir; body.Facing = dir; }

    public void Wear(int i) { Form = i; for (int k = 0; k < shades.Count; k++) shades[k].Visible = Forms.Count > i && ShadeForm.All[k] == Shade; Sfx.Play("click"); Fx.Burst(transform.position + Dir, 10, 2, Palette.ShadeLight); }
    public void Take(int arm) { if (!Arms.Contains(arm)) Arms.Add(arm); Game.I.Own(arm); Equip(arm); }
    public void Equip(int arm) { Arm = arm; body.Weapon = arm; Sfx.Play("click"); Hud.Float(transform.position + Vector3.up * 2, Held.Name, Palette.GoldLight); }
    float perfect;
    /// Dashing through a blow at the last moment: a breath of calm, and it shakes his guard.
    public void Perfect()
    {
        if (Time.unscaledTime < perfect) return; perfect = Time.unscaledTime + .6f; Fx.Stop(.09f); wait = 0; Heal(4); Sfx.Play("lamp"); Hud.Float(transform.position + Vector3.up * 2, "PERFECT", Palette.ShadeLight); Fx.Burst(transform.position + Vector3.up, 18, 4, Palette.ShadeLight, Palette.GoldLight); if (Game.I.Boss) Game.I.Boss.Brain.Shaken(11);
    }
    void OnDestroy() { if (World.I) World.I.Lamps.Remove(glow); foreach (var s in shades) if (s) Destroy(s.gameObject); if (lampBody) Destroy(lampBody.gameObject); }
    public void Learn(int id) { Forms.Add(ShadeForm.All[id]); Wear(Forms.Count - 1); }
    public void Heal(float h) { if (Hp <= 0) return; Hp = Mathf.Min(MaxHp, Hp + h); }

    public void Hurt(float dmg, Vector3 push)
    {
        if (Invulnerable || Game.I.State != GameState.Playing) return;
        dmg *= Mathf.Max(.4f, 1 - .11f * Plate) * (1 - Shade.Guard) * (Game.I.Boss ? Mathf.Max(.7f, 1 - .06f * Game.I.Falls) : 1); Hp -= dmg; hurt = .7f; knock = push; body.Hit(push, 1.6f); body.Flinch = 1; body.Flash(.15f, Palette.Rose); Fx.Shake = .35f; Fx.Stop(.07f); Sfx.Play("hurt");
        Hud.Float(transform.position + Vector3.up * 1.8f, Mathf.CeilToInt(dmg).ToString(), Palette.Rose); Fx.Burst(transform.position + Vector3.up * .8f, 10, 3, Palette.Rose, Palette.Cloak);
        if (Hp <= 0) { Hp = 0; body.Die(push); Game.I.Lose("The Hollows took your shadow."); }
    }

    public void Gain(int xp)
    {
        Xp += xp; if (Xp < NextXp || Hp <= 0) return;
        Xp -= NextXp; Level++; Heal(20); Game.I.LevelUp();
    }

    void Animate(float dt)
    {
        body.Speed = Mathf.Lerp(body.Speed, Mathf.Clamp01(vel.magnitude / 4.6f), 1 - Mathf.Exp(-12 * dt)); body.Lean = Mathf.Lerp(body.Lean, 0, 1 - Mathf.Exp(-18 * dt));
        body.Visible = Hp <= 0 || !(hurt > 0 && hurt < .55f && (int)(Time.time * 16) % 2 == 0);

        float punch = strike > 0 ? Mathf.Clamp01(strike / .22f) : 0; var s = shades[System.Array.IndexOf(ShadeForm.All, Shade)]; s.transform.position = transform.position;
        // Your own shadow copies you. A stolen one turns side-on to the light, so its shape can be read.
        if (Form == 0) s.Follow = body; else { s.Speed = body.Speed; s.Facing = Shade.Tex is "moth" or "raven" ? Dir : new Vector3(Dir.z, 0, -Dir.x); s.Strike = Mathf.Max(s.Strike, punch); }
        // Strong shadows are darker, and a strike lights the shadow up.
        var c = Color.Lerp(new Color(.05f, .03f, .1f), Palette.Void, Mathf.InverseLerp(.8f, 2.2f, Power)).A(Mathf.Lerp(.55f, .86f, Mathf.InverseLerp(.5f, 1.8f, Power)));
        s.Cast(transform.position, Dir, Reach + .25f + punch * .5f, (Form == 0 ? 1.15f : 1) * (1 + punch * .25f), Color.Lerp(c, Palette.ShadeLight.A(.95f), punch));

        glow.Pos = LampOut ? lampPos + new Vector3(0, .75f, 0) : transform.position + body.transform.rotation * new Vector3(-.2f, .8f, 0) + body.Facing * .35f;
        glow.Range = Mathf.Lerp(glow.Range, LampOut ? LampRange * 1.15f : 3, 1 - Mathf.Exp(-10 * dt)); glow.Col = Palette.Gold * (LampOut ? 1.8f : .7f);
    }
}
