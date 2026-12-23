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
    RectTransform root, low, play, title, talk, level, pause, end; Image fade;
    Image hp, xp, reach, power, bossHp, sunDot; PixelText hpT, lvT, form, src, obj, prompt, sayWho, sayWhat, banner, press, endBig, endSmall, endStats, musicT, sfxT, resumeT, restartT, quitT, hint;
    readonly Image[] hourPips = new Image[3]; GameObject bossBox; readonly PixelText[] cardName = new PixelText[3], cardText = new PixelText[3]; readonly Image[] cards = new Image[3];
    readonly List<(RectTransform r, Vector3 at, float born, PixelText t)> floats = new(); int[] offer; int pick, row; string sayFull = ""; float sayAt; GameState was = GameState.Title; float stateAt;

    float EndDelay => Game.I.State == GameState.Won ? 2.6f : 1.7f;   // time to see the fall
    static readonly (string n, string d)[] Upgrades = { ("TALLER", "Your shadow\nreaches 18%\nfurther."), ("DARKER", "Your shadow\nhits 22%\nharder."), ("HEARTIER", "+25 health,\nand heals 60\nnow."), ("BRIGHTER", "The lantern\nshines wider.\nHeals 25.") };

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
        play = Group("Playing"); BuildPlay(); talk = Group("Talk"); BuildTalk(); level = Group("Level"); BuildLevel(); pause = Group("Pause"); BuildPause(); end = Group("End"); BuildEnd(); title = Group("Title"); BuildTitle();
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
        obj = PixelText.Make(play, TR, TR, new(-7, -22), Palette.GoldLight);
        { var lo = new GameObject("Shadow panel", typeof(RectTransform)); low = (RectTransform)lo.transform; low.SetParent(play, false); low.anchorMin = Vector2.zero; low.anchorMax = Vector2.one; low.offsetMin = low.offsetMax = Vector2.zero; }
        Box(low, BL, new(4, 2), new(118, 50), Palette.Ink.A(.5f));
        form = PixelText.Make(low, BL, BL, new(8, 40), Palette.Plaster);
        PixelText.Make(low, BL, BL, new(8, 26), Palette.Plaster).Set("REACH"); reach = Bar(low, BL, new(44, 28), 60, 5, Palette.CloakLight);
        PixelText.Make(low, BL, BL, new(8, 16), Palette.Plaster).Set("POWER"); power = Bar(low, BL, new(44, 18), 60, 5, Palette.ShadeLight);
        src = PixelText.Make(low, BL, BL, new(8, 5), Palette.Gold);
        hint = PixelText.Make(play, BR, BR, new(-7, 5), Palette.Plaster.A(.85f)); hint.Set("CLICK strike  F lantern  SHIFT dash");
        prompt = PixelText.Make(play, C, C, new(0, 44), Palette.GoldLight); banner = PixelText.Make(play, C, C, new(0, 72), Palette.Gold, 2);
        bossBox = new GameObject("Boss", typeof(RectTransform)); var b = (RectTransform)bossBox.transform; b.SetParent(play, false); b.anchorMin = b.anchorMax = b.pivot = BC; b.anchoredPosition = new(0, 24); b.sizeDelta = new(202, 20);
        PixelText.Make(b, TC, BC, new(0, -8), Palette.Gold).Set("THE NOON KING"); bossHp = Bar(b, BL, Vector2.zero, 200, 6, Palette.Ember); bossBox.SetActive(false);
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
        Box(pause, C, Vector2.zero, new(UW, UH), Palette.Ink.A(.7f)); PixelText.Make(pause, C, C, new(0, 70), Palette.Gold, 3).Set("PAUSED"); PixelText T(float y) => PixelText.Make(pause, C, C, new(0, y), Palette.Plaster);
        resumeT = T(30); musicT = T(14); sfxT = T(-2); restartT = T(-18); quitT = T(-34);
        PixelText.Make(pause, C, C, new(0, -76), Palette.Plaster.A(.75f)).Set("WASD move   MOUSE look   CLICK or SPACE strike\nF lantern   SHIFT dash   Q or 1-4 shadow   E talk"); pause.gameObject.SetActive(false);
    }
    void BuildEnd()
    {
        Box(end, C, Vector2.zero, new(UW, UH), Palette.Ink.A(.72f)); endBig = PixelText.Make(end, C, C, new(0, 45), Palette.Gold, 4); endSmall = PixelText.Make(end, C, C, new(0, 5), Palette.Plaster);
        endStats = PixelText.Make(end, C, C, new(0, -22), Palette.CloakLight); PixelText.Make(end, C, C, new(0, -60), Palette.GoldLight).Set("SPACE  PLAY AGAIN"); end.gameObject.SetActive(false);
    }
    void BuildTitle()
    {
        Box(title, C, new(0, 34), new(UW, 74), Palette.Ink.A(.62f)); PixelText.Make(title, C, C, new(3, 42), Palette.Gold, 7).Set("GNOMON"); PixelText.Make(title, C, C, new(0, 8), Palette.Plaster).Set("your shadow is your weapon");
        press = PixelText.Make(title, C, C, new(0, -66), Palette.GoldLight); press.Set("PRESS ANY KEY");
    }

    public void Fade() { StopCoroutine(nameof(FadeIn)); StartCoroutine(nameof(FadeIn)); }
    IEnumerator FadeIn() { for (float t = 0; t < 1; t += Mathf.Min(.05f, Time.unscaledDeltaTime) / .5f) { fade.color = Palette.Ink.A(1 - Mathf.Floor(t * 6) / 6); yield return null; } fade.color = Palette.Clear; }

    public static void Float(Vector3 at, string s, Color c)
    {
        if (!I) return; var t = PixelText.Make(I.play, BL, C, Vector2.zero, c); t.Set(s); I.floats.Add(((RectTransform)t.transform, at + Random.insideUnitSphere * .25f, Time.unscaledTime, t));
    }
    public void Say(string who, string what) { talk.gameObject.SetActive(who != null); if (who == null) return; sayWho.Set(who); sayFull = PixelText.Wrap(what, 62); sayAt = Time.unscaledTime; }
    public void Banner(string s, Color c) { StopCoroutine(nameof(BannerRun)); banner.Col = c; banner.Set(s); StartCoroutine(nameof(BannerRun)); }
    IEnumerator BannerRun()
    {
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / .35f) { float u = t - 1; banner.transform.localScale = Vector3.one * 2 * (1 + 2.7f * u * u * u + 1.7f * u * u); yield return null; }
        banner.transform.localScale = Vector3.one * 2; yield return new WaitForSecondsRealtime(1.8f); banner.Set("");
    }
    public void OfferLevel()
    {
        var all = new List<int> { 0, 1, 2, 3 }; all.RemoveAt(Random.Range(0, 4)); offer = all.ToArray(); pick = 1; stateAt = Time.unscaledTime;
        for (int i = 0; i < 3; i++) { cardName[i].Set(Upgrades[offer[i]].n); cardText[i].Set(Upgrades[offer[i]].d); }
    }

    static void Fill(Image b, float full, float v) { var s = b.rectTransform.sizeDelta; s.x = Mathf.Lerp(s.x, full * Mathf.Clamp01(v), 1 - Mathf.Exp(-12 * Time.unscaledDeltaTime)); b.rectTransform.sizeDelta = s; }

    void Update()
    {
        var g = Game.I; var p = g.P; var st = g.State; float now = Time.unscaledTime;
        if (st != was) { was = st; stateAt = now; EndReady = false; row = 0; if (st is GameState.Won or GameState.Lost) ShowEnd(); }
        title.gameObject.SetActive(st == GameState.Title); play.gameObject.SetActive(st != GameState.Title); level.gameObject.SetActive(st == GameState.Leveling); pause.gameObject.SetActive(st == GameState.Paused); end.gameObject.SetActive((st is GameState.Won or GameState.Lost) && now - stateAt > EndDelay);
        press.Col = Palette.GoldLight.A(.65f + .35f * Mathf.Sin(now * 4));

        hpT.Set($"HP {Mathf.CeilToInt(p.Hp)}/{p.MaxHp}"); lvT.Set("LV " + p.Level); Fill(hp, 90, p.Hp / p.MaxHp); Fill(xp, 90, p.Xp / (float)p.NextXp);
        Fill(reach, 60, p.Reach / 7); Fill(power, 60, p.Power * (1 + .22f * p.Darker) / 2.8f); form.Set("SHADOW OF " + (p.Form == 0 ? "SELF" : "THE " + p.Shade.Name)); src.Set("LIT BY " + p.Source);
        sunDot.rectTransform.anchoredPosition = Arc(g.Sun.Day); sunDot.color = g.Sun.Day > .8f && (int)(now * 4) % 2 == 0 ? Palette.Rose : Palette.Gold;
        for (int i = 0; i < 3; i++) hourPips[i].color = g.Hours[i] ? Palette.Gold : Palette.StoneDark;
        obj.Set(g.Objective); prompt.Set(st == GameState.Playing ? Prompt : ""); hint.gameObject.SetActive(!g.Boss && g.HourCount < 2 && st != GameState.Talking); low.gameObject.SetActive(st != GameState.Talking);
        bossBox.SetActive(g.Boss); if (g.Boss) Fill(bossHp, 200, g.Boss.Hp / g.Boss.MaxHp);
        if (talk.gameObject.activeSelf) sayWhat.Set(sayFull[..Mathf.Clamp((int)((now - sayAt) * 70), 0, sayFull.Length)]);

        for (int i = floats.Count - 1; i >= 0; i--)
        {
            var f = floats[i]; float t = (now - f.born) / .75f; if (t >= 1) { Destroy(f.r.gameObject); floats.RemoveAt(i); continue; }
            if (!f.r) { floats.RemoveAt(i); continue; } var v = g.Cam.WorldToViewportPoint(f.at + Vector3.up * (1 - (1 - t) * (1 - t)) * .9f); f.r.anchoredPosition = new(Mathf.Round(v.x * UW), Mathf.Round(v.y * UH)); f.t.Col = f.t.Col.A(v.z < 0 ? 0 : t > .7f ? (1 - t) / .3f : 1);
        }
        if (st == GameState.Leveling && now - stateAt > .35f) Level(); if (st == GameState.Paused) Pause();
        if (st is GameState.Won or GameState.Lost) { float t = Mathf.Clamp01((now - stateAt - EndDelay) / .4f), u = t - 1; endBig.transform.localScale = Vector3.one * 4 * (1 + 2.7f * u * u * u + 1.7f * u * u); EndReady = now - stateAt > EndDelay + .8f; }
    }
    void Level()
    {
        if (In.Left) { pick = (pick + 2) % 3; Sfx.Play("click"); } if (In.Right) { pick = (pick + 1) % 3; Sfx.Play("click"); }
        for (int i = 0; i < 3; i++) { cards[i].color = i == pick ? Palette.Gold : Palette.StoneDark; cards[i].rectTransform.anchoredPosition = new((i - 1) * 104, i == pick ? -4 : -8); }
        for (int i = 0; i < 3; i++) if (In.Num(i)) { Game.I.ChooseLevel(offer[i]); Sfx.Play("pickup"); return; }
        if (In.Attack || In.Use) { Game.I.ChooseLevel(offer[pick]); Sfx.Play("pickup"); }
    }
    void Pause()
    {
        if (In.Up) { row = (row + 4) % 5; Sfx.Play("click"); } if (In.Down) { row = (row + 1) % 5; Sfx.Play("click"); }
        float d = In.Left ? -.1f : In.Right ? .1f : 0;
        if (d != 0 && row == 1) Sfx.Music = Mathf.Clamp01(Sfx.Music + d); if (d != 0 && row == 2) { Sfx.Effects = Mathf.Clamp01(Sfx.Effects + d); Sfx.Play("pickup"); }
        static string V(float v) => new string('#', Mathf.RoundToInt(v * 10)).PadRight(10, '-');
        var t = new[] { resumeT, musicT, sfxT, restartT, quitT }; var s = new[] { "RESUME", "MUSIC  " + V(Sfx.Music), "SOUND  " + V(Sfx.Effects), "RESTART", "QUIT" };
        for (int i = 0; i < 5; i++) { t[i].Set(i == row ? "> " + s[i] + " <" : s[i]); t[i].Col = i == row ? Palette.Gold : Palette.Plaster; }
        if (Time.unscaledTime - stateAt > .1f && (In.Use || In.Attack)) { if (row == 0) Game.I.Resume(); if (row == 3) Game.I.Restart(); if (row == 4) Application.Quit(); }
    }
    void ShowEnd()
    {
        var g = Game.I; bool won = g.State == GameState.Won; endBig.Set(won ? "DAYLIGHT" : "DARKNESS"); endBig.Col = won ? Palette.Gold : Palette.Rose; endSmall.Set(g.EndText); endStats.Set($"LEVEL {g.P.Level}   HOURS {g.HourCount}/3   HOLLOWS {g.Kills}");
    }
}
