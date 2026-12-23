using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// The evening road: every colour the sun leaves behind when it goes, let down in one column.
public class Rainbow : MonoBehaviour
{
    public static readonly Color[] Bands = { new(1, .2f, .22f), new(1, .5f, .12f), new(1, .85f, .2f), new(.3f, .95f, .4f), new(.2f, .8f, 1), new(.35f, .4f, 1), new(.8f, .35f, 1) };
    static Shader shader; readonly List<(Material mat, float power, Transform t)> skins = new(); readonly List<Mesh> meshes = new(); float age, life, wide, length, grow; Lamp lamp; bool arch, struck;
    /// A tube round a path. Its second texture coordinate is the distance along it.
    void Tube(System.Func<float, Vector3> path, float len, int steps, float radius, float power, float core, float flow, float inside, float fade)
    {
        const int n = 28; var v = new List<Vector3>(); var m = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        for (int i = 0; i <= steps; i++)
        {
            float k = i / (float)steps; var d = (path(Mathf.Min(1, k + .01f)) - path(Mathf.Max(0, k - .01f))).normalized; var x = Vector3.Cross(d, Mathf.Abs(d.y) > .95f ? Vector3.right : Vector3.up).normalized; var y = Vector3.Cross(d, x); var c = path(k);
            for (int q = 0; q <= n; q++) { float a = q * Mathf.PI * 2 / n; var o = x * Mathf.Cos(a) + y * Mathf.Sin(a); v.Add(c + o * radius); m.Add(o); uv.Add(new(q / (float)n, k * len)); if (i > 0 && q > 0) { int e = i * (n + 1) + q, b = e - n - 1; t.AddRange(new[] { b - 1, b, e, b - 1, e, e - 1 }); } }
        }
        var mesh = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; mesh.SetVertices(v); mesh.SetNormals(m); mesh.SetUVs(0, uv); mesh.SetTriangles(t, 0); mesh.RecalculateBounds(); meshes.Add(mesh);
        if (!shader) shader = Resources.Load<Shader>("Road"); var mat = new Material(shader); mat.SetFloat("_Core", core); mat.SetFloat("_Flow", flow); mat.SetFloat("_Inside", inside); mat.SetFloat("_Fade", fade); mat.SetFloat("_Power", 0); var g = new GameObject("Light"); g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; skins.Add((mat, power, g.transform));
    }
    static Rainbow Make(Vector3 at, float life, float wide) { var g = new GameObject("Evening road"); g.transform.position = at; var o = g.AddComponent<Rainbow>(); o.life = life; o.wide = wide; o.lamp = new Lamp { Pos = at + Vector3.up * 1.5f, Col = Color.white * 3, Range = 16, Flicker = .1f }; World.I.Lamps.Add(o.lamp); return o; }
    /// A column that comes down out of the sky and strikes the ground.
    public static void Open(Vector3 at, float life, float wide)
    {
        var o = Make(at, life, wide); Vector3 Up(float k) => Vector3.up * k * 70; o.Tube(Up, 70, 24, .16f, .45f, 1, -40, 0, 70); o.Tube(Up, 70, 24, .72f, .34f, .05f, -34, 0, 66); o.Tube(Up, 70, 24, 1, .6f, 0, -26, 0, 62); o.Tube(Up, 70, 24, 1.5f, .3f, 0, -12, 0, 40);
    }
    /// The road itself, from one place in the sky to another. You can travel inside it.
    public static Rainbow Arch(System.Func<float, Vector3> path, float life, float wide, float grow)
    {
        var o = Make(Vector3.zero, life, 1); o.arch = true; o.grow = grow; var last = path(0); for (int i = 1; i <= 40; i++) { var p = path(i / 40f); o.length += (p - last).magnitude; last = p; }
        o.Tube(path, o.length, 90, wide, .95f, 0, 46, .85f, 1e6f); o.Tube(path, o.length, 90, wide * 1.35f, .4f, 0, 22, .2f, 1e6f); return o;
    }
    public Vector3 Glow { set { if (lamp != null) lamp.Pos = value; } }
    void Update()
    {
        age += Time.deltaTime; if (age > life) { Destroy(gameObject); return; }
        float on = Mathf.SmoothStep(0, 1, (life - age) / .4f) * (arch ? Mathf.Clamp01(age / .15f) : 1); lamp.Col = (Bands[(int)(age * 9) % 7] * 1.3f + Color.white * 1.4f) * on;
        if (arch) { foreach (var s in skins) { s.mat.SetFloat("_Power", s.power * on); s.mat.SetFloat("_Head", length * Mathf.Clamp01(age / grow) + 5 * Mathf.Clamp01(age / grow)); } return; }
        // It falls, it strikes, and it swells for a moment.
        float fall = Mathf.Clamp01(age / .16f), hit = Mathf.Max(0, age - .16f), w = wide * on * (.35f + .65f * fall) * (1 + .55f * Mathf.Exp(-hit * 7) * (fall < 1 ? 0 : 1) + .04f * Mathf.Sin(age * 23)); for (int i = 0; i < skins.Count; i++) { var s = skins[i]; s.t.localPosition = Vector3.up * 60 * (1 - fall * fall); s.t.localScale = new(w, 1, w); s.t.localRotation = Quaternion.Euler(0, age * (i % 2 == 0 ? 130 : -90), 0); s.mat.SetFloat("_Power", s.power * on * (1 + 1.2f * Mathf.Exp(-hit * 6))); }
        if (fall < 1) return; if (!struck) { struck = true; Fx.Shake = Mathf.Max(Fx.Shake, .9f); for (int i = 0; i < 7; i++) Fx.Burst(transform.position + Vector3.up * .3f, 12, 5 + i, Bands[i], Color.white); Storm.Ring(transform.position, wide * 4, Palette.GoldLight); }
        for (int i = 0; i < 2; i++) { float a = Random.value * 6.28f, r = wide * Random.Range(.9f, 1.7f); Fx.Bit(transform.position + new Vector3(Mathf.Cos(a) * r, Random.Range(.1f, 2.4f), Mathf.Sin(a) * r), Bands[Random.Range(0, 7)], 3, .07f); }
    }
    void OnDestroy() { if (World.I) World.I.Lamps.Remove(lamp); foreach (var s in skins) Destroy(s.mat); foreach (var m in meshes) Destroy(m); }
}
public partial class Game
{
    float roadAt; bool bare;
    /// Near enemies it falls on them. Otherwise it asks where you are going.
    public void OpenRoad()
    {
        if (Time.time < roadAt) { Hud.Float(P.transform.position + Vector3.up * 2.2f, $"THE ROAD RESTS  {Mathf.CeilToInt(roadAt - Time.time)}", Palette.Plaster); return; }
        Enemy near = null; float best = 13; foreach (var e in Enemies) if (e) { float d = (e.transform.position - P.transform.position).magnitude; if (d < best) { best = d; near = e; } } if (near) { roadAt = Time.time + 30; StartCoroutine(Skyfall(near)); return; } if (Boss || Guard) return;
        var to = new List<(string name, string info, Vector2 at)> { ("THE VILLAGE", "Bram, bread, and a well.", World.Village + new Vector2(0, -3)), ("THE QUARRY", "Where the deep folk listen.", World.Quarry), ("THE QUEEN'S GARDEN", "It smells of rain.", World.Garden), ("THE MILL", "Mind the sails.", World.Mill) }; to.Add(World.Risen ? ("THE CASTLE", "Home.", World.Yard) : ("THE STAR TOWER", "The highest place there is.", World.Tower));
        if (World.Grand) to.Insert(0, ("YOUR VALLEY KINGDOM", "The castle, the plaza and the village.", World.Yard)); else if (Ended) to.Insert(0, ("THE GRAND PALACE", "The long hall, and the window.", default)); if (to.Count > 5) to.RemoveRange(World.Grand ? 5 : 5, to.Count - 5);
        var rows = new (string, string)[to.Count + 1]; for (int i = 0; i < to.Count; i++) rows[i] = (to[i].name, to[i].info); rows[^1] = ("Stay here", ""); Ask("THE EVENING ROAD", "Where does it go?", rows, false, i => { Set(GameState.Playing); if (i < to.Count) { roadAt = Time.time + (Ended ? 3 : 12); if (Ended && (World.Grand || i == 0)) Scene(Between(!World.Grand, to[i].at)); else Scene(Ride(to[i].at)); } });
    }
    IEnumerator Skyfall(Enemy near)
    {
        var at = near.transform.position; P.Figure.Act("hail", 1.2f); P.Figure.Armed = 1.4f; Sfx.Play("charge"); var ring = Runes(at + Vector3.up * .08f, 4.2f, Palette.GoldLight, 90); for (float t = 0; t < .7f; t += Time.deltaTime) { if (near) { at = Vector3.MoveTowards(at, near.transform.position, 5 * Time.deltaTime); ring.transform.position = at + Vector3.up * .08f; } yield return null; }
        Rainbow.Open(at, 1.7f, 2.6f); Sfx.Play("hour"); Sfx.Play("slam"); Fx.Shake = 1; for (int i = 0; i < 5; i++) { if (State == GameState.Playing) P.Smite(at, 4.2f, .95f); Storm.Ring(at, 4.6f, Palette.GoldLight); for (float t = 0; t < .28f; t += Time.deltaTime) yield return null; } Destroy(ring, 3);
    }
    IEnumerator Ride(Vector2 to)
    {
        P.TakeLamp(); var from = P.transform.position; var back = Quaternion.Euler(0, Yaw, 0) * Vector3.back; var land = World.Free(to); World.I.Height(land.x, land.z); yield return Crossing(from, land, back, back, false); P.Look(-back); look = land + Vector3.up; Cut(); Set(GameState.Playing);
    }
    /// Up out of one place, along the road, and down into another. The two views say which side the camera watches each end from.
    IEnumerator Crossing(Vector3 from, Vector3 land, Vector3 view, Vector3 view2, bool grand, System.Action half = null)
    {
        var me = P.Figure; var go = land - from; go.y = 0; var dir = go.normalized; var side = Vector3.Cross(Vector3.up, view); Settle(me, from, grand ? view : -view); me.HoldLamp(false);
        // The call: the axe goes up, and the air starts to climb.
        var a = Runes(from + Vector3.up * .08f, 2.6f, Palette.GoldLight, 130); me.Act("hail", .7f, true); me.Armed = 99; Sfx.Play("charge"); Shot(from + view * 4.9f + side * 1.5f + Vector3.up * .8f, from + Vector3.up * 1.7f, from + view * 4.2f + side * .5f + Vector3.up * .6f, from + Vector3.up * 2.1f, 1.3f);
        for (float t = 0; t < (grand ? 1.3f : .6f) && !skip; t += Time.deltaTime) { for (int i = 0; i < 2; i++) { float q = Random.value * 6.28f, r = Random.Range(.8f, 2.6f); Fx.Bit(from + At(Mathf.Cos(q) * r, .1f, Mathf.Sin(q) * r), Rainbow.Bands[Random.Range(0, 7)], 4, .06f); } Fx.Shake = Mathf.Max(Fx.Shake, t * .25f); yield return null; }
        // It answers. They sink at the knees under it.
        Rainbow.Open(from, grand ? 3.1f : 2, 1.6f); yield return Pause(.16f); Sfx.Play("slam"); Sfx.Play("thunder"); me.Act("brace", .5f, true); me.Flash(.2f, Palette.GoldLight); Shot(from + view * 6.2f + side * 1.2f + Vector3.up * .5f, from + Vector3.up * 2.6f, from + view * 5.6f + side * .6f + Vector3.up * .45f, from + Vector3.up * 2.2f, 1.4f); zoom = 58; yield return Pause(grand ? 1.1f : .5f);
        // Off the ground, slowly for an instant and then not slowly at all.
        Sfx.Play("dash"); Sfx.Play("hour"); me.Act("soar", 1.2f, false, true); Storm.Ring(from, 7, Color.white); Fx.Burst(from + Vector3.up * .2f, 50, 7, Palette.PathDark, Palette.GoldLight); Shot(from + view * 6.6f + side * .8f + Vector3.up * .45f, from + Vector3.up * 2.2f, from + view * 6.6f + side * .8f + Vector3.up * .45f, from + Vector3.up * 19, .95f); zoom = 58;
        for (float t = 0; t < .9f && !skip; t += Time.deltaTime) { float k = t / .9f; me.Lift = 26 * k * k * k; if (Random.value < .5f) Fx.Bit(from + Vector3.up * me.Lift, Color.white, 3, .09f); yield return null; }
        Hud.I.Fade(); me.Lift = 0;
        // Straight up, with the place they left getting small underneath.
        IEnumerator Shaft(Vector3 foot, bool rising, float time)
        {
            float low = rising ? 14 : 16, high = low + 62; var road = Rainbow.Arch(k => foot + Vector3.up * Mathf.Lerp(low - 12, high + 26, k), time + .3f, 2.7f, .01f); var out_ = rising ? view : view2; var across = Vector3.Cross(Vector3.up, out_); me.Lift = 0; me.Lean = 0; me.Facing = out_; me.Act("soar", 1.2f, false, true); Sfx.Play("dash");
            for (float t = 0; t < time && !skip; t += Time.deltaTime)
            {
                float k = t / time, y = rising ? Mathf.Lerp(low, high, k * k) : Mathf.Lerp(high, low, k * (2 - k) * .4f + k * .6f); var p = foot + Vector3.up * y; me.transform.position = p; me.Facing = Quaternion.Euler(0, (rising ? 70 : -70) * k, 0) * out_; road.Glow = p + out_;
                // Going up, the camera is above them looking down. Coming down, it is above their shoulder and the castle rushes up past them.
                var eye = p + Vector3.up * (rising ? 4.3f - k * .7f : 4.6f) + out_ * 1.5f + across * (.5f - k * .6f); Shot(eye, p + Vector3.up * (rising ? .6f : -1), 0); camT = 0; zoom = rising ? 66 + 10 * k : 62 + 16 * k; Fx.Shake = Mathf.Max(Fx.Shake, .16f);
                for (int i = 0; i < 3; i++) { float q = Random.value * 6.28f; Fx.Bit(p + At(Mathf.Cos(q) * 2.1f, Random.Range(-9f, 2), Mathf.Sin(q) * 2.1f), Random.value < .4f ? Color.white : Rainbow.Bands[Random.Range(0, 7)], .3f, .06f); } yield return null;
            }
            if (road) Destroy(road.gameObject);
        }
        yield return Shaft(from, true, grand ? 1.7f : .7f); half?.Invoke(); if (a) Destroy(a); Hud.I.Fade(); World.I.Height(land.x, land.z);
        // From far off: the light goes out over one place, and strikes down at the other.
        if (grand)
        {
            me.transform.position = from + Vector3.up * 90; var mid = (from + land) / 2; var w = mid - Vector3.Cross(Vector3.up, dir) * 38 + Vector3.up * 15; Rainbow.Open(from, 1.1f, 2.2f); Shot(w, mid + Vector3.up * 14, w + dir * 5, Vector3.Lerp(mid, land, .6f) + Vector3.up * 13, 2.8f); zoom = 64; yield return Pause(1.15f); Sfx.Play("thunder"); Sfx.Play("hour"); Rainbow.Open(land, 1.8f, 2.4f); Fx.Shake = .6f; yield return Pause(1.5f); Hud.I.Fade();
        }
        yield return Shaft(land, false, grand ? 1.3f : .7f); Hud.I.Fade(); me.Lean = 0;
        // Down, onto one knee, and the ground feels it.
        P.transform.position = land; Settle(me, land, grand ? view2 : -view2); side = Vector3.Cross(Vector3.up, view2); Rainbow.Open(land, grand ? 2.4f : 1.5f, 1.6f); Shot(land + view2 * 6 + side * 1.3f + Vector3.up * .55f, land + Vector3.up * 5, land + view2 * 5.2f + side * .9f + Vector3.up * .6f, land + Vector3.up * 1.3f, .5f); zoom = 56; me.Act("soar", 1.2f, false, true);
        for (float t = 0; t < .45f && !skip; t += Time.deltaTime) { me.Lift = Mathf.Lerp(20, 0, t / .45f); yield return null; }
        me.Lift = 0; me.Act("touchdown", .8f, true); var b = Runes(land + Vector3.up * .08f, 3, Palette.GoldLight, 60); Sfx.Play("slam"); Sfx.Play("stomp"); Fx.Shake = 1; for (int i = 0; i < 3; i++) Storm.Ring(land, 4 + i * 2.5f, i == 1 ? Color.white : Palette.GoldLight); Fx.Burst(land + Vector3.up * .2f, 70, 7, Palette.PathDark, Palette.GoldLight, Palette.Rose); yield return Pause(grand ? 2.1f : .9f); Destroy(b, 3);
        if (!grand) { me.Rest(); me.Armed = 0; yield break; }
        // They stand, and turn, and it is there.
        me.Rest(); for (float t = 0; t < 1.1f && !skip; t += Time.deltaTime) { me.Facing = Quaternion.Euler(0, 180 * Mathf.SmoothStep(0, 1, t / 1.1f), 0) * view2; yield return null; } me.Facing = -view2; Shot(land + view2 * 4.2f + side * 1.1f + Vector3.up * .8f, land + Vector3.up * 1.7f, land + view2 * 5.8f + side * .8f + Vector3.up * .7f, land + Vector3.up * 3.6f, 5); zoom = 66; yield return Line("", "Home, then. It is a very large word for something you have only just been given."); me.Armed = 0;
    }
}
