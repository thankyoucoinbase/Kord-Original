#if UNITY_EDITOR
// Not in the shipped game. One batchmode pass for the visuals restore: decombine the static-batched scenes, then
// render every scene. Unity.exe -batchmode -projectPath KORD -executeMethod VisualsPass.Run -quit
using UnityEditor.SceneManagement;
using UnityEngine;

public static class VisualsPass
{
    static readonly string[] Batched = { "Assets/Scenes/kids party.unity", "Assets/Scenes/monument.unity" };

    public static void Run()
    {
        // -decombineScene <name> limits the decombine to one scene; -renderScene <name> limits the renders.
        var args = System.Environment.GetCommandLineArgs();
        int ai = System.Array.IndexOf(args, "-decombineScene");
        foreach (var path in Batched)
        {
            if (ai >= 0 && System.IO.Path.GetFileNameWithoutExtension(path) != args[ai + 1])
                continue;
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            Debug.Log("DECOMBINE " + StaticBatchDecombiner.Decombine(scene));
        }
        SceneRender.Run();
    }
}
#endif
