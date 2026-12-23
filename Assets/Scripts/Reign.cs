using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// The second chapter. The sun moves again, the old King has put down his crown, and the valley asks you to pick it up.
/// Five days: hear people out in the morning, build at noon, ride out in the afternoon, hold the gate at night.
public partial class Game
{
    public bool Crowned { get; private set; } public int Today { get; private set; } = 1; public int Gold { get; private set; } = 18; public int Joy { get; private set; } = 5; public int Folk { get; private set; } = 31;
    enum Hour_ { Court, Works, Ride, Night, Bed, Last, Mask, Wards, Siege, Trial, After } Hour_ hour; int built, wave; float calmAt; bool melted, together; Body elder, mason; readonly List<Body> crowd = new(); string goal = "";
    static readonly Vector2 Hall = new(30, 109); static Vector3 In_(float x, float y, float z) => Of(Hall, x, y, z); static Vector3 F_(float x, float y, float z) => new(30 + x, y, 94.2f + z); static readonly Vector2 Seat = Hall + new Vector2(0, 4.2f), Table = Hall + new Vector2(-3.1f, 2.1f);
    public static readonly (string name, string info, int cost)[] Projects =
    {
        ("HIGH WALLS", "Four new towers. Fewer Hollows reach you at night.", 12), ("NEW HOUSES", "Room for thirty more, and more coin every morning.", 10), ("A SCHOOL IN THE RUINS", "Vesper will teach. Joy +2.", 10), ("LAMPS ON EVERY ROAD", "Nobody walks home in the dark. Joy +1.", 8), ("A HOUSE OF HEALING", "Your health grows by 40. Joy +1.", 10),
    };

    // ---------- close-ups ----------
    /// Looks somebody in the face, with a longer lens.
    void CloseUp(Body b, float side = .7f, float far = 2.5f, float lens = 34) { float h = b.Height * (b.Move is "sitting" ? .5f : .86f) - (b == P.Figure && Body.Regal >= 2 ? .24f : 0) - (b.Move is "sit" or "sitdown" ? .4f : 0); var f = b.Facing; f.y = 0; f = f.sqrMagnitude > .01f ? f.normalized : Vector3.back; var r = Vector3.Cross(Vector3.up, f); var at = b.transform.position + f * far + r * side + Vector3.up * h; var to = b.transform.position + Vector3.up * (h - .04f) - r * .12f; Shot(at, to, at - f * .28f, to, 7); zoom = lens; }
    Body Guest(string kind, float x, float z, Vector3 face) { var b = Person(kind, Hall + new Vector2(x, z)); b.Facing = face; b.Chatty = false; crowd.Add(b); return b; }
    void Dismiss() { foreach (var b in crowd) if (b) Destroy(b.gameObject); crowd.Clear(); }

    // ---------- the armour and the axe ----------
    // ---------- the crowning ----------
    IEnumerator Coronation()
    {
        Hud.I.Fade(); foreach (var b in FindObjectsByType<Body>(FindObjectsSortMode.None)) if (b.name is "father" or "lantern" or "farmer" or "weaver" or "miller" or "smith" && !people.Exists(n => n.Body == b) && b != smith) Destroy(b.gameObject); if (Boss) { var old = Boss.gameObject; Boss = null; Destroy(old); }
        Quiet(); if (!Practice) yield return Raising(); skip = false; if (Body.Regal == 0) { yield return ForgeStory(); skip = false; } Hud.I.Fade(); Sun.Held = true; Sun.Night = Sun.Gloom = 0; Sun.Day = .3f; Sun.Snap(); Sfx.Tune("memory"); vesper.Visible = true; Settle(vesper, At(World.VesperPos.x, 0, World.VesperPos.y), Vector3.back);
        Shot(F_(-16, 13, -34), F_(0, 6, 6), F_(-9, 9, -30), F_(0, 8, 8), 9); yield return Line("", "A castle is a promise. Somebody has to live in it, and keep it."); yield return Line("", "They come up the red road at first light, all of them, and they have already decided who.");
        Hud.I.Fade(); child.Rest(); Settle(child, In_(1.6f, 0, 3.4f), At(-1, 0, -.2f)); Settle(P.Figure, In_(0, 0, 2.6f), Vector3.forward); Settle(elder, In_(0, 0, 4.1f), Vector3.back); int i = 0; foreach (var (k, x, z) in new[] { ("farmer", -2.3f, 1f), ("weaver", 2.4f, .6f), ("miller", -2.5f, -1f), ("smith", 2.5f, -1.2f), ("weaver", -2.2f, -3f), ("farmer", 2.3f, -3.1f), ("miller", 2.6f, -5f), ("vesper", -2.4f, 2.7f) }) { var b = Guest(k, x, z, At(-x * .4f, 0, 1)); if (i++ % 3 == 1) b.Act("lookup", 2, true); }
        Shot(In_(0, 1.7f, -7.4f), In_(0, 1.4f, 4), In_(0, 1.9f, -2.2f), In_(0, 1.4f, 4), 6); yield return Line("THE OLD KING", "I wore this for a hundred years, and I only ever used it to hold one thing still."); CloseUp(elder, -.45f, 1.15f, 46); yield return Line("THE OLD KING", "It isn't for that. I think it is for noticing people."); CloseUp(child, .5f, 2.2f); yield return Line("PIP", "You have to kneel. I practised. I'm the one who says when.");
        P.Figure.Act("kneel", 1, true); elder.Act("reach", 1.2f, true); Shot(In_(-2.4f, 1, 1.4f), In_(0, 1.1f, 3.2f), In_(-1.8f, 1.2f, 1.7f), In_(0, 1.2f, 3.2f), 4); zoom = 44; yield return Pause(1.8f); yield return Line("PIP", "Now!"); Sfx.Play("hour"); Fx.Burst(In_(0, 1.5f, 2.6f), 60, 4, Palette.Gold, Palette.GoldLight); Hud.I.Fade(); P.Dress(2); elder.Rest(); Settle(elder, In_(-1.7f, 0, 3.9f), At(1, 0, -.6f)); P.Figure.Rest(); Settle(P.Figure, In_(0, 0, 3.4f), Vector3.back); foreach (var b in crowd) b.Act("wave", 2.4f, false, true); child.Act("wave", 2, false, true);
        var me = P.transform.position; Shot(me + At(.7f, .4f, -2.9f), me + At(0, .9f, 0), me + At(.2f, 1.7f, -3.1f), me + At(0, 1.6f, 0), 4.5f); Hud.I.Card(Body.Hero == 1 ? "THE QUEEN OF EVENING" : "THE KING OF EVENING", "who was once the hand of a clock"); yield return Pause(4); Hud.I.Card("", ""); yield return Enthroned(); Shot(In_(1.1f, 1.9f, 4.7f), In_(0, 1.2f, -4), In_(.7f, 2, 4.4f), In_(0, 1.3f, -6), 5); yield return Line("BRAM", "Speech!"); yield return Line("", "You think about it for a while. Then you ask if anybody needs anything."); yield return Line("OSRIC", "Actually...");
        // Played as one piece, a year goes by here, and the mask comes next.
        if (straight) { Dismiss(); child.Rest(); Crowned = true; Q("iron").State = 2; Today = 6; built = 31; Joy = 14; Folk = 101; skip = false; yield return Envoy(); skip = false; filming = true; Set(GameState.Scene); yield return Masking(); straight = false; yield return Onward(); yield break; }
        Dismiss(); child.Rest(); Settle(child, In_(2.4f, 0, 2.2f), At(-1, 0, -.4f)); Q("iron").State = 2; Crowned = true; Dawn(false); P.transform.position = In_(0, 0, 1.4f); P.Look(Vector3.forward); Yaw = 0; pitch = 12; look = P.transform.position + Vector3.up; Hud.I.Fade(); Cut(); Set(GameState.Playing); Hud.I.Banner("THE FIRST DAY", Palette.Gold);
    }
    /// The walk up the steps, and the sitting down.
    IEnumerator Enthroned()
    {
        // Up the steps, seen from behind and below.
        var me = P.Figure; me.Rest(); Settle(elder, In_(-3.1f, 0, 2.3f), At(1, 0, 1)); Settle(child, In_(2.7f, 0, 2.1f), At(-1, 0, 1)); foreach (var b in crowd) { b.Rest(); b.Facing = At(In_(0, 0, 0).x - b.transform.position.x, 0, 7); } Sfx.Tune("memory"); Settle(me, In_(0, 0, 2.2f), Vector3.forward); Shot(In_(.7f, .6f, -1.2f), In_(0, 2.2f, 7), In_(.3f, 1.2f, 2), In_(0, 2.4f, 8), 5.5f); float Step(float z) => z < 5 ? 0 : z < 5.35f ? .15f : z < 5.65f ? .3f : .46f;
        for (float z = 2.2f; z < 5.95f && !skip; z += 1.05f * Time.deltaTime) { var p = me.transform.position; me.transform.position = In_(0, Mathf.MoveTowards(p.y, Step(z + .15f), .9f * Time.deltaTime), z); yield return null; } me.transform.position = In_(0, .46f, 5.95f); yield return Line("", "It was built for somebody who never once sat down.");
        // He turns round, and there they all are.
        Shot(In_(1.5f, 1.5f, 2.6f), In_(0, 1.75f, 6), In_(.9f, 1.4f, 3), In_(0, 1.75f, 6), 4); for (float t = 0; t < 1.5f && !skip; t += Time.deltaTime) { float a = Mathf.SmoothStep(0, 180, t / 1.5f) * Mathf.Deg2Rad; me.Facing = At(Mathf.Sin(a), 0, Mathf.Cos(a)); yield return null; } me.Facing = Vector3.back; yield return Pause(.9f);
        // Slowly, with both hands on the arms of it.
        Shot(In_(-2.1f, 1.5f, 3.6f), In_(0, 1.35f, 6.3f), In_(-1.7f, 1.35f, 3.4f), In_(0, 1.3f, 6.4f), 3.6f); yield return Pause(.35f); me.SitTime = 1.35f; me.Act("sitdown", 1.6f, true); for (float t = 0; t < 1.35f && !skip; t += Time.deltaTime) { me.transform.position = In_(0, .46f, Mathf.Lerp(5.95f, 6.5f, Mathf.SmoothStep(0, 1, t / 1.35f))); yield return null; }
        me.transform.position = In_(0, .46f, 6.5f); me.Facing = Vector3.back; Sfx.Play("stomp", .7f); Fx.Shake = .3f; Fx.Burst(In_(0, .9f, 6.1f), 14, 1.6f, Palette.GoldLight, Palette.PathDark); yield return Pause(.9f);
        // The hand closes on the arm of the throne.
        Shot(In_(-1.35f, 1.55f, 5), In_(-.55f, 1.2f, 6.25f), In_(-1.2f, 1.45f, 5.1f), In_(-.5f, 1.22f, 6.25f), 3); zoom = 36; yield return Pause(1.7f);
        foreach (var b in crowd) b.Act("bowed", 2, true); Shot(In_(0, .9f, .4f), In_(0, 1.9f, 6.5f), In_(0, 1.25f, 2.6f), In_(0, 2.1f, 6.5f), 6); Sfx.Play("hour"); Fx.Burst(In_(0, 3.4f, 6.6f), 80, 5, Palette.Gold, Palette.GoldLight, Palette.Rose); Hud.I.Card("THE EVENING THRONE", ""); yield return Pause(4); Hud.I.Card("", "");
        Shot(In_(.8f, 1.85f, 4.5f), In_(0, 1.72f, 6.5f), In_(.45f, 1.85f, 4.7f), In_(0, 1.74f, 6.5f), 5); zoom = 38; yield return Line("", "It fits. That is the worst thing about it."); Shot(In_(0, 2, -10), In_(0, 2.6f, 6), In_(0, 2.4f, -5), In_(0, 2.6f, 6), 7); yield return Line("", "Outside, on time, the sun begins to set."); foreach (var b in crowd) b.Act("wave", 2.4f, false, true); me.SitTime = .02f;
    }
    void Court() { elder = Person("father", Hall + new Vector2(2.6f, 3.4f)); mason = Person("weaver", Table + new Vector2(-1.1f, .6f)); mason.Facing = At(1, 0, -.4f); people.Add(new() { Name = "THE OLD KING", Body = elder, At = Hall + new Vector2(2.6f, 3.4f), Speak = () => Talk("THE OLD KING", Advice[Mathf.Min(Today, 7) - 1]) }); people.Add(new() { Name = "WREN", Body = mason, At = Table, Speak = Works }); people.RemoveAll(n => n.Name == "PIP"); Castlefolk(); people.Add(new() { Name = "PIP", Body = child, At = Hall + new Vector2(2.4f, 2.2f), Speak = () => Talk("PIP", Pips[Mathf.Min(Today, 7) - 1]) }); }
    static readonly string[] Advice = { "Sit down when they talk to you. I never did. It frightened them.", "Money is only a way of saying what you care about. I spent mine on a ladder to the sun.", "You are tired. Good. I was never tired. That should have worried somebody.", "I dreamed about it last night. The crown. It was asking if I was still using my head.", "Whatever is wearing it, it learned everything it knows from me. So: it will not know when to stop.", "I wore a crown so that I would not have to feel something. Be careful what that is for you.", "I slept until noon today. Noon! It went over by itself, and I missed it. Best morning of my life." };
    static readonly string[] Pips = { "Papa snores. He never used to sleep, so nobody knew!", "I'm nine and eleven days. I'm counting ALL of them.", "Can I have a job? I could be in charge of the dog.", "I had a bad dream about noon. You were in it. You turned it off.", "Are you scared? I was, when it got dark the first time. Then there were stars. So.", "Is it still you in there? Blink twice. ...I can't see if you're blinking.", "Everybody clapped! I clapped the most. My hands are still buzzing. Do you want to go and look at things?" };

    // ---------- a day ----------
    void Dawn(bool tax)
    {
        if (Ended) { Morning(); return; } if (Today >= 6) { Year(); return; } hour = Today >= 5 ? Hour_.Last : Hour_.Court; Sun.Held = true; Sun.Night = 0; Sun.Gloom = Today >= 5 ? .35f : 0; Sun.Day = .2f; Sun.Snap(); if (tax) Gold += 5 + Folk / 9; if (elder) { elder.Facing = At(-1, 0, -.3f); child.Facing = At(-1, 0, -.3f); } P.Heal(999); goal = Today >= 5 ? "Ride to the Great Dial. Something is waiting there" : "Sit in judgement at the throne"; Keep();
    }
    static readonly (Vector2 at, string name, string news, string done)[] Rides =
    {
        (World.Mill, "the mill", "Hollows at the mill. The sails have stopped again.", "The sails turn. Tolly sends a sack of flour as big as he is, and a bill for half of it."), (World.Garden, "the Queen's garden", "They are walking in circles in the Queen's garden, and treading on the roses.", "The roses stand up again. Somebody has left one on your saddle. You do not have a horse."),
        (World.Tower, "the star tower", "There is a light in the star tower. Nobody lit it.", "On the clerk's desk, in wet ink: IT HAS NO HEAD. IT WANTS ONE."), (World.Quarry, "the quarry", "Something has been dug up in the quarry. From below.", "The hole is the shape of a crown. The edges are still warm."),
    };
    void Reigning()
    {
        var p = new Vector2(P.transform.position.x, P.transform.position.z); bool seat = (p - Seat).magnitude < 1.7f; int left = 0; foreach (var e in Enemies) if (e && e.Site >= 20) left++;
        switch (hour)
        {
            case Hour_.Court: if (seat) { Hud.I.Prompt = "E  SIT IN JUDGEMENT"; if (In.Use) Judge(); } break;
            case Hour_.Works: goal = built == 31 ? "Tell Wren there is nothing left to build" : "Talk to Wren about what to build"; break;
            case Hour_.Ride: var r = Rides[Today - 1]; goal = $"Ride out to {r.name}" + (left > 0 ? $"  ({left} left)" : ""); if (left == 0) { Gold += 7; Joy++; hour = Hour_.Night; Sun.Day = .8f; goal = "Get back to the castle before dark"; Talk("", r.done, "The valley is grateful: 7 gold, and a little more joy."); } break;
            case Hour_.Night: if (wave == 0) { if ((p - World.Yard).magnitude < 6.5f) Scene(Alarm()); } else if (left == 0) { if (wave < 2 + (Today > 2 ? 1 : 0)) Raid(); else { wave = 0; hour = Hour_.Bed; goal = "Go back to the throne and rest"; Sfx.Tune("valley"); Sfx.Play("level"); Hud.I.Banner("THE GATE HELD", Palette.Gold); Gold += 5; } } else goal = $"Hold the castle  ({left} left)"; break;
            case Hour_.Bed: if (seat) { Hud.I.Prompt = "E  REST"; if (In.Use) Scene(Nightfall()); } break;
            case Hour_.Mask: case Hour_.Wards: case Hour_.Siege: Masked(p, left); break;
            case Hour_.Trial: Trying(left); break;
            case Hour_.After: Free(p, seat, left); break;
            case Hour_.Last: if (!Guard && wave == 0 && (p - World.Dial).magnitude < 8.5f) Scene(Challenge()); else if (wave == 1 && left == 0 && !Guard) { wave = 2; Scene(Epilogue()); } break;
        }
    }

    // ---------- the morning: people who want something ----------
    class Plea { public string Who, Figure, Text; public (string say, string cost, int gold, int joy, int folk, string then)[] Ways; }
    static readonly Plea[] Pleas =
    {
        new() { Who = "MAUDE", Figure = "weaver", Text = "There are forty strangers at the south gate. They fell asleep on the far side of the hill when the noon came, and woke up last week. They have nothing. Some of them have shoes.", Ways = new[] { ("Open the gate.", "-5 gold, more people, joy +1", -5, 1, 40, "By evening nobody can tell which ones were strangers, except that they are the ones washing up."), ("Give them bread, and a map.", "-2 gold, joy -1", -2, -1, 0, "They thank you. They are very polite about it. It would have been easier if they were not.") } },
        new() { Who = "TOLLY", Figure = "miller", Text = "There's one well and two families, and they've each got a bucket, if you follow me. Last night one of the buckets was used as a hat. By somebody who didn't want it.", Ways = new[] { ("Dig a second well.", "-6 gold, joy +2", -6, 2, 0, "The second well turns out to be sweeter. Now they argue about that, but over dinner."), ("They share. A day each.", "joy -1, +3 gold in fines", 3, -1, 0, "It works. It works the way a stone in a shoe works.") } },
        new() { Who = "VESPER", Figure = "vesper", Text = "Three people woke up without a shadow this morning. It is starting again. They want to know whether to be frightened, and I would rather not be the one who tells them.", Ways = new[] { ("Tell them the truth, and stand watch.", "joy +1, you strike harder", 0, 1, 0, "You stand in the square and say it. Nobody runs. Bram starts handing out hammers."), ("Tell them it is nothing.", "joy -2", 0, -2, 0, "They nod. They have been told it was nothing before. For about a hundred years.") } },
        new() { Who = "THE OLD KING", Figure = "father", Text = "It was the crown. I threw it down the well of the dial, and it has climbed out. It is empty, and it cannot bear it. It will come for a head. Mine, I expect. Let me go to it.", Ways = new[] { ("No. We go together.", "joy +1, he will fight beside you", 0, 1, 0, "He looks at you for a long time. \"Nobody has said that to me,\" he says, \"since Ilse.\""), ("Stay with Pip. I will go.", "he gives you his strength: health +40", 0, 0, 0, "He takes off his ring and puts it over your gauntlet. It is far too big. It fits.") } },
    };
    void Judge()
    {
        var q = Pleas[Today - 1]; Scene(Hear()); IEnumerator Hear()
        {
            Hud.I.Fade(); P.TakeLamp(); Settle(P.Figure, In_(0, .46f, 6.5f), Vector3.back); P.Figure.Act("sit", 1, true); Body b = q.Who == "THE OLD KING" ? elder : Guest(q.Figure, 0, -3, Vector3.forward); b.CastsShadow = Today != 3 || b != crowd[^1]; if (b == elder) Settle(b, In_(0, 0, -3), Vector3.forward); StartCoroutine(Walk(b, In_(0, 0, 1.6f), 1.8f));
            Shot(In_(2.6f, 2.6f, 8.2f), In_(0, 1, 0), In_(2, 2.3f, 7.8f), In_(0, 1, 1), 5); yield return Pause(2.2f); b.Facing = Vector3.forward; b.Chatty = true; CloseUp(b, .8f, 2.6f); yield return Line(q.Who, q.Text); Shot(In_(-1, 1.9f, -.1f), In_(.1f, 1.5f, 6), .3f); zoom = 40; yield return Pause(.4f); if (q.Ways[0].gold < -Gold) Gold = -q.Ways[0].gold; int pick = -1; Ask(q.Who, "What do you say?", new[] { (q.Ways[0].say, q.Ways[0].cost), (q.Ways[1].say, q.Ways[1].cost) }, false, i => pick = i); while (pick < 0) yield return null; Set(GameState.Scene); skip = false;
            var way = q.Ways[pick]; Gold = Mathf.Max(0, Gold + way.gold); Joy += way.joy; Folk += way.folk; if (Today == 3 && pick == 0) P.Edge++; if (Today == 4) { together = pick == 0; if (!together) { P.MaxHp += 40; P.Heal(999); } } CloseUp(b, -.7f, 2.4f); b.Act(way.joy > 0 ? "wave" : "bowed", 1.8f, way.joy <= 0); yield return Line("", way.then);
            Dismiss(); elder.Rest(); Settle(elder, In_(2.6f, 0, 3.4f), At(-1, 0, -.3f)); P.Figure.Rest(); P.transform.position = In_(0, 0, 3.6f); P.Look(Vector3.back); Yaw = 180; hour = Hour_.Works; Sun.Day = .42f; Hud.I.Fade(); Cut(); Set(GameState.Playing);
        }
    }

    // ---------- noon: what to build ----------
    void Works()
    {
        if (hour != Hour_.Works) { Talk("WREN", hour == Hour_.Court ? "After court. I need you in a deciding mood." : "Plaster takes a day. Even for a king."); return; }
        var rows = new List<(string, string)>(); var ids = new List<int>(); for (int pass = 0; pass < 2; pass++) for (int i = 0; i < Projects.Length; i++) if ((built & 1 << i) == 0 && Gold >= Projects[i].cost == (pass == 0)) { rows.Add(($"{Projects[i].name}   {Projects[i].cost} gold", Projects[i].info)); ids.Add(i); } int rest = rows.Count; for (int i = 0; i < ids.Count; i++) if (Gold < Projects[ids[i]].cost) { rest = i; break; } rows.Insert(rest, ("That is all for today", "Ride out, and see to the valley.")); ids.Insert(rest, -1);
        Ask("WREN THE MASON", $"What shall we build?   {Gold} gold", rows.ToArray(), false, i => { if (ids[i] < 0) { Set(GameState.Playing); Rideout(); return; } int id = ids[i]; if (Gold < Projects[id].cost) { Set(GameState.Playing); Hud.I.Banner("NOT ENOUGH GOLD", Palette.Rose); return; } Gold -= Projects[id].cost; Scene(Building(id)); });
    }
    void Built(int id, bool show) { built |= 1 << id; World.I.Work(id); if (!show) return; if (id == 1) Folk += 30; if (id == 2) Joy += 2; if (id is 3 or 4) Joy++; if (id == 4) { P.MaxHp += 40; P.Heal(999); } }
    IEnumerator Building(int id)
    {
        Hud.I.Fade(); var (at, h) = id switch { 0 => (F_(0, 0, 10), 7f), 1 => (Of(World.Cross, 0, 0, -1), 2f), 2 => (Of(World.Ruins, 3, 0, 2), 2f), 3 => (Of(World.Cross, 0, 0, -8), 1.5f), _ => (Of(World.Garden, 3, 0, 2), 2f) }; float r = id == 0 ? 42 : id == 1 ? 13 : 9; var a = at + At(-r * .55f, r * .45f, -r * .8f); Shot(a, at + Vector3.up * h, a + At(r * .4f, -r * .08f, r * .06f), at + Vector3.up * h, 7);
        for (int i = 0; i < 5; i++) { Sfx.Play("anvil", .6f); Fx.Burst(at + At(Random.Range(-2f, 2), 1, Random.Range(-2f, 2)), 14, 3, Palette.PathDark, Palette.Plaster); yield return Pause(.22f); } Built(id, true); Sfx.Play("slam", .5f); Fx.Shake = .3f; Fx.Burst(at + Vector3.up, 60, 6, Palette.PathDark, Palette.Plaster, Palette.Gold); if (id == 3) { Sun.Day = .97f; Sun.Snap(); }
        Hud.I.Card(Projects[id].name, "built in the reign of the clock's hand"); yield return Pause(3); yield return Line("WREN", id switch { 0 => "Taller than my ambitions, that is, and I'm an ambitious woman.", 1 => "Thirty beds. I counted them twice, because I kept getting a lump in my throat.", 2 => "Vesper wants a bell. I said how loud. She said yes.", 3 => "Look at that. You could read a letter from here to the pond.", _ => "White walls. Big windows. It smells of mint already." }); Hud.I.Card("", ""); Sun.Day = .42f; Sun.Snap(); Hud.I.Fade(); Cut(); Set(GameState.Playing);
    }
    void Rideout()
    {
        hour = Hour_.Ride; Sun.Day = .6f; var r = Rides[Today - 1]; Kind[] who = Today switch { 1 => new[] { Kind.Wisp, Kind.Wisp, Kind.Wisp, Kind.Hound, Kind.Hound }, 2 => new[] { Kind.Moth, Kind.Moth, Kind.Moth, Kind.Wisp, Kind.Wisp, Kind.Hound }, 3 => new[] { Kind.Moth, Kind.Moth, Kind.Hound, Kind.Hound, Kind.Stag }, _ => new[] { Kind.Stag, Kind.Stag, Kind.Hound, Kind.Hound, Kind.Moth, Kind.Moth } }; for (int i = 0; i < who.Length; i++) { float a = i * 6.28f / who.Length; Enemy.Spawn(who[i], r.at + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 3, 10, null, 30 + Today * 14 + (who[i] == Kind.Stag ? 90 : 0)).Site = 20; }
        Talk("WREN", r.news, "Off you go, then. I'll mind the plaster.");
    }

    // ---------- the night ----------
    IEnumerator Alarm()
    {
        wave = 1; Hud.I.Fade(); Sun.Day = .93f; Sfx.Tune("boss"); Sfx.Play("hour"); Dismiss();
        // They come up the causeway between the lamps, in rows, and each day they look a little more like an army.
        P.transform.position = F_(0, 0, -9.6f); P.Look(Vector3.back); var glows = new List<Lamp>(); for (int i = 0; i < 9; i++) { string kind = Today == 2 && i % 3 == 1 ? "hound" : Today >= 3 && (Today == 4 || i < 3) && i % 3 != 1 ? "knight" : "wisp"; var at = F_((i % 3 - 1) * 1.15f, 0, -20.5f - i / 3 * 1.9f); var b = Person(kind, new Vector2(at.x, at.z)); b.Chatty = false; b.Facing = Vector3.forward; b.Speed = 1; crowd.Add(b); if (i % 3 == 1) { var l = new Lamp { Pos = at + Vector3.up * 1.6f, Col = Palette.Ember * 1.3f, Range = 5, Flicker = .2f }; glows.Add(l); World.I.Lamps.Add(l); } }
        IEnumerator March() { while (crowd.Count > 0) { for (int i = 0; i < crowd.Count; i++) if (crowd[i]) { crowd[i].transform.position += Vector3.forward * (.62f * Time.deltaTime); if (i % 3 == 1 && i / 3 < glows.Count) glows[i / 3].Pos = crowd[i].transform.position + Vector3.up * 1.6f; } yield return null; } } StartCoroutine(March());
        Shot(F_(1.7f, 2.3f, -11.4f), F_(-.2f, 1, -21), F_(1.1f, 1.7f, -12.2f), F_(-.1f, 1.1f, -20), 6); zoom = 46; yield return Pause(.6f); yield return Line("WREN", Today switch { 1 => "Lights on the south road. They're not carrying them. They ARE them.", 2 => "They're back, and they've brought the big dogs!", 3 => "Your Majesty. They are walking in step.", _ => "That's all of them. That must be all of them there are." });
        Dismiss(); foreach (var l in glows) World.I.Lamps.Remove(l); Shot(F_(1.3f, .8f, -12.8f), F_(0, 1.5f, -9.6f), F_(1, .7f, -12.2f), F_(0, 1.6f, -9.6f), 2); P.Figure.Armed = 3; P.Figure.Act("roar", 1.4f); zoom = 42; yield return Pause(1.5f); P.Figure.Rest(); P.Look(Vector3.back); Yaw = 180; wave = 0; Cut(); Hud.I.Fade(); Set(GameState.Playing); Hud.I.Banner("HOLD THE CASTLE", Palette.Rose); Raid();
    }
    void Raid()
    {
        wave++; int n = 3 + Today + wave - ((built & 1) != 0 ? 2 : 0); var doors = new[] { new Vector2(0, -6), new(-15.5f, 0), new(15.5f, 0) }; for (int i = 0; i < n; i++) { var k = i % 4 == 3 && Today > 1 ? Kind.Moth : i % 3 == 1 ? Kind.Hound : Kind.Wisp; var e = Enemy.Spawn(k, World.Yard + doors[(i + wave) % ((built & 1) != 0 ? 2 : 3)] + Random.insideUnitCircle * 1.6f, 20, Today > 2 && k == Kind.Wisp ? "knight" : null, 26 + Today * 12); e.Rouse(); }
        if (wave == 3) { Guard = Enemy.Spawn(Today == 3 ? Kind.Hound : Kind.Stag, World.Yard + doors[0], 20, Today == 3 ? "bear" : "knight", 320 + Today * 50, 1.35f, Today == 3 ? "THE GATE-BREAKER" : "THE CROWN'S HERALD"); } Hud.I.Banner(wave == 1 ? "HOLD THE CASTLE" : wave == 2 ? "MORE OF THEM" : "SOMETHING LARGE", Palette.Rose); Sfx.Play("charge");
    }
    IEnumerator Nightfall()
    {
        int d = Today; Hud.I.Fade(); Sfx.Tune("memory"); Sun.Gloom = 0; Sun.Night = 1; Sun.Day = .97f; Sun.Snap(); P.Figure.Act("sitting", 1, true); Settle(P.Figure, F_(-.7f, 0, -10.8f), Vector3.back); Settle(d == 3 ? elder : child, F_(.5f, 0, -10.9f), Vector3.back); var by = d == 3 ? elder : child; by.Act("sitting", 1, true);
        Shot(F_(.2f, 1.2f, -8.4f), F_(0, .95f, -11.4f), F_(.2f, 1.5f, -7.6f), F_(0, 2.6f, -15), 12); yield return Pause(1);
        foreach (var (who, say) in d switch
        {
            1 => new[] { ("PIP", "What's it like, being king?"), ("", "Heavy, you tell her. And people keep asking you where things are."), ("PIP", "Papa says he never once knew where anything was."), ("PIP", "He says that was the trouble.") },
            2 => new[] { ("PIP", "That one's called the Ladle. That one's the Goose. I made that one up."), ("PIP", "Did you have a mama? Before you were a clock?"), ("", "You had a clockmaker. She hummed. You think that might be the same thing."), ("PIP", "I think so too.") },
            3 => new[] { ("THE OLD KING", "I can hear it at night. It hums, you know. One note. It's the note I used to hold."), ("THE OLD KING", "I thought that if I never let go, nothing could be taken."), ("THE OLD KING", "But you cannot pick anything up, either. Not with your hands full."), ("", "You sit there until the frogs start. It seems to help.") },
            _ => new[] { ("PIP", "You're going tomorrow, aren't you. To the dial."), ("PIP", "When I was sick, Vesper used to say, 'see you in the morning.' Every night. Even when it was never night."), ("PIP", "So. See you in the morning."), ("", "See you in the morning, you say.") },
        }) { if (who != "") { if (Random.value < .6f) CloseUp(by, -.6f, 2); else Shot(F_(2.4f, 1.1f, -13.6f), F_(0, .9f, -10.8f), .4f); } else Shot(F_(0, 1.1f, -8.6f), F_(0, 1.1f, -12), F_(0, 1.4f, -8), F_(0, 2.2f, -15), 6); yield return Line(who, say); }
        yield return Pause(1); by.Rest(); Settle(child, In_(2.4f, 0, 2.2f), At(-1, 0, -.4f)); Settle(elder, In_(2.6f, 0, 3.4f), At(-1, 0, -.3f)); P.Figure.Rest(); Today++; wave = 0; int tax = 5 + Folk / 9; Dawn(true); Hud.I.Fade(); P.transform.position = In_(0, 0, 1.4f); P.Look(Vector3.forward); Yaw = 0; Shot(F_(-14, 9, -31), F_(0, 7, 4), F_(-10, 11, -32), F_(0, 9, 6), 6); Hud.I.Card(new[] { "", "", "THE SECOND DAY", "THE THIRD DAY", "THE FOURTH DAY", "THE LAST DAY" }[Today], $"{Folk} people   joy {Joy}   {tax} gold in taxes"); Sfx.Tune("valley"); yield return Pause(3.4f); Hud.I.Card("", ""); look = P.transform.position + Vector3.up; Hud.I.Fade(); Cut(); Set(GameState.Playing);
    }

    // ---------- the last day ----------
    IEnumerator Challenge()
    {
        var c = World.Dial; Hud.I.Fade(); Sfx.Tune(""); P.TakeLamp(); Settle(P.Figure, Of(c, 0, 0, -4.4f), Vector3.forward); if (together) { Settle(elder, Of(c, -1.8f, 0, -4.8f), Vector3.forward); } Sun.Gloom = .55f; var a = Person("knight", c + new Vector2(0, 3.4f)); a.Grow(1.9f); a.Facing = Vector3.back; a.Act("kneel", 1, true); Shot(Of(c, 0, 1.1f, -8), Of(c, 0, 1.8f, 3), Of(c, 0, 1.5f, -6.6f), Of(c, 0, 1.8f, 3), 5); yield return Line("", "It is sitting where he used to stand. It has put on every suit of armour it could find.");
        CloseUp(a, .9f, 4.2f, 40); a.Act("lookup", 2, true); yield return Line("THE EMPTY CROWN", "KING. SIT. HOLD STILL."); if (together) { CloseUp(elder, .6f); yield return Line("THE OLD KING", "No. I've a daughter to put to bed."); } CloseUp(P.Figure, -.6f); yield return Line("", "You are the hand of a clock. Holding still is the one thing you were never made to do."); a.Act("roar", 1.4f); Fx.Shake = .8f; Sfx.Play("roar"); Shot(Of(c, 1.6f, .8f, -2.6f), Of(c, 0, 2.4f, 3), .5f); Hud.I.Card("THE EMPTY CROWN", "that only knows how to be worn"); yield return Pause(2); Hud.I.Card("", ""); Destroy(a.gameObject); Muster();
        Yaw = 0; pitch = 14; Cut(); Set(GameState.Playing); Sfx.Tune("boss");
    }
    void Muster() { wave = 1; goal = "Put the crown to rest"; Guard = Enemy.Spawn(Kind.Stag, World.Dial + new Vector2(0, 3.4f), 22, "knight", together ? 1300 : 1500, 1.9f, "THE EMPTY CROWN"); Guard.Rouse(); }
    IEnumerator Epilogue()
    {
        var c = World.Dial; foreach (var o in Orbs.ToArray()) o.Pop(); Hazard.Clear(); P.Heal(999); Hud.I.Fade(); Sun.Gloom = .1f; Sfx.Tune("memory"); Settle(P.Figure, Of(c, 0, 0, -1.2f), Vector3.forward); P.Figure.Act("kneel", 1, true); var cr = Person("hour", c + new Vector2(0, .2f)); cr.Lift = .1f; Shot(Of(c, -2, .8f, -2.6f), Of(c, 0, .6f, -.3f), .4f); zoom = 40; yield return Line("", "The armour falls down, one piece at a time. In the middle of it there is a ring of gold, about the size of a head."); yield return Line("THE EMPTY CROWN", "...worn?"); yield return Line("", "You could keep it. It would never let go of you. That is the only thing it knows how to do."); yield return Line("", "You carry it to Bram instead."); Destroy(cr.gameObject);
        P.Figure.Rest(); Hud.I.Fade(); Sun.Gloom = 0; Sun.Day = .35f; Sun.Snap(); var f = World.SmithPos; Settle(P.Figure, Of(f, 2, 0, -1.6f), At(-1, 0, .6f)); Shot(Of(f, 3, 1.8f, -4), Of(f, .4f, 1, 0), .5f); Sfx.Play("anvil"); Fx.Burst(Of(f, 0, 1, -.75f), 40, 5, Palette.Gold, Palette.GoldLight); yield return Line("BRAM", "What do you want it to be?"); yield return Line("", "A bell, you say.");
        void View(Vector2 at, float r, float h) { Hud.I.Fade(); Shot(Of(at, -r * .5f, r * .42f, -r * .85f), Of(at, 1, h, 1), Of(at, -r * .1f, r * .38f, -r * .8f), Of(at, 1, h, 1), 8); }
        if ((built & 4) != 0) { View(World.Ruins, 10, 1.5f); Kids(World.Ruins + new Vector2(1, -.6f)); yield return Line("", "It hangs outside the school. Pip rings it every morning, and is very strict about who is late."); } if ((built & 2) != 0) { View(World.Cross, 14, 1.5f); yield return Line("", "There are new names on the doors at the crossroads. By winter there is a football team. It is terrible."); } if ((built & 16) != 0) { View(World.Garden, 10, 1.5f); yield return Line("", "In the Queen's garden people sit in the sun until they are well, and then a little longer."); } if ((built & 8) != 0) { Sun.Day = .97f; View(World.Cross + new Vector2(0, -8), 11, 1.5f); Sun.Snap(); yield return Line("", "At dusk the lamps come on, one after another, all the way to the hills. Osric has written them forty verses."); Sun.Day = .35f; }
        Hud.I.Fade(); Sun.Day = .9f; Sun.Snap(); Settle(P.Figure, F_(0, 0, -11.2f), Vector3.back); Settle(child, F_(.9f, 0, -11.4f), Vector3.back); child.Act("wave", 2.4f, false, true); Settle(elder, F_(-1, 0, -11.2f), Vector3.back); foreach (var (k, x) in new[] { ("farmer", -2.6f), ("weaver", 2.4f), ("miller", 3.6f), ("smith", -3.8f), ("vesper", 1.8f) }) Guest(k, x, -25.6f - Mathf.Abs(x) * .2f, Vector3.back).Act("wave", 2 + Mathf.Abs(x) * .2f, false, true);
        var me = P.transform.position; Shot(me + At(.5f, 1.1f, -3.6f), me + Vector3.up * 1.3f, me + At(-5, 6, -17), me + At(0, 6, 8), 11); yield return Line("PIP", "It's getting late!"); yield return Line("", "It is. It gets late every day now. Nobody in the valley has got tired of it yet."); yield return Pause(3.4f); Dismiss(); skip = false; Today = 6; Hud.I.Fade(); yield return Envoy();
    }
    int Bits() { int n = 0; for (int i = 0; i < 5; i++) n += built >> i & 1; return n; }
    void Kids(Vector2 at) { for (int i = 0; i < 4; i++) { var b = Person("pip", at + new Vector2(i * .8f - 1.2f, -i % 2 * .7f)); b.Facing = At(i - 1.5f, 0, -1); b.Act(i % 2 == 0 ? "wave" : "lookup", 2, i % 2 == 1, i % 2 == 0); } }

    // ---------- falling, and coming back another day ----------
    /// Knocked down during the reign: the valley picks you up, and the same trouble is still waiting.
    void PickUp()
    {
        Hazard.Clear(); foreach (var o in Orbs.ToArray()) o.Pop(); foreach (var e in Enemies.ToArray()) if (e) Destroy(e.gameObject); Enemies.Clear(); Guard = null; Hud.I.Fade(); wave = 0; if (Ended) { Air(false); Companions(false); } bool dial = hour is Hour_.Last or Hour_.Siege; P.Revive(dial ? Of(World.Dial, 0, 0, -6) : In_(0, 0, 1)); Yaw = 0; look = P.transform.position + Vector3.up; Set(GameState.Playing); if (hour == Hour_.Trial) { P.transform.position = Of(World.Dial, 0, 0, -6); calmAt = Time.time + 3; goal = ""; } else if (dial) { if (hour == Hour_.Siege) March(); else Muster(); Sfx.Tune("boss"); } else if (hour == Hour_.Ride) Rideout(); else Sfx.Tune("valley");
    }
    [System.Serializable] class Saved_ { public int hero, today, gold, joy, folk, built, level, xp, arm, found, quests; public float hp; public int[] up, arms, forms; public bool together, discount, ended; }
    public static bool Saved => PlayerPrefs.HasKey("reign");
    /// Writes down the reign at the start of every day.
    void Keep()
    {
#if !GNOMON_TEST
        if (Practice) return; var forms = new List<int>(); foreach (var f in P.Forms) forms.Add(System.Array.IndexOf(ShadeForm.All, f)); PlayerPrefs.SetString("reign", JsonUtility.ToJson(new Saved_ { hero = Body.Hero, today = Today, gold = Gold, joy = Joy, folk = Folk, built = built, level = P.Level, xp = P.Xp, arm = P.Arm, hp = P.MaxHp, quests = QuestsDone, up = new[] { P.Taller, P.Darker, P.Brighter, P.Edge, P.Plate, P.Spring, P.Swift, P.Quick, P.Thirst }, arms = P.Arms.ToArray(), forms = forms.ToArray(), together = together, discount = discount, ended = Ended })); PlayerPrefs.Save();
#endif
    }
    public void Continue()
    {
        var s = JsonUtility.FromJson<Saved_>(PlayerPrefs.GetString("reign")); if (s == null) { NewGame(); return; } if (Body.Hero != s.hero) Pick((s.hero - Body.Hero + 3) % 3); Reach(); Body.Regal = 0; P.Dress(2);
        P.Level = s.level; P.Xp = s.xp; P.MaxHp = s.hp; P.Taller = s.up[0]; P.Darker = s.up[1]; P.Brighter = s.up[2]; P.Edge = s.up[3]; P.Plate = s.up[4]; P.Spring = s.up[5]; P.Swift = s.up[6]; P.Quick = s.up[7]; P.Thirst = s.up[8]; foreach (int f in s.forms) if (f > 0 && !P.Forms.Contains(ShadeForm.All[f])) P.Learn(f); foreach (int a in s.arms) if (a > 0) P.Take(a); P.Equip(s.arm); Today = s.today; Gold = s.gold; Joy = s.joy; Folk = s.folk; together = s.together; discount = s.discount; QuestsDone = s.quests; for (int i = 0; i < 5; i++) if ((s.built & 1 << i) != 0) Built(i, false);
        if (s.ended) { built = s.built; After(); return; }
        Dawn(false); P.transform.position = In_(0, 0, 1.4f); P.Look(Vector3.forward); Yaw = 0; pitch = 12; look = P.transform.position + Vector3.up; Hud.I.Fade(); Set(GameState.Playing); Hud.I.Banner("THE REIGN GOES ON", Palette.Gold);
    }
    /// Practice from the main menu: everything unlocked, and nothing here touches the saved reign.
    public bool Practice { get; private set; }
    public void TryStory() { Practice = straight = true; Sfx.Play("hour"); P.Level = 5; P.Darker = 2; P.Edge += 2; P.Learn(1); Reach(); Crowned = false; Today = 1; Hud.I.Fade(); P.transform.position = Of(World.Dial, 0, 0, -6); Scene(Coronation()); }
    public void Try(bool boss)
    {
        Practice = true; Sfx.Play("hour"); P.Level = 9; P.MaxHp = 260; P.Edge += 4; P.Plate += 2; P.Darker += 2; for (int i = 1; i < Weapon.All.Length; i++) P.Take(i); Reach(); Body.Regal = 0; P.Dress(boss ? 3 : 2); P.Equip(4); P.Heal(999); Today = 6; built = 31; Joy = 14; Folk = 101; Crowds(false); Sun.Held = true; Sun.Day = .3f; Sun.Snap(); Hud.I.Fade(); Yaw = 0; pitch = 14;
        P.transform.position = Of(World.Dial, 0, 0, -6); P.Look(Vector3.forward); look = P.transform.position + Vector3.up; wave = 0; calmAt = Time.time + 9; if (boss) { hour = Hour_.Siege; Fed = 2; for (int i = 0; i < 3; i++) Lit(i); Scene(SheComes()); return; }
        hour = Hour_.Trial; Set(GameState.Playing); Sfx.Tune("boss"); Hud.I.Banner("SKYCLEAVER", Palette.Gold);
    }
    /// Endless rounds in the plaza, a little harder each time.
    void Trying(int left)
    {
        if (left > 0) { goal = $"Round {wave}  ({left} left)  X blast  Z skyfall  T last storm"; calmAt = Time.time + 4; return; }
        goal = "X blast  Z skyfall  T last storm  C storm  G throw"; if (Time.time < calmAt) return; wave++; P.Heal(80); Hud.I.Banner("ROUND " + wave, Palette.Rose); int n = Mathf.Min(3 + wave, 9);
        for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n; var at = World.Dial + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 6.5f; var e = i % 4 == 3 ? Enemy.Spawn(Kind.Hound, at, 20) : i % 4 == 1 ? Enemy.Spawn(Kind.Wisp, at, 20, "knight", 90 + wave * 12) : Enemy.Spawn(Kind.Wisp, at, 20); e.Rouse(); } if (wave % 3 == 0) Enemy.Spawn(Kind.Stag, World.Dial + new Vector2(0, 6), 20).Rouse();
    }
    /// Sets the valley up as it is after the first chapter.
    void Reach() { Met = true; for (int i = 0; i < 3; i++) Hours[i] = true; HourCount = 3; World.I.OpenGate(); World.Wind = true; foreach (var e in Enemies.ToArray()) if (e) Destroy(e.gameObject); Enemies.Clear(); Quiet(); World.I.Rise(); World.I.Stand(); World.I.Market(); Court(); Settle(child, In_(2.4f, 0, 2.2f), At(-1, 0, -.4f)); Q("iron").State = 2; Crowned = true; }
#if GNOMON_TEST
    public void Night(int day) { foreach (var e in Enemies.ToArray()) if (e) Destroy(e.gameObject); Enemies.Clear(); Guard = null; Today = day; hour = Hour_.Night; Scene(Alarm()); }
    /// For the test player: where the ruler is needed next.
    public Vector3? Duty => !Crowned ? null : hour switch { Hour_.Court or Hour_.Bed => In_(0, 0, 3.5f), Hour_.Works => Of(Table, .3f, 0, -.5f), Hour_.Night => wave == 0 ? Of(World.Yard, 0, 0, 0) : null, Hour_.Mask => new Vector3(30, 0, 121.4f), Hour_.Wards => wave == 0 ? NextWard : null, Hour_.Siege => wave == 0 ? Of(World.Dial, 0, 0, -1) : null, Hour_.Last => Of(World.Dial, 0, 0, -3), _ => null };
    public string Ledger => Crowned ? $" DAY {Today} {hour} gold {Gold} joy {Joy} folk {Folk} built {built} wave {wave}" : ""; /// Holds the camera still somewhere, for pictures.
    public void Frame(Vector3 at, Vector3 to, float lens) { filming = true; Shot(at, to, 0); zoom = lens; } public void Sit() { P.Figure.transform.position = In_(0, .46f, 6.5f); P.Figure.Facing = Vector3.back; P.Figure.Act("sit", 1, true); }
    public void Stage(string s) { if (s == "forge") { Scene(Forging()); return; } P.Level = 9; P.MaxHp = 260; P.Heal(999); P.Edge += 4; P.Plate += 2; P.Darker += 2; P.Take(4); P.Take(5); Reach(); P.Dress(2); Today = 6; built = 31; Joy = 14; Folk = 101; if (s == "show") { hour = Hour_.Court; Quiet(); Set(GameState.Playing); return; } if (s == "mask") { Scene(Envoy()); return; } P.Dress(3); hour = Hour_.Siege; Fed = 2; for (int i = 0; i < 3; i++) Lit(i); Set(GameState.Playing); P.transform.position = Of(World.Dial, 0, 0, 7.6f); } public void Ascend() { Rush(); P.Take(4); P.Take(5); Scene(Coronation()); }
#endif

    // ---------- asking ----------
    System.Action<int> answer; public void Answer(int i) { if (State != GameState.Deciding) return; var a = answer; answer = null; Sfx.Play("click"); a?.Invoke(i); }
    void Ask(string who, string what, (string, string)[] ways, bool free, System.Action<int> then) { answer = then; Set(GameState.Deciding); Hud.I.Ask(who, what, ways); }
}
