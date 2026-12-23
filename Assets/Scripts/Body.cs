using System.Collections.Generic;
using UnityEngine;

/// A jointed 3D figure that walks, floats, flaps and strikes. Also used, flattened, as the player's shadow.
public partial class Body : MonoBehaviour
{
    public Vector2 Squash = Vector2.one; public float Lift, Shake, Speed, Lean, Strike, Windup; public Vector3 Facing = Vector3.back; public bool Chatty = true;
    public float Height { get; private set; } = 1.8f;
    readonly Dictionary<string, Transform> j = new(); readonly List<Material> mats = new(); readonly Dictionary<string, Material> own = new(); readonly List<GameObject> glowing = new();
    Transform root; string kind; bool shade; float phase, yaw = 180, flash; public Body Follow; public System.Action Step; Color flashCol; Color tint = new(1, 1, 1, 1); readonly List<Color> baseTint = new(); readonly List<float> baseGlow = new(); float size = 1;
    /// 0 the Wanderer, 1 the Huntress, 2 the Sentinel. And which weapon is in the fist.
    public static int Hero; public int Weapon;
    /// Rolling runs from 1 to 0 during a dodge; Flinch from 1 to 0 after a blow; Armed keeps the weapon out for so many seconds.
    public float Rolling, Flinch, Armed; int style; float swing = .42f, idle; Ribbon ribbon;
    /// Starts a blow. 0 slash, 1 backhand, 2 overhead, 3 full turn, 4 thrust. Heavy weapons and spears swap some of them.
    public void Swing(int which, float seconds) { style = which > 2 ? which : Weapon switch { 2 => which == 1 ? 3 : 2, 3 => which == 2 ? 3 : 4, 4 => which == 0 ? 2 : which == 1 ? 1 : 3, 5 => which == 2 ? 3 : which, _ => which }; swing = seconds; Strike = 1; swinging = false; drawn = 1.4f; }
    public void Discard() { foreach (var r in root.GetComponentsInChildren<Renderer>()) r.enabled = false; Destroy(root.gameObject); if (ribbon) Destroy(ribbon.gameObject); Destroy(this); }
    /// The weapon is somewhere else just now.
    public bool Away;
    public Transform Joint(string n) => j.TryGetValue(n, out var t) ? t : null;
    /// A loose copy of everything that hangs on one joint, for armour that is not being worn yet.
    public GameObject Piece(string n, string only = null) { var g = new GameObject("plate " + n); foreach (Transform t in j[n]) if (t.GetComponent<MeshRenderer>() && (only == null || t.name == only)) Instantiate(t.gameObject, g.transform, false); g.transform.localScale = j[n].lossyScale; return g; }
    /// Makes a figure bigger or smaller than its kind usually is.
    public void Grow(float k) { size *= k; Height *= k; }

    public static Body Make(GameObject on, string kind, bool shade = false)
    {
        var b = on.AddComponent<Body>(); b.kind = kind; b.shade = shade; b.root = new GameObject(kind).transform; b.root.SetParent(on.transform, false); b.phase = Random.value * 6;
        b.Sculpt();
        b.Height *= b.size; foreach (var m in b.mats) { b.baseTint.Add(m.GetColor("_Tint")); b.baseGlow.Add(shade ? 0 : m.GetFloat("_Glow")); }
        return b;
    }

    // ---------- helpers ----------
    static Vector3 V(float x, float y, float z) => new(x, y, z);
    Transform J(string name, Transform parent, Vector3 at) { var o = new GameObject(name).transform; o.SetParent(parent, false); o.localPosition = at; j[name] = o; return o; }
    Material M(string tex, Color c, float scale = 1, float spec = .03f, float gloss = 14, float metal = 0, float glow = 0)
    {
        string k = tex + c + metal + glow; if (own.TryGetValue(k, out var m)) return m;
        m = shade ? Art.Shade(tex, scale) : Art.Surf(tex, c, scale, spec, gloss, metal, glow); mats.Add(m); return own[k] = m;
    }

    // ---------- being alive ----------
    public void Flash(float s = .12f, Color? c = null) { flash = s; flashCol = c ?? Palette.GoldLight; }
    public Color Tint { set { if (value == tint) return; tint = value; for (int i = 0; i < mats.Count; i++) mats[i].SetColor("_Tint", baseTint[i] * value); } }
    public float Glow { set { for (int i = 0; i < mats.Count; i++) mats[i].SetFloat("_Glow", baseGlow[i] + value); } }
    public bool CastsShadow { set { foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true)) r.shadowCastingMode = value ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; } }
    public bool Visible { set => root.gameObject.SetActive(value); }
    /// A ruler carries no lantern: the light is in the armour.
    public void HoldLamp(bool on) { if (kind == "gnomon" && Regal >= 2) on = false; if (j.TryGetValue("lamp", out var l)) l.gameObject.SetActive(on); }
    /// For the shadow only: which way it falls, how long it is and how wide.
    public void Cast(Vector3 feet, Vector3 dir, float length, float width, Color c) { foreach (var m in mats) { m.SetVector("_Base", new(feet.x, feet.y, feet.z, width)); m.SetVector("_Cast", new(dir.x, 0, dir.z, length / Height)); m.SetColor("_Tint", c); } }

    // A spring that overshoots a little and settles: this is what gives cloaks, tails and flinches their weight.
    class Spring { public float x, v; public float To(float goal, float stiff, float damp, float dt) { for (int i = 0; i < 2; i++) { v += ((goal - x) * stiff - v * damp) * dt * .5f; x += v * dt * .5f; } return x; } }
    readonly Dictionary<string, Spring> springs = new(); Spring Sp(string n) => springs.TryGetValue(n, out var q) ? q : springs[n] = new Spring();
    float clock, turn, gait, dead = -1, talk; bool hitSide, swinging; Vector3 last, vel, lean; bool placed; int planted;

    void Rot(string n, float x, float y = 0, float z = 0) { if (j.TryGetValue(n, out var t)) t.localRotation = Quaternion.Euler(x, y, z); }
    static float Ease(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
    /// Reads a value off a list of (time, value) poses, easing between them.
    static float Key(float t, params (float t, float v)[] k) { if (t <= k[0].t) return k[0].v; for (int i = 1; i < k.Length; i++) if (t < k[i].t) return Mathf.Lerp(k[i - 1].v, k[i].v, Ease((t - k[i - 1].t) / (k[i].t - k[i - 1].t))); return k[^1].v; }

    /// Bends a two-part leg so that its foot reaches the target. bend: 1 = knee forward, -1 = backward.
    void Leg(string e, float a, float b, Vector3 t, float bend, float pitch)
    {
        float d = Mathf.Clamp(new Vector2(t.y, t.z).magnitude, (a + b) * .3f, (a + b) * .998f), al = Mathf.Acos(Mathf.Clamp((a * a + d * d - b * b) / (2 * a * d), -1, 1)) * Mathf.Rad2Deg, kn = 180 - Mathf.Acos(Mathf.Clamp((a * a + b * b - d * d) / (2 * a * b), -1, 1)) * Mathf.Rad2Deg;
        float th = -(Mathf.Atan2(t.z, -t.y) * Mathf.Rad2Deg + bend * al), sh = bend * kn; Rot("leg" + e, th, 0, Mathf.Atan2(t.x, -t.y) * Mathf.Rad2Deg); Rot("shin" + e, sh); Rot("foot" + e, pitch - th - sh);
    }
    /// Where a foot is in its stride. While it is down it moves back exactly as fast as the body moves on, so it never slides.
    static (float z, float y, float pitch) Stride(float p, float duty, float len, float lift)
    {
        p = Mathf.Repeat(p, 1); float half = duty * len / 2; if (p < duty) { float s = p / duty; return (Mathf.Lerp(half, -half, s), Mathf.Max(0, s - .72f) * .22f, s < .2f ? Mathf.Lerp(-20, 0, s * 5) : s > .7f ? Mathf.Lerp(0, 38, (s - .7f) / .3f) : 0); }
        float q = (p - duty) / (1 - duty); return (Mathf.Lerp(-half, half, Ease(q)), Mathf.Sin(Mathf.Pow(q, .8f) * Mathf.PI) * lift + .06f * (1 - q), Mathf.Lerp(48, -20, Ease(q)));
    }

    /// Knocks the figure away from a blow.
    public void Hit(Vector3 dir, float power) { var l = Quaternion.Euler(0, -yaw, 0) * dir.normalized; Sp("hitX").v += l.z * 260 * power; Sp("hitZ").v -= l.x * 260 * power; Sp("hitHead").v -= l.z * 420 * power; }
    /// Falls down, dissolves, and removes itself.
    public void Die(Vector3 dir) { if (dead >= 0) return; dead = 0; Lift = 0; var l = Quaternion.Euler(0, -yaw, 0) * dir; hitSide = l.x < 0; Hit(dir, .8f); Tint = new Color(1, 1, 1, 1); Glow = 0; }
    public bool Dying => dead >= 0;
    public void Revive() { dead = -1; root.localPosition = Vector3.zero; foreach (var m in mats) if (!shade) m.SetFloat("_Dissolve", 0); }

    void LateUpdate()
    {
        if (Follow) { Copy(Follow); return; }
        var g = Game.I ? Game.I.State : GameState.Playing; float dt = dead >= 0 || g == GameState.Talking ? Mathf.Min(.05f, Time.unscaledDeltaTime) : Fx.Stopped ? 0 : Mathf.Min(.05f, Time.deltaTime); clock += dt; float T = clock + phaseSeed;
        flash -= Time.unscaledDeltaTime; if (!shade) foreach (var m in mats) m.SetColor("_Flash", flashCol.A(flash > 0 ? .55f * flashCol.a : 0)); if (dt <= 0) return;
        Squash = Vector2.Lerp(Squash, Vector2.one, 1 - Mathf.Exp(-14 * dt)); if (Strike > .98f && !swinging) { swinging = true; hitSide = !hitSide; } Strike = Mathf.MoveTowards(Strike, 0, dt / SwingTime); if (Strike < .6f) swinging = false;

        // How is the body really moving? Everything below follows from this.
        var pos = transform.position; if (!placed) { last = pos; placed = true; } var now = Vector3.ClampMagnitude((pos - last) / dt, 14); now.y = 0; last = pos; var old = vel; vel = Vector3.Lerp(vel, now, 1 - Mathf.Exp(-16 * dt)); lean = Vector3.Lerp(lean, Vector3.ClampMagnitude((vel - old) / dt, 30), 1 - Mathf.Exp(-9 * dt));
        if (Facing.sqrMagnitude > .01f && dead < 0) yaw = Mathf.SmoothDampAngle(yaw, Mathf.Atan2(Facing.x, Facing.z) * Mathf.Rad2Deg, ref turn, kind == "king" ? .16f : .075f, 1400, dt);
        var inv = Quaternion.Euler(0, -yaw, 0); Vector3 lv = inv * vel / size, la = inv * lean; float v = Mathf.Min(6.5f, lv.magnitude), run = Mathf.InverseLerp(1.2f, 4.2f, v); seat = Mathf.MoveTowards(seat, OnChair ? 1 : 0, dt / Mathf.Max(.02f, SitTime)); gait = Mathf.MoveTowards(gait, v > .25f && !OnChair ? 1 : 0, dt * 6);
        float hx = Sp("hitX").To(0, 190, 15, dt), hz = Sp("hitZ").To(0, 190, 15, dt), hh = Sp("hitHead").To(0, 150, 11, dt), pitch = Lean + hx * .5f + Mathf.Clamp(la.z * .5f, -9, 11), bank = hz * .5f - Mathf.Clamp(la.x * .55f + turn * .006f * v, -13, 13), sink = 0;
        if (dead >= 0) Fall(dt, ref pitch, ref bank, ref sink);
        Rolling = Mathf.MoveTowards(Rolling, 0, dt / .4f); Flinch = Mathf.MoveTowards(Flinch, 0, dt / .45f); float spin = kind == "gnomon" && Strike > 0 && style == 3 ? Key(1 - Strike, (0, -30), (.14f, -62), (.62f, 340), (.8f, 366), (1, 360)) : 0;
        root.localPosition = V(Mathf.Sin(T * 60) * Shake * .012f, Lift - sink, 0); root.localRotation = Quaternion.Euler(pitch * .5f, yaw + spin, bank);
        // A roll turns the whole body over a point at belt height, so that the back meets the ground and the feet come round again.
        if (Rolling > 0) { float k = 1 - Rolling, turnOver = Ease(k * 1.08f) * 360; var q = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(turnOver, 0, 0); float tuck = Mathf.Sin(k * Mathf.PI); var pivot = V(0, Mathf.Lerp(.95f, .62f, tuck), 0) * size; root.localRotation = q; root.localPosition = V(0, Mathf.Lerp(.95f, .52f, tuck) * size, 0) - q * pivot; } root.localScale = V(Squash.x, Squash.y, Squash.x) * size;
        switch (kind)
        {
            case "gnomon": case "vesper": case "pip": case "king": case "smith": case "farmer": case "weaver": case "miller": case "father": case "knight": Walker(T, dt, v, run, lv, pitch, hx, hh, g); break;
            case "hound": case "stag": case "bear": Runner(T, dt, v, lv, hx, hh); break;
            case "wisp": Drifter(T, dt, lv, la, hx, hh); break;
            case "moth": case "raven": Flyer(T, dt, v, la, hx); break;
            case "hour": root.localRotation = Quaternion.Euler(0, T * 90, 0); break; case "heart": root.localRotation = Quaternion.Euler(0, T * 60, 12); break;
        }
    }
    float SwingTime => kind switch { "king" => .8f, "gnomon" => swing, "wisp" => .5f, _ => .45f }; readonly float phaseSeed = Random.value * 20;

    void Walker(float T, float dt, float v, float run, Vector3 lv, float pitch, float hx, float hh, GameState g)
    {
        float len = Mathf.Lerp(1.15f, 2.5f, Mathf.InverseLerp(.4f, 5, v)), duty = Mathf.Lerp(.62f, .4f, run), lift = Mathf.Lerp(.11f, .3f, run); phase = Mathf.Repeat(phase + v * dt / len, 1); bool dash = Lean > 14; float breathe = Mathf.Sin(T * 1.8f), sway = Mathf.Sin(T * .7f) * (1 - gait), c = Mathf.Cos(phase * Mathf.PI * 2), s = Mathf.Sin(phase * Mathf.PI * 2);
        float at = 1 - Strike; bool hit = Strike > 0; float side = hitSide ? 1 : -1; bool crook = kind == "vesper";
        // Attack: coil back, whip through, carry past the target, recover.
        bool me = kind == "gnomon"; if (me) hitSide = style != 1; float ball = Mathf.Sin(Mathf.Clamp01(1 - Rolling) * Mathf.PI) * (Rolling > 0 ? 1 : 0), side2 = style == 1 ? -1 : 1;
        float twist = hit ? me ? style switch { 2 => Key(at, (0, 6), (.2f, 22), (.42f, -16), (.62f, -12), (1, 0)), 4 => Key(at, (0, 20), (.2f, 52), (.38f, -34), (.62f, -30), (1, 0)), 3 => Key(at, (0, 20), (.14f, 34), (.6f, -26), (1, 0)), _ => Key(at, (0, 18), (.18f, 56), (.42f, -58), (.62f, -52), (1, 0)) * side2 } : Key(at, (0, -20), (.1f, -42), (.32f, 46), (.55f, 38), (1, 0)) * side : 0, bow = hit ? me && style != 2 ? Key(at, (0, 0), (.18f, -5), (.4f, 14), (.62f, 11), (1, 0)) : Key(at, (0, -6), (.2f, -20), (.4f, 34), (.62f, 27), (1, 0)) : 0, arm = hit ? Key(at, (0, -60), (.1f, -150), (.3f, -34), (.48f, 18), (1, 0)) : 0, step = hit ? Key(at, (0, 0), (.28f, 1), (.6f, .9f), (1, 0)) : 0;
        twist -= Windup * 38; bow -= Windup * 13;
        float over = Posed(dt), sat = Ease(seat), ground = move == "sitting" ? over : 0, drop = pose[11] * over + .035f + sat * .395f + gait * Mathf.Lerp(.02f, .075f, run) + step * .07f + Windup * .07f + (dash ? .18f : 0) + ball * .3f + Flinch * .09f + (hit && me && style == 2 ? Key(at, (0, 0), (.2f, -.03f), (.42f, .15f), (.7f, .12f), (1, 0)) : 0) + Sp("land").To(0, 160, 16, dt), bounce = gait * Mathf.Cos(phase * Mathf.PI * 4 + Mathf.Lerp(2.6f, .5f, run)) * Mathf.Lerp(.018f, -.045f, run); float hipY = .93f - drop + bounce - breathe * .004f, hipX = gait * s * .025f + sway * .022f;
        j["hips"].localPosition = V(hipX, hipY, 0); Rot("hips", 0, gait * -c * Mathf.Lerp(6, 11, run) + twist * .3f, gait * s * 3 + sway * 2);
        var dir = v > .1f ? lv / Mathf.Max(lv.magnitude, .01f) : Vector3.forward; int down = 0;
        foreach (int f in new[] { -1, 1 })
        {
            string e = f < 0 ? "L" : "R"; var (z, y, fp) = Stride(phase + (f > 0 ? .5f : 0), duty, len, lift); if (Mathf.Repeat(phase + (f > 0 ? .5f : 0), 1) < duty) down |= f < 0 ? 1 : 2; bool front = f == (hitSide ? 1 : -1); float rest = (front ? .05f : -.05f) + step * (front ? .34f : -.3f) + Windup * (f < 0 ? .2f : -.2f), pz = Mathf.Lerp(rest, z * dir.z, gait), px = Mathf.Lerp(f * .035f, z * dir.x, gait), py = y * gait; if (dash) { pz = f < 0 ? .42f : -.52f; py = f < 0 ? .16f : .2f; fp = f < 0 ? -10 : 50; }
            if (ball > .05f) { pz = Mathf.Lerp(pz, .3f, ball); py = Mathf.Lerp(py, .34f, ball); } if (Flinch > 0) pz -= Flinch * (f < 0 ? .3f : -.08f);
            pz = Mathf.Lerp(Mathf.Lerp(pz, .43f, sat), .56f, ground); px = Mathf.Lerp(px, f * .1f, Mathf.Max(sat, ground));
            Leg(e, .42f, .42f, V(px - hipX, .055f + py - (hipY - .04f), pz), 1, fp * gait + (step > .2f && !front ? step * 22 : 0));
        }
        if ((down & ~planted) != 0 && gait > .8f && v > 1) { Step?.Invoke(); if (kind == "king") { Fx.Shake = Mathf.Max(Fx.Shake, .07f); Sfx.Play("stomp", .5f); } } planted = down;
        float up = Sp("spine").To(hx * .6f + bow + gait * Mathf.Lerp(2, 9, run), 260, 24, dt), look = Mathf.Sin(T * .45f) * 13 * (1 - gait); Rot("chest", up + breathe * 1.1f, gait * c * Mathf.Lerp(8, 17, run) + twist * .75f, -gait * s * 2.5f - sway * 2.5f); up += ball * 40 - Flinch * 16; Rot("head", -up * .7f + ball * 46 + hh * .35f + breathe * .5f, look - twist * .8f - gait * c * 7, 0);
        // Arms: opposite to the legs, elbows bend more in a run and lag behind the shoulders.
        talk = Mathf.MoveTowards(talk, g == GameState.Talking && kind is "vesper" or "pip" && Chatty ? 1 : 0, dt * 3); float reach = gait * Mathf.Lerp(20, 44, run), aL = Sp("aL").To(c * reach, 200, 20, dt), aR = Sp("aR").To(-c * reach, 200, 20, dt), bent = -14 - gait * Mathf.Lerp(8, 62, run), open = 7 + breathe * 1.2f;
        if (kind == "gnomon" && HasLamp) { Rot("armL", -16 + aL * .35f - bow * .5f, 0, -open - 4); Rot("foreL", -52 + aL * .2f); } else Rot("armL", aL + (dash ? 62 : 0) - talk * (34 + Mathf.Sin(T * 2.7f) * 14) - Windup * 118, talk * 20, -open - (dash ? 14 : 0) - Windup * 16 - talk * 8);
        if (!(kind == "gnomon" && HasLamp)) Rot("foreL", bent + aL * .35f - talk * (38 + Mathf.Sin(T * 3.4f + 1) * 20));
        if (crook) { Rot("armR", -32 + aR * .3f, 0, open); Rot("foreR", -58); } else { Rot("armR", aR * (hit ? .2f : 1) + arm + (dash ? 62 : 0) - Windup * 142, hit ? -twist * .5f : 0, open + (dash ? 14 : 0) + Windup * 16 + (hit ? Key(at, (0, 20), (.12f, 34), (.32f, -28), (.55f, -20), (1, 0)) : 0)); Rot("foreR", hit ? Key(at, (0, -60), (.12f, -78), (.3f, -8), (.55f, -14), (1, bent)) : bent + aR * .35f - Windup * 26); }
        if (me && hit)
        {
            // The arm leads, the elbow straightens at the moment of contact, and the wrist carries the weapon past it.
            float ax, ay, az, el; if (style == 2) { ax = Key(at, (0, -110), (.2f, -205), (.42f, -46), (.62f, -30), (1, 0)); ay = 0; az = Key(at, (0, 14), (.2f, 4), (.42f, -10), (1, 7)); el = Key(at, (0, -50), (.2f, -84), (.4f, -6), (.62f, -14), (1, bent)); }
            else if (style == 4) { ax = Key(at, (0, -20), (.2f, 38), (.38f, -88), (.62f, -84), (1, 0)); ay = Key(at, (0, 0), (.38f, 24), (.62f, 22), (1, 0)); az = 6; el = Key(at, (0, -60), (.2f, -122), (.38f, -4), (.62f, -8), (1, bent)); }
            else { ax = Key(at, (0, -50), (.18f, -78), (.42f, -80), (.62f, -62), (1, 0)); ay = Key(at, (0, 20), (.18f, 62), (.42f, -44), (.62f, -58), (1, 0)) * side2; az = Key(at, (0, 12), (.18f, 20), (.42f, 4), (1, 7)); el = Key(at, (0, -50), (.18f, -72), (.4f, -10), (.62f, -26), (1, bent)); if (style == 3) { ay = Key(at, (0, 30), (.14f, 52), (.6f, 30), (1, 0)); el = -8; } }
            Rot("armR", ax, ay, az); Rot("foreR", el); wrist = style == 2 ? Key(at, (0, 10), (.2f, -20), (.42f, 78), (.62f, 70), (1, 34)) : Mathf.Lerp(34, -(ax + el), Key(at, (0, .3f), (.18f, 1), (.7f, 1), (1, 0)));
            // Two hands on the heavy ones.
            if (Weapon is 2 or 4 or 5) { Rot("armL", ax * .92f, ay * .6f + 26, -az * .3f); Rot("foreL", el - 22); } else if (!HasLamp) { Rot("armL", Key(at, (0, -20), (.2f, -50), (.42f, 46), (.65f, 40), (1, 0)), 0, -open - 12); Rot("foreL", -40); }
        }
        if (ball > .05f) foreach (int f in new[] { -1, 1 }) { string e = f < 0 ? "L" : "R"; Mix("arm" + e, ball, -64, 0, f * 4); Mix("fore" + e, ball, -96); }
        if (Flinch > 0 && !hit) { float k = Ease(Flinch); Mix("armR", k * .7f, 24, 0, 46); Mix("armL", k * .7f, 18, 0, -52); Mix("foreR", k * .7f, -46); }
        // Standing still for a while, he looks about, weighs the weapon in his hand and rolls a shoulder.
        idle = me && v < .1f && !hit && move == null && Windup <= 0 ? idle + dt : 0; if (idle > 4) { float q = Mathf.Repeat(idle - 4, 9), k = Mathf.Clamp01(Mathf.Min(q, 2.6f - q) * 2.4f); if (k > 0) { Mix("armR", k, -34 + Mathf.Sin(q * 5) * 5, -8, 10); Mix("foreR", k, -78 + Mathf.Sin(q * 5 + 1) * 9); Mix("head", k, 17, 16); } float r = Mathf.Repeat(idle - 8.5f, 9), k2 = Mathf.Clamp01(Mathf.Min(r, 2 - r) * 2.4f); if (k2 > 0 && idle > 8.5f) { Mix("chest", k2, -5, Mathf.Sin(r * 3.2f) * 11, Mathf.Sin(r * 3.2f) * 5); Mix("head", k2, -9, -Mathf.Sin(r * 3.2f) * 24, 0); } }
        Draw(dt, hit, at); if (me && !shade) Trail(hit, at);
        // Everything loose swings after the body.
        Rot("cloak", Sp("ck").To(5 + v * 6.5f + Mathf.Sin(T * 5.5f) * v * .9f + (dash ? 34 : 0) - up * .6f, 70, 8, dt), Sp("cy").To(-twist * .5f - turn * .03f, 60, 7, dt), Sp("cz").To(gait * s * 5, 60, 7, dt)); Rot("skirt", Sp("sk").To(v * 2.2f - up * .3f, 90, 9, dt), Sp("sy").To(gait * -c * 8 - turn * .02f, 80, 8, dt), 0);
        if (j.TryGetValue("lamp", out var lamp)) lamp.rotation = Quaternion.Euler(Sp("lx").To(Mathf.Clamp(-lean.z * .9f, -34, 34) + gait * s * 6, 55, 3.2f, dt), yaw, Sp("lz").To(Mathf.Clamp(lean.x * .9f, -34, 34) + gait * c * 5, 55, 3.2f, dt)); if (j.TryGetValue("beard", out _)) Rot("beard", Sp("bd").To(-up * .5f + breathe * 2, 60, 6, dt), 0, Sp("bz").To(-look * .3f, 50, 6, dt)); if (kind == "king") Rot("halo", 0, 0, T * 14);
        Overlay(over, breathe);
    }
    float drawn, wrist = 34; static readonly float[] tips = { 1.15f, .85f, 1.15f, 1.75f, 1.25f, 1.45f };
    void Trail(bool hit, float at)
    {
        bool on = hit && at > .16f && at < .64f && move == null && j.TryGetValue("blade", out var b) && b.gameObject.activeInHierarchy; if (on && !ribbon) ribbon = Ribbon.Make(); if (!ribbon) return; if (!on) { ribbon.Rest(); return; }
        var f = j["blade" + Weapon]; float tip = tips[Weapon]; ribbon.Add(f.TransformPoint(0, 0, tip * .45f), f.TransformPoint(0, 0, tip), global::Weapon.All[Weapon].Trail);
    }
    /// Takes the clock hand off his back to strike, and puts it away again a moment later.
    void Draw(float dt, bool hit, float at)
    {
        if (!j.TryGetValue("blade", out var b)) return; drawn = hit ? 1.4f : drawn - dt; Armed -= dt; bool on = !Away && (drawn > 0 && move == null || Armed > 0) && dead < 0 && Rolling <= 0; b.gameObject.SetActive(on); j["back"].gameObject.SetActive(!on || Weapon != 0); for (int i = 0; i < 6; i++) j["blade" + i].gameObject.SetActive(i == Weapon);
        Rot("blade", hit ? wrist : Armed > 0 && move != null ? 60 : 34);
    }
    bool HasLamp => j.TryGetValue("lamp", out var l) && l.gameObject.activeSelf;

    void Runner(float T, float dt, float v, Vector3 lv, float hx, float hh)
    {
        bool stag = kind == "stag"; float y = stag ? 1.05f : .72f, a = y * .5f, b = y - .04f - a, run = Mathf.InverseLerp(1.4f, 3, v), len = Mathf.Lerp(.8f, 2.3f, Mathf.InverseLerp(.3f, 5, v)) * y / .72f, duty = Mathf.Lerp(.6f, .36f, run); phase = Mathf.Repeat(phase + v * dt / len, 1); float leap = Sp("leap").To(Lift > .02f || Strike > .55f ? 1 : 0, 220, 22, dt), breathe = Mathf.Sin(T * 3.1f);
        // Trot moves the legs in diagonal pairs; a gallop throws the front pair and then the back pair, and the spine flexes between them.
        float wave = Mathf.Sin(phase * Mathf.PI * 2 + .6f) * run * gait, hipY = y - .045f - gait * .03f - Windup * .2f * y / .72f + gait * Mathf.Abs(Mathf.Sin(phase * Mathf.PI * 2)) * Mathf.Lerp(.02f, .09f, run) + breathe * .004f - Sp("land").To(0, 170, 13, dt), tilt = wave * 9 + Windup * 11 - leap * 13 + hx * .7f; j["chest"].localPosition = V(0, hipY, -Windup * .12f); Rot("chest", tilt, Mathf.Sin(T * 1.1f) * 2 * (1 - gait), Mathf.Sin(phase * Mathf.PI * 2) * gait * (1 - run) * 3);
        foreach (int f in new[] { -1, 1 }) foreach (int q in new[] { -1, 1 })
        {
            string e = (f > 0 ? "f" : "b") + (q < 0 ? "L" : "R"); float off = Mathf.Lerp(f * q > 0 ? 0 : .5f, (f > 0 ? .5f : 0) + (q > 0 ? .11f : 0), run); var (z, up, _) = Stride(phase + off, duty, len, Mathf.Lerp(.1f, .26f, run)); float rad = tilt * Mathf.Deg2Rad, pz = f > 0 ? .27f : -.38f, drop = -Mathf.Sin(rad) * pz, rest = (f > 0 ? .03f : -.05f) + Windup * (f > 0 ? .16f : .1f); z = Mathf.Lerp(rest, z, gait); float gy = up * gait; if (leap > .05f) { z = Mathf.Lerp(z, f > 0 ? .46f : -.5f, leap); gy = Mathf.Lerp(gy, f > 0 ? .34f : .2f, leap); }
            var t = Quaternion.Euler(-tilt, 0, 0) * V(0, gy + .03f - (hipY - .04f + drop), z); Leg(e, a, b, t, f > 0 ? 1 : -1, 0);
        }
        Rot("neck", Sp("nk").To(-tilt * .8f + Mathf.Sin(T * .8f) * 4 * (1 - gait) - Windup * 12 + leap * 6, 120, 12, dt), Mathf.Sin(T * .55f) * 16 * (1 - gait)); Rot("head", Sp("hd").To(-hh * .3f - Windup * 10 + wave * -5, 120, 11, dt), 0, Mathf.Sin(T * .37f) * 5); Rot("jaw", Sp("jw").To(5 + breathe * 2 + Windup * 30 + leap * 26, 200, 18, dt)); Rot("tail", Sp("tx").To(-v * 5 + leap * 26 + 6, 55, 5, dt), Sp("ty").To(Mathf.Sin(T * 2.4f) * 14 - turn * .09f, 45, 5, dt));
    }
    void Drifter(float T, float dt, Vector3 lv, Vector3 la, float hx, float hh)
    {
        float at = 1 - Strike; bool hit = Strike > 0; float slash = hit ? Key(at, (0, -128), (.28f, -18), (.5f, 6), (1, -26)) : 0, bow = Sp("bow").To(6 + lv.z * 5 - Windup * 24 + (hit ? Key(at, (0, -10), (.25f, 34), (.55f, 22), (1, 0)) : 0) + hx, 120, 12, dt), roll = Sp("rl").To(Mathf.Sin(T * 1.5f) * 5 - lv.x * 5, 60, 7, dt); j["chest"].localPosition = V(0, .95f - Windup * .06f + Mathf.Sin(T * 2) * .02f, Mathf.Sin(T * .9f) * .02f); Rot("chest", bow, Mathf.Sin(T * .8f) * 7, roll);
        Rot("head", Sp("hd").To(-bow * .6f - hh * .3f + Mathf.Sin(T * 1.3f) * 5, 90, 8, dt), Mathf.Sin(T * .7f) * 16, Mathf.Sin(T * .5f) * 9); foreach (int f in new[] { -1, 1 }) { string e = f < 0 ? "L" : "R"; float idle = -24 + Mathf.Sin(T * 1.9f + f) * 9 - Windup * 108; Rot("arm" + e, Sp("a" + e).To(hit ? slash + f * 8 : idle, hit ? 420 : 110, hit ? 34 : 12, dt), 0, f * (10 + Windup * 22 - (hit ? 16 : 0) + Mathf.Sin(T * 1.4f + f * 2) * 5)); }
    }
    void Flyer(float T, float dt, float v, Vector3 la, float hx)
    {
        // Quick down-stroke, slower recovery; the body rises on every beat. It hangs with its wings raised before it shoots.
        phase = Mathf.Repeat(phase + dt * Mathf.Lerp(shade ? 1.4f : 2.7f, 4.6f, Mathf.InverseLerp(0, 3, v)) * (1 - Windup * .6f), 1); float w = phase < .38f ? Mathf.Lerp(58, -34, Ease(phase / .38f)) : Mathf.Lerp(-34, 58, Ease((phase - .38f) / .62f)); w = Mathf.Lerp(w, 64, Windup * .8f); float beat = phase < .38f ? phase / .38f : 1 - (phase - .38f) / .62f; if (Strike > .5f) w = -46;
        j["chest"].localPosition = V(Mathf.Sin(T * 1.3f) * .05f, 1.06f + Ease(beat) * .1f, 0); Rot("chest", Sp("bx").To(16 + v * 6 - Windup * 30 + hx - Mathf.Clamp(la.z, -8, 8), 90, 9, dt), Mathf.Sin(T * .9f) * 8, Sp("bz").To(Mathf.Sin(T * 1.7f) * 6 - Mathf.Clamp(la.x * 1.5f, -20, 20), 70, 7, dt)); float tip = Mathf.Cos(phase * Mathf.PI * 2) * 13; Rot("wingL", tip, 0, w); Rot("wingR", tip, 0, -w);
    }

    void Fall(float dt, ref float pitch, ref float bank, ref float sink)
    {
        dead += dt; float t = dead, len = kind == "king" ? 3 : kind == "gnomon" ? 99 : 1.35f, side = hitSide ? 1 : -1; Shake = 0; Windup = 0; Strike = 0;
        switch (kind)
        {
            case "hound": case "bear": bank += side * Key(t, (0, 0), (.12f, -8), (.45f, 92), (.55f, 84), (.68f, 88)); sink = Key(t, (0, 0), (.42f, .3f), (.55f, .24f), (.7f, .27f)); break;
            case "moth": case "raven": bank += side * Key(t, (0, 0), (.7f, 110), (1, 96)); sink = Key(t, (0, 0), (.15f, -.12f), (.62f, .92f), (.72f, .84f), (.85f, .9f)); Windup = .9f; break;
            case "wisp": pitch += Key(t, (0, -26), (.18f, -40), (.8f, 26)); sink = Key(t, (0, 0), (.15f, -.1f), (1, 1.05f)); Squash = new(1 + Mathf.Clamp01(t) * .3f, Mathf.Max(.25f, 1 - Ease(t) * .7f)); break;
            case "king": pitch += Key(t, (0, -30), (.5f, -14), (1.1f, 30), (1.8f, 34)); sink = Key(t, (0, 0), (.4f, 0), (.95f, .42f), (1.1f, .38f), (1.3f, .4f)) * size; Shake = Mathf.Clamp01(1.4f - t); if (Random.value < dt * 50) Fx.Bit(transform.position + new Vector3(Random.Range(-.7f, .7f), Random.Range(.3f, 3), Random.Range(-.5f, .5f)), Palette.GoldLight, 2.4f); break;
            default: pitch += Key(t, (0, 0), (.25f, -14), (.8f, 0), (1.25f, 164), (1.4f, 154), (1.55f, 160)); sink = Key(t, (0, 0), (.3f, .05f), (.75f, .42f), (1.2f, .1f), (1.4f, -.12f)); break;
        }
        float gone = kind == "gnomon" ? 0 : Mathf.Clamp01((t - len * .42f) / (len * .58f)); foreach (var m in mats) m.SetFloat("_Dissolve", gone); if (gone > .45f) foreach (var q in GetComponentsInChildren<MeshRenderer>()) q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (gone > 0 && Random.value < dt * 26) Fx.Bit(transform.position + new Vector3(Random.Range(-.5f, .5f), Random.Range(.05f, .6f) * size, Random.Range(-.5f, .5f)), Palette.ShadeLight, 1.3f, .05f); if (t > len) Destroy(gameObject);
    }

    /// The player's own shadow takes exactly the pose of the body that casts it.
    void Copy(Body o)
    {
        root.localPosition = o.root.localPosition; root.localRotation = o.root.localRotation; root.localScale = o.root.localScale; foreach (var (n, t) in j) if (o.j.TryGetValue(n, out var q)) { t.localPosition = q.localPosition; t.localRotation = q.localRotation; if (n is "lamp" or "back" || n.StartsWith("blade")) t.gameObject.SetActive(q.gameObject.activeSelf); }
    }
    void OnDestroy() { if (ribbon) Destroy(ribbon.gameObject); foreach (var m in mats) if (m) Destroy(m); }
}
