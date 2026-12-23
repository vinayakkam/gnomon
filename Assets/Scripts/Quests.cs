using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// Everything there is to do besides the three Hours: errands for the villagers, the King's diary, and the great Hollows that hold each place.
public partial class Game
{
    /// Nobody is left guarding anything.
    public void Quiet() { foreach (var l in Lairs) l.Called = l.Done = true; }
#if GNOMON_TEST
    /// For the test player: straight to the King, about as strong as a player who took the short way.
    public void Rush() { Met = true; for (int i = 0; i < 3; i++) { Hours[i] = true; P.Learn(i + 1); Lairs[i].Called = Lairs[i].Done = true; } HourCount = 3; P.Level = 5; P.Darker = 2; P.Taller = 1; P.MaxHp += 25; P.Take(3); P.Heal(999); World.I.OpenGate(); foreach (var e in Enemies.ToArray()) Destroy(e.gameObject); Enemies.Clear(); foreach (var l in Lairs) l.Called = l.Done = true; P.transform.position = new(30, 0, 59); }
#endif
    // ---------- errands ----------
    public class Quest { public string Id, Name, Giver, Thing; public int Need, Have, State; public string[] Ask, Thanks; public System.Action Reward, After; }
    public readonly List<Quest> Quests = new(); public int QuestsDone { get; private set; }
    Quest Q(string id) => Quests.Find(q => q.Id == id);

    void Errands()
    {
        Quests.Add(new() { Id = "lily", Name = "BITTER ROOT", Giver = "VESPER", Thing = "Noon-lilies", Need = 5, Reward = () => { P.MaxHp += 30; P.Heal(999); },
            Ask = new[] { "One more thing, if you're walking anyway. I need noon-lilies. Five. They glow, you can't miss them.", "Try the marsh, past the mill. And the pond, and the Queen's garden.", "What for? Medicine. I never stopped making it. A hundred years, and I still set out one cup every night." },
            Thanks = new[] { "Five. Still warm. Here, drink this one yourself, there's more than she'll need.", "Your health grows by 30." } });
        Quests.Add(new() { Id = "toy", Name = "HIDE AND SEEK", Giver = "PIP", Thing = "Lost toys", Need = 4, Reward = () => { P.Taller++; P.Swift++; },
            Ask = new[] { "Will you play with me? I hid my things so I'd have something to look for. Then I forgot where.", "A horse, a ribbon, a marble and a kite. One's in the field, one's at the mill, and the others are further than I'm allowed." },
            Thanks = new[] { "You found ALL of them! You're much better at this than Vesper. She just stands there and says 'warmer'.", "Pip ties the ribbon round your wrist. You run faster, and your shadow stretches further." } });
        Quests.Add(new() { Id = "iron", Name = "THE NIGHT PLATE", Giver = "BRAM", Thing = "Night-iron", Need = 4, Reward = () => { }, After = () => Scene(Forging()),
            Ask = new[] { "There's a metal that only forms in the dark. I've not seen any for a hundred years. No dark, you see.", "The great Hollows have it. They've been carrying their own night about inside them all this time.", "Bring me four pieces. I can't work it, but I know three who can, and they live under the quarry." },
            Thanks = new[] { "Four. Cold as a well. Put your hand on it. Hear that? That's midnight, that is.", "Come on. We're going down to see the deep folk. Mind your head. They never do." } });
        Quests.Add(new() { Id = "sky", Name = "CAUGHT LIGHTNING", Giver = "BRAM", Thing = "Bottled lightning", Need = 3, Reward = () => { P.Edge += 2; P.Quick++; },
            Ask = new[] { "The star-clerk used to catch lightning. In bottles. Said it was for reading by.", "There should be three left: one at his tower, one where they dug the quarry, one in the ruins.", "Bring them here. There is not a blade made that would not be better for a drink of that." },
            Thanks = new[] { "Don't shake them! Don't. All right. Give them here. Slowly.", "There. All of it, into the steel. Your blows land harder, and you recover faster." } });
        Quests.Add(new() { Id = "gear", Name = "FOUR GOOD GEARS", Giver = "BRAM", Thing = "Brass gears", Need = 4, Reward = () => P.Take(2),
            Ask = new[] { "You'll want something heavier than that clock hand, where you're going.", "Bring me four good gears. The quarry's full of them, and the star tower had some. I'll build you something that swings." },
            Thanks = new[] { "Look at that. Not a tooth missing. Stand back.", "Bram gives you the PENDULUM: slow, and terribly heavy. Change weapons with R." } });
        Quests.Add(new() { Id = "lamp", Name = "FORTY VERSES", Giver = "OSRIC", Thing = "Way-lamps lit", Need = 6, Reward = () => { P.Brighter += 2; P.Darker++; },
            Ask = new[] { "There used to be lamps on the far roads. Six of them. I've a verse for each, and nobody can see to come and hear it.", "Just stand by them with that lantern of yours. They'll remember what to do." },
            Thanks = new[] { "All six! I can see them from here. That's verse nineteen finished.", "Your lantern shines much wider, and your shadow hits harder." } });
        Quests.Add(new() { Id = "thread", Name = "RED THREAD", Giver = "MAUDE", Thing = "Pieces of cloak", Need = 3, Reward = () => { P.Plate++; P.MaxHp += 15; P.Heal(999); },
            Ask = new[] { "He tore it, you know. The red cloak. Threw it away in three pieces when she got ill.", "They'll be where he used to walk: the palace, the marsh, the star tower. Bring them and I'll make something of it." },
            Thanks = new[] { "There. That's not a cloak any more, that's a lining. It'll turn a blade.", "Maude sews it into your coat. Every blow hurts you less, and your health grows by 15." } });
        Quests.Add(new() { Id = "sweep", Name = "A GOOD NIGHT'S SLEEP", Giver = "TOLLY", Thing = "Hollows sent home", Need = 14, Reward = () => { Shards += 15; P.Darker++; },
            Ask = new[] { "Those grey things on the roads. I can hear them humming. How's a man supposed to nap?", "Send fourteen of them home, would you? They were people. They'll thank you. I certainly will." },
            Thanks = new[] { "Listen. No, listen. Nothing! Beautiful.", "Tolly gives you 15 dial shards he was using as a pillow. Your shadow hits harder." } });
        Quests.Add(new() { Id = "page", Name = "THE KING'S DIARY", Giver = "", Thing = "Torn pages", Need = Pages.Length, State = 1, Reward = () => Known = true });
        foreach (var (kind, quest, at, text) in Laid) Thing.Lay(kind, quest, at, text);
    }
    /// You have read the whole diary, and you know how he thinks: his guard breaks sooner.
    public bool Known { get; private set; }
    static readonly string[] Pages =
    {
        "The barley is up to her chin. She says when it is over her head she will live in it, and I must post her letters.",
        "The cough came back with the rain. Vesper says it is only the damp. Vesper is kind, and a poor liar.",
        "Ilse has been gone three winters. I promised her I would look after our girl. I said it to a stone, but I said it.",
        "I asked the clockmakers what would happen if a great dial lost its hand. They laughed. I paid them to stop laughing.",
        "I made Aldous swear to keep the gate until evening. I did not tell him there would not be one.",
        "One candle for each day she has had. I lit them all tonight. It looks like so many. It is not.",
        "The star-clerk says the light we see left long ago. So a thing can be over, and still be shining. I have thought of nothing else.",
    };
    static readonly (string kind, string quest, Vector2 at, string text)[] Laid =
    {
        ("lily", "lily", World.Marsh + new Vector2(-5.4f, .6f), null), ("lily", "lily", World.Marsh + new Vector2(1, -5.6f), null), ("lily", "lily", World.Marsh + new Vector2(5.4f, 2.8f), null), ("lily", "lily", World.Pond + new Vector2(-5, 1.6f), null), ("lily", "lily", World.Garden + new Vector2(-2.6f, 2), null), ("lily", "lily", World.Garden + new Vector2(5.3f, -2.6f), null),
        ("horse", "toy", World.Field + new Vector2(-4.6f, -4), "A little wooden horse. Somebody has brushed its mane so often that there isn't much left."), ("kite", "toy", World.Mill + new Vector2(-4.4f, 4), "A kite, folded small. It has been waiting a hundred years for some wind."), ("marble", "toy", World.Quarry + new Vector2(-1.2f, -4.6f), "A blue marble. If you hold it up to the sun, there is another, smaller sun in it."), ("ribbon", "toy", World.Garden + new Vector2(-4, -4.6f), "A red ribbon, tied to a rose stem in a very careful bow."),
        ("gear", "gear", World.Quarry + new Vector2(3, .6f), null), ("gear", "gear", World.Quarry + new Vector2(-4.6f, -1.6f), null), ("gear", "gear", World.Quarry + new Vector2(1, 5.4f), null), ("gear", "gear", World.Tower + new Vector2(5, -1), null),
        ("thread", "thread", World.Palace + new Vector2(3, 3.4f), null), ("thread", "thread", World.Marsh + new Vector2(-.4f, .4f), null), ("thread", "thread", World.Tower + new Vector2(-5.4f, 1), null),
        ("waylamp", "lamp", World.Field + new Vector2(6, 1), null), ("waylamp", "lamp", World.Mill + new Vector2(5.4f, -2), null), ("waylamp", "lamp", World.Garden + new Vector2(5, 4), null), ("waylamp", "lamp", World.Quarry + new Vector2(5, -5), null), ("waylamp", "lamp", World.Palace + new Vector2(-6, -4), null), ("waylamp", "lamp", World.Marsh + new Vector2(5.4f, -5.6f), null),
        ("bottle", "sky", World.Tower + new Vector2(-2, 4.6f), null), ("bottle", "sky", World.Quarry + new Vector2(4.4f, 4), null), ("bottle", "sky", World.Ruins + new Vector2(-4, -3), null),
        ("page", "page", World.Field + new Vector2(1.6f, -3.6f), Pages[0]), ("page", "page", World.Mill + new Vector2(-1, -4.6f), Pages[1]), ("page", "page", World.Garden + new Vector2(1.6f, 5), Pages[2]), ("page", "page", World.Quarry + new Vector2(-3, 1.6f), Pages[3]), ("page", "page", World.Palace + new Vector2(-2, 4), Pages[4]), ("page", "page", World.Marsh + new Vector2(0, 2.4f), Pages[5]), ("page", "page", World.Tower + new Vector2(2.6f, -3.6f), Pages[6]),
    };

    /// The errand side of a conversation. Returns false when there is nothing to say about it.
    bool Errand(string who)
    {
        if (!Met) return false; var q = Quests.Find(x => x.Giver == who && x.State == 1 && x.Have >= x.Need) ?? Quests.Find(x => x.Giver == who && x.State == 0); if (q == null) return false;
        if (q.State == 0) { q.State = 1; bool ready = q.Have >= q.Need; Talk(who, () => { Hud.I.Banner(q.Name, Palette.CloakLight); Sfx.Play("hour"); }, q.Ask); return true; }
        if (q.Have < q.Need) return false; Reap(q); Talk(who, q.After, q.Thanks); return true;
    }
    void Reap(Quest q) { q.State = 2; if (q.Giver != "") QuestsDone++; q.Reward(); Sfx.Play("level"); Fx.Burst(P.transform.position + Vector3.up, 30, 4, Palette.Gold, Palette.CloakLight, Palette.GoldLight); }
    public void Take(string quest, string text)
    {
        var q = Q(quest); q.Have++; int n = Mathf.Min(q.Have, q.Need); Sfx.Play("found"); if (quest == "lamp") Sun.Day = Mathf.Max(.1f, Sun.Day - .015f);
        if (q.Id == "page" && q.Have == q.Need) { Reap(q); Talk("THE KING'S DIARY", text, "That was the last page. Now you know how he thinks. His guard will break sooner."); }
        else if (text != null) Talk(quest == "page" ? "THE KING'S DIARY" : "A LOST TOY", text); else Hud.I.Banner($"{q.Thing}  {n}/{q.Need}".ToUpper(), Palette.CloakLight);
    }
    /// Short lines for the corner of the screen.
    public IEnumerable<string> Journal(bool all) { foreach (var q in Quests) if (q.State == 1 && (all || q.Giver != "" || q.Have > 0)) yield return q.Have >= q.Need ? $"{q.Name}: go back to {q.Giver}" : $"{(all ? q.Name + ": " : "")}{q.Thing}  {q.Have}/{q.Need}"; else if (all && q.State == 2) yield return q.Name + ": done"; }

    // ---------- the great Hollows ----------
    public class Lair { public int Site, Form = -1; public Vector2 At; public Kind Kind; public string Figure, Name, Sub, Line, End; public float Hp, Grow = 1; public bool Called, Done; }
    public readonly List<Lair> Lairs = new()
    {
        new() { Site = 0, At = World.Grove, Kind = Kind.Hound, Hp = 260, Grow = 1.75f, Name = "OLD GREYJAW", Sub = "who is still waiting", Line = "He was the King's hunting dog. Nobody ever told him the walk was over.", End = "He turns round three times, and lies down. Far off, on the hill, a man stops what he is doing and listens." },
        new() { Site = 1, At = World.Pond + new Vector2(0, -2.5f), Kind = Kind.Moth, Hp = 230, Grow = 1.7f, Name = "THE PALE MOTHER", Sub = "who drinks the light", Line = "Every moth in the valley flew to the one light that never went out. She was the first.", End = "She folds up like a letter. The water is darker now, and easier to look at." },
        new() { Site = 2, At = World.Ruins, Kind = Kind.Stag, Hp = 420, Grow = 1.35f, Name = "THE CROWNED STAG", Sub = "who remembers the forest", Line = "Before there was a king there was a stag. He has not forgiven the hill for changing its mind.", End = "He lowers his head to you, slowly, as if you were a tree he used to know." },
        new() { Site = 13, At = World.Quarry, Kind = Kind.Hound, Figure = "bear", Hp = 400, Grow = 1.3f, Form = 4, Name = "THE DIGGER", Sub = "who went looking for the end of the day", Line = "She dug down to find the night. She thought it might have fallen in somewhere.", End = "Under her, at the bottom of the hole, there is a small round patch of dark. She looks pleased." },
        new() { Site = 14, At = World.Palace, Kind = Kind.Stag, Figure = "knight", Hp = 480, Grow = 1.3f, Form = 6, Name = "SIR ALDOUS", Sub = "captain of the evening gate", Line = "\"I am relieved at sundown,\" says the armour. \"It cannot be long now.\"", End = "\"Is it evening?\" he asks. You tell him it soon will be. He gives you his shadow to hold, and goes off duty." },
        new() { Site = 16, At = World.Tower, Kind = Kind.Moth, Figure = "raven", Hp = 340, Grow = 1.6f, Form = 5, Name = "THE STAR-CLERK", Sub = "who has nothing to count", Line = "He wrote down every star, every night, for thirty years. Then there was a very long page with nothing on it.", End = "He looks up, once, out of habit. Then he hands you the pen." },
    };
    public Enemy Guard { get; private set; }

    void Lairing()
    {
        foreach (var l in Lairs)
        {
            if (l.Done) continue;
            if (!l.Called) { if (Enemies.TrueForAll(e => e.Site != l.Site)) { l.Called = true; Guard = null; Scene(Meet(l)); return; } continue; }
            if (Guard) continue; l.Done = true; var iron = Q("iron"); if (iron.State < 2) { iron.Have++; Hud.Float(P.transform.position + Vector3.up * 2.6f, "NIGHT-IRON", Palette.ShadeLight); }
            if (l.Form < 0) { Pickup.Drop("hour", World.Free(l.At), l.Site); Hud.I.Banner("AN HOUR APPEARS", Palette.Gold); Sfx.Play("hour"); Talk(l.Name, l.End); }
            else { var f = ShadeForm.All[l.Form]; P.Learn(l.Form); Sfx.Play("hour"); if (l.Site == 14) P.Take(5); Talk(l.Name, l.End, (l.Site == 14 ? "He leaves you his sword, the OATHKEEPER. " : "") + $"You can now wear the shadow of the {f.Name}. {f.Info}"); } return;
        }
    }
    IEnumerator Meet(Lair l)
    {
        var at = World.Free(l.At); if ((at - P.transform.position).magnitude < 4.5f) for (int i = 0; i < 12; i++) { float a = i * .52f; var q = at + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 5; if (!World.I.Solid(q.x, q.z) && (q - P.transform.position).magnitude > 4.5f) { at = q; break; } }
        Guard = Enemy.Spawn(l.Kind, new(at.x, at.z), l.Site, l.Figure, l.Hp, l.Grow, l.Name); at = Guard.transform.position; var b = Guard.Figure; var from = P.transform.position - at; from.y = 0; from = from.sqrMagnitude > .1f ? from.normalized : Vector3.back; b.Facing = from; P.Look(-from); var side = Vector3.Cross(Vector3.up, from); float h = b.Height;
        Sfx.Tune("boss"); Sfx.Play("charge"); Fx.Burst(at + Vector3.up, 50, 6, Palette.Shade, Palette.ShadeLight, Palette.Hollow); Shot(at + from * (h * 1.9f + 1.4f) + side * 1.6f + Vector3.up * .8f, at + Vector3.up * h * .55f, at + from * (h * 1.3f + 1.4f) + side * .5f + Vector3.up * .7f, at + Vector3.up * h * .62f, 4);
        yield return Pause(.7f); Hud.I.Card(l.Name, l.Sub); b.Windup = 1; Sfx.Play("roar", .6f); Fx.Shake = .5f; yield return Pause(1.4f); b.Windup = 0; yield return Line("", l.Line); Hud.I.Card("", ""); Cut(); Yaw = Mathf.Atan2(-from.x, -from.z) * Mathf.Rad2Deg; Set(GameState.Playing);
    }

    // ---------- halfway ----------
    /// After the second Hour the story looks in on the King.
    IEnumerator Interlude()
    {
        var c = World.Dial; float day = Sun.Day; Sfx.Tune("memory"); Hud.I.Fade(); Sun.Day = .5f; Sun.Snap(); var k = Person("king", c + new Vector2(0, 2)); k.Facing = Vector3.back; k.Chatty = false; k.Act("kneel", 1, true);
        Shot(Of(c, -5, 1.6f, -5), Of(c, 0, 1.7f, 2), Of(c, -3.6f, 1.4f, -3.4f), Of(c, 0, 1.8f, 2), 12); yield return Line("NOON KING", "Another one gone. I can feel them go, you know. Like stairs that aren't there."); yield return Line("NOON KING", "That dog used to sleep across my feet. I haven't slept since.");
        Hud.I.Fade(); var home = child.transform.position; child.Facing = Vector3.forward; child.Act("wave", 2.6f, false, true); Shot(home + At(1.3f, 1, 2.6f), home + At(0, .85f, 0), home + At(.6f, .9f, 2.1f), home + At(0, .85f, 0), 8); yield return Line("PIP", "He's sad today. You can always tell. He gets brighter."); child.Rest();
        Hud.I.Fade(); k.Act("lookup", 1.4f, true); Shot(Of(c, 1.8f, 3, -3.4f), Of(c, 0, 3, 2), .4f); yield return Line("NOON KING", "Don't wave, love. I can't wave back. I would have to put down the sky."); Destroy(k.gameObject); Sun.Day = day; Sun.Snap(); Hud.I.Fade(); Sfx.Tune("valley"); Cut(); Set(GameState.Playing);
    }

    // ---------- where are we ----------
    int place = -1; readonly HashSet<int> seenPlaces = new();
    public string Here => World.Grand ? "THE GRAND PALACE" : place < 0 ? "ON THE ROAD" : World.Places[place].name; public bool Seen(int i) => seenPlaces.Contains(i);
    void Wander() { var p = new Vector2(P.transform.position.x, P.transform.position.z); int at = System.Array.FindIndex(World.Places, w => (w.c - p).magnitude < w.r); if (at == place) return; place = at; if (at >= 0 && seenPlaces.Add(at) && at != 0 && at != 5) Hud.I.Banner(World.Places[at].name, Palette.GoldLight); }
}

/// Something lying about that somebody misses. Way-lamps stay where they are and are lit instead.
public class Thing : MonoBehaviour
{
    public static readonly List<Thing> Here = new(); public string Quest; public bool Lit; string kind, text; Body b; float t; Lamp glow;
    public static void Lay(string kind, string quest, Vector2 at, string text)
    {
        var g = new GameObject(kind); g.transform.position = World.Free(at); var x = g.AddComponent<Thing>(); x.kind = kind; x.Quest = quest; x.text = text; x.b = Body.Make(g, kind); x.t = at.x; x.glow = new Lamp { Pos = g.transform.position + Vector3.up * .5f, Col = kind == "page" ? Palette.GoldLight * .8f : kind == "waylamp" ? Palette.ShadeLight * .5f : Palette.CloakLight * 1.1f, Range = 2.4f, Flicker = .2f }; World.I.Lamps.Add(x.glow); Here.Add(x);
    }
    void Update()
    {
        t += Time.deltaTime; if (kind != "waylamp" && kind != "lily") { b.Lift = .12f + Mathf.Sin(t * 2.2f) * .05f; b.Facing = Quaternion.Euler(0, t * 50, 0) * Vector3.forward; } if (Lit) return;
        var d = Game.I.P.transform.position - transform.position; d.y = 0; if (d.magnitude < 9 && Random.value < Time.deltaTime * 3) Fx.Bit(transform.position + Vector3.up * .5f, Palette.GoldLight, .9f, .04f); if (d.magnitude > 1.15f || Game.I.State != GameState.Playing || !Game.I.Met) return;
        Fx.Burst(transform.position + Vector3.up * .6f, 18, 3, Palette.Gold, Palette.CloakLight, Palette.GoldLight); Here.Remove(this);
        if (kind == "waylamp") { Lit = true; b.Light(); glow.Pos = transform.position + Vector3.up * 1.4f; glow.Col = Palette.Ember * 1.9f; glow.Range = 9; } else Destroy(gameObject);
        Game.I.Take(Quest, text);
    }
    void OnDestroy() { Here.Remove(this); if (World.I) World.I.Lamps.Remove(glow); }
}
