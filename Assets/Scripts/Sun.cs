using UnityEngine;

/// The falling sun. Its position is the clock, the lighting and the player's weapon at the same time.
public class Sun : MonoBehaviour
{
    public const float DayLength = 1000;
    public float Day = .08f;                    // 0 = sunrise, 1 = sunset
    public float Elevation { get; private set; }
    public Vector3 ShadowDir { get; private set; }
    /// Held: the King has stopped the sky. Gloom: he has drawn the light into himself. Night: only after the story ends.
    public bool Held; public float Gloom, Night; float gloom, night;
    Light key; float shown;

    static readonly Gradient light = Ramp((0, 0xFF9A5C), (.15f, 0xFFC98F), (.35f, 0xFFEBCB), (.6f, 0xFFF1DA), (.8f, 0xFFC27A), (.92f, 0xFF7F42), (1, 0xC8402E));
    static readonly Gradient sky = Ramp((0, 0x6C7FA8), (.2f, 0x7E9CC4), (.5f, 0x86AAD2), (.8f, 0x7C8AB2), (1, 0x3E3F66));
    static readonly Gradient haze = Ramp((0, 0xE0B79A), (.2f, 0xC9CFD2), (.5f, 0xBFD0DC), (.8f, 0xDDBE9E), (.93f, 0xD88A66), (1, 0x5C4660));

    static Gradient Ramp(params (float t, int c)[] k)
    {
        var g = new Gradient(); var keys = new GradientColorKey[k.Length];
        for (int i = 0; i < k.Length; i++) keys[i] = new(new Color32((byte)(k[i].c >> 16), (byte)(k[i].c >> 8), (byte)k[i].c, 255), k[i].t);
        g.SetKeys(keys, new[] { new GradientAlphaKey(1, 0) }); return g;
    }

    void Awake()
    {
        key = gameObject.AddComponent<Light>(); key.type = LightType.Directional; key.shadows = LightShadows.Soft;
        key.shadowBias = .3f; key.shadowNormalBias = .3f; shown = Day; Apply();
    }
    void Update()
    {
        if (Game.I.State == GameState.Playing && !Held) Day = Mathf.Min(1, Day + Time.deltaTime / DayLength);
        shown = Mathf.MoveTowards(shown, Day, Mathf.Max(.02f, Mathf.Abs(shown - Day) * 2) * Time.unscaledDeltaTime); gloom = Mathf.MoveTowards(gloom, Gloom, Time.unscaledDeltaTime * .8f); night = Mathf.MoveTowards(night, Night, Time.unscaledDeltaTime * .25f); Apply();
    }
    /// Jumps straight to the wanted light, for a cut between two scenes.
    public void Snap() { shown = Day; gloom = Gloom; night = Night; Apply(); }
    void Apply()
    {
        Elevation = 11 + 57 * Mathf.Sin(Mathf.PI * Mathf.Clamp01(shown * .96f + .02f));
        float a = Mathf.PI * (1 - shown), e = Elevation * Mathf.Deg2Rad;
        ShadowDir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a) * .8f + .12f).normalized;
        transform.rotation = Quaternion.LookRotation(ShadowDir * Mathf.Cos(e) + Vector3.down * Mathf.Sin(e));
        var c = Color.Lerp(Color.Lerp(light.Evaluate(shown), new Color(1, .42f, .2f), gloom), new Color(.42f, .55f, .95f), night); key.color = c; key.intensity = Mathf.Lerp(1.55f, 2, Mathf.InverseLerp(11, 45, Elevation)) * (1 - gloom * .8f) * (1 - night * .55f);
        float dim = (1 - gloom * .72f) * (1 - night * .6f); Color s = Color.Lerp(sky.Evaluate(shown).linear, new Color(.2f, .28f, .6f), night) * dim, h = Color.Lerp(Color.Lerp(haze.Evaluate(shown).linear, new Color(.5f, .13f, .07f), gloom), new Color(.12f, .16f, .34f), night) * dim; float up = Mathf.Lerp(.95f, 1, Mathf.InverseLerp(11, 50, Elevation));
        Shader.SetGlobalVector("_AmbSky", s * up); Shader.SetGlobalVector("_AmbGround", Color.Lerp(s * .28f, Palette.Soil.linear * .4f * dim, .55f)); h.a = World.Grand ? .00085f : World.Risen ? .0088f : .0125f; Shader.SetGlobalVector("_FogCol", h); Shader.SetGlobalVector("_SunGlow", c.linear * .55f * dim); Shader.SetGlobalFloat("_Night", night);
    }
}
