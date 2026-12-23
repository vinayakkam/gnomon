using System.Collections.Generic;
using UnityEngine;

/// Sound effects and music, synthesised when the game starts.
public class Sfx : MonoBehaviour
{
    /// Both start silent. Turn them up in the menu; the choice is remembered.
    public static float Music, Effects;
    public static void Keep() { PlayerPrefs.SetFloat("music", Music); PlayerPrefs.SetFloat("sound", Effects); PlayerPrefs.Save(); }
    static Sfx me;
    const int Rate = 22050;
    readonly Dictionary<string, AudioClip> clips = new();
    readonly List<AudioSource> pool = new();
    AudioSource music, bed, other; string playing = ""; readonly Dictionary<string, AudioClip> songs = new(); float mix = 1, layer;
    /// How far the boss fight has come; the second drum layer joins from phase two.
    public static int Phase = 1; AudioSource drums;
    int next;

    void Awake()
    {
        me = this; Music = PlayerPrefs.GetFloat("music", 0); Effects = PlayerPrefs.GetFloat("sound", 0);
#if GNOMON_TEST
        AudioListener.volume = 0;
#endif
        for (int i = 0; i < 12; i++) pool.Add(gameObject.AddComponent<AudioSource>());
        clips["strike"] = Make(.16f, (t, p) => (Noise() * .5f + Sin(Mathf.Lerp(300, 90, p), t) * .7f) * (1 - p));
        clips["hit"] = Make(.14f, (t, p) => (Sq(Mathf.Lerp(220, 70, p), t) * .4f + Noise() * .4f) * (1 - p) * (1 - p));
        clips["kill"] = Make(.4f, (t, p) => Sin(Mathf.Lerp(700, 120, p), t) * (1 - p) * .6f + Noise() * .2f * (1 - p));
        clips["hurt"] = Make(.25f, (t, p) => Sq(Mathf.Lerp(180, 60, p), t) * .5f * (1 - p));
        clips["dash"] = Make(.18f, (t, p) => Noise() * .35f * Mathf.Sin(p * Mathf.PI));
        clips["pickup"] = Make(.1f, (t, p) => Sin(Mathf.Lerp(880, 1320, p), t) * (1 - p) * .5f);
        clips["lamp"] = Make(.22f, (t, p) => (Sin(660, t) + Sin(990, t) * .5f) * .35f * (1 - p));
        clips["step"] = Make(.07f, (t, p) => (Noise() * .3f + Sin(Mathf.Lerp(120, 60, p), t) * .5f) * (1 - p) * (1 - p));
        clips["click"] = Make(.03f, (t, p) => Noise() * .4f * (1 - p));
        clips["talk"] = Make(.05f, (t, p) => Sq(330, t) * .15f * (1 - p));
        clips["orb"] = Make(.2f, (t, p) => Sin(Mathf.Lerp(1200, 600, p), t) * .3f * (1 - p));
        clips["level"] = Make(.6f, (t, p) => Note(t, 0, 523) + Note(t, .12f, 659) + Note(t, .24f, 784));
        clips["hour"] = Make(1.6f, (t, p) => (Sin(196, t) + Sin(392.6f, t) * .6f + Sin(588, t) * .4f + Sin(1050, t) * .2f) * .35f * Mathf.Exp(-3 * t));
        clips["lose"] = Make(1.2f, (t, p) => Note(t, 0, 392) + Note(t, .25f, 311) + Note(t, .5f, 233));
        clips["swing"] = Make(.3f, (t, p) => (Noise() * .5f * Mathf.Sin(p * Mathf.PI) + Sin(Mathf.Lerp(420, 140, p), t) * .3f) * (1 - p));
        clips["slam"] = Make(.9f, (t, p) => (Sin(Mathf.Lerp(95, 32, Mathf.Sqrt(p)), t) * .9f + Noise() * .5f * Mathf.Exp(-9 * t)) * (1 - p));
        clips["stomp"] = Make(.22f, (t, p) => (Sin(Mathf.Lerp(80, 38, p), t) * .7f + Noise() * .15f) * (1 - p) * (1 - p));
        clips["spear"] = Make(.45f, (t, p) => (Sin(Mathf.Lerp(1500, 200, Mathf.Sqrt(p)), t) * .3f + Noise() * .4f * Mathf.Exp(-14 * t) + Sin(70, t) * .5f) * (1 - p));
        clips["charge"] = Make(.9f, (t, p) => (Sin(Mathf.Lerp(130, 520, p * p), t) + Sin(Mathf.Lerp(196, 780, p * p), t) * .5f) * .3f * p * Mathf.Min(1, (1 - p) * 8));
        clips["beam"] = Make(1.2f, (t, p) => (Sq(110 + Mathf.Sin(t * 40) * 6, t) * .18f + Sin(880, t) * .2f + Sin(1320, t) * .14f) * (1 - p));
        clips["roar"] = Make(1.6f, (t, p) => (Sq(58 + 22 * Mathf.Sin(p * 3.1f) + Mathf.Sin(t * 60) * 5, t) * .32f + Noise() * .28f + Sin(74, t) * .4f) * Mathf.Sin(Mathf.Sqrt(p) * Mathf.PI));
        clips["break"] = Make(1.1f, (t, p) => (Noise() * .5f * Mathf.Exp(-12 * t) + (Sin(1240, t) + Sin(1867, t) * .7f + Sin(2611, t) * .5f) * .25f * Mathf.Exp(-5 * t) + Sin(48, t) * .6f * (1 - p)) * (1 - p * .5f));
        clips["anvil"] = Make(.5f, (t, p) => (Sin(1870, t) + Sin(2790, t) * .6f + Sin(4100, t) * .3f) * .28f * Mathf.Exp(-9 * t) + Noise() * .3f * Mathf.Exp(-60 * t));
        clips["thunder"] = Make(1.5f, (t, p) => (Noise() * .6f * Mathf.Exp(-16 * t) + Noise() * .22f * Mathf.Exp(-2.5f * t) * (.6f + .4f * Mathf.Sin(t * 37)) + Sin(Mathf.Lerp(70, 34, p), t) * .6f * Mathf.Exp(-3 * t)) * (1 - p));
        clips["found"] = Make(1.1f, (t, p) => Note(t, 0, 440) + Note(t, .13f, 554) + Note(t, .26f, 659) + Note(t, .39f, 880));
        songs["valley"] = Song(); songs["boss"] = Battle(false); songs["drums"] = Battle(true); songs["memory"] = Lullaby(); Phase = 1;
        music = gameObject.AddComponent<AudioSource>(); other = gameObject.AddComponent<AudioSource>(); drums = gameObject.AddComponent<AudioSource>(); music.loop = other.loop = drums.loop = true; drums.clip = songs["drums"]; Tune("valley");
        bed = gameObject.AddComponent<AudioSource>(); bed.loop = true; float brown = 0;
        bed.clip = Make(5, (t, p) => { brown = Mathf.Clamp(brown * .98f + Noise() * .06f, -1, 1); return brown * .5f * Mathf.Min(1, Mathf.Min(p, 1 - p) * 12); });
        bed.Play();
    }

    void Update()
    {
        bool quiet = Game.I && Game.I.State == GameState.Paused;
        mix = Mathf.MoveTowards(mix, 1, Time.unscaledDeltaTime * .9f); layer = Mathf.MoveTowards(layer, playing == "boss" && Phase >= 2 ? 1 : 0, Time.unscaledDeltaTime * 1.5f);
        float loud = Music * (quiet ? .1f : .24f); music.volume = loud * mix; other.volume = loud * (1 - mix); drums.volume = loud * layer * mix; if (playing == "boss") music.pitch = drums.pitch = Phase == 3 ? 1.08f : 1;
        bed.volume = Music * .2f;
    }

    /// Fades from the tune that is playing to another one. An empty name fades to silence.
    public static void Tune(string name)
    {
        if (!me || me.playing == name) return; me.playing = name; (me.music, me.other) = (me.other, me.music); me.mix = 0; me.music.pitch = 1; me.music.Stop(); me.music.clip = name == "" ? null : me.songs[name]; if (name != "") me.music.Play();
        if (name == "boss") { me.drums.pitch = 1; me.drums.Stop(); me.drums.Play(); } else Phase = 1;
    }
    public static void Play(string name, float vol = 1, float vary = .08f)
    {
        if (!me || Effects <= 0) return;
        var s = me.pool[me.next++ % me.pool.Count];
        s.clip = me.clips[name]; s.volume = vol * Effects * .5f; s.pitch = 1 + Random.Range(-vary, vary); s.Play();
    }

    static readonly System.Random rnd = new(3);
    static float Noise() => (float)rnd.NextDouble() * 2 - 1;
    static float Sin(float f, float t) => Mathf.Sin(t * f * Mathf.PI * 2);
    static float Sq(float f, float t) => Mathf.Sign(Sin(f, t));
    static float Tri(float f, float t) => Mathf.PingPong(t * f * 4, 2) - 1;
    static float Note(float t, float at, float f) => t < at ? 0 : Tri(f, t - at) * .4f * Mathf.Exp(-(t - at) * 9);

    static AudioClip Make(float len, System.Func<float, float, float> f)
    {
        int n = (int)(len * Rate); var d = new float[n];
        for (int i = 0; i < n; i++) d[i] = Mathf.Clamp(f(i / (float)Rate, i / (float)n), -1, 1) * Mathf.Min(1, Mathf.Min(i, n - i) / 110f);
        var c = AudioClip.Create("sfx", n, 1, Rate, false); c.SetData(d, 0); return c;
    }

    /// A slow plucked tune over held chords: eight bars that loop cleanly.
    static AudioClip Song()
    {
        const float beat = .42f; const int steps = 64;
        int n = (int)(beat * steps * Rate); var d = new float[n];
        int[] roots = { 45, 41, 48, 43, 45, 41, 38, 40 };
        int[] tune = { 0, 7, 12, 15, 12, 7, 10, 7, 0, 7, 14, 12, 19, 15, 12, 7 };
        void Add(float at, float len, float f, float vol, float decay, bool pad)
        {
            int s = (int)(at * Rate), c = (int)(len * Rate);
            for (int i = 0; i < c; i++)
            {
                float t = i / (float)Rate, e = pad ? Mathf.Sin(Mathf.PI * i / c) : Mathf.Exp(-t * decay) * Mathf.Min(1, i / 60f);
                d[(s + i) % n] += (pad ? Sin(f, t) + .4f * Sin(f * 1.5f, t) : Tri(f, t)) * e * vol;
            }
        }
        for (int b = 0; b < 8; b++)
        {
            Add(b * 8 * beat, 8.5f * beat, Hz(roots[b]), .16f, 0, true);
            for (int i = 0; i < 8; i++)
                if ((b * 3 + i * 5) % 7 != 0) Add((b * 8 + i) * beat, 1.6f, Hz(roots[b] + 12 + tune[(b % 2 * 8 + i) % 16]), .15f, 3.2f, false);
        }
        var clip = AudioClip.Create("song", n, 1, Rate, false); clip.SetData(d, 0); return clip;
    }

    static float Hz(int m) => 440 * Mathf.Pow(2, (m - 69) / 12f);
    static void Lay(float[] d, float at, float len, System.Func<float, float, float> f) { int s = (int)(at * Rate), c = (int)(len * Rate); for (int i = 0; i < c; i++) d[(s + i) % d.Length] += f(i / (float)Rate, i / (float)c) * Mathf.Min(1, i / 40f); }
    static AudioClip Clip(float[] d) { for (int i = 0; i < d.Length; i++) d[i] = d[i] / (1 + Mathf.Abs(d[i])) * 1.3f; var c = AudioClip.Create("song", d.Length, 1, Rate, false); c.SetData(d, 0); return c; }

    /// The Noon King's theme: a driving bass, a brass call and a low choir. The drum layer has exactly the same length, so the two can run together.
    static AudioClip Battle(bool extra)
    {
        const float step = .19f; const int bars = 8, per = 16; var d = new float[(int)(step * bars * per * Rate)]; int[] roots = { 38, 38, 34, 36, 38, 38, 39, 33 }; int[] riff = { 0, 0, 12, 0, 0, 7, 0, 10, 0, 0, 12, 0, 13, 12, 7, 3 };
        (int at, int len, int note)[] call = { (0, 6, 62), (6, 2, 65), (8, 8, 69), (16, 6, 70), (22, 2, 69), (24, 8, 65), (32, 6, 65), (38, 2, 64), (40, 4, 62), (44, 4, 58), (48, 16, 60), (64, 6, 62), (70, 2, 65), (72, 8, 74), (80, 6, 72), (86, 2, 70), (88, 8, 69), (96, 8, 70), (104, 8, 67), (112, 16, 61) };
        for (int b = 0; b < bars; b++) for (int i = 0; i < per; i++)
        {
            float at = (b * per + i) * step;
            if (extra)
            {
                if (i is 0 or 3 or 6 or 10 or 11 or 14) Lay(d, at, .3f, (t, p) => Sin(Mathf.Lerp(120, 40, Mathf.Sqrt(p)), t) * (1 - p) * .7f); if (i is 4 or 12) Lay(d, at, .22f, (t, p) => (Noise() * .5f + Sin(190, t) * .3f) * (1 - p) * (1 - p)); if (i % 2 == 0) Lay(d, at, .05f, (t, p) => Noise() * .16f * (1 - p));
                float hi = Hz(roots[b] + 36 + riff[(i * 3) % 16]); if (i % 2 == 1) Lay(d, at, .3f, (t, p) => Tri(hi, t) * .1f * Mathf.Exp(-t * 9)); continue;
            }
            float f = Hz(roots[b] + riff[i]); Lay(d, at, step * 1.1f, (t, p) => (Tri(f, t) + Sq(f, t) * .22f) * .34f * (1 - p * .8f)); if (i is 0 or 8) Lay(d, at, .45f, (t, p) => Sin(Mathf.Lerp(110, 36, Mathf.Sqrt(p)), t) * (1 - p) * .8f);
            if (i == 0) foreach (int c in new[] { 12, 19, 24, 27 }) { float q = Hz(roots[b] + c); Lay(d, at, step * per * 1.02f, (t, p) => (Sin(q, t) + Sin(q * 1.006f, t) + Sin(q * 2, t) * .25f) * .055f * Mathf.Sin(p * Mathf.PI)); }
        }
        if (!extra) foreach (var (at, len, note) in call) { float f = Hz(note); Lay(d, at * step, len * step, (t, p) => { float v = 1 + .004f * Mathf.Sin(t * 34); return (Tri(f * v, t) + Sin(f * 2 * v, t) * .4f + Sq(f, t) * .12f) * .17f * Mathf.Min(1, t * 14) * Mathf.Min(1, (1 - p) * 5); }); }
        return Clip(d);
    }
    /// For memories and for the end: a music box, slow, with a warm pad under it.
    static AudioClip Lullaby()
    {
        const float beat = .5f; var d = new float[(int)(beat * 48 * Rate)]; int[] roots = { 53, 48, 50, 46, 53, 48, 46, 48 }; int[] tune = { 77, -1, 76, 72, -1, -1, 74, -1, 72, 69, -1, -1, 70, -1, 74, 72, -1, 69, 65, 67, -1, 67, -1, -1, 77, -1, 79, 81, -1, -1, 79, -1, 77, 74, -1, 72, 70, 72, 74, 72, -1, 69, 67, -1, 65, 65, -1, -1 };
        for (int b = 0; b < 8; b++) foreach (int c in new[] { 0, 7, 12, b is 2 ? 15 : 16 }) { float f = Hz(roots[b] + c); Lay(d, b * 6 * beat, 6.6f * beat, (t, p) => (Sin(f, t) + Sin(f * 1.004f, t) * .6f) * .07f * Mathf.Sin(p * Mathf.PI)); }
        for (int i = 0; i < 48; i++) if (tune[i] > 0) { float f = Hz(tune[i]); Lay(d, i * beat, 2.2f, (t, p) => (Sin(f, t) + Sin(f * 3.01f, t) * .22f * Mathf.Exp(-t * 6) + Sin(f * 2, t) * .3f) * .24f * Mathf.Exp(-t * 2.4f) * (1 - p)); }
        return Clip(d);
    }
}
