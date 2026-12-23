using System.Collections.Generic;
using UnityEngine;

/// Flying pixels, floating text, camera shake and hit-stop.
public class Fx : MonoBehaviour
{
    class P { public Transform t; public Vector3 v; public float life; public Renderer r; }
    static Fx me; readonly List<P> live = new(); readonly Stack<P> spare = new();
    readonly Dictionary<Color, Material> mats = new();
    public static float Shake; static float stop; static Mesh bit;
    public static bool Stopped => stop > 0;

    void Awake() { me = this; Shake = stop = 0; }
    public static void Stop(float s) => stop = Mathf.Max(stop, s);

    public static void Bit(Vector3 at, Color c, float speed = 3, float size = .07f)
    {
        if (!me || me.live.Count > 260) return;
        P p;
        if (me.spare.Count > 0) p = me.spare.Pop();
        else
        {
            var g = new GameObject("Bit"); g.transform.SetParent(me.transform); g.AddComponent<MeshFilter>().sharedMesh = bit ? bit : bit = new Shape().Mid(Vector3.zero, Vector3.one).Mesh();
            p = new P { t = g.transform, r = g.AddComponent<MeshRenderer>() }; p.r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        if (!me.mats.TryGetValue(c, out var m)) me.mats[c] = m = Art.Surf("white", c, 1, 0, 8, 0, 1.2f); p.r.sharedMaterial = m; p.t.gameObject.SetActive(true); p.t.position = at; p.t.localScale = Vector3.one * size * Random.Range(.6f, 1.3f); p.t.rotation = Random.rotation;
        p.v = Random.insideUnitSphere * speed + Vector3.up * speed * .8f; p.life = Random.Range(.35f, .7f); me.live.Add(p);
    }
    public static void Burst(Vector3 at, int n, float speed, params Color[] c) { for (int i = 0; i < n; i++) Bit(at, c[i % c.Length], speed); }

    void Update()
    {
        stop -= Time.unscaledDeltaTime; Shake = Mathf.MoveTowards(Shake, 0, Time.unscaledDeltaTime * 1.6f);
        for (int i = live.Count - 1; i >= 0; i--)
        {
            var p = live[i]; p.life -= Time.deltaTime; p.v.y -= 9 * Time.deltaTime; var q = p.t.position + p.v * Time.deltaTime;
            if (q.y < .05f && p.v.y < 0) { q.y = .05f; p.v = new(p.v.x * .5f, -p.v.y * .35f, p.v.z * .5f); }
            p.t.position = q;
            if (p.life <= 0) { p.t.gameObject.SetActive(false); spare.Push(p); live.RemoveAt(i); }
        }
    }
}
