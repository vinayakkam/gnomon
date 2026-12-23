using System.Collections.Generic;
using UnityEngine;

/// Hand-posed moves laid over the walking in Body.cs: the King's sword work, and what people do in scenes.
public partial class Body
{
    // Each key: time, then chest forward, chest turn, right arm (forward, turn, out), right elbow, left arm (forward, out), left elbow, sword tilt, how far the hips drop, head.
    // Arms: 0 hangs down, -90 points ahead, -180 points up.
    static readonly Dictionary<string, float[][]> Moves = new()
    {
        ["guard"] = new[] { K(0, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        ["slash1"] = new[] { K(0, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0), K(.4f, -4, 66, -62, 24, 58, -46, -46, -20, -50, 62, .07f, -4), K(.5f, -6, 74, -66, 28, 62, -52, -50, -20, -50, 62, .08f, -4), K(.62f, 14, -34, -84, -20, 8, -6, 30, -34, -20, 88, .12f, 6), K(.76f, 12, -58, -74, -34, 0, -20, 40, -38, -20, 92, .11f, 4), K(1, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        ["slash2"] = new[] { K(0, 12, -58, -74, -34, 0, -20, 40, -38, -20, 92, .11f, 4), K(.4f, 6, -72, -80, -50, -6, -52, 20, -30, -30, 84, .09f, 0), K(.58f, 12, 30, -82, 20, 30, -6, -40, -24, -30, 88, .12f, 4), K(.75f, 8, 56, -70, 36, 56, -14, -50, -20, -40, 84, .09f, 2), K(1, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        ["slash3"] = new[] { K(0, 8, 56, -70, 36, 56, -14, -50, -20, -40, 84, .09f, 2), K(.42f, -20, 18, -186, 0, 12, -36, -170, 10, -40, 24, -.02f, -14), K(.52f, -22, 18, -190, 0, 12, -40, -174, 10, -44, 20, -.03f, -14), K(.62f, 36, 0, -56, 0, 2, -6, -50, 10, -10, 82, .22f, 18), K(.82f, 34, 0, -46, 0, 2, -8, -42, 10, -12, 84, .22f, 16), K(1, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        ["slam"] = new[] { K(0, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0), K(.3f, 18, 0, -30, 0, 20, -60, -30, -20, -60, 30, .2f, 10), K(.55f, -26, 0, -196, 0, 8, -20, -196, -8, -20, 6, -.05f, -20), K(.66f, -28, 0, -200, 0, 8, -24, -200, -8, -24, 2, -.05f, -20), K(.74f, 48, 0, -52, 0, 0, -4, -52, 0, -4, 86, .34f, 22), K(.9f, 46, 0, -48, 0, 0, -6, -48, 0, -6, 88, .34f, 20), K(1, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        ["cast"] = new[] { K(0, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0), K(.25f, -14, -20, -20, 0, 34, -20, -172, -12, -14, 50, -.02f, -22), K(.8f, -16, -24, -24, 0, 38, -20, -178, -12, -10, 50, -.02f, -26), K(1, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        ["plant"] = new[] { K(0, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0), K(.1f, -10, 0, -130, 0, 0, -50, -130, 0, -50, 120, 0, -8), K(.16f, 14, 0, -62, -22, 0, -46, -62, 22, -46, 196, .1f, 4), K(.93f, 12, 0, -62, -22, 0, -46, -62, 22, -46, 196, .1f, -6), K(1, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        ["aim"] = new[] { K(0, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0), K(.6f, 16, 52, -54, 34, 26, -84, -86, 6, -8, 116, .17f, -10), K(1, 18, 56, -52, 36, 26, -90, -88, 6, -6, 118, .19f, -12) },
        ["thrust"] = new[] { K(0, 18, 56, -52, 36, 26, -90, -88, 6, -6, 118, .19f, -12), K(.16f, 32, -26, -96, -12, 4, -4, 34, -30, -20, 94, .16f, -18), K(.8f, 30, -28, -96, -12, 4, -4, 36, -30, -20, 94, .16f, -18), K(1, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        ["roar"] = new[] { K(0, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0), K(.2f, 32, 0, -30, 0, 10, -90, -30, -10, -90, 60, .16f, 24), K(.36f, -22, 0, -46, 0, 76, -26, -46, -76, -26, 40, .04f, -30), K(.85f, -24, 0, -50, 0, 80, -24, -50, -80, -24, 40, .04f, -32), K(1, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        ["stagger"] = new[] { K(0, -20, 10, 10, 0, 40, -10, 20, -44, -10, 50, .05f, -24), K(.09f, 40, 4, -40, 0, 12, -14, -26, -10, -20, 78, .4f, 34), K(.86f, 36, 4, -42, 0, 12, -14, -24, -10, -20, 78, .39f, 28), K(1, 4, 14, -22, 0, 16, -34, -14, -16, -30, 42, .02f, 0) },
        // Scenes.
        ["kneel"] = new[] { K(0, 34, 0, -44, 0, 6, -16, -30, -6, -40, 80, .4f, 26) },
        ["bowed"] = new[] { K(0, 24, 0, -34, 0, 8, -40, -34, -8, -40, 80, .4f, 16) },
        ["sit"] = new[] { K(0, 10, 0, -70, 0, 14, -50, -70, -14, -50, 0, .5f, -4) },
        ["sitting"] = new[] { K(0, 14, 0, -52, 0, 4, -46, -52, -4, -46, 0, .6f, -14) },
        ["reach"] = new[] { K(0, 10, 0, -14, 0, 8, -20, -14, -8, -20, 60, .06f, 6), K(.4f, 14, 0, -84, 0, -4, -16, -84, 4, -16, 60, .08f, 8), K(1, 14, 0, -84, 0, -4, -16, -84, 4, -16, 60, .08f, 8) },
        ["wave"] = new[] { K(0, 0, 0, 0, 0, 6, -10, 0, -6, -10, 0, 0, 0), K(.2f, -4, 0, -160, 0, 14, -20, 0, -6, -10, 0, 0, -8), K(.35f, -4, 0, -160, 0, 34, -30, 0, -6, -10, 0, 0, -8), K(.5f, -4, 0, -160, 0, 10, -20, 0, -6, -10, 0, 0, -8), K(.65f, -4, 0, -160, 0, 34, -30, 0, -6, -10, 0, 0, -8), K(.8f, -4, 0, -160, 0, 10, -20, 0, -6, -10, 0, 0, -8), K(1, 0, 0, 0, 0, 6, -10, 0, -6, -10, 0, 0, 0) },
        ["lookup"] = new[] { K(0, 0, 0, 0, 0, 6, -10, 0, -6, -10, 0, 0, 0), K(.4f, -10, 0, 8, 0, 9, -12, 8, -9, -12, 0, 0, -30), K(1, -10, 0, 8, 0, 9, -12, 8, -9, -12, 0, 0, -30) },
        ["forge"] = new[] { K(0, 18, -8, -50, 0, 6, -40, -46, -4, -50, 0, .07f, 12), K(.4f, -4, 12, -158, 0, 14, -60, -46, -4, -50, 0, .02f, 2), K(.5f, -6, 14, -164, 0, 14, -66, -46, -4, -50, 0, .02f, 2), K(.6f, 24, -10, -42, 0, 4, -30, -46, -4, -50, 0, .09f, 16), K(.72f, 20, -8, -54, 0, 5, -40, -46, -4, -50, 0, .08f, 13), K(1, 18, -8, -50, 0, 6, -40, -46, -4, -50, 0, .07f, 12) },
    };
    static float[] K(params float[] k) => k;

    string move; float moveAt, moveLen, moveIn; bool moveLoop; readonly float[] pose = new float[13], from = new float[13]; float mixed;
    /// Plays a move over so many seconds. A move with hold stays in its last pose until the next one.
    public void Act(string name, float seconds, bool hold = false, bool loop = false) { System.Array.Copy(pose, from, 13); moveIn = 0; move = name; moveAt = 0; moveLen = Mathf.Max(.01f, seconds); moveHold = hold; moveLoop = loop; }
    bool moveHold; public void Rest() => move = null; public string Move => move;

    /// Works out this frame's pose and how strongly it covers the walking. Returns that strength.
    float Posed(float dt)
    {
        if (move != null)
        {
            moveAt += dt; if (moveAt >= moveLen) { if (moveLoop) moveAt -= moveLen; else if (!moveHold && kind != "king") move = null; }
        }
        mixed = Mathf.MoveTowards(mixed, move != null ? 1 : 0, dt * 7); if (move == null) return Ease(mixed); moveIn = Mathf.Min(1, moveIn + dt * 9);
        var keys = Moves[move]; float t = Mathf.Clamp01(moveAt / moveLen); int i = 0; while (i < keys.Length - 1 && keys[i + 1][0] <= t) i++; var a = keys[i]; var b = keys[Mathf.Min(i + 1, keys.Length - 1)]; float f = b[0] > a[0] ? Ease((t - a[0]) / (b[0] - a[0])) : 0;
        for (int n = 1; n < 13; n++) pose[n] = Mathf.Lerp(from[n], Mathf.Lerp(a[n], b[n], f), Ease(moveIn)); return Ease(mixed);
    }
    void Mix(string n, float k, float x, float y = 0, float z = 0) { if (j.TryGetValue(n, out var t)) t.localRotation = Quaternion.Slerp(t.localRotation, Quaternion.Euler(x, y, z), k); }
    void Overlay(float k, float breathe)
    {
        if (k <= 0) return; var p = pose; Mix("chest", k, p[1] + breathe * 1.2f, p[2]); Mix("head", k, -p[1] * .6f + p[12], -p[2] * .7f); Mix("armR", k, p[3], p[4], p[5]); Mix("foreR", k, p[6]); Mix("armL", k, p[7], 0, p[8]); Mix("foreL", k, p[9]); Mix("sword", k, p[10]);
    }
}
