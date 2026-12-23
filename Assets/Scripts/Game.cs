using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public enum GameState { Title, Playing, Talking, Trading, Leveling, Paused, Scene, Choosing, Deciding, Won, Lost }

/// Owns the run: sets the world up, tracks the quest and decides when it is won or lost. The story itself is in Story.cs.
public partial class Game : MonoBehaviour
{
    public const int PixelW = 960, PixelH = 540;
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
    public bool CanRetry => State == GameState.Lost && (Boss || Crowned);
    public int Kills { get; private set; } public int Falls { get; private set; }
    public RenderTexture Screen_ { get; private set; }

    static readonly Vector2[] Sites = { World.Grove, World.Pond + new Vector2(0, -2.5f), World.Ruins };
    Camera cam; Vector3 look; Body vesper, child; Material sky; float pitch = 21, reach = 6; public float Yaw { get; set; } string[] lines; int line; System.Action after; float orbit;
    public Camera Cam => cam;

    void Awake()
    {
        I = this; Body.Regal = 0; Lost.Here.Clear(); Thing.Here.Clear(); World.Wind = false; Time.timeScale = 1; Application.targetFrameRate = 120;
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
        vesper = Person("vesper", World.VesperPos); child = Person("pip", World.ChildPos); Settlers(); Errands();
        new GameObject("HUD").AddComponent<Hud>(); Populate(); look = P.transform.position + Vector3.up;
    }
    static Body Person(string tex, Vector2 at) { var g = new GameObject(tex); g.transform.position = new(at.x, 0, at.y); return Body.Make(g, tex); }

    void Populate()
    {
        void Pack(int site, params (Kind k, float x, float y)[] e) => Troop(site, null, 0, e); void Troop(int site, string figure, float hp, params (Kind k, float x, float y)[] e) { foreach (var (k, x, y) in e) Enemy.Spawn(k, (site < 0 ? World.Cross : site >= 10 ? Far[site - 10] : Sites[site]) + new Vector2(x, y), site, figure, hp); }
        Pack(-1, (Kind.Wisp, 0, 1), (Kind.Wisp, 2.5f, 3), (Kind.Wisp, -2.5f, 2.5f));
        Pack(0, (Kind.Hound, 0, 0), (Kind.Hound, -3, 2), (Kind.Wisp, 1, 3), (Kind.Wisp, -1, -3));
        Pack(1, (Kind.Moth, 0, 0), (Kind.Moth, 3, -2), (Kind.Moth, -3, 0), (Kind.Wisp, 1, -2));
        Pack(2, (Kind.Stag, 0, 1), (Kind.Hound, -2, 1), (Kind.Moth, 0, 3), (Kind.Wisp, 1, -2), (Kind.Wisp, -2, -2));
        Pack(10, (Kind.Wisp, 3, 0), (Kind.Wisp, -4, 5), (Kind.Hound, 0, -3)); Pack(11, (Kind.Hound, -2, -2), (Kind.Hound, 2, -3), (Kind.Wisp, -3, 2)); Pack(12, (Kind.Moth, 3, 2), (Kind.Moth, -3, -1), (Kind.Wisp, 0, -3), (Kind.Wisp, 3, -3));
        Pack(13, (Kind.Hound, 1, 1), (Kind.Hound, -2, -2), (Kind.Wisp, 2, -2), (Kind.Wisp, -2, 3)); Troop(14, "knight", 48, (Kind.Wisp, -2, -2), (Kind.Wisp, 2, -2), (Kind.Wisp, -2, 2), (Kind.Wisp, 2, 2)); Pack(15, (Kind.Moth, 0, 0), (Kind.Moth, -3, -3), (Kind.Wisp, 1, 3), (Kind.Wisp, 5, 1)); Troop(16, "raven", 30, (Kind.Moth, -2, -2), (Kind.Moth, 2, -3), (Kind.Moth, 4, 0)); Troop(16, "knight", 48, (Kind.Wisp, 0, -4));
    }
    static readonly Vector2[] Far = { World.Field, World.Mill, World.Garden, World.Quarry, World.Palace, World.Marsh, World.Tower };

    public string Objective => Crowned ? goal : !Met ? "Speak to Vesper by the sundial" : HourCount < 3 ? $"Take back the Hours  {HourCount}/3" : !Boss ? "Go north, through the gate" : Boss.Brain.Dark ? "Your lantern is the only light" : "Defeat the Noon King";

    void Set(GameState s) { State = s; Time.timeScale = s is GameState.Playing or GameState.Title or GameState.Scene ? Rate : 0; }

    void Update()
    {
        switch (State)
        {
            case GameState.Title: break;   // the menu is in Hud.cs
            case GameState.Playing: Play(); break;
            case GameState.Talking:
                if (In.Use || In.Attack) { line++; Sfx.Play("talk"); if (line >= lines.Length) { Set(GameState.Playing); Hud.I.Say(null, null); var a = after; after = null; a?.Invoke(); } else Hud.I.Say(speaker, lines[line]); }
                break;
            case GameState.Paused: if (In.Pause) Set(GameState.Playing); break;
            case GameState.Won or GameState.Lost: if (Hud.I.EndReady && (In.Use || In.Attack)) { if (State == GameState.Won && Ended) After(); else if (CanRetry && Crowned) PickUp(); else if (CanRetry) StandUp(); else Restart(); } else if (State == GameState.Won && Ended && Hud.I.EndReady && In.Pause) Restart(); break;
        }
        // Villagers look at you when you come close.
        if (State != GameState.Scene) foreach (var n in people) { var v = n.Body; if (v == smith) { v.Facing = Vector3.back; continue; } var d = P.transform.position - v.transform.position; v.Facing = d.magnitude < 6 ? d : Vector3.back; }
        Cursor.lockState = HoldMouse && Application.isFocused && (State is GameState.Playing or GameState.Talking or GameState.Leveling or GameState.Trading or GameState.Scene or GameState.Choosing or GameState.Deciding) ? CursorLockMode.Locked : CursorLockMode.None;
    }

    void Play()
    {
        if (In.Pause) { Set(GameState.Paused); return; }
        var p = P.transform.position;
        Village(); if (State != GameState.Playing) return;
        if (Crowned) { Reigning(); if (State != GameState.Playing) return; }
        Wander(); Lairing(); if (State != GameState.Playing) return; bool fight = Guard && !Boss; if (fight != tense) { tense = fight; if (!Boss) Sfx.Tune(fight ? "boss" : "valley"); }
        if (HourCount == 3 && !Boss && !Crowned && p.z > 60) { Arrive(); return; }
        if (Sun.Day >= 1) Lose("The sun has set on a broken dial. It will not rise again.");
    }

    bool tense; string speaker;
    /// Another hero steps up on the title screen.
    public void NewGame() { Sfx.Play("hour"); Begin(); }
    public void Pick(int by) { Body.Hero = (Body.Hero + by) % 3; Destroy(P.gameObject); P = new GameObject("Gnomon").AddComponent<Player>(); P.transform.position = new(31.6f, 0, 7); Sfx.Play("click"); Fx.Burst(P.transform.position + Vector3.up, 16, 2, Palette.Gold, Palette.GoldLight); }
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
    public void Killed(Enemy e) { Kills++; var sweep = Q("sweep"); if (sweep.State == 1 && e.Site != 9) sweep.Have++; if (e.Kind == Kind.King) { P.Heal(999); foreach (var o in Orbs.ToArray()) o.Pop(); foreach (var o in Enemies.ToArray()) if (o) { o.Figure.Die(Vector3.zero); Destroy(o); } Enemies.Clear(); Kneel(); } }
    public void Lose(string why) { if (State == GameState.Playing) { Falls++; Sfx.Play("lose"); End(GameState.Lost, "DARKNESS", Boss ? "The light was too much. But you are made of brass, and brass gets up." : Crowned ? "They carry you home on a door. Nobody lets go of it until you open your eyes." : why); } }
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
        switch (id) { case 0: P.Taller++; break; case 1: P.Darker++; break; case 2: P.MaxHp += 25; P.Heal(60); break; case 3: P.Brighter++; P.Heal(25); break; case 4: P.Swift++; break; case 5: P.Quick++; break; case 6: P.Thirst++; break; case 7: P.Spring++; break; }
        Set(GameState.Playing);
    }
    public void Resume() => Set(GameState.Playing);
    public void Restart() { Time.timeScale = 1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }

    void LateUpdate()
    {
        if (State == GameState.Scene || State == GameState.Choosing || State == GameState.Deciding && Hud.I.Filmed || filming) { Film(); return; }
        cam.fieldOfView = 52; float dt = Time.unscaledDeltaTime, dist = 6.4f; Vector3 want;
        if (State == GameState.Title) { orbit += dt; want = P.transform.position + Vector3.up * .95f; look = want; Yaw = -16 + Mathf.Sin(orbit * .25f) * 20; pitch = 5; dist = 4.3f; }
        else
        {
            if (State == GameState.Playing) { var m = In.Look; Yaw += m.x; pitch = Mathf.Clamp(pitch - m.y, -4, 62); }
            want = P.transform.position + Vector3.up * (Boss ? 1.9f : Guard ? 1.6f : 1.35f); look = Vector3.Lerp(look, want, 1 - Mathf.Exp(-11 * dt)); if (Boss) dist = 8.6f; else if (Guard) dist = 7.6f;
        }
        if (World.Indoors(P.transform.position)) dist = Mathf.Min(dist, 5);
        var rot = Quaternion.Euler(pitch, Yaw, 0); var at = look + rot * new Vector3(State == GameState.Title ? -.95f : .45f, 0, 0); var back = rot * Vector3.back;
        // Come closer when a hillside is in the way.
        float free = dist; for (float d = .8f; d <= dist; d += .2f) { var q = at + back * d; if (q.y < World.I.Height(q.x, q.z) + .55f || Boss && d > 3.6f && new Vector2(q.x - World.Dial.x, q.z - World.Dial.y).magnitude > 9.2f) { free = Mathf.Max(.8f, d - .2f); break; } }
        reach = free < reach ? Mathf.Lerp(reach, free, 1 - Mathf.Exp(-22 * dt)) : Mathf.Lerp(reach, free, 1 - Mathf.Exp(-4 * dt));
        cam.transform.SetPositionAndRotation(at + back * reach + Shaken(rot), rot); Shader.SetGlobalVector("_Focus", look);
    }
    static Vector3 Shaken(Quaternion rot) => Fx.Shake > 0 ? rot * new Vector3(Random.Range(-1f, 1), Random.Range(-1f, 1)) * Fx.Shake * .22f : Vector3.zero;
    void OnDestroy() { if (cam) cam.targetTexture = null; if (Screen_) Screen_.Release(); if (I == this) I = null; }
}
