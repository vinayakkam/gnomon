#if GNOMON_TEST
using System.Collections;
using System.IO;
using UnityEngine;

/// Plays the whole game by itself through the normal controls and saves screenshots.
/// Only compiled into the test build (Gnomon > Build test player); the real game never contains it.
public class AutoPlay : MonoBehaviour
{
    /// Which ending the test player picks: 0 sunset, 1 noon.
    public static int Ending; static bool Everything; float swapAt; int traded = -1; int trick; float wrathAt; int wrath; float axeAt, close = 3, sceneShot, bossAt, mightAt; IEnumerator After(float t, string n) { yield return new WaitForSeconds(t); Shot(n); }
    static string dir; static int errors; int shots; float began; string last = "";
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Go()
    {
        var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-shots"); dir = i > 0 ? a[i + 1] : "Shots"; Ending = System.Array.IndexOf(a, "-noon") > 0 ? 1 : 0; Everything = System.Array.IndexOf(a, "-all") > 0; i = System.Array.IndexOf(a, "-hero"); if (i > 0) { Body.Hero = int.Parse(a[i + 1]); Game.I.Pick(3); } Directory.CreateDirectory(dir);
        Application.runInBackground = true; var g = new GameObject("AutoPlay"); DontDestroyOnLoad(g); g.AddComponent<AutoPlay>(); if (System.Array.IndexOf(a, "-film") > 0) { Film.On = true; g.AddComponent<Film>().Dir = dir; }
        Application.logMessageReceived += (m, s, t) => { if ((t is LogType.Error or LogType.Exception) && ++errors <= 10) File.AppendAllText(Path.Combine(dir, "log.txt"), "ERROR " + m + "\n" + s + "\n"); };
    }
    void Log(string s) => File.AppendAllText(Path.Combine(dir, "log.txt"), $"{Time.realtimeSinceStartup:0.0}s {s}\n");
    void Shot(string n) { ScreenCapture.CaptureScreenshot(Path.Combine(dir, $"{++shots:00}-{n}.png")); }
    /// Every attack of the axe, one after another, at normal speed.
    IEnumerator Wrath()
    {
        Game.Rate = 1; Time.timeScale = 1; yield return new WaitForSeconds(9.6f); float Life() { float h = 0; foreach (var e in Game.I.Enemies) if (e) h += e.Hp; return h; }
        for (int i = 0; i < 5; i++)
        {
            while (Game.I.State == GameState.Leveling) { In.BotUse = true; yield return null; Clear(); yield return new WaitForSecondsRealtime(.6f); } Game.I.P.transform.position = new Vector3(World.Dial.x, 0, World.Dial.y - 5); Game.I.P.Heal(999); for (int q = 0; q < 6; q++) Enemy.Spawn(Kind.Wisp, World.Dial + new Vector2(q * 1.6f - 4, q % 3 * 1.6f - 1), 20).Rouse(); yield return new WaitForSecondsRealtime(.4f); var name = new[] { "blast", "fall", "wave", "last", "storm" }[i]; float before = Life(); int many = Game.I.Enemies.Count;
            if (i == 0) In.BotBlast = true; if (i == 1) In.BotFall = true; if (i == 3) In.BotLast = true; if (i == 4) In.BotMight = true; yield return null; Clear(); float len = i == 3 ? 6 : 1.8f; for (float t = 0; t < len;) { if (i == 2) In.BotAttack = true; float step = i == 3 ? .5f : .12f; yield return null; Clear(); yield return new WaitForSecondsRealtime(step); t += step; Shot(name); if (Game.I.State == GameState.Leveling) { yield return new WaitForSecondsRealtime(.5f); In.BotUse = true; yield return null; Clear(); } }
            Log($"WRATH {name} enemies {many} -> {Game.I.Enemies.Count} health {before:0} -> {Life():0} hp {Game.I.P.Hp:0} lift {Game.I.P.Figure.Lift:0.0}"); yield return new WaitForSecondsRealtime(1.5f);
        }
        Application.Quit();
    }
    static void Clear() { In.BotMove = Vector2.zero; In.BotAttack = In.BotDash = In.BotLamp = In.BotUse = In.BotAny = In.BotSwap = In.BotMight = In.BotThrow = In.BotPlant = In.BotRoad = In.BotBlast = In.BotFall = In.BotLast = false; In.BotNum = -1; }

    /// From the title into the game, passing the opening line by line.
    static IEnumerator Begin(bool jump = false)
    {
        if (Film.On && jump) yield break; if (Film.On) { In.BotAny = true; yield return null; Clear(); while (Game.I.State != GameState.Playing) yield return null; yield break; }
         In.BotAny = true; yield return null; Clear(); while (Game.I.State != GameState.Playing) { In.BotUse = !In.BotUse; yield return null; } Clear(); yield return new WaitForSecondsRealtime(.5f); }

    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(2.5f); Shot("title"); yield return new WaitForSecondsRealtime(.3f);
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-look") > 0) { yield return Tour(); Application.Quit(); yield break; }
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-stills") > 0) { yield return Stills(); Application.Quit(); yield break; }
        Game.Rate = 3; if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-king") > 0) { yield return Begin(); Game.I.Rush(); traded = 0; } if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-reign") > 0) { yield return Begin(true); Game.I.Ascend(); traded = 0; } foreach (var n in new[] { "forge", "mask", "siege", "trial", "throne", "finale" }) if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-" + n) > 0) { yield return Begin(true); if (n == "trial") Game.I.Try(false); else if (n == "throne") Game.I.TryStory(); else if (n == "finale") Game.I.TryFinale(); else Game.I.Stage(n); traded = 0; Map(); close = n == "forge" ? 1 : 2; } if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-alarm") > 0) { yield return Begin(true); Game.Rate = 1; Game.I.Stage("show"); yield return new WaitForSecondsRealtime(2); for (int d = 1; d <= 4; d++) { Game.I.Night(d); for (int i = 0; Game.I.State == GameState.Scene; i++) { yield return new WaitForSecondsRealtime(1.5f); Shot("alarm" + d); } yield return new WaitForSecondsRealtime(.8f); Shot("after" + d); } Log("ALARM done"); yield return new WaitForSecondsRealtime(1); Application.Quit(); yield break; } if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-wrath") > 0) { yield return Begin(true); Game.I.Try(false); yield return Wrath(); yield break; } yield return Play();
        // Falling to the King is part of the game: stand up at the dial and try again, a few times.
        for (int i = 0; i < 14 && Game.I.CanRetry; i++) { Log($"FELL to {(Game.I.Boss ? "the King at " + Game.I.Boss.Hp.ToString("0") : "the Hollows" + Game.I.Ledger)}"); yield return new WaitForSecondsRealtime(3); if (i < 2) Shot("fell"); In.BotUse = true; yield return null; Clear(); yield return new WaitForSecondsRealtime(.5f); Log($"RETRY {Game.I.State} hp={Game.I.P.Hp:0} boss={(Game.I.Boss ? Game.I.Boss.Hp : 0):0} sun held={Game.I.Sun.Held}"); yield return Play(); }
        Log($"RUN 1 END {Game.I.State} day={Game.I.Sun.Day:0.00} level={Game.I.P.Level} kills={Game.I.Kills} hp={Game.I.P.Hp:0} fps~{Time.frameCount / Time.realtimeSinceStartup:0}");
        if (Game.I.Ended)
        {
            // The story is over: carry on, walk about, call the axe, ask for challengers, and come out of it still playing.
            yield return new WaitForSecondsRealtime(4); In.BotUse = true; yield return null; Clear(); yield return new WaitForSecondsRealtime(1.5f); Shot("after"); Log("AFTER " + Game.I.State + " " + Game.I.Objective + Game.I.Ledger + " regal " + Body.Regal);
            bool called = false, seen = false; for (float t = 0; t < 12; t += Time.unscaledDeltaTime) { In.BotMove = new Vector2(0, -1); if (t > 5 && !called) called = In.BotThrow = true; yield return null; Clear(); if (t > 6 && !seen) { seen = true; Shot("after"); } } Shot("after"); Log($"AFTER pos {Game.I.P.transform.position.x:0},{Game.I.P.transform.position.z:0} arm {Game.I.P.Held.Name} {Game.I.State}{Game.I.Ledger}");
            for (int trip = 0; trip < 3; trip++) { yield return new WaitForSecondsRealtime(3.2f); if (Game.I.P.Arm != 4) { Clear(); In.BotThrow = true; yield return null; Clear(); yield return new WaitForSecondsRealtime(.5f); Shot("after"); float call = Time.realtimeSinceStartup; while (Game.I.P.Flying && Time.realtimeSinceStartup - call < 8) yield return null; Shot("after"); Log($"AFTER called, holding {Game.I.P.Held.Name}"); } In.BotRoad = true; yield return null; Clear(); yield return new WaitForSecondsRealtime(1); Shot("after"); In.BotUse = true; yield return null; Clear(); float gone = Time.realtimeSinceStartup; while (Game.I.State != GameState.Playing && Time.realtimeSinceStartup - gone < 20) yield return null; yield return new WaitForSecondsRealtime(1.2f); Shot("after"); yield return new WaitForSecondsRealtime(4); Shot("after"); Log($"AFTER trip {trip} holding {Game.I.P.Held.Name} grand {World.Grand} pos {Game.I.P.transform.position.x:0},{Game.I.P.transform.position.z:0} at {Game.I.Here} {Game.I.State} {Game.I.Objective}"); }
            In.BotRoad = false;
            Game.I.P.transform.position = new Vector3(World.Dial.x, 0, World.Dial.y); yield return null; yield return null; In.BotUse = true; yield return null; Clear(); yield return new WaitForSecondsRealtime(2); Shot("after"); Log($"AFTER challengers {Game.I.Enemies.Count}{Game.I.Ledger} {Game.I.Objective}"); yield return new WaitForSecondsRealtime(1);
        }
        yield return new WaitForSecondsRealtime(1); Shot("king-falls"); yield return new WaitForSecondsRealtime(3); Shot("end"); yield return new WaitForSecondsRealtime(.4f);
        In.BotUse = true; yield return null; In.BotUse = false; yield return new WaitForSecondsRealtime(1);
        Log($"RESTART {Game.I.State} hp={Game.I.P.Hp} hours={Game.I.HourCount} level={Game.I.P.Level} enemies={Game.I.Enemies.Count}");
        yield return Begin();
        Game.I.Sun.Day = .93f; yield return new WaitForSecondsRealtime(1.5f); Shot("dusk"); yield return new WaitForSecondsRealtime(.3f);
        Game.I.Sun.Day = .9999f; yield return new WaitForSecondsRealtime(3.4f); Log("DUSK " + Game.I.State); Shot("lost"); yield return new WaitForSecondsRealtime(.5f); Application.Quit();
    }

    /// Only looks around: a few fixed views for checking the art.
    /// Pictures of the castle and the axe. No scenes are played.
    IEnumerator Stills()
    {
        yield return null; var g = Game.I; g.Stage("show"); yield return new WaitForSecondsRealtime(1.5f); var me = g.P;
        IEnumerator See(string n, Vector3 a, Vector3 b, float lens, float day) { g.Sun.Day = day; g.Sun.Snap(); g.Frame(a, b, lens); yield return new WaitForSecondsRealtime(.5f); Shot(n); yield return new WaitForSecondsRealtime(.15f); }
        me.transform.position = new(30, 0, 88); me.TakeLamp(); yield return See("front", new(30, 6, 48), new(30, 15, 106), 52, .3f); yield return See("front-dusk", new(24, 5, 52), new(31, 14, 106), 52, .9f); yield return See("side", new(0, 30, 74), new(30, 10, 108), 52, .4f); yield return See("plaza", new(25, 4, 57), new(31, 3, 74), 56, .35f); yield return See("causeway", new(31, 2.2f, 74), new(30, 6, 96), 56, .35f); yield return See("yard", new(16, 5, 87), new(33, 4, 97), 58, .35f);
        me.transform.position = new(30, 0, 113); g.Sit(); yield return See("hall", new(30, 2.4f, 98), new(30, 3.4f, 116), 56, .4f); yield return See("throne", new(31.6f, 1.2f, 110.6f), new(30, 2.2f, 115.4f), 52, .4f); yield return See("king", new(30.8f, 1.85f, 113.4f), new(30, 1.72f, 115.5f), 38, .4f);
        me.transform.position = new(18, 0, 106); yield return See("library", new(20, 3.4f, 105.4f), new(14, 1.4f, 99), 60, .4f); me.transform.position = new(42, 0, 106); yield return See("feast", new(40.4f, 3.2f, 105.6f), new(46, 1, 101), 60, .4f); yield return See("court", new(40, 3, 116.6f), new(45, 2, 113), 60, .4f); me.transform.position = new(18, 0, 109); yield return See("armoury", new(20, 2.8f, 109.4f), new(14, 1.4f, 116), 60, .4f); yield return See("workshop", new(33, 2.2f, 120.6f), new(29, 2, 124.6f), 60, .4f);
        me.Figure.Rest(); me.transform.position = new(30, 0, 88); me.Take(4); me.Look(Vector3.back); me.Figure.Act("hail", 1, true); me.Figure.Armed = 60; yield return See("axe-up", new(31.2f, 1, 84.4f), new(29.9f, 2.1f, 88), 46, .3f); yield return See("axe-close", new(31.2f, 3.2f, 86.3f), new(29.7f, 3.1f, 88), 36, .3f); me.Figure.Rest(); g.Frame(new(37, 4.4f, 87), new(30, .8f, 84), 60); yield return new WaitForSeconds(.4f);
        In.BotThrow = true; yield return null; In.BotThrow = false; for (int i = 0; i < 4; i++) { yield return new WaitForSeconds(.22f); Shot("throw" + i); } yield return new WaitForSeconds(1.6f); In.BotPlant = true; yield return null; In.BotPlant = false; yield return new WaitForSeconds(.42f); Shot("plant0"); yield return new WaitForSeconds(.9f); g.Frame(me.transform.position + new Vector3(1.9f, 1.2f, -2.4f), me.transform.position + new Vector3(0, .8f, -.6f), 46); yield return new WaitForSeconds(.4f); Shot("planted"); yield return new WaitForSeconds(.3f);
        me.transform.position = new(30, 0, 100); g.Frame(new(33, 2.4f, 96), new(30, 1.8f, 100), 52); yield return new WaitForSeconds(.3f); In.BotThrow = true; yield return null; In.BotThrow = false; for (int i = 0; i < 5; i++) { yield return new WaitForSeconds(.16f); Shot("call" + i); } yield return new WaitForSeconds(.5f); Log("AXE arm=" + me.Arm + " planted=" + me.Planted + " flying=" + me.Flying);
        me.transform.position = new(30, 0, 88); g.Frame(new(27, 1.4f, 60), new(31, 5, 70), 60); Rainbow.Open(new(31, 0, 70), 1.6f, 1.5f); yield return new WaitForSeconds(.6f); Shot("road"); yield return new WaitForSeconds(.6f);
    }
    IEnumerator Tour()
    {
        yield return Begin(); var g = Game.I; g.Quiet();
        IEnumerator At(string n, float x, float z, float yaw, float day) { g.Sun.Day = day; g.P.transform.position = new(x, 0, z); g.P.Hp = 100; g.Yaw = yaw; yield return new WaitForSecondsRealtime(.9f); Shot(n); yield return new WaitForSecondsRealtime(.2f); }
        yield return At("village", 30, 6.6f, 0, .25f); yield return At("house", 23, 11.8f, -20, .3f); yield return At("vesper", 30.8f, 13.4f, -25, .3f); yield return At("cross", 30, 24.6f, 0, .2f); yield return At("grove", 16.5f, 32, -80, .3f); yield return At("pond", 44, 28.6f, 50, .75f); yield return At("ruins", 30, 43, 0, .4f); yield return At("dial", 30, 59.5f, 0, .85f);
        foreach (var (n, x, z, yaw) in new[] { ("field", 14.6f, 8.6f, -60f), ("mill", 47.5f, 9f, 60f), ("garden", 9f, 47.8f, 0f), ("quarry", 48f, 47.6f, 25f), ("palace", 77f, 23.6f, 0f), ("marsh", 71.6f, 9f, 70f), ("tower", 73.5f, 48.2f, 22f) }) yield return At(n, x, z, yaw, .32f);
        // The three heroes, each from the front and drawing a weapon; then the map.
        for (int h = 0; h < 3; h++) { Body.Hero = h; var o = new GameObject("Hero"); o.transform.position = new(28.4f + h * 1.6f, 0, 66); var b = Body.Make(o, "gnomon"); b.Facing = Vector3.back; b.Weapon = h + 1; o.name = "Show hero" + h; } g.P.transform.position = new(30, 0, 64.6f); g.P.Figure.Visible = false; g.Yaw = 0; g.Sun.Day = .3f; Body.Hero = 0; yield return new WaitForSecondsRealtime(.8f); Shot("heroes"); foreach (var b in FindObjectsByType<Body>(FindObjectsSortMode.None)) if (b.name.StartsWith("Show hero")) b.Strike = 1; yield return new WaitForSecondsRealtime(.3f); Shot("heroes-armed"); yield return null; foreach (var b in FindObjectsByType<Body>(FindObjectsSortMode.None)) if (b.name.StartsWith("Show hero")) Destroy(b.gameObject);
        // The armour, the axe and the sword, each in the middle of a blow, and a roll frame by frame.
        g.P.Figure.Visible = true; foreach (var (arm, regal, n) in new[] { (0, 0, "hand"), (1, 0, "shears"), (2, 0, "pendulum"), (3, 1, "spear"), (4, 1, "axe"), (5, 2, "sword") }) { g.P.transform.position = new(30, 0, 66); g.P.Dress(regal); g.P.Look(Vector3.back); g.P.Take(arm); g.Yaw = 205; yield return new WaitForSecondsRealtime(.7f); Shot("wear-" + n); for (int c = 0; c < 3; c++) { g.P.Figure.Swing(c, global::Weapon.All[arm].Swing); for (int i = 0; i < 4; i++) { yield return new WaitForSeconds(global::Weapon.All[arm].Swing * .17f); Shot($"{n}-{c}{i}"); } yield return new WaitForSeconds(.3f); } }
        g.P.Figure.Rolling = 1; for (int i = 0; i < 6; i++) { Shot("roll" + i); yield return new WaitForSeconds(.066f); }
        In.BotPause = true; yield return null; In.BotPause = false; yield return new WaitForSecondsRealtime(.5f); Shot("map"); yield return new WaitForSecondsRealtime(.2f); g.Resume();
        foreach (var e in g.Enemies.ToArray()) if (e.Kind != Kind.Wisp || e.Site >= 0) Destroy(e.gameObject);
        // Eight frames of a run and eight of a swing, to judge the movement.
        g.Sun.Day = .3f; g.Yaw = 62; g.P.transform.position = new(30, 0, 18); for (int i = 0; i < 26; i++) { In.BotMove = new(0, 1); yield return new WaitForSeconds(.02f); } for (int i = 0; i < 8; i++) { In.BotMove = new(0, 1); Shot("run" + i); yield return new WaitForSeconds(.066f); } In.BotMove = Vector2.zero;
        yield return new WaitForSeconds(.5f); In.BotAttack = true; yield return null; In.BotAttack = false; for (int i = 0; i < 8; i++) { Shot("swing" + i); yield return new WaitForSeconds(.05f); }
        // One of each, close up.
        g.Enemies.Clear(); foreach (var (k, x) in new[] { (Kind.Wisp, -4.6f), (Kind.Hound, -2.6f), (Kind.Moth, -1.2f), (Kind.Stag, 1.8f), (Kind.King, 4.4f) }) { var o = new GameObject("Show " + k); o.transform.position = new(30 + x, 0, 67); var b = Body.Make(o, k.ToString().ToLower()); b.Facing = k == Kind.Hound ? new Vector3(-1, 0, -.6f) : Vector3.back; }
        yield return At("creatures", 30, 62.5f, 0, .35f);
        int fi = 0; var show = FindObjectsByType<Body>(FindObjectsSortMode.None); foreach (var b in show) if (b.name.StartsWith("Show")) { b.Windup = 1; } yield return new WaitForSeconds(.4f); Shot("windup"); yield return null; foreach (var b in show) if (b.name.StartsWith("Show")) { b.Windup = 0; b.Strike = 1; b.Facing = Vector3.back; } yield return new WaitForSeconds(.14f); Shot("strike"); yield return new WaitForSeconds(.5f);
        foreach (var b in show) if (b.name.StartsWith("Show")) b.Die(new Vector3(.3f, 0, 1)); for (; fi < 4; fi++) { yield return new WaitForSeconds(.28f); Shot("death" + fi); } yield return new WaitForSeconds(.3f);
    }

    IEnumerator Play()
    {
        began = Time.realtimeSinceStartup; float nextLog = 0; int seenFights = 0; float stuck = 0; Vector3 old = Vector3.zero; bool lampShot = false, bossShot = false, far = false;
        while (Game.I.State is not (GameState.Won or GameState.Lost) && Time.realtimeSinceStartup - began < 900)
        {
            Clear(); var g = Game.I; var p = g.P; var me = p.transform.position;
            if (g.State.ToString() != last) { last = g.State.ToString(); Log(last + " " + g.Objective); if (g.State is GameState.Talking or GameState.Leveling) { yield return new WaitForSecondsRealtime(1.2f); Shot(last.ToLower()); yield return new WaitForSecondsRealtime(.2f); } }
            if (g.State == GameState.Title) In.BotAny = true;
            else if (g.State == GameState.Talking) { In.BotUse = true; yield return null; Clear(); yield return new WaitForSecondsRealtime(.1f); continue; }
            else if (g.State == GameState.Scene) { if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-skip") > 0) { In.BotPause = true; yield return null; In.BotPause = false; } if (Time.unscaledTime > sceneShot) { sceneShot = Time.unscaledTime + close; Shot("scene"); } yield return null; continue; }
            else if (g.State == GameState.Choosing) { yield return new WaitForSecondsRealtime(.7f); Shot("choice"); yield return new WaitForSecondsRealtime(.4f); In.BotNum = Ending; yield return null; Clear(); In.BotUse = true; yield return null; Clear(); }
            else if (g.State == GameState.Deciding) { yield return new WaitForSecondsRealtime(.7f); Shot("ask"); yield return new WaitForSecondsRealtime(.3f); if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-gentle") > 0) { In.BotDown = true; yield return null; In.BotDown = false; yield return null; } In.BotUse = true; yield return null; Clear(); yield return null; if (last != "x") { last = "x"; Log("DECIDED" + g.Ledger); } }
            else if (g.State == GameState.Leveling) { In.BotNum = 1; }
            else if (g.State == GameState.Trading) { yield return new WaitForSecondsRealtime(.6f); Shot("forge"); yield return new WaitForSecondsRealtime(.2f); for (int i = 0; i < 7; i++) { In.BotNum = 6 - i; yield return null; Clear(); yield return null; } Log($"SHOP left {g.Shards} edge {p.Edge} plate {p.Plate}"); g.Resume(); traded = g.Shards; }
            else if (g.State == GameState.Playing)
            {
                if (Time.time > nextLog) { nextLog = Time.time + 10; Log($"pos {me.x:0},{me.z:0} hp {p.Hp:0} day {g.Sun.Day:0.00} left {g.Enemies.Count} hours {g.HourCount} quests {g.QuestsDone} things {Thing.Here.Count} form {p.Shade.Name} arm {p.Held.Name} at {g.Here}{g.Ledger} len {p.Length:0.0} pow {p.Power:0.0}" + (g.Boss ? $" boss {g.Boss.Hp:0} phase {g.Boss.Brain.Phase} stagger {g.Boss.Brain.Stagger:0}" : "")); }
                Enemy foe = null; float best = g.Boss ? 30 : 7.5f; foreach (var e in g.Enemies) { float d = (e.transform.position - me).magnitude; if (d < best) { best = d; foe = e; } }
                if (!g.Met) { In.BotMove = To(me, Route(me, new(World.VesperPos.x + 1, 0, World.VesperPos.y - .3f))); In.BotUse = (me - new Vector3(World.VesperPos.x, 0, World.VesperPos.y)).magnitude < 1.5f; }
                else if (foe)
                {
                    var fp = foe.transform.position; var dirTo = (fp - me); dirTo.y = 0;
                    // Aim: drop the lantern, then step past it so the shadow points at the target.
                    if (!p.LampOut && best < 6 && best > 2) In.BotLamp = true;
                    else if (p.LampOut && p.Source != "LANTERN") In.BotLamp = true;
                    var spot = fp - p.Dir * Mathf.Clamp(p.Reach * .7f, 1.3f, 3); In.BotMove = Vector2.ClampMagnitude(new Vector2(spot.x - me.x, spot.z - me.z), 1);
                    if (Vector3.Dot(p.Dir, dirTo.normalized) < .2f) In.BotMove = new Vector2(dirTo.x, dirTo.z).normalized;
                    if (p.Touches(fp, foe.Radius)) In.BotAttack = true;
                    if (p.Arms.Contains(4) && Time.time > axeAt) { axeAt = Time.time + 5; int n = trick++ % 6; if (p.Arm == 4 && n == 2) In.BotPlant = true; else if (p.Arm == 4 && n == 4) In.BotRoad = true; else In.BotThrow = true; StartCoroutine(After(.45f, "axe")); } if (best < 1.3f && Random.value < .06f) In.BotDash = true;
                    if (p.Arm == 4 && best < 9 && Time.time > wrathAt) { wrathAt = Time.time + 2.4f; int w = wrath++ % 5; if (w == 4) In.BotLast = true; else if (w % 2 == 0) In.BotBlast = true; else In.BotFall = true; string what = w == 4 ? "last" : w % 2 == 0 ? "blast" : "fall"; foreach (float d in w == 4 ? new[] { 1.2f, 3, 5.1f } : new[] { .36f, .6f, .82f }) StartCoroutine(After(d, what)); }
                    if (p.Might >= 1 && best < 3.4f) { In.BotMight = true; if (Time.time > mightAt) { mightAt = Time.time + 20; StartCoroutine(After(.25f, "power")); } }
                    if (g.Boss) { Dodge(g, me); if (Time.time > bossAt) { bossAt = Time.time + 3.1f; Shot("king"); } }
                    if (In.BotAttack && ++seenFights is 3 or 40 or 90 or 160) Shot("fight");
                    if (p.Arms.Count > 1 && Time.time > swapAt) { swapAt = Time.time + 25; In.BotSwap = true; }
                    if (g.Guard && foe == g.Guard && Time.time > bossAt) { bossAt = Time.time + 6; Shot("guard"); } if (g.Guard) Dodge(g, me);
                    if (p.LampOut && !lampShot && p.Length > 2) { lampShot = true; Shot("lantern"); }
                    if (g.Boss && !bossShot && p.LampOut) { bossShot = true; Shot("boss"); }
                }
                else
                {
                    if (p.LampOut) In.BotLamp = true;
                    var hour = GameObject.Find("hour"); Vector3 goal; Lost lost = null; float ld = g.HourCount == 3 ? 70 : 14; if (g.P.Level < 5 || g.HourCount < 3) foreach (var l in Lost.Here) { float d = (l.transform.position - me).magnitude; if (d < ld) { ld = d; lost = l; } }
                    bool shop = g.HourCount == 3 && traded < 0;
                    Thing thing = null; float td = 999; Vector3? giver = null; if (Everything) { foreach (var x in Thing.Here) { float d = (x.transform.position - me).magnitude; if (d < td) { td = d; thing = x; } } giver = g.Wanted; }
                    if (hour) goal = hour.transform.position;
                    else if (g.Crowned && g.Duty != null) { goal = g.Duty.Value; In.BotUse = (goal - me).magnitude < 1.6f && Time.frameCount % 6 == 0; }
                    else if (lost) { goal = lost.transform.position - p.Dir * 1.2f; if (World.I.Solid(goal.x, goal.z)) goal = lost.transform.position; if (p.Touches(lost.transform.position, .4f)) { Shot("lost"); In.BotAttack = true; } }
                    else if (giver != null) { goal = giver.Value; In.BotUse = (goal - me).magnitude < 1.7f; }
                    else if (thing && (td < 12 || g.Enemies.Count == 0)) goal = thing.transform.position;
                    else if (shop) { goal = new(World.SmithPos.x + 1.7f, 0, World.SmithPos.y + .2f); if ((goal - me).magnitude < .8f) { In.BotUse = true; } }
                    else
                    {
                        Enemy n = null; float bd = 999; foreach (var e in g.Enemies) { if (!Everything && e.Site >= 10 && e.Site < 20) continue; float d = (e.transform.position - me).magnitude + (e.Site == 2 ? 40 : 0); if (d < bd) { bd = d; n = e; } }
                        goal = n ? n.transform.position : new(30, 0, 64);
                    }
                    In.BotMove = To(me, Route(me, goal)); if (!far && g.HourCount == 1) { far = true; Shot("travel"); }
                }
                stuck = (me - old).magnitude < .01f && In.BotMove.magnitude > .3f ? stuck + Time.deltaTime : 0; old = me;
                if (stuck > .4f) { In.BotMove = Random.insideUnitCircle.normalized; In.BotDash = true; for (int i = 0; i < 12; i++) { yield return null; In.BotDash = false; } }
            }
            if (g.State == GameState.Playing) { var look = g.Met && In.BotMove.magnitude > .2f ? In.BotMove : Vector2.zero; if (look != Vector2.zero) g.Yaw = Mathf.LerpAngle(g.Yaw, Mathf.Atan2(look.x, look.y) * Mathf.Rad2Deg, Time.deltaTime * 1.2f); }
            yield return null;
        }
        Clear();
    }
    /// Steps out of marked ground and dashes through waves and beams, a little late, as a person would.
    static float seen; static void Dodge(Game g, Vector3 me)
    {
        if (Hazard.Sweeping(me) && Random.value < .5f) { In.BotDash = true; return; } if (!Hazard.Marked(me)) { seen = 0; return; } seen += Time.deltaTime; if (seen < .25f) return;
        for (int r = 1; r < 5; r++) for (int i = 0; i < 12; i++) { float a = i * Mathf.PI / 6; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); if (Hazard.Marked(me + d * r) || World.I.Solid(me.x + d.x * r, me.z + d.z * r)) continue; In.BotMove = new(d.x, d.z); if (seen > .4f && r > 1) In.BotDash = true; return; }
    }
    static Vector2 To(Vector3 a, Vector3 b) { var d = new Vector2(b.x - a.x, b.z - a.z); return d.magnitude < .15f ? Vector2.zero : d.normalized; }
    /// Draws which ground can be walked on, and which of it can be reached.
    static void Map()
    {
        int W = World.W, H = World.H; var seen = new bool[W, H]; var q = new System.Collections.Generic.Queue<(int, int)>(); q.Enqueue(((int)World.Dial.x, (int)World.Dial.y)); seen[(int)World.Dial.x, (int)World.Dial.y] = true; while (q.Count > 0) { var (x, z) = q.Dequeue(); foreach (var (a, b) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { int i = x + a, k = z + b; if (i < 0 || k < 0 || i >= W || k >= H || seen[i, k] || World.I.Solid(i + .5f, k + .5f)) continue; seen[i, k] = true; q.Enqueue((i, k)); } }
        var s = new System.Text.StringBuilder(); for (int z = H - 1; z >= 0; z--) { s.Append(z.ToString("000 ")); for (int x = 0; x < W; x++) s.Append(seen[x, z] ? '.' : World.I.Solid(x + .5f, z + .5f) ? '#' : '?'); s.Append('\n'); } System.IO.File.WriteAllText(Application.dataPath + "/../../Logs/map.txt", s.ToString());
    }
    static float routeAt; static Vector3 way;
    /// Finds a way round everything solid and returns the next step along it.
    static Vector3 Route(Vector3 me, Vector3 goal)
    {
        if (Time.realtimeSinceStartup < routeAt) return way; routeAt = Time.realtimeSinceStartup + .12f; way = goal;
        int W = World.W, H = World.H, s = (int)me.z * W + (int)me.x, e = (int)goal.z * W + (int)goal.x; var from = new int[W * H]; System.Array.Fill(from, -1); var q = new System.Collections.Generic.Queue<int>(); q.Enqueue(e); from[e] = e;
        while (q.Count > 0 && from[s] < 0) { int c = q.Dequeue(), x = c % W, z = c / W; foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { int k = (z + dz) * W + x + dx; if (!World.I.Solid(x + dx + .5f, z + dz + .5f) && from[k] < 0) { from[k] = c; q.Enqueue(k); } } }
        if (from[s] >= 0 && from[s] != s) way = new(from[s] % W + .5f, 0, from[s] / W + .5f); return way;
    }
}
#endif
