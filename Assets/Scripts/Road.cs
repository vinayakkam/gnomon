using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// The evening road: every colour the sun leaves behind when it goes, let down in one column.
public class Rainbow : MonoBehaviour
{
    static readonly Color[] Bands = { new(1, .2f, .22f), new(1, .5f, .12f), new(1, .85f, .2f), new(.3f, .95f, .4f), new(.2f, .8f, 1), new(.35f, .4f, 1), new(.8f, .35f, 1) };
    static readonly Material[] mats = new Material[7]; float age, life, wide; Lamp lamp;
    public static void Open(Vector3 at, float life, float wide)
    {
        var g = new GameObject("Evening road"); g.transform.position = at; var o = g.AddComponent<Rainbow>(); o.life = life; o.wide = wide;
        for (int c = 0; c < 7; c++)
        {
            // Two ribbons of each colour, climbing round each other.
            var s = new Shape(); for (int k = 0; k < 2; k++) for (int i = 0; i < 34; i++) { Vector3 P(int n, float w) { float a = c * .4488f + k * Mathf.PI + n * .16f + w; float r = 1 + .12f * Mathf.Sin(n * .7f + c); return new(Mathf.Cos(a) * r, n * 1.7f, Mathf.Sin(a) * r); } s.Face(P(i, 0), P(i, .3f), P(i + 1, .3f), P(i + 1, 0)).Face(P(i, .3f), P(i, 0), P(i + 1, 0), P(i + 1, .3f)); }
            if (!mats[c]) mats[c] = Art.Surf("white", Bands[c], 1, 0, 8, 0, 1.5f); s.Put("Band", mats[c], g.transform, false);
        }
        o.lamp = new Lamp { Pos = at + Vector3.up * 1.5f, Col = Color.white * 3, Range = 14, Flicker = .1f }; World.I.Lamps.Add(o.lamp); g.transform.localScale = Vector3.zero;
    }
    void Update()
    {
        age += Time.deltaTime; if (age > life) { Destroy(gameObject); return; } float k = Mathf.Min(Mathf.SmoothStep(0, 1, age / .22f), Mathf.SmoothStep(0, 1, (life - age) / .35f)); transform.localScale = new(wide * k, 1, wide * k); transform.Rotate(0, 260 * Time.deltaTime, 0); lamp.Col = Bands[(int)(age * 9) % 7] * 1.5f * k + Color.white * k; float a = Random.value * 6.28f; Fx.Bit(transform.position + new Vector3(Mathf.Cos(a) * wide, .2f, Mathf.Sin(a) * wide), Bands[Random.Range(0, 7)], 2, .08f);
    }
    void OnDestroy() { if (World.I) World.I.Lamps.Remove(lamp); }
}
public partial class Game
{
    float roadAt; bool bare;
    /// Near enemies it falls on them. Otherwise it asks where you are going.
    public void OpenRoad()
    {
        if (Time.time < roadAt) { Hud.Float(P.transform.position + Vector3.up * 2.2f, $"THE ROAD RESTS  {Mathf.CeilToInt(roadAt - Time.time)}", Palette.Plaster); return; }
        Enemy near = null; float best = 13; foreach (var e in Enemies) if (e) { float d = (e.transform.position - P.transform.position).magnitude; if (d < best) { best = d; near = e; } } if (near) { roadAt = Time.time + 30; StartCoroutine(Skyfall(near)); return; } if (Boss || Guard) return;
        var to = new List<(string name, string info, Vector2 at)> { ("THE VILLAGE", "Bram, bread, and a well.", World.Village + new Vector2(0, -3)), ("THE QUARRY", "Where the deep folk listen.", World.Quarry), ("THE QUEEN'S GARDEN", "It smells of rain.", World.Garden), ("THE MILL", "Mind the sails.", World.Mill) }; to.Add(World.Risen ? ("THE CASTLE", "Home.", World.Yard) : ("THE STAR TOWER", "The highest place there is.", World.Tower));
        var rows = new (string, string)[to.Count + 1]; for (int i = 0; i < to.Count; i++) rows[i] = (to[i].name, to[i].info); rows[^1] = ("Stay here", ""); Ask("THE EVENING ROAD", "Where does it go?", rows, false, i => { Set(GameState.Playing); if (i < to.Count) { roadAt = Time.time + 12; Scene(Ride(to[i].at)); } });
    }
    IEnumerator Skyfall(Enemy near)
    {
        var at = near.transform.position; P.Figure.Act("hail", 1.2f); P.Figure.Armed = 1.4f; Sfx.Play("charge"); var ring = Runes(at + Vector3.up * .08f, 4.2f, Palette.GoldLight, 90); for (float t = 0; t < .7f; t += Time.deltaTime) { if (near) { at = Vector3.MoveTowards(at, near.transform.position, 5 * Time.deltaTime); ring.transform.position = at + Vector3.up * .08f; } yield return null; }
        Rainbow.Open(at, 1.7f, 2.6f); Sfx.Play("hour"); Sfx.Play("slam"); Fx.Shake = 1; for (int i = 0; i < 5; i++) { if (State == GameState.Playing) P.Smite(at, 4.2f, .95f); Storm.Ring(at, 4.6f, Palette.GoldLight); for (float t = 0; t < .28f; t += Time.deltaTime) yield return null; } Destroy(ring, 3);
    }
    IEnumerator Ride(Vector2 to)
    {
        P.TakeLamp(); var me = P.Figure; var at = P.transform.position; var back = Quaternion.Euler(0, Yaw, 0) * Vector3.back; me.Act("hail", 1, true); me.Armed = 3; Shot(at + back * 5 + Vector3.up * 1.2f, at + Vector3.up * 2.4f, at + back * 6.4f + Vector3.up * 1, at + Vector3.up * 5, 2.4f); var a = Runes(at + Vector3.up * .08f, 2.4f, Palette.GoldLight, 120); Sfx.Play("charge"); yield return Pause(.8f); Rainbow.Open(at, 1.8f, 1.5f); Sfx.Play("hour"); Fx.Shake = .8f; StartCoroutine(Rise_(me, 9, .9f)); yield return Pause(.75f); Hud.I.Fade();
        me.Lift = 0; var land = World.Free(to); P.transform.position = land; P.Look(-back); World.I.Height(land.x, land.z); Rainbow.Open(land, 1.4f, 1.5f); var b = Runes(land + Vector3.up * .08f, 2.4f, Palette.GoldLight, 60); Shot(land + back * 6.4f + Vector3.up * 1.6f, land + Vector3.up * 2.6f, land + back * 5 + Vector3.up * 1.6f, land + Vector3.up * 1.4f, 1.6f); me.Act("slam", .8f); Storm.Ring(land, 6, Palette.GoldLight); Fx.Burst(land + Vector3.up * .2f, 40, 6, Palette.Gold, Palette.Rose, Palette.ShadeLight); Fx.Shake = .8f; Sfx.Play("slam"); yield return Pause(1.3f); Destroy(a); Destroy(b, 6); me.Rest(); look = land + Vector3.up; Cut(); Set(GameState.Playing);
    }
}
