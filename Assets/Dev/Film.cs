#if GNOMON_TEST
using System.Collections;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

/// Films every cutscene to its own video, at normal speed. Needs ffmpeg on the path. Test build only, started with -film.
public class Film : MonoBehaviour
{
    public static bool On; public string Dir; Process pen; BlockingCollection<byte[]> reel; Thread hand; RenderTexture rt; byte[] last; double next; float ended; int n, w, h; bool won;
    IEnumerator Start()
    {
        var end = new WaitForEndOfFrame(); while (true)
        {
            yield return end; var g = Game.I; if (!g) continue; bool scene = g.State is GameState.Scene or GameState.Choosing || g.State == GameState.Deciding && g.Filming; if (g.State == GameState.Scene && Time.timeScale > 1) Time.timeScale = 1;
            if (scene) { ended = Time.unscaledTime; won = false; } else if (g.State == GameState.Won && pen != null) won = true;
            if (scene && pen == null) Open(); if (pen != null && !scene && Time.unscaledTime - ended > (won ? 5 : .15f)) Close(); if (pen == null) continue;
            ScreenCapture.CaptureScreenshotIntoRenderTexture(rt); var to = reel; AsyncGPUReadback.Request(rt, 0, TextureFormat.RGBA32, r => { if (r.hasError || to == null || to.IsAddingCompleted) return; last = r.GetData<byte>().ToArray(); });
            // Thirty pictures a second, whatever the game manages.
            for (int i = 0; next <= Time.unscaledTimeAsDouble && i < 30; i++) { next += 1 / 30.0; if (last != null && reel.Count < 240) reel.Add(last); }
        }
    }
    void Open()
    {
        w = Screen.width / 2 * 2; h = Screen.height / 2 * 2; if (rt) Destroy(rt); rt = new RenderTexture(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32); last = null; next = Time.unscaledTimeAsDouble; reel = new();
        var name = $"{++n:00}-{Game.SceneName}.mp4"; pen = Process.Start(new ProcessStartInfo("ffmpeg", $"-hide_banner -loglevel error -y -f rawvideo -pix_fmt rgba -s {Screen.width}x{Screen.height} -r 30 -i - -vf crop={w}:{h} -c:v libx264 -preset veryfast -crf 19 -pix_fmt yuv420p -movflags +faststart \"{Path.Combine(Dir, name)}\"") { UseShellExecute = false, RedirectStandardInput = true, CreateNoWindow = true });
        var p = pen; var q = reel; hand = new Thread(() => { try { var s = p.StandardInput.BaseStream; foreach (var f in q.GetConsumingEnumerable()) s.Write(f, 0, f.Length); s.Close(); } catch (IOException) { } }) { IsBackground = false }; hand.Start();
    }
    void Close() { reel.CompleteAdding(); reel = null; pen = null; }
    void OnApplicationQuit() { if (pen != null) { var p = pen; Close(); hand.Join(8000); p.WaitForExit(8000); } }
}
#endif
