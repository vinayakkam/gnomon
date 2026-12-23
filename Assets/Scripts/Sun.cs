using UnityEngine;

/// The falling sun. Its position is the clock, the lighting and the player's weapon at the same time.
public class Sun : MonoBehaviour
{
    public const float DayLength = 540;
    public float Day = .08f;                    // 0 = sunrise, 1 = sunset
    public float Elevation { get; private set; }
    public Vector3 ShadowDir { get; private set; }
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
        if (Game.I.State == GameState.Playing) Day = Mathf.Min(1, Day + Time.deltaTime / DayLength);
        shown = Mathf.MoveTowards(shown, Day, Mathf.Max(.02f, Mathf.Abs(shown - Day) * 2) * Time.unscaledDeltaTime); Apply();
    }
    void Apply()
    {
        Elevation = 11 + 57 * Mathf.Sin(Mathf.PI * Mathf.Clamp01(shown * .96f + .02f));
        float a = Mathf.PI * (1 - shown), e = Elevation * Mathf.Deg2Rad;
        ShadowDir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a) * .8f + .12f).normalized;
        transform.rotation = Quaternion.LookRotation(ShadowDir * Mathf.Cos(e) + Vector3.down * Mathf.Sin(e));
        var c = light.Evaluate(shown); key.color = c; key.intensity = Mathf.Lerp(1.15f, 1.9f, Mathf.InverseLerp(11, 45, Elevation));
        Color s = sky.Evaluate(shown).linear, h = haze.Evaluate(shown).linear; float up = Mathf.Lerp(.62f, .85f, Mathf.InverseLerp(11, 50, Elevation));
        Shader.SetGlobalVector("_AmbSky", s * up); Shader.SetGlobalVector("_AmbGround", Color.Lerp(s * .28f, Palette.Soil.linear * .4f, .55f)); h.a = .0125f; Shader.SetGlobalVector("_FogCol", h); Shader.SetGlobalVector("_SunGlow", c.linear * .55f);
    }
}
