using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// The story: scenes with their own camera, what people say, and the two endings.
/// The King stopped the sun because his daughter was going to die at dusk. Pip is that daughter. You are the hand he broke off the dial.
public partial class Game
{
    // ---------- the film camera ----------
    Vector3 camA, camB, lookA, lookB; float camT, camLen = 1; bool filming, skip; public bool Filming => filming; int endChoice = -1;
    /// Moves the camera from a to b while it looks from la to lb.
    void Shot(Vector3 a, Vector3 la, Vector3 b, Vector3 lb, float time) { camA = a; camB = b; lookA = la; lookB = lb; camT = 0; camLen = time; zoom = 52; }
    float zoom = 52;
    void Shot(Vector3 a, Vector3 la, float drift = .4f) => Shot(a, la, a + (la - a).normalized * drift, la, 8);
    void Film()
    {
        if (P && P.Figure && (bare || Body.Regal >= 2)) P.Figure.HoldLamp(false);
        camT += Time.unscaledDeltaTime / camLen; float k = Mathf.Clamp01(camT); k = k * k * (3 - 2 * k); var at = Vector3.Lerp(camA, camB, k); var to = Vector3.Lerp(lookA, lookB, k); cam.fieldOfView = zoom; float hand = Time.unscaledTime * .35f; at += new Vector3(Mathf.PerlinNoise(hand, 3) - .5f, Mathf.PerlinNoise(7, hand) - .5f, 0) * .07f; at.y = Mathf.Max(at.y, World.I.Height(at.x, at.z) + .4f); var rot = Quaternion.LookRotation(to - at);
        cam.transform.SetPositionAndRotation(at + Shaken(rot), rot); Shader.SetGlobalVector("_Focus", at + Vector3.up * 60); look = P.transform.position + Vector3.up;
    }
    IEnumerator Pause(float t) { for (; t > 0 && !skip; t -= Time.deltaTime) { if (In.Pause) skip = true; yield return null; } }
    /// Shows one line and waits until it has been read or passed.
    IEnumerator Line(string who, string text)
    {
        // Long speeches are shown a few sentences at a time.
        if (text.Length > 118) { int cut = text.LastIndexOf(". ", 118); if (cut < 30) cut = text.IndexOf(". "); if (cut > 0) { yield return Line(who, text[..(cut + 1)]); yield return Line(who, text[(cut + 2)..]); yield break; } }
        if (skip) yield break; Hud.I.Caption(who, text); if (who != "") Sfx.Play("talk"); yield return null;
        for (float t = 0; t < 1.9f + text.Length * .058f; t += Time.deltaTime) { if (In.Pause) skip = true; if (skip || t > .25f && (In.Use || In.Attack)) break; yield return null; } Hud.I.Caption("", "");
    }
    IEnumerator Walk(Body who, Vector3 to, float speed)
    {
        while (!skip) { var d = to - who.transform.position; d.y = 0; if (d.magnitude < .06f) break; who.Facing = d.normalized; who.transform.position += Vector3.ClampMagnitude(d.normalized * speed * Time.deltaTime, d.magnitude); yield return null; } who.transform.position = new(to.x, 0, to.z);
    }
    /// What the running scene is called.
    public static string SceneName = "";
    void Scene(IEnumerator s) { var kind = s.GetType().Name; SceneName = kind.Contains('>') ? kind[1..kind.IndexOf('>')] : kind; SceneName = System.Text.RegularExpressions.Regex.Replace(SceneName, "[^A-Za-z0-9]", ""); skip = false; filming = true; Hud.I.Prompt = ""; Set(GameState.Scene); StartCoroutine(s); }
    void Cut() { filming = bare = false; if (P && P.Figure) P.Figure.HoldLamp(!P.LampOut); Hud.I.Caption("", ""); }
    static Vector3 At(float x, float y, float z) => new(x, y, z);
    static Vector3 Of(Vector2 p, float x, float y, float z) => new(p.x + x, y, p.y + z);

    // ---------- the beginning ----------
    void Begin() { Hud.I.Fade(); Scene(Opening()); }
    IEnumerator Opening()
    {
        P.Look(Vector3.forward); P.transform.position = At(31.6f, 0, 7); Sun.Day = .5f;
        Shot(Of(World.Dial, 0, 7, -15), Of(World.Dial, 0, 3, 2), Of(World.Dial, 0, 3, -11), Of(World.Dial, 0, 7, 12), 9); yield return Line("", "Long ago, the sun stopped above this valley. Nobody remembers who asked it to."); Hud.I.Fade();
        Shot(At(24, 2.2f, 24), At(30, 1, 30), At(27, 1.8f, 25), At(30, 1.2f, 30), 9); yield return Line("", "Under a noon that never ended the shadows shrank, and were gone. So were the people who cast them."); Hud.I.Fade(); Sun.Day = .15f; Sun.Snap();
        P.Figure.Act("kneel", 1, true); Shot(At(32.6f, .5f, 9.6f), At(31.6f, .7f, 7), At(33, 1.1f, 10.2f), At(31.6f, 1, 7), 8); yield return Pause(.4f); yield return Line("", "Then, one morning, the great dial cracked. A piece of it fell into the grass...");
        P.Figure.Rest(); Fx.Burst(P.transform.position + Vector3.up, 14, 2, Palette.Gold, Palette.GoldLight); Sfx.Play("lamp"); yield return Line("", "...and got up.");
        Shot(At(31.6f, 2.2f, 1.6f), At(31, 1.4f, 9), At(31.6f, 2, 2.4f), At(31, 2.4f, 12), 6); yield return Line("", "And the sun began to fall."); Sun.Day = .15f; Yaw = 0; pitch = 21; reach = 4; look = P.transform.position + Vector3.up; Cut(); Set(GameState.Playing); Hud.I.Banner("GNOMON", Palette.Gold);
    }

    // ---------- the village ----------
    void TalkVesper()
    {
        if (!Met) Talk("VESPER", () => { Met = true; Hud.I.Banner("FIND THE THREE HOURS", Palette.GoldLight); }, new[]
        {
            "You're awake. Good. I'm Vesper. I look after what's left of this village: me, the smith, and the little one.",
            "Someone on the hill broke the great dial. Three of its Hours are lost, and the Hollows sit on them like hens.",
            "If the sun sets while the dial is broken, it will never come up again.",
            "You can't touch a Hollow. Your SHADOW can. Stand so your shadow covers one, then CLICK to strike.",
            "A long shadow reaches far but hits softly. A short one hits like a hammer. The sun decides... unless you do.",
            "Press F to set your lantern down. Your shadow will point away from it. That is how you aim.",
            "West to the grove, east to the pond, north to the ruins. Bring the Hours home before dusk.", "The far roads lead further out: a mill, a marsh, a palace. You will be stronger if you walk them. ESC shows you the map.",
        });
        else if (HourCount == 0) Talk("VESPER", "Step away from the lantern to stretch your shadow. Step close to make it strong.", "If you see a shadow on the ground with nobody standing in it, strike it with yours. Five of us went missing.", "The Hours remember things. When you touch one, don't be frightened by what you see.");
        else if (HourCount == 1) Talk("VESPER", "So you saw him. The King. He wasn't always bright. He used to have the loudest laugh in the valley.", "His girl was ill that spring. I was the physician. I still have the bag.");
        else if (HourCount == 2) Talk("VESPER", "Yes. That was me by the water. I told him she would go when the sun went.", "I meant it kindly. He took it as an instruction.");
        else Talk("VESPER", "All three. Then you know what he did. And you know what's strapped to your back.", "You're the hand he broke off. You only ever wanted to turn.", "He shines from within, so your shadow will run from him. Put your lantern BEHIND you.", "And watch the ground. He marks it before he strikes. When he's tired enough he'll kneel. Then hit him with everything.");
    }
    void TalkPip()
    {
        if (!Met) Talk("PIP", "You've got a shadow! Can I look at it? I haven't got one.", "Vesper says I'm not a Hollow. I'm just... paused.");
        else if (HourCount == 0) Talk("PIP", "I've been eight for a really long time. Bram says he's been fifty for longer, and it's worse.", "Your shadow is longer in the morning. Does it hit softer when it's stretched thin?");
        else if (HourCount == 1) Talk("PIP", "I dreamed someone was carrying me through the trees. I could hear him laughing in his chest.", "I coughed a lot in the dream. I don't cough now. I don't do anything now.");
        else if (HourCount == 2) Talk("PIP", "There's a man on the hill who waves at me sometimes. He's so bright I can't see his face.", "I always wave back.");
        else Talk("PIP", "You're going up there, aren't you?", "Tell him I'm not scared of the dark. I never was. He was.");
    }

    // ---------- what the Hours remember ----------
    static readonly (string name, string[] text)[] Memories =
    {
        ("A MEMORY OF MORNING", new[] { "A king walks through the grove with his daughter on his shoulders.", "She is coughing. Then she is laughing at the coughing, and so he laughs too.", "\"When I'm nine,\" she says, \"I'll carry you.\"" }),
        ("A MEMORY OF AFTERNOON", new[] { "The physician kneels by the pond, washing her hands for longer than they need.", "\"She won't see the dark, sire. When the sun goes, she goes with it.\"", "The king looks at the sun for a long time. You are not supposed to do that." }),
        ("A MEMORY OF EVENING", new[] { "The king climbs the great dial with a hammer.", "\"Then it will not set,\" he says, and breaks off the hand.", "It falls a long way. It lands in the grass. It lies there for a hundred years, wanting to turn." }),
    };
    static Vector3 Round(Vector2 p, float x, float y, float z, float turn) => Of(p, 0, 0, 1) + Quaternion.Euler(0, turn, 0) * At(x, y, z - 1);
    /// How far to swing the camera so that no tree stands between it and the people.
    static float Unblocked(Vector2 site)
    {
        foreach (float turn in new[] { 0, 18, -18, 36, -36, 54, -54, 72, -72, 90, -90 })
        {
            bool open = true; foreach (var from in new[] { Round(site, .6f, 0, -4.4f, turn), Round(site, 1.2f, 0, -3.4f, turn) }) foreach (float x in new[] { -1.8f, -.9f, 0, .9f, 1.8f }) { var to = Of(site, x, 0, .6f); float len = (to - from).magnitude; for (float d = 0; d < len - .8f && open; d += .25f) { var q = Vector3.Lerp(from, to, d / len); open = !World.I.Solid(q.x, q.z); } }
            if (open) return turn;
        }
        return 0;
    }
    void Remember(int id, ShadeForm f)
    {
        bool all = HourCount == 3; Scene(Memory()); IEnumerator Memory()
        {
            var site = Sites[id]; float day = Sun.Day; Sfx.Tune("memory"); Hud.I.Tinted(true); Hud.I.Fade(); P.Figure.Act("lookup", 2, true); var ghosts = new List<GameObject>(); Body Ghost(string kind, float x, float z, Vector3 face) { var b = Person(kind, site + new Vector2(x, z)); b.Facing = face; b.Chatty = false; ghosts.Add(b.gameObject); return b; }
            var me = P.transform.position; P.transform.position = Of(site, -2.3f, 0, -.9f); P.Look(Vector3.forward); Sun.Day = id == 0 ? .2f : id == 1 ? .7f : .9f; var from = id == 2 ? World.Dial : site; Hud.I.Card(Memories[id].name, "");
            if (id == 0) { var dad = Ghost("father", 2.6f, 2.4f, Vector3.left); var girl = Ghost("pip", 2.6f, 2.4f, Vector3.left); girl.Lift = 1.52f; girl.Act("sit", 1, true); StartCoroutine(Walk(dad, Of(site, -2.5f, 0, 2.4f), .55f)); StartCoroutine(Walk(girl, Of(site, -2.5f, 0, 2.4f), .55f)); }
            else if (id == 1) { var v = Ghost("vesper", .9f, .4f, Vector3.left); v.Act("bowed", 1, true); Ghost("father", -.9f, .3f, Vector3.right).Act("lookup", 1.5f, true); }
            else { var b = Person("father", World.Dial + new Vector2(0, 7.4f)); ghosts.Add(b.gameObject); b.Facing = Vector3.forward; b.Act("forge", 1.4f, false, true); }
            if (id == 2) Shot(Of(World.Dial, -4.5f, 1.2f, 2.5f), Of(World.Dial, 0, 2, 8), Of(World.Dial, -3, 1.4f, 3.6f), Of(World.Dial, 0, 2, 8.6f), 16); else { float turn = Unblocked(site); Shot(Round(site, .6f, 1.7f, -4.4f, turn), Of(site, 0, 1.4f, 1), Round(site, 1.2f, 1.6f, -3.4f, turn), Of(site, 0, 1.3f, 1), 16); }
            yield return Pause(2.2f); foreach (var l in Memories[id].text) yield return Line("", l); foreach (var g in ghosts) Destroy(g);
            P.transform.position = me; P.Figure.Rest(); Sun.Day = day; Hud.I.Tinted(false); Hud.I.Fade(); Sfx.Tune("valley"); Cut();
            Talk("AN HOUR RETURNS", HourCount == 2 ? () => Scene(Interlude()) : null, new[] { $"The sun climbs back a little. You can now wear the shadow of the {f.Name}. {f.Info}", all ? "That was the last one. The gate to the great dial is open, north of the ruins." : $"Change shadows with Q, or with the keys 1 to {P.Forms.Count}." });
        }
    }

    // ---------- the King comes ----------
    void Arrive() { Hud.I.Fade(); P.TakeLamp(); Scene(Arrival()); }
    IEnumerator Arrival()
    {
        var c = World.Dial; Sfx.Tune(""); P.transform.position = Of(c, 0, 0, -7); P.Look(Vector3.forward); SummonKing(); var king = Boss.Figure; king.Visible = false; king.Lift = 26; king.Facing = Vector3.back; king.Act("kneel", 1, true); P.Figure.Act("lookup", 1.4f, true);
        Shot(Of(c, 1.6f, 1, -10), Of(c, 0, 2, 4), Of(c, 1.2f, 1.2f, -9.4f), Of(c, 0, 9, 9), 3.2f); yield return Pause(1.4f); Sfx.Play("charge"); yield return Pause(1.8f);
        // He falls out of the sun.
        king.Visible = true; for (float t = 0; t < .5f && !skip; t += Time.deltaTime) { king.Lift = 26 * (1 - t / .5f); Fx.Bit(Boss.transform.position + Vector3.up * king.Lift, Palette.GoldLight, 2, .14f); yield return null; }
        king.Lift = 0; Fx.Shake = 1.1f; Sfx.Play("slam"); Sfx.Play("break", .7f); Fx.Burst(Boss.transform.position + Vector3.up * .3f, 80, 9, Palette.Gold, Palette.Stone, Palette.GoldLight); P.Figure.Rest();
        Shot(Of(c, -3.4f, .7f, -2.6f), Of(c, 0, 1.6f, 3), Of(c, -2.4f, .7f, -1.6f), Of(c, 0, 2.9f, 3), 5); yield return Pause(1.5f); king.Act("guard", 1, true); yield return Pause(1.1f); yield return Line("NOON KING", "You came back.");
        Shot(Of(c, 1.6f, 3.5f, -.9f), Of(c, 0, 3.7f, 3), .3f); yield return Line("NOON KING", "I broke you off with my own hands, little piece of the clock. And you walked home."); Shot(Of(c, 1.2f, 1.4f, -3.9f), Of(c, 0, 1.5f, -7), .3f); yield return Line("NOON KING", "If the hand goes back, the sun goes down. If the sun goes down, she goes with it.");
        Shot(Of(c, -1.4f, 1.3f, -9.6f), Of(c, 0, 2.6f, 3), Of(c, -1, 1.7f, -9), Of(c, 0, 2.6f, 3), 4); yield return Line("NOON KING", "So. Come and be broken again.");
        king.Act("roar", 2.6f); yield return Pause(.6f); Sfx.Tune("boss"); if (!skip) Sfx.Play("roar"); Fx.Shake = 1; Shot(Of(c, 0, 1.1f, -1.9f), Of(c, 0, 3.2f, 3), Of(c, 0, .9f, -2.8f), Of(c, 0, 3, 3), 2.6f); Hud.I.Card("THE NOON KING", "who stopped the sun"); yield return Pause(2.4f);
        king.Act("guard", 1, true); king.Visible = true; king.Lift = 0; Sfx.Tune("boss"); Hud.I.Card("", ""); Hud.I.Fade(); Yaw = 0; pitch = 16; reach = 6; look = P.transform.position + Vector3.up; P.Figure.Rest(); Cut(); Set(GameState.Playing);
    }

    // ---------- the end ----------
    void Kneel() => Scene(Fallen());
    Body king => Boss.Figure;
    void Settle(Body b, Vector3 at, Vector3 face) { b.transform.position = at; b.Facing = face; b.Lift = 0; b.Chatty = false; }
    IEnumerator Fallen()
    {
        var c = World.Dial; Sfx.Tune(""); king.Act("stagger", 2, true); king.Flash(0); king.Glow = 0; king.Lift = 0; king.Tint = new Color(1, 1, 1, 1); var k = Boss.transform.position; var away = Of(c, 0, 0, 0) - k; away.y = 0; away = away.magnitude > 1 ? away.normalized : Vector3.back; var beside = Vector3.Cross(Vector3.up, away); Settle(P.Figure, k + away * 3.6f + beside * 1.9f, -away); Shot(k + away * 7 - beside * 1.2f + Vector3.up * 1.4f, k + Vector3.up * 1.9f, k + away * 8.2f - beside * .6f + Vector3.up * 2, k + Vector3.up * 1.7f, 3.5f); yield return Pause(2.6f); Hud.I.Fade();
        P.TakeLamp(); Sun.Gloom = .3f; Settle(king, Of(c, 0, 0, 3), Vector3.back); king.Act("kneel", 1, true); Settle(P.Figure, Of(c, 1.7f, 0, -.4f), Vector3.forward); World.I.Gate(false); Settle(child, Of(c, -.2f, 0, -8), Vector3.forward); Settle(vesper, Of(c, -2.6f, 0, -7), Vector3.forward);
        Shot(Of(c, -3, 1.3f, -2.6f), Of(c, 0, 1.5f, 3), .5f); yield return Line("NOON KING", "Do it, then. Put it back. I am so tired of holding it up.");
        Shot(Of(c, -2.6f, 1.5f, -1), Of(c, -.3f, .9f, -7), .6f); StartCoroutine(Walk(child, Of(c, -.1f, 0, .9f), 1.7f)); StartCoroutine(Walk(vesper, Of(c, -2.4f, 0, -2.4f), 1.5f)); Sfx.Tune("memory"); yield return Line("PIP", "You're the man who waves."); yield return Pause(1.4f);
        Shot(Of(c, -3.6f, 1.5f, -2.2f), Of(c, 0, 1.45f, 2.2f), .3f); yield return Line("NOON KING", "Pip. Don't look, love. It's bright."); child.Act("reach", 1.2f, true); yield return Line("PIP", "You're always bright. That's why I could never see your face."); yield return Line("PIP", "Papa. It's been the same day for so long. I'd like to see what happens next.");
        king.Act("bowed", 1, true); Shot(Of(c, 2.7f, 2, -3.6f), Of(c, .4f, 1.2f, 2), .6f); yield return Line("VESPER", "It's yours to decide, hand of the dial. It always was."); skip = false; Set(GameState.Choosing); Hud.I.Offer();
        while (endChoice < 0) yield return null; Set(GameState.Scene); skip = false; if (endChoice == 0) yield return Sunset(); else yield return Noon();
    }
    public void ChooseEnding(int i) { if (State == GameState.Choosing) { endChoice = i; Sfx.Play("hour"); } }

    /// Let the sun set. It was only ever that one day that was killing her, and now it is over.
    IEnumerator Sunset()
    {
        var c = World.Dial; Hud.I.Fade(); Sun.Gloom = 0; Settle(P.Figure, Of(c, 0, 0, -.6f), Vector3.forward); Shot(Of(c, 3.6f, 2.4f, -5), Of(c, 0, 1, 1), Of(c, 2.6f, 2, -4), Of(c, 0, 1, 1), 7); P.Figure.Act("kneel", 1, true); yield return Pause(.9f); Sfx.Play("hour"); Fx.Shake = .4f; Fx.Burst(Of(c, 0, .4f, 0), 50, 5, Palette.Gold, Palette.GoldLight); yield return Line("", "You kneel where you were broken, and set yourself back in place.");
        Sun.Day = .97f; Shot(Of(c, 0, 2.4f, -7), Of(c, 0, 2.2f, 4), Of(c, 0, 4.4f, -9.5f), Of(c, 0, 3, 6), 9); yield return Line("", "And after a hundred years of noon, it is suddenly, ordinarily, evening."); Hud.I.Fade();
        // His light goes out. Under it there is only a father.
        king.Visible = false; var dad = Person("father", c + new Vector2(.35f, 2.2f)); dad.Act("sitting", 1, true); dad.Facing = Vector3.back; Settle(child, Of(c, -.35f, 0, 2.1f), Vector3.back); child.Act("sitting", 1, true); Settle(vesper, Of(c, -2.4f, 0, 1.4f), At(1, 0, -.4f)); P.Figure.Rest(); Settle(P.Figure, Of(c, 2.3f, 0, .9f), At(-1, 0, .2f)); foreach (var l in new List<Lamp>(World.I.Lamps)) if (l.Range == 12) World.I.Lamps.Remove(l);
        var ember = new Lamp { Pos = Of(c, -.6f, 1.1f, .5f), Col = Palette.Gold * 1.1f, Range = 6, Flicker = .15f }; World.I.Lamps.Add(ember);
        Shot(Of(c, -1.6f, 1, -1.4f), Of(c, 0, .75f, 2.2f), .4f); yield return Line("PIP", "There you are."); yield return Line("THE KING", "There I am."); Shot(Of(c, 0, 1.3f, 5.6f), Of(c, 0, 2.4f, -8), Of(c, 0, .8f, 5.4f), Of(c, 0, 8, -10), 7); Sun.Night = 1; yield return Line("PIP", "It isn't scary at all. Look. There's so many of them."); yield return Pause(2);
        Hud.I.Fade(); Hollowed(c); Shot(Of(c, -7, 3.2f, -7.5f), Of(c, 0, 1, 0), Of(c, -5.4f, 2.6f, -7), Of(c, 0, 1.2f, 0), 9); yield return Line("", "All over the valley the shadows come home, and the people come home with them."); yield return Line("", "Somebody lights a lantern. Then everybody does. Nobody sleeps, in case they miss it.");
        Hud.I.Fade(); Shot(Of(c, 1.6f, .9f, -.2f), Of(c, 0, .7f, 2.2f), .3f); yield return Line("THE KING", "She's asleep. Vesper... is she..."); yield return Line("VESPER", "She's breathing. Clear as a bell."); yield return Line("VESPER", "It was that day that was killing her, you old fool. It only needed to end.");
        Hud.I.Fade(); World.I.Lamps.RemoveAll(l => l == ember || l.Flicker == .15f); foreach (var l in FindObjectsByType<Body>(FindObjectsSortMode.None)) if (l.name == "lantern") l.Visible = false; Sun.Night = 0; Sun.Day = .2f; child.Act("wave", 2.4f, false, true); child.transform.position = Of(c, 0, 0, -3.4f); child.Facing = Vector3.back; dad.Act("lookup", 1, true); dad.transform.position = Of(c, 1, 0, -3); Sun.Snap(); Settle(P.Figure, Of(c, -1, 0, -2.8f), Vector3.back);
        Shot(Of(c, .2f, .9f, -7.4f), Of(c, 0, 1.2f, -2), Of(c, .2f, 2.6f, -9.4f), Of(c, 0, 2.6f, 2), 10); yield return Line("", "And in the morning, there is a morning."); yield return Line("PIP", "Papa! Papa, I'm NINE!"); if (QuestsDone >= 6) { yield return Line("", "By evening there is a table in the square. Osric sings all forty verses. Nobody stops him."); yield return Line("", "Pip wears a red ribbon, and flies a kite, because the wind is back. The King holds the string. He has a very loud laugh."); } yield return Pause(1.2f); skip = false; yield return Coronation();
    }
    void Hollowed(Vector2 c) { int i = 0; foreach (var (k, x, z) in new[] { ("farmer", -3.6f, -2f), ("weaver", -4.4f, -.4f), ("miller", 3.8f, -2.2f), ("smith", 4.6f, -.2f), ("weaver", 2.6f, -3.8f), ("farmer", -2f, -4f) }) { var b = Person(k, c + new Vector2(x, z)); b.Chatty = false; b.Facing = At(-x, 0, 2 - z); b.Act(i++ % 2 == 0 ? "lookup" : "wave", 2.6f, i % 2 == 1, i % 2 == 0); var l = Person("lantern", c + new Vector2(x * .82f, z * .82f)); World.I.Lamps.Add(new Lamp { Pos = l.transform.position + Vector3.up * .5f, Col = Palette.Gold * 1.5f, Range = 5, Flicker = .15f }); } }

    /// Keep the noon. She stays eight, he stays bright, and nothing is ever lost or found again.
    IEnumerator Noon()
    {
        var c = World.Dial; Hud.I.Fade(); Sun.Gloom = 0; Sun.Day = .5f; king.Act("guard", 1, true); Settle(P.Figure, Of(c, 0, 0, -1.6f), Vector3.forward); child.Rest(); Settle(child, Of(c, .9f, 0, 1.6f), Vector3.back); Shot(Of(c, 3, 1.8f, -4.6f), Of(c, 0, 1.4f, 1.6f), .7f); yield return Line("", "You take the hand from your back, and hold it out to him."); Sfx.Play("break"); Fx.Shake = .5f; Fx.Burst(Of(c, 0, 1, .4f), 60, 6, Palette.Gold, Palette.GoldLight); yield return Line("NOON KING", "...Thank you.");
        Hud.I.Fade(); Shot(Of(c, 0, 5, -10), Of(c, 0, 2, 2), Of(c, 0, 9, -13), Of(c, 0, 5, 6), 12); yield return Line("", "The sun climbs to the top of the sky, and stays."); yield return Line("", "It is a beautiful day. It is always a beautiful day.");
        Hud.I.Fade(); vesper.Visible = false; king.Visible = true; Shot(Of(c, -1.4f, 1, -1.4f), Of(c, .6f, 1.1f, 2), .3f); yield return Line("PIP", "Papa? What day is it?"); yield return Line("NOON KING", "The same one, love."); yield return Line("PIP", "Oh.");
        Hud.I.Fade(); P.Figure.Act("lookup", 2, true); Settle(P.Figure, At(31.6f, 0, 7), Vector3.back); Shot(At(31.6f, 1.2f, 3.4f), At(31.6f, 1, 7), At(31.6f, 2.6f, .6f), At(31.6f, 1, 7), 12); yield return Line("", "You go back to the grass where you fell. Your shadow gets smaller every time you look."); P.Figure.Act("kneel", 1, true); yield return Line("", "Then you look, and it isn't there."); yield return Pause(1.4f); Finish("ENDLESS NOON", "Nothing in the valley will ever be lost again. Or found.");
    }
    void Finish(string title, string text) { Hud.I.Caption("", ""); End(GameState.Won, title, text); }
}
