using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public enum GameState { Title, Playing, Talking, Leveling, Paused, Scene, Choosing, Won, Lost }

/// Owns the run: sets the world up, tracks the quest and decides when it is won or lost. The story itself is in Story.cs.
public partial class Game : MonoBehaviour
{
    public const int PixelW = 640, PixelH = 360;
    public static Game I;
#if GNOMON_TEST
    public static float Rate = 1; const bool HoldMouse = false;
#else
    const float Rate = 1; const bool HoldMouse = true;
#endif
    public GameState State { get; private set; } = GameState.Title;
    public Player P { get; private set; }
    public Sun Sun { get; private set; }
    public Enemy Boss { get; private set; }
    public readonly List<Enemy> Enemies = new(); public readonly List<Orb> Orbs = new();
    public readonly bool[] Hours = new bool[3]; public int HourCount { get; private set; }
    public bool Met { get; private set; }
    public string EndTitle { get; private set; } = ""; public string EndText { get; private set; } = "";
    /// You fell to the King: you may stand up again at the dial instead of starting over.
    public bool CanRetry => State == GameState.Lost && Boss;
    public int Kills { get; private set; } public int Falls { get; private set; }
    public RenderTexture Screen_ { get; private set; }

    static readonly Vector2[] Sites = { World.Grove, World.Pond + new Vector2(0, -2.5f), World.Ruins };
    readonly bool[] cleared = new bool[3];
    Camera cam; Vector3 look; Body vesper, child; Material sky; float pitch = 21, reach = 6; public float Yaw { get; set; } string[] lines; int line; System.Action after; float orbit;
    public Camera Cam => cam;

    void Awake()
    {
        I = this; Time.timeScale = 1; Application.targetFrameRate = 120;
        Screen_ = new RenderTexture(PixelW, PixelH, 24, RenderTextureFormat.Default) { filterMode = FilterMode.Point, name = "Pixels" };
        var c = new GameObject("Pixel camera") { tag = "MainCamera" }; cam = c.AddComponent<Camera>(); c.AddComponent<AudioListener>();
        cam.fieldOfView = 52; cam.clearFlags = CameraClearFlags.Skybox; cam.targetTexture = Screen_; cam.nearClipPlane = .2f; cam.farClipPlane = 320;
        sky = new Material(Resources.Load<Shader>("Sky")); sky.SetTexture("_Noise", Art.Tex("dirt").tex); RenderSettings.skybox = sky;
        cam.GetUniversalAdditionalCameraData().renderPostProcessing = true;
        var s = new GameObject("Screen camera").AddComponent<Camera>(); s.cullingMask = 0; s.clearFlags = CameraClearFlags.SolidColor; s.backgroundColor = Palette.Ink;
        var v = new GameObject("Look").AddComponent<Volume>(); v.isGlobal = true; v.sharedProfile = Resources.Load<VolumeProfile>("Look");

        new GameObject("Sound").AddComponent<Sfx>(); new GameObject("Effects").AddComponent<Fx>();
        new GameObject("World").AddComponent<World>(); Sun = new GameObject("Sun").AddComponent<Sun>();
        P = new GameObject("Gnomon").AddComponent<Player>(); P.transform.position = new(31.6f, 0, 7);
        vesper = Person("vesper", World.VesperPos); child = Person("pip", World.ChildPos);
        new GameObject("HUD").AddComponent<Hud>(); Populate(); look = P.transform.position + Vector3.up;
    }
    static Body Person(string tex, Vector2 at) { var g = new GameObject(tex); g.transform.position = new(at.x, 0, at.y); return Body.Make(g, tex); }

    void Populate()
    {
        void Pack(int site, params (Kind k, float x, float y)[] e) { foreach (var (k, x, y) in e) Enemy.Spawn(k, (site < 0 ? World.Cross : Sites[site]) + new Vector2(x, y), site); }
        Pack(-1, (Kind.Wisp, 0, 1), (Kind.Wisp, 2.5f, 3), (Kind.Wisp, -2.5f, 2.5f));
        Pack(0, (Kind.Hound, 0, 0), (Kind.Hound, -3, 2), (Kind.Wisp, 1, 3), (Kind.Wisp, -1, -3));
        Pack(1, (Kind.Moth, 0, 0), (Kind.Moth, 3, -2), (Kind.Moth, -3, 0), (Kind.Wisp, 1, -2));
        Pack(2, (Kind.Stag, 0, 1), (Kind.Hound, -2, 1), (Kind.Moth, 0, 3), (Kind.Wisp, 1, -2), (Kind.Wisp, -2, -2));
    }

    public string Objective =>
        !Met ? "Speak to Vesper by the sundial" : HourCount < 3 ? $"Take back the Hours  {HourCount}/3" : !Boss ? "Go north, through the gate" : "Defeat the Noon King";

    void Set(GameState s) { State = s; Time.timeScale = s is GameState.Playing or GameState.Title or GameState.Scene ? Rate : 0; }

    void Update()
    {
        switch (State)
        {
            case GameState.Title: if (In.Any) { Sfx.Play("hour"); Begin(); } break;
            case GameState.Playing: Play(); break;
            case GameState.Talking:
                if (In.Use || In.Attack) { line++; Sfx.Play("talk"); if (line >= lines.Length) { Set(GameState.Playing); Hud.I.Say(null, null); var a = after; after = null; a?.Invoke(); } else Hud.I.Say(speaker, lines[line]); }
                break;
            case GameState.Paused: if (In.Pause) Set(GameState.Playing); break;
            case GameState.Won or GameState.Lost: if (Hud.I.EndReady && (In.Use || In.Attack)) { if (CanRetry) StandUp(); else Restart(); } break;
        }
        // Villagers look at you when you come close.
        if (State != GameState.Scene) foreach (var v in new[] { vesper, child }) { var d = P.transform.position - v.transform.position; v.Facing = d.magnitude < 6 ? d : Vector3.back; }
        Cursor.lockState = HoldMouse && Application.isFocused && (State is GameState.Playing or GameState.Talking or GameState.Leveling or GameState.Scene or GameState.Choosing) ? CursorLockMode.Locked : CursorLockMode.None;
    }

    void Play()
    {
        if (In.Pause) { Set(GameState.Paused); return; }
        var p = P.transform.position;
        bool nearV = Near(World.VesperPos), nearC = Near(World.ChildPos);
        Hud.I.Prompt = nearV || nearC ? "E  TALK" : "";
        if (In.Use && nearV) TalkVesper(); else if (In.Use && nearC) TalkPip();
        for (int i = 0; i < 3; i++)
            if (!cleared[i] && Enemies.TrueForAll(e => e.Site != i))
            {
                cleared[i] = true; Vector2 at = Sites[i]; Pickup.Drop("hour", new(at.x, 0, at.y), i); Hud.I.Banner("AN HOUR APPEARS", Palette.Gold); Sfx.Play("hour");
            }
        if (HourCount == 3 && !Boss && p.z > 60) { Arrive(); return; }
        if (Sun.Day >= 1) Lose("The sun has set on a broken dial. It will not rise again.");
    }
    bool Near(Vector2 q) => (new Vector2(P.transform.position.x, P.transform.position.z) - q).magnitude < 1.7f;

    string speaker;
    void Talk(string who, params string[] what) => Talk(who, null, what);
    void Talk(string who, System.Action then, string[] what)
    {
        speaker = who; lines = what; line = 0; after = then; Hud.I.Prompt = ""; vesper.Chatty = who == "VESPER"; child.Chatty = who == "PIP"; Set(GameState.Talking); Hud.I.Say(who, what[0]); Sfx.Play("talk");
    }

    public void TakeHour(int id)
    {
        Hours[id] = true; HourCount++; Sun.Day = Mathf.Max(.08f, Sun.Day - .1f); Sfx.Play("hour"); Fx.Shake = .3f;
        int form = id == 0 ? 1 : id == 1 ? 2 : 3; P.Learn(form); P.Heal(40); if (HourCount == 3) World.I.OpenGate(); Remember(id, ShadeForm.All[form]);
    }
    public void Killed(Enemy e) { Kills++; if (e.Kind == Kind.King) { P.Heal(999); foreach (var o in Orbs.ToArray()) o.Pop(); foreach (var o in Enemies.ToArray()) if (o) { o.Figure.Die(Vector3.zero); Destroy(o); } Enemies.Clear(); Kneel(); } }
    public void Lose(string why) { if (State == GameState.Playing) { Falls++; Sfx.Play("lose"); End(GameState.Lost, "DARKNESS", Boss ? "The light was too much. But you are made of brass, and brass gets up." : why); } }
    void End(GameState s, string title, string text) { EndTitle = title; EndText = text; Set(s); Hud.I.Prompt = ""; }

    /// Tries the King again: same level, same shadows, full health.
    void StandUp()
    {
        Hazard.Clear(); foreach (var o in Orbs.ToArray()) o.Pop(); foreach (var e in Enemies.ToArray()) if (e) Destroy(e.gameObject); Enemies.Clear(); Boss = null;
        P.Revive(new(World.Dial.x, 0, 60)); Yaw = 0; pitch = 16; look = P.transform.position + Vector3.up; Hud.I.Fade(); Set(GameState.Playing); SummonKing(); Sfx.Tune("boss"); Sfx.Play("roar", .6f); Hud.I.Banner("THE NOON KING", Palette.Gold);
    }
    void SummonKing() { Sun.Held = true; Sun.Day = .5f; Sun.Gloom = 0; Sfx.Phase = 1; World.I.Gate(true); Boss = Enemy.Spawn(Kind.King, World.Dial + new Vector2(0, 3), 9); }

    public void LevelUp() { if (State != GameState.Playing) return; Set(GameState.Leveling); Sfx.Play("level"); Hud.I.OfferLevel(); Fx.Burst(P.transform.position + Vector3.up, 40, 5, Palette.Gold, Palette.ShadeLight, Palette.GoldLight); }
    public void ChooseLevel(int id)
    {
        switch (id) { case 0: P.Taller++; break; case 1: P.Darker++; break; case 2: P.MaxHp += 25; P.Heal(60); break; case 3: P.Brighter++; P.Heal(25); break; }
        Set(GameState.Playing);
    }
    public void Resume() => Set(GameState.Playing);
    public void Restart() { Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }

    void LateUpdate()
    {
        if (State == GameState.Scene || State == GameState.Choosing || filming) { Film(); return; }
        float dt = Time.unscaledDeltaTime, dist = 6.4f; Vector3 want;
        if (State == GameState.Title) { orbit += dt; want = new(30, 1.6f, 13); look = want; Yaw = -28 + Mathf.Sin(orbit * .12f) * 26; pitch = 11; dist = 10.5f; }
        else
        {
            if (State == GameState.Playing) { var m = In.Look; Yaw += m.x; pitch = Mathf.Clamp(pitch - m.y, -4, 62); }
            want = P.transform.position + Vector3.up * (Boss ? 1.9f : 1.35f); look = Vector3.Lerp(look, want, 1 - Mathf.Exp(-11 * dt)); if (Boss) dist = 8.6f;
        }
        var rot = Quaternion.Euler(pitch, Yaw, 0); var at = look + rot * new Vector3(State == GameState.Title ? 0 : .45f, 0, 0); var back = rot * Vector3.back;
        // Come closer when a hillside is in the way.
        float free = dist; for (float d = .8f; d <= dist; d += .2f) { var q = at + back * d; if (q.y < World.I.Height(q.x, q.z) + .3f) { free = Mathf.Max(.8f, d - .2f); break; } }
        reach = free < reach ? Mathf.Lerp(reach, free, 1 - Mathf.Exp(-22 * dt)) : Mathf.Lerp(reach, free, 1 - Mathf.Exp(-4 * dt));
        cam.transform.SetPositionAndRotation(at + back * reach + Shaken(rot), rot); Shader.SetGlobalVector("_Focus", look);
    }
    static Vector3 Shaken(Quaternion rot) => Fx.Shake > 0 ? rot * new Vector3(Random.Range(-1f, 1), Random.Range(-1f, 1)) * Fx.Shake * .22f : Vector3.zero;
    void OnDestroy() { if (cam) cam.targetTexture = null; if (Screen_) Screen_.Release(); if (I == this) I = null; }
}
