using System.Collections.Generic;
using UnityEngine;

/// Life in the village: the smith and what he sells, and the five lost shadows that bring people back.
public partial class Game
{
    public class Ware { public string Name, Info; public int[] Price; public int Got; public bool SoldOut => Got >= Price.Length; }
    public readonly Ware[] Wares =
    {
        new() { Name = "WHETTED EDGE", Info = "Your shadow strikes harder.", Price = new[] { 5, 9, 14 } },
        new() { Name = "BRASS PLATE", Info = "Every blow hurts you less.", Price = new[] { 5, 9, 14 } },
        new() { Name = "CLOCK SPRING", Info = "You can dash again sooner.", Price = new[] { 4, 8 } },
        new() { Name = "BRIGHTER WICK", Info = "Your lantern lights more ground.", Price = new[] { 4, 8 } },
        new() { Name = "HALF-SHEARS", Info = "A weapon. Very fast and light, always at your heels.", Price = new[] { 9 } },
        new() { Name = "PENDULUM", Info = "A weapon. Slow, and terribly heavy.", Price = new[] { 16 } },
        new() { Name = "SUN SPEAR", Info = "A weapon. Narrow, but your shadow reaches much further.", Price = new[] { 13 } },
    };
    public int Shards { get; private set; } public int Found { get; private set; }
    class Neighbour { public string Name; public Body Body; public Vector2 At; public System.Action Speak; public bool Shop; }
    readonly List<Neighbour> people = new(); Body smith; bool discount; float ring;

    void Settlers()
    {
        smith = Person("smith", World.SmithPos); smith.Act("forge", 1.5f, false, true); smith.CastsShadow = false; child.CastsShadow = false;
        people.Add(new() { Name = "VESPER", Body = vesper, At = World.VesperPos, Speak = TalkVesper }); people.Add(new() { Name = "PIP", Body = child, At = World.ChildPos, Speak = TalkPip }); people.Add(new() { Name = "BRAM", Body = smith, At = World.SmithPos + new Vector2(1.2f, 0), Speak = TalkSmith });
        foreach (var l in Lost.All) Lost.Lay(l);
    }
#if GNOMON_TEST
    /// For the test player: somebody with an errand to give or to finish.
    public Vector3? Wanted { get { if (!Met) return null; foreach (var n in people) { if (Quests.Exists(x => x.Giver == n.Name && (x.State == 0 || x.State == 1 && x.Have >= x.Need))) return new Vector3(n.At.x, 0, n.At.y); } return null; } }
#endif
    public IEnumerable<Vector3> Friends { get { foreach (var n in people) yield return n.Body.transform.position; } }
    Neighbour Close() { Neighbour best = null; float d = 1.9f; var p = new Vector2(P.transform.position.x, P.transform.position.z); foreach (var n in people) { float m = (n.At - p).magnitude; if (m < d) { d = m; best = n; } } return best; }
    void Village()
    {
        var n = Close(); Hud.I.Prompt = n == null ? "" : n.Name == "BRAM" || n.Shop ? "E  TALK AND TRADE" : "E  TALK"; if (In.Use && n != null && !Errand(n.Name)) n.Speak();
        // The hammer rings while he works, and sparks fly.
        ring -= Time.deltaTime; if (ring <= 0) { ring += 1.5f; float far = (P.transform.position - smith.transform.position).magnitude; if (far < 12) { Sfx.Play("anvil", .5f * (1 - far / 12)); Fx.Burst(smith.transform.position + new Vector3(0, 1, -.75f), 5, 2, Palette.Gold, Palette.Ember); } }
    }

    // ---------- the smith ----------
    int smithTalk;
    void TalkSmith()
    {
        string[] say = smithTalk++ == 0 ? new[] { "Name's Bram. I've been hitting this same horseshoe for a hundred years. The horse is long gone.", "The Hollows are full of dial brass. Bring me the shards they drop, and I'll put them to better use on you." }
            : Found >= 3 ? new[] { "There's voices in the street again. I'd forgotten how much I don't like Osric's singing. Lovely, isn't it?" }
            : HourCount >= 2 ? new[] { "I made that crown of his, you know. He asked for something that would keep the light in." } : new[] { "What'll it be?" };
        Talk("BRAM", () => { Set(GameState.Trading); Hud.I.Trade(); }, say);
    }
    public void Own(int weapon) { if (weapon > 3) return; var w = Wares[weapon + 3]; w.Got = w.Price.Length; }
    public int Cost(Ware w) => w.SoldOut ? 0 : Mathf.Max(1, w.Price[w.Got] - (discount ? 2 : 0));
    public bool Buy(int i)
    {
        var w = Wares[i]; if (w.SoldOut || Shards < Cost(w)) { Sfx.Play("lamp", .5f); return false; }
        Shards -= Cost(w); w.Got++; switch (i) { case 0: P.Edge++; break; case 1: P.Plate++; break; case 2: P.Spring++; break; case 3: P.Brighter++; break; default: P.Take(i - 3); break; } Sfx.Play("anvil"); return true;
    }
    public void TakeShard(int n) { Shards += n; Sfx.Play("pickup", .6f); }

    // ---------- the lost shadows ----------
    public void Bring(Lost.One l)
    {
        Found++; Sfx.Play("found"); var home = new Vector3(l.Home.x, 0, l.Home.y); string who = l.Name;
        if (l.Kind == "pip") { child.CastsShadow = true; P.Heal(999); } else if (l.Kind == "smith") smith.CastsShadow = true;
        else { var b = Person(l.Kind, l.Home); people.Add(new() { Name = l.Name, Body = b, At = l.Home, Speak = () => Talk(who, l.Chat[Mathf.Min(HourCount / 2, l.Chat.Length - 1)]) }); Fx.Burst(home + Vector3.up, 10, 2, Palette.ShadeLight); }
        switch (l.Kind) { case "farmer": P.MaxHp += 30; P.Heal(60); break; case "weaver": P.Swift++; break; case "miller": Shards += 8; World.Wind = true; break; case "smith": discount = true; break; case "pip": P.Darker++; P.Taller++; break; }
        Talk("A LOST SHADOW", new[] { l.Text, l.Gift, Found == Lost.All.Length ? "That was the last of them. The village is loud tonight, and it isn't even night." : $"Lost shadows found: {Found} of {Lost.All.Length}." });
    }
}

/// A shadow that lost its owner. It lies on the ground and trembles; cover it with your own shadow and strike to pick it up.
public class Lost : MonoBehaviour
{
    public class One { public string Kind, Name, Text, Gift; public string[] Chat; public Vector2 At, Home; }
    public static readonly One[] All =
    {
        new() { Kind = "farmer", Name = "OSRIC", At = new(5.8f, 35.5f), Home = new(27.4f, 7.6f), Text = "It smells of turned earth. Osric the farmer, who sang while he worked, and was asked not to.", Gift = "Osric is home. He shares his supper: your health grows by 30.", Chat = new[] { "I was sowing barley. Is it late? It feels late. Finally!", "I've written a song about you. It has forty verses. Sit down." } },
        new() { Kind = "weaver", Name = "MAUDE", At = new(54.2f, 28.6f), Home = new(33.6f, 13.2f), Text = "It is thin, and patterned, and folds itself neatly over your arm. Maude the weaver.", Gift = "Maude is home. She mends your cloak: you run faster.", Chat = new[] { "A hundred years on the pond floor and not one moth hole. That's good wool, that is.", "The King's cloak was mine too. Red, for the little one. She chose it." } },
        new() { Kind = "miller", Name = "TOLLY", At = new(25.4f, 53.2f), Home = new(32.4f, 8.3f), Text = "It is wide and dusty, and it is snoring. Tolly the miller.", Gift = "Tolly is home. He had 8 dial shards in his apron and does not know why.", Chat = new[] { "Best sleep I ever had. Did I miss much?", "If the sun moves, the wind moves. If the wind moves, I'm back in business." } },
        new() { Kind = "smith", Name = "BRAM", At = new(36.2f, 31.2f), Home = World.SmithPos, Text = "It is heavier than the others, and warm. You know those arms. This is Bram's own shadow.", Gift = "Bram has his shadow back. From now on everything he sells costs 2 shards less.", Chat = new[] { "" } },
        new() { Kind = "pip", Name = "PIP", At = new(38.6f, 12.2f), Home = World.ChildPos, Text = "It is very small, and it is hiding behind a house. It has been playing hide and seek for a hundred years.", Gift = "Pip has a shadow! It is taller than Pip. Yours grows too: more reach and more power.", Chat = new[] { "" } },
    };
    public static readonly List<Lost> Here = new(); One one; Body b; float t; Lamp glow;
    public static void Lay(One o)
    {
        var p = new Vector3(o.At.x, 0, o.At.y); for (int i = 0; i < 60 && World.I.Solid(p.x, p.z); i++) { float a = i * 2.4f, r = .25f * Mathf.Sqrt(i) * 1.6f; p = new(o.At.x + Mathf.Cos(a) * r, 0, o.At.y + Mathf.Sin(a) * r); }
        p.y = Mathf.Max(0, World.I.Height(p.x, p.z)); var g = new GameObject("Lost shadow"); g.transform.position = p; var l = g.AddComponent<Lost>(); l.one = o; l.b = Body.Make(g, o.Kind, true); l.t = o.At.x; l.glow = new Lamp { Pos = p + Vector3.up * .5f, Col = Palette.ShadeLight * 1.3f, Range = 3, Flicker = .4f }; World.I.Lamps.Add(l.glow); Here.Add(l);
    }
    void Update()
    {
        t += Time.deltaTime; float shy = Mathf.Sin(t * 9) * Mathf.Max(0, Mathf.Sin(t * .9f)); bool covered = Game.I.P.Touches(transform.position, .5f);
        var dir = Quaternion.Euler(0, one.At.x * 40 + shy * 7, 0) * Vector3.forward; b.Facing = dir; b.Cast(transform.position - dir * .7f, dir, 1.7f + .1f * Mathf.Sin(t * 2), 1.2f, Color.Lerp(Palette.Shade, Palette.ShadeLight, covered ? .9f : .35f + .3f * Mathf.Sin(t * 2.4f)).A(.88f));
        if (Random.value < Time.deltaTime * 5) Fx.Bit(transform.position + new Vector3(Random.Range(-.5f, .5f), .1f, Random.Range(-.5f, .5f)), Palette.ShadeLight, .9f, .07f);
        if ((Game.I.P.transform.position - transform.position).magnitude < 5 && Game.I.State == GameState.Playing && !seen) { seen = true; Hud.I.Banner("SOMETHING TREMBLES", Palette.ShadeLight); }
    }
    bool seen;
    public void Lift() { Here.Remove(this); Fx.Burst(transform.position + Vector3.up * .4f, 26, 3, Palette.ShadeLight, Palette.Shade); Destroy(gameObject); Game.I.Bring(one); }
    void OnDestroy() { Here.Remove(this); if (World.I) World.I.Lamps.Remove(glow); }
}
