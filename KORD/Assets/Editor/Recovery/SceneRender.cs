#if UNITY_EDITOR
// Not in the shipped game. Batchmode render and lighting report for every scene in the build settings (built-in
// render pipeline, Unity lightmapper). For each scene it logs renderers with a missing or unsupported shader, the
// lightmaps and lightmapped renderers LightingData applied, and static-batch leftovers, then renders fixed views with a
// plain camera to Docs/Reports/Visuals/renders/<scene>_<view>.png. Camera poses are written to renders/poses on the first run
// and reused, so before/after renders line up. Each view is saved as rendered (<view>_raw) and through the scene's
// ColorGrade component (<view>), the full-screen grade the game applies in OnRenderImage, with the component's own
// serialized settings (Play-mode overrides from scripts are not applied). Other runtime-built visuals are not shown.
// Unity.exe -batchmode -projectPath KORD -executeMethod SceneRender.Run [-renderScene <name>] -quit
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SceneRender
{
    static string S(Vector3 v) => System.FormattableString.Invariant($"{v.x:R},{v.y:R},{v.z:R}");
    static Vector3 V(string s) { var p = s.Split(',').Select(x => float.Parse(x, System.Globalization.CultureInfo.InvariantCulture)).ToArray(); return new Vector3(p[0], p[1], p[2]); }

    public static void Run()
    {
        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "Docs", "Reports", "Visuals", "renders"));
        Directory.CreateDirectory(outDir);
        var args = System.Environment.GetCommandLineArgs();
        int ai = System.Array.IndexOf(args, "-renderScene");
        var scenes = EditorBuildSettings.scenes.Select(s => s.path)
            .Where(s => ai < 0 || Path.GetFileNameWithoutExtension(s) == args[ai + 1]).ToArray();
        foreach (var path in scenes)
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            var renderers = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .Where(r => r.enabled && !(r is ParticleSystemRenderer)).ToArray();
            bool Broken(Material m) => m == null || m.shader == null || !m.shader.isSupported ||
                                       m.shader.name == "Hidden/InternalErrorShader";
            int broken = renderers.Count(r => r.sharedMaterials.Any(Broken));
            int batched = renderers.OfType<MeshRenderer>().Count(r => r.isPartOfStaticBatch);
            var lms = LightmapSettings.lightmaps;
            Debug.Log($"RENDER {scene.name}: {renderers.Length} renderers, {broken} with a missing/unsupported shader " +
                      $"or material, static-batched {batched}, lightmaps {lms.Length} " +
                      $"({string.Join(", ", lms.Select(l => l.lightmapColor == null ? "null" : $"{l.lightmapColor.name} {l.lightmapColor.format} {l.lightmapColor.width}"))}), " +
                      $"lightmapped renderers {renderers.Count(r => r.lightmapIndex >= 0 && r.lightmapIndex < 0xFFFE)}, " +
                      $"lightmap mode {LightmapSettings.lightmapsMode}, light probes {(LightmapSettings.lightProbes != null ? LightmapSettings.lightProbes.count : 0)}, " +
                      $"skybox {(RenderSettings.skybox != null ? RenderSettings.skybox.shader.name : "none")}, " +
                      $"ambient {RenderSettings.ambientMode}, reflection {RenderSettings.defaultReflectionMode} x{RenderSettings.reflectionIntensity}");
            foreach (var r in renderers.Where(r => r.sharedMaterials.Any(Broken)).Take(20))
                Debug.Log($"RENDER   broken: {GetPath(r.transform)} [{string.Join(", ", r.sharedMaterials.Select(m => m == null ? "null" : m.name + ":" + (m.shader != null ? m.shader.name : "null")))}]");
            foreach (var g in renderers.SelectMany(r => r.sharedMaterials).Where(m => m != null && m.shader != null)
                         .GroupBy(m => m.shader.name).OrderByDescending(g => g.Count()).Take(25))
                Debug.Log($"RENDER   shader {g.Key}: {g.Count()} material slots");

            var level = renderers.Where(r => r.bounds.size.magnitude < 300f).ToArray();
            if (level.Length == 0) level = renderers;
            var bounds = new Bounds(Vector3.zero, Vector3.one);
            if (level.Length > 0)
            {
                var c = level.Select(r => r.bounds.center).ToArray();
                var median = new Vector3(c.Select(v => v.x).OrderBy(x => x).ElementAt(c.Length / 2),
                    c.Select(v => v.y).OrderBy(y => y).ElementAt(c.Length / 2),
                    c.Select(v => v.z).OrderBy(z => z).ElementAt(c.Length / 2));
                bounds = new Bounds(median, Vector3.one);
                foreach (var r in level.Where(r => (r.bounds.center - median).magnitude < 150f))
                    bounds.Encapsulate(r.bounds);
            }

            var go = new GameObject("RenderCam");
            var cam = go.AddComponent<Camera>();
            cam.farClipPlane = 2000f;
            cam.nearClipPlane = 0.05f;
            cam.fieldOfView = 70f;
            cam.clearFlags = CameraClearFlags.Skybox;
            var views = new (string, Vector3, Vector3)[]
            {
                ("overview", bounds.center + new Vector3(-0.45f * bounds.size.x, 0.4f * bounds.size.y + 4f, -0.45f * bounds.size.z), bounds.center),
                ("inside", bounds.center + new Vector3(0f, 1.6f, 0f), bounds.center + new Vector3(10f, 1.6f, 10f)),
            };
            var spawn = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Where(t => t.name.ToLowerInvariant().Contains("spawn")).OrderBy(t => t.name).FirstOrDefault();
            if (spawn != null)
                views = views.Append(("spawn", spawn.position + Vector3.up * 1.6f, spawn.position + Vector3.up * 1.6f + Flat(spawn.forward) * 10f)).ToArray();

            string posePath = Path.Combine(outDir, "poses", scene.name + ".txt");
            if (File.Exists(posePath))
                views = File.ReadAllLines(posePath).Where(l => l.Contains('|')).Select(l => l.Split('|')).Select(p => (p[0], V(p[1]), V(p[2]))).ToArray();
            else
            {
                Directory.CreateDirectory(Path.GetDirectoryName(posePath));
                File.WriteAllLines(posePath, views.Select(v => $"{v.Item1}|{S(v.Item2)}|{S(v.Item3)}"));
            }

            var grade = Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                .FirstOrDefault(m => m != null && m.enabled && m.GetType().Name == "ColorGrade");
            Material gradeMat = grade != null ? GradeMaterial(grade) : null;
            Debug.Log($"RENDER   color grade: {(gradeMat != null ? GetPath(grade.transform) : "none")}");
            foreach (var (name, pos, target) in views)
            {
                go.transform.position = pos;
                go.transform.LookAt(target);
                var rt = new RenderTexture(1600, 900, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                cam.targetTexture = rt;
                for (int i = 0; i < 2; i++)
                    cam.Render(); // the first render after load can come out unlit
                cam.targetTexture = null;
                Save(rt, Path.Combine(outDir, $"{scene.name}_{name}{(gradeMat != null ? "_raw" : "")}.png"));
                if (gradeMat != null)
                {
                    var graded = new RenderTexture(rt.width, rt.height, 0, RenderTextureFormat.ARGB32);
                    Graphics.Blit(rt, graded, gradeMat);
                    Save(graded, Path.Combine(outDir, $"{scene.name}_{name}.png"));
                    Object.DestroyImmediate(graded);
                }
                Object.DestroyImmediate(rt);
            }
            Object.DestroyImmediate(go);
        }
    }

    static void Save(RenderTexture rt, string path)
    {
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        RenderTexture.active = null;
        Object.DestroyImmediate(tex);
    }

    // Same uniforms ColorGrade.OnRenderImage sets outside Play mode.
    static Material GradeMaterial(MonoBehaviour grade)
    {
        var so = new SerializedObject(grade);
        var shader = so.FindProperty("shader")?.objectReferenceValue as Shader ?? Shader.Find("Hidden/Gorilla/Color Grade");
        if (shader == null)
            return null;
        var m = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        m.SetFloat("_Exposure", so.FindProperty("exposure").floatValue);
        m.SetFloat("_Contrast", so.FindProperty("contrast").floatValue);
        m.SetFloat("_Saturation", so.FindProperty("saturation").floatValue);
        m.SetColor("_Tint", so.FindProperty("tint").colorValue);
        m.SetColor("_Shadows", so.FindProperty("shadows").colorValue);
        m.SetColor("_Highlights", so.FindProperty("highlights").colorValue);
        return m;
    }

    static Vector3 Flat(Vector3 f) { f.y = 0f; return f.sqrMagnitude < 1e-6f ? Vector3.forward : f.normalized; }

    static string GetPath(Transform t) => t.parent == null ? t.name : GetPath(t.parent) + "/" + t.name;
}
#endif
