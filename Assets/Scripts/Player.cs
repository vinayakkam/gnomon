using System.Collections.Generic;
using UnityEngine;

public class ShadeForm
{
    public string Name, Tex, Info; public float Damage, Width, Cooldown, Knock, Heal;
    public static readonly ShadeForm[] All =
    {
        new() { Name = "SELF", Tex = "gnomon", Info = "Your own shadow. Balanced.", Damage = 10, Width = .62f, Cooldown = .42f, Knock = 5 },
        new() { Name = "HOUND", Tex = "hound", Info = "Bites twice as fast.", Damage = 6.5f, Width = .55f, Cooldown = .2f, Knock = 2 },
        new() { Name = "MOTH", Tex = "moth", Info = "Wide, and heals you a little.", Damage = 7.5f, Width = 1, Cooldown = .5f, Knock = 4, Heal = 2 },
        new() { Name = "STAG", Tex = "stag", Info = "Slow, heavy, throws them back.", Damage = 18, Width = .85f, Cooldown = .8f, Knock = 13 },
    };
}

/// The Gnomon: walks, dashes, places the lantern, and strikes with the shadow.
public class Player : MonoBehaviour
{
    const float Tall = 1.35f, LampTop = 2.1f;
    public float Hp = 100, MaxHp = 100; public int Level = 1, Xp;
    public int NextXp => 14 + 10 * Level;
    public int Taller, Darker, Brighter, Edge, Plate, Spring, Swift;
    public readonly List<ShadeForm> Forms = new() { ShadeForm.All[0] }; public int Form;
    public ShadeForm Shade => Forms[Form];

    public Vector3 Dir { get; private set; } = Vector3.forward;
    public float Length { get; private set; } = 2;
    public float Power { get; private set; } = 1;
    public string Source { get; private set; } = "SUN";
    public bool LampOut { get; private set; }
    public float LampRange => 5.5f + Brighter * 1.5f;
    public float Reach => Length * (1 + .18f * Taller);
    public bool Invulnerable => dash > 0 || hurt > 0;

    Body body, lampBody; readonly List<Body> shades = new(); readonly Lamp glow = new() { Range = 0 };
    Vector3 face = Vector3.back, vel, knock; float dash, dashWait, wait, hurt, strike, rawLen = 2; Vector3 rawDir = Vector3.forward;
    Vector3 lampPos;

    void Awake()
    {
        body = Body.Make(gameObject, "gnomon"); body.Step = () => { Sfx.Play("step", .35f, .15f); for (int i = 0; i < 2; i++) Fx.Bit(transform.position + Vector3.up * .05f, Palette.PathDark, .8f, .04f); };
        foreach (var f in ShadeForm.All) { var s = Body.Make(new GameObject("Shadow of " + f.Name), f.Tex, true); s.Visible = f == Shade; shades.Add(s); }
        lampBody = Body.Make(new GameObject("Lantern"), "lantern"); lampBody.Visible = false;
        glow.Col = Palette.Gold * .7f; glow.Flicker = .06f; World.I.Lamps.Add(glow);
    }

    void Update()
    {
        float dt = Time.deltaTime; var g = Game.I;
        dash -= dt; dashWait -= dt; wait -= dt; hurt -= dt; strike -= dt;
        Cast(dt);
        if (g.State == GameState.Playing && !Fx.Stopped)
        {
            var want = In.Walk(g.Yaw);
            if (want.sqrMagnitude > .02f) face = want.normalized;
            if (In.Dash && dashWait <= 0) { dash = .17f; dashWait = .6f - .14f * Spring; knock = Vector3.zero; Sfx.Play("dash"); body.Squash = new(1.08f, .88f); Fx.Burst(transform.position + Vector3.up * .1f, 8, 1.6f, Palette.PathDark); }
            if (strike <= 0) body.Facing = face;
            vel = dash > 0 ? face * 15 : Vector3.Lerp(vel, want * (4.6f + .7f * Swift), 1 - Mathf.Exp(-16 * dt));
            var p = transform.position; World.I.Move(ref p, (vel + knock) * dt, .28f); p.y = Mathf.Max(0, World.I.Height(p.x, p.z)); transform.position = p; knock = Vector3.Lerp(knock, Vector3.zero, 1 - Mathf.Exp(-9 * dt));
            if (In.Lamp) ToggleLamp();
            if (In.Cycle && Forms.Count > 1) Wear((Form + 1) % Forms.Count);
            for (int i = 0; i < Forms.Count; i++) if (In.Num(i) && i != Form) Wear(i);
            if (In.Attack && wait <= 0) Strike();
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
        else if (boss && (boss.transform.position - me).magnitude < 13 && Game.I.State != GameState.Scene)
        {
            Source = "NOON KING"; d = me - boss.transform.position; d.y = 0; len = .9f + d.magnitude * .35f; d.Normalize();
        }
        else { Source = "SUN"; d = Game.I.Sun.ShadowDir; len = Tall / Mathf.Tan(Game.I.Sun.Elevation * Mathf.Deg2Rad); }
        len = Mathf.Clamp(len, .9f, 6.5f);
        float k = 1 - Mathf.Exp(-14 * dt);
        rawDir = Vector3.Slerp(rawDir, d, k); rawDir.y = 0; if (rawDir.sqrMagnitude < .01f) rawDir = d; rawDir.Normalize();
        rawLen = Mathf.Lerp(rawLen, len, k); Dir = rawDir; Length = rawLen;
        Power = Mathf.Clamp(2.4f / Mathf.Pow(rawLen, .85f), .5f, 2.4f);
    }

    public bool Touches(Vector3 p, float radius, float slack = 0)
    {
        var d = p - transform.position; d.y = 0; float along = Vector3.Dot(d, Dir);
        if (along < -radius * .5f || along > Reach + .25f + radius + slack) return false;
        return (d - Dir * along).magnitude < Shade.Width + radius + slack;
    }

    void Strike()
    {
        wait = Shade.Cooldown; Sfx.Play("strike", .7f); body.Strike = 1; strike = .22f; body.Facing = Dir; bool any = false;
        foreach (var e in Game.I.Enemies.ToArray())
            if (e && Touches(e.transform.position, e.Radius))
            {
                float dmg = Shade.Damage * Power * (1 + .22f * Darker + .15f * Edge) * Random.Range(.9f, 1.1f);
                e.Hurt(dmg, Dir * Shade.Knock, Power); any = true;
            }
        foreach (var o in Game.I.Orbs.ToArray()) if (o && Touches(o.transform.position, .35f)) o.Pop();
        foreach (var l in Lost.Here.ToArray()) if (l && Game.I.State == GameState.Playing && Touches(l.transform.position, .5f)) l.Lift();
        for (int i = 0; i < 8; i++) Fx.Bit(transform.position + Dir * Random.Range(0, Reach) + Vector3.up * .1f, Palette.ShadeLight, 1.6f);
        if (any) { Fx.Shake = Mathf.Max(Fx.Shake, .1f + .08f * Power); Fx.Stop(.045f + .015f * Power); if (Shade.Heal > 0) Heal(Shade.Heal); }
    }

    void ToggleLamp()
    {
        LampOut = !LampOut; Sfx.Play("lamp");
        if (LampOut) { lampPos = transform.position; lampBody.transform.position = lampPos; lampBody.Squash = new(1.4f, .6f); }
        Fx.Burst((LampOut ? lampPos : transform.position) + Vector3.up * .5f, 8, 2, Palette.Gold, Palette.GoldLight);
        lampBody.Visible = LampOut; body.HoldLamp(!LampOut);
    }

    public void TakeLamp() { if (LampOut) ToggleLamp(); }
    public Body Figure => body;
    /// Stands up again where the story puts you.
    public void Revive(Vector3 at) { body.Revive(); transform.position = at; Hp = MaxHp; hurt = 1; dash = dashWait = wait = 0; knock = vel = Vector3.zero; face = Vector3.forward; body.Facing = face; TakeLamp(); }
    public void Look(Vector3 dir) { face = dir; body.Facing = dir; }

    public void Wear(int i) { Form = i; for (int k = 0; k < shades.Count; k++) shades[k].Visible = Forms.Count > i && ShadeForm.All[k] == Shade; Sfx.Play("click"); Fx.Burst(transform.position + Dir, 10, 2, Palette.ShadeLight); }
    public void Learn(int id) { Forms.Add(ShadeForm.All[id]); Wear(Forms.Count - 1); }
    public void Heal(float h) { if (Hp <= 0) return; Hp = Mathf.Min(MaxHp, Hp + h); }

    public void Hurt(float dmg, Vector3 push)
    {
        if (Invulnerable || Game.I.State != GameState.Playing) return;
        dmg *= 1 - .13f * Plate; Hp -= dmg; hurt = .7f; knock = push; body.Hit(push, 1.1f); body.Flash(.15f, Palette.Rose); Fx.Shake = .35f; Fx.Stop(.07f); Sfx.Play("hurt");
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
        body.Speed = Mathf.Lerp(body.Speed, Mathf.Clamp01(vel.magnitude / 4.6f), 1 - Mathf.Exp(-12 * dt)); body.Lean = Mathf.Lerp(body.Lean, dash > 0 ? 28 : 0, 1 - Mathf.Exp(-18 * dt));
        body.Visible = Hp <= 0 || !(hurt > 0 && hurt < .55f && (int)(Time.time * 16) % 2 == 0);

        float punch = strike > 0 ? Mathf.Clamp01(strike / .22f) : 0; var s = shades[System.Array.IndexOf(ShadeForm.All, Shade)]; s.transform.position = transform.position;
        // Your own shadow copies you. A stolen one turns side-on to the light, so its shape can be read.
        if (Form == 0) s.Follow = body; else { s.Speed = body.Speed; s.Facing = Shade.Tex == "moth" ? Dir : new Vector3(Dir.z, 0, -Dir.x); s.Strike = Mathf.Max(s.Strike, punch); }
        // Strong shadows are darker, and a strike lights the shadow up.
        var c = Color.Lerp(new Color(.05f, .03f, .1f), Palette.Void, Mathf.InverseLerp(.8f, 2.2f, Power)).A(Mathf.Lerp(.55f, .86f, Mathf.InverseLerp(.5f, 1.8f, Power)));
        s.Cast(transform.position, Dir, Reach + .25f + punch * .5f, (Form == 0 ? 1.15f : 1) * (1 + punch * .25f), Color.Lerp(c, Palette.ShadeLight.A(.95f), punch));

        glow.Pos = LampOut ? lampPos + new Vector3(0, .75f, 0) : transform.position + body.transform.rotation * new Vector3(-.2f, .8f, 0) + body.Facing * .35f;
        glow.Range = Mathf.Lerp(glow.Range, LampOut ? LampRange * 1.15f : 3, 1 - Mathf.Exp(-10 * dt)); glow.Col = Palette.Gold * (LampOut ? 1.8f : .7f);
    }
}
