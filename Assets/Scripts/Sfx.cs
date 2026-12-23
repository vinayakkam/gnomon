using System.Collections.Generic;
using UnityEngine;

/// Sound effects and music, synthesised when the game starts.
public class Sfx : MonoBehaviour
{
    public static float Music = .6f, Effects = .8f;
    static Sfx me;
    const int Rate = 22050;
    readonly Dictionary<string, AudioClip> clips = new();
    readonly List<AudioSource> pool = new();
    AudioSource music, bed;
    int next;

    void Awake()
    {
        me = this;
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
        music = gameObject.AddComponent<AudioSource>(); music.loop = true; music.clip = Song(); music.Play();
        bed = gameObject.AddComponent<AudioSource>(); bed.loop = true; float brown = 0;
        bed.clip = Make(5, (t, p) => { brown = Mathf.Clamp(brown * .98f + Noise() * .06f, -1, 1); return brown * .5f * Mathf.Min(1, Mathf.Min(p, 1 - p) * 12); });
        bed.Play();
    }

    void Update()
    {
        bool quiet = Game.I && Game.I.State == GameState.Paused;
        music.volume = Music * (quiet ? .2f : .4f); bed.volume = Music * .5f;
    }

    public static void Play(string name, float vol = 1, float vary = .08f)
    {
        if (!me) return;
        var s = me.pool[me.next++ % me.pool.Count];
        s.clip = me.clips[name]; s.volume = vol * Effects; s.pitch = 1 + Random.Range(-vary, vary); s.Play();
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
        float Hz(int m) => 440 * Mathf.Pow(2, (m - 69) / 12f);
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
}
