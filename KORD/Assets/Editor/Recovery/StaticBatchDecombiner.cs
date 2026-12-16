#if UNITY_EDITOR
// Not in the shipped game. Undoes Unity's build-time static batching in place, for scenes lit by Unity's own
// lightmapper (LightingData asset, no Bakery).
//
// In the build every static-batched renderer points at a shared "Combined Mesh (root: scene) N" whose vertices are in
// world space, and m_StaticBatchInfo selects the renderer's submesh range. For each batched renderer this writes one
// mesh holding just its submeshes, in the renderer's local space, assigns it to the same MeshFilter (and MeshCollider
// that used the combined mesh) and clears m_StaticBatchInfo. GameObjects, colliders and LODGroups stay as they are.
// Identical results (instances of one prop) are saved once and shared.
//
// Lightmap UVs: static batching bakes each lightmapped renderer's lightmapST into the combined UV2, while LightingData
// (and the shipped renderer) keep the lightmapST, so it is taken back out of UV2 and LightingData applies it once.
// Verified on Kord: with this, before/after renders of the decombined scenes are pixel-identical; keeping UV2 for the
// two renderers whose lightmap rectangle covers the whole unit square shifted their lightmap. A renderer whose UV2
// falls outside its lightmap rectangle is logged as a warning (it would not have been batched that way).
//
// LightingData also keeps one uvMesh per lightmapped renderer, attached at load as the renderer's enlightenVertexStream.
// Pointing at the combined mesh it overrides the decombined mesh's vertex data on the GPU, so those entries are
// cleared (text edit; LightingDataAsset hides the field from SerializedObject).
//
// Menu: Tools/Recovery/Decombine Static Batches (Open Scenes)
// Batchmode: Unity.exe -batchmode -projectPath KORD -executeMethod StaticBatchDecombiner.RunAll
//            [-decombineScene <name>] -quit
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public static class StaticBatchDecombiner
{
    const string OutRoot = "Assets/Meshes/Decombined";

    [MenuItem("Tools/Recovery/Decombine Static Batches (Open Scenes)")]
    static void Menu()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            var scene = SceneManager.GetSceneAt(i);
            if (scene.isLoaded)
                Debug.Log(Decombine(scene));
        }
    }

    public static void RunAll()
    {
        var args = System.Environment.GetCommandLineArgs();
        int ai = System.Array.IndexOf(args, "-decombineScene");
        string only = ai >= 0 && ai + 1 < args.Length ? args[ai + 1] : null;
        foreach (var path in EditorBuildSettings.scenes.Select(s => s.path)
                     .Where(p => only == null || Path.GetFileNameWithoutExtension(p) == only))
        {
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            Debug.Log("DECOMBINE " + Decombine(scene));
        }
    }

    public static string Decombine(Scene scene)
    {
        var renderers = scene.GetRootGameObjects()
            .SelectMany(g => g.GetComponentsInChildren<MeshRenderer>(true))
            .Where(r => r.isPartOfStaticBatch && r.TryGetComponent<MeshFilter>(out var f) && f.sharedMesh != null)
            .ToList();
        if (renderers.Count == 0)
            return $"{scene.name}: no static-batched renderers";

        string dir = $"{OutRoot}/{scene.name}";
        Directory.CreateDirectory(dir);
        var byHash = new Dictionary<string, Mesh>();
        var combined = new HashSet<Mesh>();
        int written = 0, shared = 0, unbaked = 0, kept = 0;

        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var r in renderers)
            {
                var filter = r.GetComponent<MeshFilter>();
                var source = filter.sharedMesh;
                combined.Add(source);
                var so = new SerializedObject(r);
                int first = so.FindProperty("m_StaticBatchInfo.firstSubMesh").intValue;
                int count = so.FindProperty("m_StaticBatchInfo.subMeshCount").intValue;

                bool lightmapped = r.lightmapIndex >= 0 && r.lightmapIndex < 0xFFFE;
                Vector4 st = lightmapped ? r.lightmapScaleOffset : new Vector4(1f, 1f, 0f, 0f);
                var mesh = Extract(source, first, count, r.transform.localToWorldMatrix, st, lightmapped, out string uvNote);
                if (uvNote.StartsWith("unbaked")) unbaked++; else if (lightmapped) kept++;
                Debug.Log($"DECOMBINE   {r.name}: submeshes {first}+{count}, lightmap {r.lightmapIndex} st {st}: {uvNote}");

                string hash = Hash(mesh);
                if (byHash.TryGetValue(hash, out var existing))
                {
                    Object.DestroyImmediate(mesh);
                    mesh = existing;
                    shared++;
                }
                else
                {
                    mesh.name = $"{Sanitize(r.name)}_{written}";
                    AssetDatabase.CreateAsset(mesh, $"{dir}/{mesh.name}.asset");
                    byHash[hash] = mesh;
                    written++;
                }

                Undo.RecordObject(filter, "Decombine");
                filter.sharedMesh = mesh;
                so.FindProperty("m_StaticBatchInfo.firstSubMesh").intValue = 0;
                so.FindProperty("m_StaticBatchInfo.subMeshCount").intValue = 0;
                var root = so.FindProperty("m_StaticBatchRoot");
                if (root != null)
                    root.objectReferenceValue = null;
                so.ApplyModifiedPropertiesWithoutUndo();
                foreach (var collider in r.GetComponents<MeshCollider>())
                    if (collider.sharedMesh == source)
                        collider.sharedMesh = mesh;
                PrefabUtility.RecordPrefabInstancePropertyModifications(filter);
                PrefabUtility.RecordPrefabInstancePropertyModifications(r);
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        int cleared = ClearCombinedUvMeshes(scene, combined);
        return $"{scene.name}: {renderers.Count} renderers decombined from {combined.Count} combined meshes; " +
               $"{written} meshes written to {dir}, {shared} share an identical mesh; lightmap UV2 unbaked {unbaked}, " +
               $"kept {kept}; {cleared} LightingData uvMesh streams cleared";
    }

    public static int ClearCombinedUvMeshes(Scene scene, ICollection<Mesh> combined)
    {
        if (SceneManager.GetActiveScene() != scene)
            SceneManager.SetActiveScene(scene);
        var data = Lightmapping.lightingDataAsset;
        string path = data != null ? AssetDatabase.GetAssetPath(data) : null;
        if (string.IsNullOrEmpty(path) || !File.ReadAllText(path).StartsWith("%YAML"))
            return 0;
        var combinedPaths = new HashSet<string>(combined.Select(AssetDatabase.GetAssetPath));
        int cleared = 0;
        string text = System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(path),
            @"uvMesh: \{fileID: -?\d+, guid: ([0-9a-f]{32}), type: \d+\}", match =>
            {
                if (!combinedPaths.Contains(AssetDatabase.GUIDToAssetPath(match.Groups[1].Value)))
                    return match.Value;
                cleared++;
                return "uvMesh: {fileID: 0}";
            });
        if (cleared > 0)
        {
            File.WriteAllText(path, text);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        return cleared;
    }

    static Mesh Extract(Mesh source, int first, int count, Matrix4x4 localToWorld, Vector4 st, bool lightmapped,
                        out string uvNote)
    {
        var worldToLocal = localToWorld.inverse;
        var normalMatrix = localToWorld.transpose; // inverse-transpose of worldToLocal
        float handedness = localToWorld.determinant < 0f ? -1f : 1f;

        var remap = new Dictionary<int, int>();
        var order = new List<int>();
        var subIndices = new List<int[]>();
        var topologies = new List<MeshTopology>();
        for (int s = first; s < first + count; s++)
        {
            var idx = source.GetIndices(s);
            for (int i = 0; i < idx.Length; i++)
            {
                if (!remap.TryGetValue(idx[i], out int n))
                {
                    n = order.Count;
                    remap[idx[i]] = n;
                    order.Add(idx[i]);
                }
                idx[i] = n;
            }
            subIndices.Add(idx);
            topologies.Add(source.GetTopology(s));
        }

        var mesh = new Mesh { indexFormat = order.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
        var srcV = source.vertices;
        mesh.SetVertices(order.Select(i => worldToLocal.MultiplyPoint3x4(srcV[i])).ToList());
        if (source.HasVertexAttribute(VertexAttribute.Normal))
        {
            var n = source.normals;
            mesh.SetNormals(order.Select(i => normalMatrix.MultiplyVector(n[i]).normalized).ToList());
        }
        if (source.HasVertexAttribute(VertexAttribute.Tangent))
        {
            var t = source.tangents;
            mesh.SetTangents(order.Select(i =>
            {
                var v = worldToLocal.MultiplyVector(new Vector3(t[i].x, t[i].y, t[i].z)).normalized;
                return new Vector4(v.x, v.y, v.z, t[i].w * handedness);
            }).ToList());
        }
        if (source.HasVertexAttribute(VertexAttribute.Color))
        {
            var c = source.colors32;
            mesh.SetColors(order.Select(i => c[i]).ToList());
        }
        uvNote = lightmapped ? "no UV2" : "not lightmapped";
        for (int ch = 0; ch < 8; ch++)
        {
            var attr = VertexAttribute.TexCoord0 + ch;
            if (!source.HasVertexAttribute(attr))
                continue;
            int dim = source.GetVertexAttributeDimension(attr);
            var uv = new List<Vector4>();
            source.GetUVs(ch, uv);
            var outUv = order.Select(i => uv[i]).ToList();
            if (ch == 1 && lightmapped && outUv.Count > 0)
            {
                Vector2 min = new Vector2(outUv.Min(u => u.x), outUv.Min(u => u.y));
                Vector2 max = new Vector2(outUv.Max(u => u.x), outUv.Max(u => u.y));
                const float eps = 1e-3f;
                bool insideRect = min.x >= st.z - eps && max.x <= st.z + st.x + eps &&
                                  min.y >= st.w - eps && max.y <= st.w + st.y + eps;
                bool baked = true;
                if (!insideRect)
                    Debug.LogWarning($"DECOMBINE UV2 outside the lightmap rectangle {st}: {min}..{max}");
                if (baked)
                    for (int i = 0; i < outUv.Count; i++)
                    {
                        var u = outUv[i];
                        outUv[i] = new Vector4((u.x - st.z) / st.x, (u.y - st.w) / st.y, u.z, u.w);
                    }
                uvNote = $"unbaked (UV2 {min.x:F4},{min.y:F4}..{max.x:F4},{max.y:F4}; inside st rect {insideRect})";
            }
            if (dim == 2) mesh.SetUVs(ch, outUv.Select(u => new Vector2(u.x, u.y)).ToList());
            else if (dim == 3) mesh.SetUVs(ch, outUv.Select(u => new Vector3(u.x, u.y, u.z)).ToList());
            else mesh.SetUVs(ch, outUv);
        }
        // Static batching reverses the winding of mirrored renderers (negative determinant) so the world-space batch
        // faces outward; in local space Unity mirrors again at draw time, so undo that flip.
        if (handedness < 0f)
            for (int s = 0; s < subIndices.Count; s++)
                if (topologies[s] == MeshTopology.Triangles)
                    ReverseTriangles(subIndices[s]);
        mesh.subMeshCount = subIndices.Count;
        for (int s = 0; s < subIndices.Count; s++)
            mesh.SetIndices(subIndices[s], topologies[s], s, false);
        mesh.RecalculateBounds();
        return mesh;
    }

    public static void ReverseTriangles(int[] idx)
    {
        for (int i = 0; i + 2 < idx.Length; i += 3)
            (idx[i + 1], idx[i + 2]) = (idx[i + 2], idx[i + 1]);
    }

    // Identical-after-decombine check, quantized so instances whose transforms round differently still match.
    static string Hash(Mesh m)
    {
        var sb = new StringBuilder();
        void Q(float f) => sb.Append(Mathf.RoundToInt(f * 10000f)).Append(',');
        foreach (var v in m.vertices) { Q(v.x); Q(v.y); Q(v.z); }
        sb.Append('|');
        foreach (var v in m.normals) { Q(v.x); Q(v.y); Q(v.z); }
        sb.Append('|');
        for (int ch = 0; ch < 8; ch++)
        {
            var uv = new List<Vector4>();
            m.GetUVs(ch, uv);
            foreach (var u in uv) { Q(u.x); Q(u.y); }
            sb.Append('|');
        }
        for (int s = 0; s < m.subMeshCount; s++)
            sb.Append(string.Join(",", m.GetIndices(s))).Append('|');
        using (var sha = System.Security.Cryptography.SHA1.Create())
            return System.Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString())));
    }

    static string Sanitize(string name)
    {
        var sb = new StringBuilder();
        foreach (char c in name)
            sb.Append(char.IsLetterOrDigit(c) && c < 128 ? c : '_');
        return sb.Length > 0 ? sb.ToString().Trim('_') : "mesh";
    }
}
#endif
