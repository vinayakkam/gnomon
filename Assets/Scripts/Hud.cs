using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// Text in the game's own pixel font.
public class PixelText : MonoBehaviour
{
    RawImage img; string shown; Color shadow;
    public static PixelText Make(Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Color c, int scale = 1)
    {
        var g = new GameObject("Text", typeof(RectTransform)); g.transform.SetParent(parent, false); var r = (RectTransform)g.transform;
        r.anchorMin = r.anchorMax = anchor; r.pivot = pivot; r.anchoredPosition = pos; r.localScale = Vector3.one * scale;
        var t = g.AddComponent<PixelText>(); t.img = g.AddComponent<RawImage>(); t.img.raycastTarget = false; t.img.color = c; t.shadow = Palette.Ink; t.Set(""); return t;
    }
    public Color Col { get => img.color; set => img.color = value; }
    public void Set(string s)
    {
        s ??= ""; if (s == shown) return; shown = s; if (img.texture) Destroy(img.texture); img.enabled = s != ""; if (s == "") return;
        var t = Art.Text(s, shadow); img.texture = t; img.rectTransform.sizeDelta = new(t.width, t.height);
    }
    public static string Wrap(string s, int width)
    {
        var o = new StringBuilder(); int n = 0;
        foreach (var w in s.Split(' ')) { if (n + w.Length > width) { o.Append('\n'); n = 0; } else if (n > 0) { o.Append(' '); n++; } o.Append(w); n += w.Length; }
        return o.ToString();
    }
    void OnDestroy() { if (img && img.texture) Destroy(img.texture); }
}

/// Everything drawn over the world: bars, clock, dialogue, menus.
public class Hud : MonoBehaviour
{
    const int UW = 480, UH = 270;
    public static Hud I; public string Prompt = ""; public bool EndReady { get; private set; }
    RectTransform court, root, low, play, title, talk, level, pause, end, film, choose, shop; const int Wares = 7; readonly Image[] rows = new Image[Wares]; readonly PixelText[] wareName = new PixelText[Wares], wareInfo = new PixelText[Wares], warePrice = new PixelText[Wares], notes = new PixelText[9]; PixelText armT, questT, bossName, heroName, heroInfo, hereT; readonly List<Image> marks = new(); RawImage map; readonly List<Image> dots = new(); PixelText purse, shardT, lostT; Image fade, stagger, barTop, barLow, tint; PixelText filmWho, filmWhat, cardBig, cardSmall, shoutWho, shoutWhat, again; readonly Image[] doors = new Image[2]; float cardAt = -99, shoutAt = -99, bars;
    Image hp, xp, reach, power, bossHp, sunDot; PixelText hpT, lvT, form, src, obj, prompt, sayWho, sayWhat, banner, press, endBig, endSmall, endStats, musicT, sfxT, resumeT, restartT, quitT, hint;
    readonly Image[] hourPips = new Image[3]; GameObject bossBox; readonly PixelText[] cardName = new PixelText[3], cardText = new PixelText[3]; readonly Image[] cards = new Image[3];
    readonly List<(RectTransform r, Vector3 at, float born, PixelText t)> floats = new(); int[] offer; int pick, row; string sayFull = ""; float sayAt; GameState was = GameState.Title; float stateAt;

    float EndDelay => Game.I.State == GameState.Won ? .6f : 1.7f;   // time to see the fall
    static readonly (string n, string d)[] Upgrades = { ("TALLER", "Your shadow\nreaches 18%\nfurther."), ("DARKER", "Your shadow\nhits 22%\nharder."), ("HEARTIER", "+25 health,\nand heals 60\nnow."), ("BRIGHTER", "The lantern\nshines wider.\nHeals 25."), ("SWIFTER", "You run\n15% faster."), ("QUICKER", "You strike\n10% more\noften."), ("THIRSTY", "Every hit\nheals you a\nlittle."), ("LIGHTER", "You can dash\nagain much\nsooner.") };

    static readonly Vector2 TL = new(0, 1), TC = new(.5f, 1), TR = new(1, 1), C = new(.5f, .5f), BL = new(0, 0), BC = new(.5f, 0), BR = new(1, 0);

    RectTransform Group(string n) { var g = new GameObject(n, typeof(RectTransform)); var r = (RectTransform)g.transform; r.SetParent(root, false); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; return r; }
    static Image Box(Transform p, Vector2 anchor, Vector2 pos, Vector2 size, Color c, Vector2? pivot = null)
    {
        var g = new GameObject("Box", typeof(RectTransform)); var r = (RectTransform)g.transform; r.SetParent(p, false); r.anchorMin = r.anchorMax = anchor; r.pivot = pivot ?? anchor; r.anchoredPosition = pos; r.sizeDelta = size;
        var i = g.AddComponent<Image>(); i.color = c; i.raycastTarget = false; return i;
    }
    /// A panel with a one-pixel gold frame.
    static Image Panel(Transform p, Vector2 anchor, Vector2 pos, Vector2 size, Color frame) { var f = Box(p, anchor, pos, size, frame); var i = Box(f.transform, C, Vector2.zero, size - Vector2.one * 2, Palette.Ink); return i; }
    static Image Bar(Transform p, Vector2 anchor, Vector2 pos, float w, float h, Color c) { Box(p, anchor, pos, new(w + 2, h + 2), Palette.Ink.A(.85f)); var b = Box(p, anchor, pos + new Vector2(1, anchor.y > .5f ? -1 : 1), new(w, h), c); return b; }

    void Awake()
    {
        I = this; var cv = gameObject.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; var sc = gameObject.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new(UW, UH); sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var g = new GameObject("Picture", typeof(RectTransform)); root = (RectTransform)g.transform; root.SetParent(transform, false); root.sizeDelta = new(UW, UH);
        var img = g.AddComponent<RawImage>(); img.texture = Game.I.Screen_; img.raycastTarget = false;
        play = Group("Playing"); BuildPlay(); talk = Group("Talk"); BuildTalk(); level = Group("Level"); BuildLevel(); shop = Group("Shop"); BuildShop(); pause = Group("Pause"); BuildPause(); end = Group("End"); BuildEnd(); film = Group("Film"); BuildFilm(); choose = Group("Choose"); BuildChoose(); court = Group("Court"); BuildCourt(); title = Group("Title"); BuildTitle();
        fade = Box(root, C, Vector2.zero, new(UW, UH), Palette.Ink); Fade();
    }

    void BuildPlay()
    {
        Box(play, TL, new(4, -3), new(102, 30), Palette.Ink.A(.5f));
        hpT = PixelText.Make(play, TL, TL, new(8, -7), Palette.Plaster); hp = Bar(play, TL, new(8, -17), 90, 6, Palette.Rose);
        xp = Bar(play, TL, new(8, -27), 90, 2, Palette.Gold); lvT = PixelText.Make(play, TL, new(1, 1), new(100, -7), Palette.Gold);
        // The day: a dotted arc with the sun travelling along it.
        for (int i = 0; i <= 14; i++) { var p = Arc(i / 14f); Box(play, TC, p, i is 0 or 14 ? new(4, 4) : new(2, 2), i > 11 ? Palette.Ember : Palette.Plaster.A(.8f), C); }
        sunDot = Box(play, TC, Vector2.zero, new(10, 10), Palette.Gold, C); sunDot.sprite = Sprite.Create(Art.Tex("disc").tex, new(0, 0, 24, 24), C);
        for (int i = 0; i < 3; i++) { Box(play, TR, new(-7 - (2 - i) * 13, -7), new(11, 11), Palette.Ink.A(.8f)); hourPips[i] = Box(play, TR, new(-9 - (2 - i) * 13, -9), new(7, 7), Palette.StoneDark); }
        obj = PixelText.Make(play, TR, TR, new(-7, -22), Palette.GoldLight); shardT = PixelText.Make(play, TL, TL, new(8, -36), Palette.Gold); lostT = PixelText.Make(play, TR, TR, new(-7, -34), Palette.ShadeLight); questT = PixelText.Make(play, TR, TR, new(-7, -46), Palette.CloakLight);
        { var lo = new GameObject("Shadow panel", typeof(RectTransform)); low = (RectTransform)lo.transform; low.SetParent(play, false); low.anchorMin = Vector2.zero; low.anchorMax = Vector2.one; low.offsetMin = low.offsetMax = Vector2.zero; }
        Box(low, BL, new(4, 2), new(118, 62), Palette.Ink.A(.5f)); armT = PixelText.Make(low, BL, BL, new(8, 52), Palette.GoldLight);
        form = PixelText.Make(low, BL, BL, new(8, 40), Palette.Plaster);
        PixelText.Make(low, BL, BL, new(8, 26), Palette.Plaster).Set("REACH"); reach = Bar(low, BL, new(44, 28), 60, 5, Palette.CloakLight);
        PixelText.Make(low, BL, BL, new(8, 16), Palette.Plaster).Set("POWER"); power = Bar(low, BL, new(44, 18), 60, 5, Palette.ShadeLight);
        src = PixelText.Make(low, BL, BL, new(8, 5), Palette.Gold);
        hint = PixelText.Make(play, BR, BR, new(-7, 5), Palette.Plaster.A(.85f)); hint.Set("CLICK strike  C power  F lantern  SHIFT roll  R weapon  ESC map");
        prompt = PixelText.Make(play, C, C, new(0, 44), Palette.GoldLight); banner = PixelText.Make(play, C, C, new(0, 72), Palette.Gold, 2);
        bossBox = new GameObject("Boss", typeof(RectTransform)); var b = (RectTransform)bossBox.transform; b.SetParent(play, false); b.anchorMin = b.anchorMax = b.pivot = BC; b.anchoredPosition = new(60, 12); b.sizeDelta = new(282, 30);
        bossName = PixelText.Make(b, TC, BC, new(0, -7), Palette.Gold); Box(b, BL, new(-2, 7), new(286, 12), Palette.Gold.A(.9f)); bossHp = Bar(b, BL, new(0, 8), 280, 8, Palette.Ember); foreach (float f in new[] { .25f, .5f, .75f }) marks.Add(Box(b, BL, new(1 + 280 * f, 7), new(2, 12), Palette.GoldLight));
        stagger = Bar(b, BL, new(40, 1), 200, 3, Palette.ShadeLight); bossBox.SetActive(false);
        shoutWho = PixelText.Make(play, TC, TC, new(0, -66), Palette.Gold); shoutWhat = PixelText.Make(play, TC, TC, new(0, -78), Palette.Plaster);
    }
    static Vector2 Arc(float t) { float a = Mathf.PI * (1 - t); return new(Mathf.Cos(a) * 46, -34 + Mathf.Sin(a) * 24); }

    void BuildTalk()
    {
        var p = Panel(talk, BC, new(0, 10), new(400, 66), Palette.Gold); sayWho = PixelText.Make(p.transform, TL, TL, new(10, -8), Palette.Gold); sayWhat = PixelText.Make(p.transform, TL, TL, new(10, -22), Palette.Plaster);
        PixelText.Make(p.transform, BR, BR, new(-8, 5), Palette.CloakLight).Set("E  NEXT"); talk.gameObject.SetActive(false);
    }
    void BuildLevel()
    {
        Box(level, C, Vector2.zero, new(UW, UH), Palette.Ink.A(.6f)); PixelText.Make(level, C, C, new(0, 82), Palette.Gold, 3).Set("LEVEL UP"); PixelText.Make(level, C, C, new(0, 58), Palette.Plaster).Set("How does your shadow grow?");
        for (int i = 0; i < 3; i++)
        {
            var p = Panel(level, C, new((i - 1) * 104, -8), new(94, 84), Palette.Gold); cards[i] = p.transform.parent.GetComponent<Image>();
            PixelText.Make(p.transform, TC, TC, new(0, -7), Palette.CloakLight).Set((i + 1).ToString()); cardName[i] = PixelText.Make(p.transform, TC, TC, new(0, -20), Palette.GoldLight); cardText[i] = PixelText.Make(p.transform, TL, TL, new(10, -37), Palette.Plaster);
        }
        PixelText.Make(level, C, C, new(0, -68), Palette.Plaster.A(.8f)).Set("LEFT / RIGHT to choose, SPACE to take it"); level.gameObject.SetActive(false);
    }
    void BuildPause()
    {
        Box(pause, C, Vector2.zero, new(UW, UH), Palette.Ink.A(.86f)); PixelText.Make(pause, C, C, new(-125, 112), Palette.Gold, 2).Set("PAUSED"); PixelText T(float y) => PixelText.Make(pause, C, C, new(-125, y), Palette.Plaster);
        resumeT = T(88); musicT = T(76); sfxT = T(64); restartT = T(52); quitT = T(40); PixelText.Make(pause, C, new(0, .5f), new(-226, 20), Palette.Gold).Set("THINGS TO DO"); for (int i = 0; i < notes.Length; i++) notes[i] = PixelText.Make(pause, C, new(0, .5f), new(-226, 6 - i * 11), Palette.Plaster);
        Box(pause, C, new(118, 24), new(188, 160), Palette.Gold.A(.8f)); Box(pause, C, new(118, 24), new(186, 158), Palette.Ink); var mg = new GameObject("Map", typeof(RectTransform)); var mr = (RectTransform)mg.transform; mr.SetParent(pause, false); mr.anchoredPosition = new(118, 24); mr.sizeDelta = new(184, 156); map = mg.AddComponent<RawImage>(); map.raycastTarget = false; for (int i = 0; i < 60; i++) { var dot = Box(mr, BL, Vector2.zero, new(4, 4), Palette.Gold, C); dot.enabled = false; dots.Add(dot); } hereT = PixelText.Make(pause, C, C, new(118, 112), Palette.GoldLight); PixelText.Make(pause, C, C, new(118, -64), Palette.Plaster.A(.8f)).Set("GOLD you   GREEN friends\nVIOLET Hours   BLUE things to find");
        PixelText.Make(pause, C, C, new(0, -114), Palette.Plaster.A(.75f)).Set("WASD move   MOUSE look   CLICK or SPACE strike   F lantern\nSHIFT roll   Q or 1-7 shadow   R weapon   C power   E talk\nThe axe:  G throw or call back   H plant   B sky road"); pause.gameObject.SetActive(false);
    }
    void BuildEnd()
    {
        Box(end, C, Vector2.zero, new(UW, UH), Palette.Ink.A(.72f)); endBig = PixelText.Make(end, C, C, new(0, 45), Palette.Gold, 4); endSmall = PixelText.Make(end, C, C, new(0, 5), Palette.Plaster);
        endStats = PixelText.Make(end, C, C, new(0, -22), Palette.CloakLight); again = PixelText.Make(end, C, C, new(0, -60), Palette.GoldLight); end.gameObject.SetActive(false);
    }
    void BuildShop()
    {
        Box(shop, C, Vector2.zero, new(UW, UH), Palette.Ink.A(.6f)); PixelText.Make(shop, C, C, new(0, 92), Palette.Ember, 3).Set("THE FORGE"); purse = PixelText.Make(shop, C, C, new(0, 70), Palette.Gold);
        for (int i = 0; i < Wares; i++)
        {
            var p = Panel(shop, C, new(0, 46 - i * 26), new(350, 24), Palette.Gold); rows[i] = p.transform.parent.GetComponent<Image>(); wareName[i] = PixelText.Make(p.transform, TL, TL, new(8, -2), Palette.GoldLight); wareInfo[i] = PixelText.Make(p.transform, TL, TL, new(8, -12), Palette.Plaster); warePrice[i] = PixelText.Make(p.transform, TR, TR, new(-8, -10), Palette.Gold);
        }
        PixelText.Make(shop, C, C, new(0, -128), Palette.Plaster.A(.8f)).Set("UP / DOWN to choose, SPACE to buy, ESC to leave"); shop.gameObject.SetActive(false);
    }
    public void Trade() { pick = 0; stateAt = Time.unscaledTime; }
    void Shop()
    {
        var g = Game.I; if (In.Up) { pick = (pick + Wares - 1) % Wares; Sfx.Play("click"); } if (In.Down) { pick = (pick + 1) % Wares; Sfx.Play("click"); } purse.Set($"You carry {g.Shards} dial shards");
        for (int i = 0; i < Wares; i++) { var w = g.Wares[i]; rows[i].color = i == pick ? Palette.Gold : Palette.StoneDark; wareName[i].Set($"{w.Name} {new string('+', w.Got)}"); wareInfo[i].Set(w.Info); warePrice[i].Set(w.SoldOut ? i > 3 ? "YOURS" : "SOLD OUT" : g.Cost(w) + " SHARDS"); warePrice[i].Col = w.SoldOut || g.Cost(w) > g.Shards ? Palette.StoneDark : Palette.Gold; if (In.Num(i)) { pick = i; g.Buy(i); return; } }
        if (In.Pause || In.Dash) g.Resume(); else if (In.Attack || In.Use) g.Buy(pick);
    }

    /// Black bars, captions and title cards for the scenes.
    void BuildFilm()
    {
        tint = Box(film, C, Vector2.zero, new(UW, UH), new Color(.55f, .35f, .12f, .2f)); tint.enabled = false; barTop = Box(film, TC, new(0, 0), new(UW, 0), new Color(0, 0, 0, 1)); barLow = Box(film, BC, new(0, 0), new(UW, 0), new Color(0, 0, 0, 1));
        filmWho = PixelText.Make(film, BC, BC, new(0, 32), Palette.Gold); filmWhat = PixelText.Make(film, BC, TC, new(0, 29), Palette.Plaster); cardBig = PixelText.Make(film, C, C, new(0, 46), Palette.Gold, 3); cardSmall = PixelText.Make(film, C, C, new(0, 24), Palette.Plaster);
        PixelText.Make(film, TR, TR, new(-6, -6), Palette.Plaster.A(.5f)).Set("E next   ESC skip");
    }
    void BuildChoose()
    {
        for (int i = 0; i < 2; i++)
        {
            var p = Panel(choose, C, new(i == 0 ? -92 : 92, -30), new(168, 72), Palette.Gold); doors[i] = p.transform.parent.GetComponent<Image>(); PixelText.Make(p.transform, TC, TC, new(0, -10), i == 0 ? Palette.ShadeLight : Palette.Gold).Set(i == 0 ? "LET THE SUN SET" : "KEEP THE NOON");
            PixelText.Make(p.transform, TC, TC, new(0, -28), Palette.Plaster).Set(i == 0 ? "Put the hand back.\nWhatever comes after\nnoon, let it come." : "Give him the hand.\nShe will be eight,\nand safe, for ever.");
        }
        PixelText.Make(choose, C, C, new(0, -78), Palette.Plaster.A(.8f)).Set("LEFT / RIGHT to choose, SPACE to do it"); choose.gameObject.SetActive(false);
    }
    public void Offer() { pick = 0; stateAt = Time.unscaledTime; }
    public void Caption(string who, string what) { filmWho.Set(who); sayFull = PixelText.Wrap(what, 66); sayAt = Time.unscaledTime; filmWhat.Set(""); filmWhat.Col = who == "" ? Palette.GoldLight : Palette.Plaster; }
    public void Card(string big, string small) { cardBig.Set(big); cardSmall.Set(small); cardAt = Time.unscaledTime; }
    public void Tinted(bool on) => tint.enabled = on;
    /// Something said in the middle of a fight, without stopping it.
    public void Shout(string who, string what) { shoutWho.Set(who); shoutWhat.Set(what); shoutAt = Time.unscaledTime; }

    const int Ways = 6; readonly Image[] wayBox = new Image[Ways]; readonly PixelText[] waySay = new PixelText[Ways], wayInfo = new PixelText[Ways]; PixelText askWho, askWhat; int ways; public bool Filmed { get; private set; }
    void BuildCourt()
    {
        Box(court, C, new(0, -40), new(340, 184), Palette.Gold.A(.8f)); Box(court, C, new(0, -40), new(338, 182), Palette.Ink.A(.94f)); askWho = PixelText.Make(court, C, new(0, .5f), new(-158, 42), Palette.Gold); askWhat = PixelText.Make(court, C, new(0, .5f), new(-158, 30), Palette.Plaster);
        for (int i = 0; i < Ways; i++) { wayBox[i] = Box(court, C, new(0, 10 - i * 24), new(326, 22), Palette.Clear); waySay[i] = PixelText.Make(wayBox[i].transform, TL, TL, new(6, -1), Palette.GoldLight); wayInfo[i] = PixelText.Make(wayBox[i].transform, TL, TL, new(6, -11), Palette.Plaster.A(.8f)); } court.gameObject.SetActive(false);
    }
    /// Puts a question with up to six answers on the screen.
    public void Ask(string who, string what, (string say, string info)[] list) { Filmed = Game.I.Filming; askWho.Set(who); askWhat.Set(what); ways = list.Length; pick = 0; for (int i = 0; i < Ways; i++) { wayBox[i].gameObject.SetActive(i < ways); if (i < ways) { waySay[i].Set(list[i].say); wayInfo[i].Set(list[i].info); } } }
    void Decide() { if (In.Up) { pick = (pick + ways - 1) % ways; Sfx.Play("click"); } if (In.Down) { pick = (pick + 1) % ways; Sfx.Play("click"); } for (int i = 0; i < ways; i++) { if (In.Num(i)) pick = i; wayBox[i].color = i == pick ? Palette.Gold.A(.22f) : Palette.Clear; } if (Time.unscaledTime - stateAt > .25f && (In.Use || In.Attack)) Game.I.Answer(pick); }

    void BuildTitle()
    {
        for (int i = 0; i < 8; i++) Box(title, new(0, .5f), new(i * 26, 0), new(26, UH), Palette.Ink.A(.8f - i * .1f)); PixelText.Make(title, C, new(0, .5f), new(-222, 96), Palette.Gold, 5).Set("GNOMON"); PixelText.Make(title, C, new(0, .5f), new(-220, 70), Palette.Plaster).Set("your shadow is your weapon"); Box(title, C, new(-220, 58), new(150, 1), Palette.Gold.A(.6f), new(0, .5f));
        for (int i = 0; i < menu.Length; i++) { spots[i] = Box(title, C, new(-226, 40 - i * 17), new(190, 16), Palette.Clear, new(0, .5f)); menu[i] = PixelText.Make(title, C, new(0, .5f), new(-218, 40 - i * 17), Palette.Plaster); }
        keys = PixelText.Make(title, C, new(0, .5f), new(-218, 16), Palette.Plaster); keys.Set("WASD        walk\nMOUSE       look\nCLICK       strike (keep going: combos)\nC           your weapon's power\nF           put down the lantern\nSHIFT       roll\nQ, 1 to 7   change shadow\nR           change weapon\nE           talk\nESC         map and list of things to do");
        heroName = PixelText.Make(title, C, C, new(112, -100), Palette.Gold, 2); heroInfo = PixelText.Make(title, C, C, new(112, -115), Palette.Plaster); Box(title, C, new(112, -106), new(248, 36), Palette.Ink.A(.6f)).transform.SetSiblingIndex(0);
        press = PixelText.Make(title, C, new(0, .5f), new(-218, -122), Palette.GoldLight); press.Set("W/S move  A/D change  SPACE pick");
    }

    readonly PixelText[] menu = new PixelText[11]; readonly Image[] spots = new Image[11]; PixelText keys; bool showKeys; int at;
    static string Level(float v) => v <= 0 ? "OFF" : new string('#', Mathf.RoundToInt(v * 10)).PadRight(10, '-');
    static void Louder(ref float v, float d) { v = Mathf.Clamp01(Mathf.Round((v + d) * 10) / 10); Sfx.Keep(); Sfx.Play("pickup"); }
    static bool opened;   // started with -last, the game opens on the last scene
    /// The main menu. Keyboard, mouse and gamepad all work.
    void Menu()
    {
        var g = Game.I; if (In.BotAny) { g.NewGame(); return; } if (!opened && Time.unscaledTime - stateAt > 1.5f) { opened = true; if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-last") > 0) { g.TryFinale(); return; } } bool saved = Game.Saved, click = In.Clicked;
        var s = new[] { "NEW GAME", saved ? "CONTINUE YOUR REIGN" : "", "HERO    < " + Player.Heroes[Body.Hero].name[4..] + " >", "MUSIC   < " + Level(Sfx.Music) + " >", "SOUND   < " + Level(Sfx.Effects) + " >", "CONTROLS", "FORGE TO THE END", "THE LAST SCENE", "TRY THE AXE", "FIGHT THE EMPRESS", "QUIT" };
        if (showKeys) { foreach (var m in menu) m.Set(""); keys.gameObject.SetActive(true); if (In.Use || In.Attack || In.Pause) { showKeys = false; Sfx.Play("click"); } return; }
        keys.gameObject.SetActive(false); int go = (In.Down ? 1 : 0) - (In.Up ? 1 : 0); if (go != 0) { do at = (at + go + s.Length) % s.Length; while (s[at] == ""); Sfx.Play("click"); }
        for (int i = 0, line = 0; i < s.Length; i++) if (s[i] != "") { float y = 50 - line++ * 14; spots[i].rectTransform.anchoredPosition = new(-226, y); ((RectTransform)menu[i].transform).anchoredPosition = new(-218, y); }
        bool over = false; for (int i = 0; i < s.Length; i++) if (s[i] != "" && In.Over(spots[i].rectTransform)) { over = true; if (In.Moved) at = i; }
        for (int i = 0; i < s.Length; i++) { menu[i].Set((i == at ? "> " : "  ") + s[i]); menu[i].Col = i == at ? Palette.Gold : Palette.Plaster; spots[i].color = i == at ? Palette.Gold.A(.13f) : Palette.Clear; }
        int d = In.Left ? -1 : In.Right ? 1 : 0; bool ok = In.Use || In.Attack && (!click || over); if (d == 0 && ok && at is 2 or 3 or 4 && ok) d = 1;
        if (d != 0 && at == 2) g.Pick(d < 0 ? 2 : 1); if (d != 0 && at == 3) { if (ok && Sfx.Music >= 1) Sfx.Music = -.1f; Louder(ref Sfx.Music, d * .1f); } if (d != 0 && at == 4) { if (ok && Sfx.Effects >= 1) Sfx.Effects = -.1f; Louder(ref Sfx.Effects, d * .1f); }
        if (!ok) return; if (at == 0) g.NewGame(); if (at == 1) g.Continue(); if (at == 5) { showKeys = true; Sfx.Play("click"); } if (at == 6) g.TryStory(); if (at == 7) g.TryFinale(); if (at == 8) g.Try(false); if (at == 9) g.Try(true); if (at == 10) Application.Quit();
    }

    public void Fade() { StopCoroutine(nameof(FadeIn)); StartCoroutine(nameof(FadeIn)); }
    IEnumerator FadeIn() { for (float t = 0; t < 1; t += Mathf.Min(.05f, Time.unscaledDeltaTime) / .5f) { fade.color = Palette.Ink.A(1 - Mathf.Floor(t * 6) / 6); yield return null; } fade.color = Palette.Clear; }

    public static void Float(Vector3 at, string s, Color c)
    {
        if (!I) return; var t = PixelText.Make(I.play, BL, C, Vector2.zero, c); t.Set(s); I.floats.Add(((RectTransform)t.transform, at + Random.insideUnitSphere * .25f, Time.unscaledTime, t));
    }
    public void Say(string who, string what) { talk.gameObject.SetActive(who != null); if (who == null) return; sayWho.Set(who); sayFull = PixelText.Wrap(what, 62); sayAt = Time.unscaledTime; }
    public void Banner(string s, Color c) { if (!play.gameObject.activeInHierarchy) play.gameObject.SetActive(true); StopCoroutine(nameof(BannerRun)); banner.Col = c; banner.Set(s); StartCoroutine(nameof(BannerRun)); }
    IEnumerator BannerRun()
    {
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / .35f) { float u = t - 1; banner.transform.localScale = Vector3.one * 2 * (1 + 2.7f * u * u * u + 1.7f * u * u); yield return null; }
        banner.transform.localScale = Vector3.one * 2; yield return new WaitForSecondsRealtime(1.8f); banner.Set("");
    }
    public void OfferLevel()
    {
        var all = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7 }; if (Game.I.P.Spring >= 3) all.Remove(7); if (Game.I.P.Swift >= 4) all.Remove(4); while (all.Count > 3) all.RemoveAt(Random.Range(0, all.Count)); offer = all.ToArray(); pick = 1; stateAt = Time.unscaledTime;
        for (int i = 0; i < 3; i++) { cardName[i].Set(Upgrades[offer[i]].n); cardText[i].Set(Upgrades[offer[i]].d); }
    }

    static void Fill(Image b, float full, float v) { var s = b.rectTransform.sizeDelta; s.x = Mathf.Lerp(s.x, full * Mathf.Clamp01(v), 1 - Mathf.Exp(-12 * Time.unscaledDeltaTime)); b.rectTransform.sizeDelta = s; }

    void Update()
    {
        var g = Game.I; var p = g.P; var st = g.State; float now = Time.unscaledTime;
        if (st != was) { was = st; stateAt = now; EndReady = false; row = 0; if (st is GameState.Won or GameState.Lost) ShowEnd(); }
        title.gameObject.SetActive(st == GameState.Title); bool scene = st is GameState.Scene or GameState.Choosing || st == GameState.Deciding && Filmed; play.gameObject.SetActive(st != GameState.Title && !scene && st != GameState.Won); choose.gameObject.SetActive(st == GameState.Choosing); level.gameObject.SetActive(st == GameState.Leveling); shop.gameObject.SetActive(st == GameState.Trading); pause.gameObject.SetActive(st == GameState.Paused); end.gameObject.SetActive((st is GameState.Won or GameState.Lost) && now - stateAt > EndDelay);
        if (st == GameState.Title) { Menu(); heroName.Set(Player.Heroes[Body.Hero].name); heroInfo.Set(Player.Heroes[Body.Hero].info); }
        press.Col = Palette.GoldLight.A(.65f + .35f * Mathf.Sin(now * 4));

        hpT.Set($"HP {Mathf.CeilToInt(p.Hp)}/{p.MaxHp}"); lvT.Set("LV " + p.Level); Fill(hp, 90, p.Hp / p.MaxHp); Fill(xp, 90, p.Xp / (float)p.NextXp);
        Fill(reach, 60, p.Reach / 7); Fill(power, 60, p.Power * (1 + .22f * p.Darker) / 2.8f); form.Set("SHADOW OF " + (p.Form == 0 ? "SELF" : "THE " + p.Shade.Name)); src.Set("LIT BY " + p.Source);
        sunDot.rectTransform.anchoredPosition = Arc(g.Sun.Day); sunDot.color = g.Sun.Day > .8f && (int)(now * 4) % 2 == 0 ? Palette.Rose : Palette.Gold;
        for (int i = 0; i < 3; i++) hourPips[i].color = g.Hours[i] ? Palette.Gold : Palette.StoneDark;
        obj.Set(g.Objective); prompt.Set(st == GameState.Playing ? Prompt : ""); hint.gameObject.SetActive(!g.Boss && g.HourCount < 2 && st != GameState.Talking);
        bossBox.SetActive(g.Boss || g.Guard); foreach (var m in marks) m.enabled = g.Boss; stagger.enabled = g.Boss; if (!g.Boss && g.Guard) { bossName.Set(g.Guard.Title); Fill(bossHp, 280, g.Guard.Hp / g.Guard.MaxHp); } armT.Set(p.Held.Name + (p.Might >= 1 ? "   C: READY" : $"   C: {Mathf.CeilToInt((1 - p.Might) * p.Held.Rest)}")); armT.Col = p.Might >= 1 ? Palette.GoldLight : Palette.Plaster.A(.7f); low.gameObject.SetActive(st != GameState.Talking); if (g.Boss) { bossName.Set("THE NOON KING"); Fill(bossHp, 280, g.Boss.Hp / g.Boss.MaxHp); Fill(stagger, 200, g.Boss.Brain.Stagger / 100); stagger.color = g.Boss.Brain.Open && (int)(now * 8) % 2 == 0 ? Palette.GoldLight : Palette.ShadeLight; }
        // Scenes: the bars slide in, the caption types itself, the card fades.
        bars = Mathf.MoveTowards(bars, scene ? 1 : 0, Time.unscaledDeltaTime * 3); film.gameObject.SetActive(bars > 0 && st != GameState.Won); float bh = Mathf.Round(46 * bars); barTop.rectTransform.sizeDelta = new(UW, Mathf.Round(bh * .6f)); barLow.rectTransform.sizeDelta = new(UW, bh);
        if (scene) filmWhat.Set(sayFull[..Mathf.Clamp((int)((now - sayAt) * 48), 0, sayFull.Length)]); float ca = now - cardAt, cf = Mathf.Clamp01(ca * 2) * Mathf.Clamp01((3.4f - ca) * 1.5f); cardBig.Col = Palette.Gold.A(cf); cardSmall.Col = Palette.Plaster.A(cf);
        float sf = Mathf.Clamp01((4 - now + shoutAt) * 2); shoutWho.Col = Palette.Gold.A(sf); shoutWhat.Col = Palette.Plaster.A(sf); if (st == GameState.Choosing && now - stateAt > .5f) Choose();
        if (talk.gameObject.activeSelf) sayWhat.Set(sayFull[..Mathf.Clamp((int)((now - sayAt) * 70), 0, sayFull.Length)]);

        for (int i = floats.Count - 1; i >= 0; i--)
        {
            var f = floats[i]; float t = (now - f.born) / .75f; if (t >= 1) { Destroy(f.r.gameObject); floats.RemoveAt(i); continue; }
            if (!f.r) { floats.RemoveAt(i); continue; } var v = g.Cam.WorldToViewportPoint(f.at + Vector3.up * (1 - (1 - t) * (1 - t)) * .9f); f.r.anchoredPosition = new(Mathf.Round(v.x * UW), Mathf.Round(v.y * UH)); f.t.Col = f.t.Col.A(v.z < 0 ? 0 : t > .7f ? (1 - t) / .3f : 1);
        }
        hint.Set(g.P.Arm == 4 || g.P.Planted ? "CLICK strike  C storm  G throw/call  H plant  B sky road  F lantern  R weapon" : g.P.Arms.Contains(4) ? "CLICK strike  C power  G call the axe  F lantern  SHIFT roll  R weapon" : "CLICK strike  C power  F lantern  SHIFT roll  R weapon  ESC map"); shardT.Set($"SHARDS {g.Shards}"); lostT.Set(g.Boss || !g.Met ? "" : $"Lost shadows  {g.Found}/{Lost.All.Length}"); court.gameObject.SetActive(st == GameState.Deciding); if (st == GameState.Deciding) Decide(); if (now > questAt) { questAt = now + .25f; questT.Set(g.Boss || g.Guard ? "" : (g.Crowned ? $"DAY {g.Today}   GOLD {g.Gold}   JOY {g.Joy}   PEOPLE {g.Folk}\n" : "") + string.Join("\n", System.Linq.Enumerable.Take(g.Journal(false), 4))); } if (st == GameState.Trading && now - stateAt > .3f) Shop();
        if (st == GameState.Leveling && now - stateAt > .35f) Level(); if (st == GameState.Paused) Pause();
        if (st is GameState.Won or GameState.Lost) { float t = Mathf.Clamp01((now - stateAt - EndDelay) / .4f), u = t - 1; endBig.transform.localScale = Vector3.one * (g.EndTitle.Length > 16 ? 3 : 4) * (1 + 2.7f * u * u * u + 1.7f * u * u); EndReady = now - stateAt > EndDelay + .8f; }
    }
    void Choose()
    {
        if (In.Left && pick != 0) { pick = 0; Sfx.Play("click"); } if (In.Right && pick != 1) { pick = 1; Sfx.Play("click"); } if (In.Num(0)) pick = 0; if (In.Num(1)) pick = 1;
        for (int i = 0; i < 2; i++) { doors[i].color = i == pick ? Palette.Gold : Palette.StoneDark; doors[i].rectTransform.anchoredPosition = new(i == 0 ? -92 : 92, i == pick ? -26 : -30); } if (In.Attack || In.Use) Game.I.ChooseEnding(pick);
    }
    void Level()
    {
        if (In.Left) { pick = (pick + 2) % 3; Sfx.Play("click"); } if (In.Right) { pick = (pick + 1) % 3; Sfx.Play("click"); }
        for (int i = 0; i < 3; i++) { cards[i].color = i == pick ? Palette.Gold : Palette.StoneDark; cards[i].rectTransform.anchoredPosition = new((i - 1) * 104, i == pick ? -4 : -8); }
        for (int i = 0; i < 3; i++) if (In.Num(i)) { Game.I.ChooseLevel(offer[i]); Sfx.Play("pickup"); return; }
        if (In.Attack || In.Use) { Game.I.ChooseLevel(offer[pick]); Sfx.Play("pickup"); }
    }
    float questAt; float mapAt = -1;
    void Map()
    {
        if (mapAt == stateAt) return; mapAt = stateAt; var g = Game.I; map.texture = World.I.Chart(); float low = World.Risen && g.P.transform.position.z > 58 ? 54 : 0; map.uvRect = new(0, low / World.H, 1, 78f / World.H); hereT.Set(g.Here); int n = 0; void Dot(Vector3 p, Color c, float s) { if (n >= dots.Count || p.z < low || p.z > low + 78) return; var d = dots[n++]; d.enabled = true; d.color = c; d.rectTransform.anchoredPosition = new(p.x * 2, (p.z - low) * 2); d.rectTransform.sizeDelta = new(s, s); }
        for (int i = 0; i < 3; i++) if (!g.Hours[i]) { var l = g.Lairs[i]; Dot(new(l.At.x, 0, l.At.y), Palette.ShadeLight, 8); } if (g.HourCount == 3) Dot(new(World.Dial.x, 0, World.Dial.y), Palette.Rose, 9); foreach (var v in g.Friends) Dot(v, new Color(.4f, 1, .5f), 4);
        foreach (var t in Thing.Here) for (int i = 0; i < World.Places.Length; i++) if (g.Seen(i) && (new Vector2(t.transform.position.x, t.transform.position.z) - World.Places[i].c).magnitude < 9.5f) { Dot(t.transform.position, new Color(.45f, .8f, 1), 4); break; } Dot(g.P.transform.position, Palette.Gold, 7); while (n < dots.Count) dots[n++].enabled = false; int k = 0; foreach (var s in g.Journal(true)) if (k < notes.Length) notes[k++].Set(s); if (k == 0) notes[k++].Set("Talk to people. They all want something."); while (k < notes.Length) notes[k++].Set("");
    }
    void Pause()
    {
        Map();
        if (In.Up) { row = (row + 4) % 5; Sfx.Play("click"); } if (In.Down) { row = (row + 1) % 5; Sfx.Play("click"); }
        float d = In.Left ? -.1f : In.Right ? .1f : 0;
        if (d != 0 && row == 1) Louder(ref Sfx.Music, d); if (d != 0 && row == 2) Louder(ref Sfx.Effects, d); static string V(float v) => Level(v);
        var t = new[] { resumeT, musicT, sfxT, restartT, quitT }; var s = new[] { "RESUME", "MUSIC  " + V(Sfx.Music), "SOUND  " + V(Sfx.Effects), "RESTART", "QUIT" };
        for (int i = 0; i < 5; i++) { t[i].Set(i == row ? "> " + s[i] + " <" : s[i]); t[i].Col = i == row ? Palette.Gold : Palette.Plaster; }
        if (Time.unscaledTime - stateAt > .1f && (In.Use || In.Attack)) { if (row == 0) Game.I.Resume(); if (row == 3) Game.I.Restart(); if (row == 4) Application.Quit(); }
    }
    void ShowEnd()
    {
        var g = Game.I; bool won = g.State == GameState.Won; endBig.Set(g.EndTitle); again.Set(won && g.Ended ? "SPACE  KEEP PLAYING    ESC  MAIN MENU" : g.CanRetry ? "SPACE  STAND UP AGAIN" : "SPACE  PLAY AGAIN"); endBig.Col = won ? Palette.Gold : Palette.Rose; endSmall.Set(g.EndText); endStats.Set($"LEVEL {g.P.Level}   HOURS {g.HourCount}/3   HOLLOWS {g.Kills}   FALLS {g.Falls}");
    }
}
