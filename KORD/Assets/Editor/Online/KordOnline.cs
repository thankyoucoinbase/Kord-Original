// Not in the shipped game: the online test for Kord's own relay (Server/, Tools/Deploy).
//
// KordOnline.Test enters Play mode in the first build scene for -onlineSeconds (default 40) and exits; with
// KORD_ALLOW_ONLINE=1 set before Unity starts, the game connects to the relay.
//   Unity.exe -batchmode -nographics -projectPath KORD -executeMethod KordOnline.Test [-onlineSeconds 40]
//     [-onlineScene "kids party"] [-onlineRole grab|grabsolo|watch] [-onlineServer 127.0.0.1:7777] -logFile <log>
// -onlineScene picks a build scene by name; -onlineRole runs KordSyncProbe (voice and toy check, two clients);
// -onlineServer uses that relay instead of the address VersionCheck reads (Realtime's own inspector field).
using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class KordOnline
{
	private const string KeyQuitAt = "KordOnline.QuitAt";
	private const string KeyRole = "KordOnline.Role";
	private const string KeyServer = "KordOnline.Server";

	// Entering Play mode reloads the domain; the deadline survives in SessionState and the tick is re-hooked here.
	static KordOnline()
	{
		if (SessionState.GetFloat(KeyQuitAt, 0f) > 0f)
		{
			EditorUtility.audioMasterMute = true;
			EditorApplication.update += Tick;
			if (SessionState.GetString(KeyServer, "").Length > 0)
			{
				SceneManager.sceneLoaded += UseServer;
			}
			string role = SessionState.GetString(KeyRole, "");
			if (role.Length > 0)
			{
				KordSyncProbe.Begin(role);
			}
		}
	}

	private static void UseServer(Scene scene, LoadSceneMode mode)
	{
		string server = SessionState.GetString(KeyServer, "");
		foreach (var realtime in UnityEngine.Object.FindObjectsOfType<Svyaz.Realtime>(true))
		{
			realtime.server = server;
		}
	}

	public static void Test()
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, "-onlineSeconds");
		double seconds = i >= 0 && i + 1 < args.Length ? double.Parse(args[i + 1]) : 40.0;
		Debug.Log("[KordOnline] KORD_ALLOW_ONLINE=" + Environment.GetEnvironmentVariable("KORD_ALLOW_ONLINE"));
		string scene = Arg(args, "-onlineScene");
		string path = scene == null
			? EditorBuildSettings.scenes[0].path
			: EditorBuildSettings.scenes.Select(s => s.path).First(p => System.IO.Path.GetFileNameWithoutExtension(p) == scene);
		SessionState.SetString(KeyRole, Arg(args, "-onlineRole") ?? "");
		SessionState.SetString(KeyServer, Arg(args, "-onlineServer") ?? "");
		EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
		EditorUtility.audioMasterMute = true;
		SessionState.SetFloat(KeyQuitAt, (float)(EditorApplication.timeSinceStartup + seconds));
		EditorApplication.update += Tick;
		EditorApplication.EnterPlaymode();
	}

	private static string Arg(string[] args, string name)
	{
		int i = Array.IndexOf(args, name);
		return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
	}

	private static void Tick()
	{
		if (EditorApplication.timeSinceStartup < SessionState.GetFloat(KeyQuitAt, 0f))
		{
			KordSyncProbe.Tick();
			return;
		}
		EditorApplication.update -= Tick;
		SessionState.EraseFloat(KeyQuitAt);
		SessionState.EraseString(KeyRole);
		SessionState.EraseString(KeyServer);
		// Networked players show up as avatar components; count them per type so a two-client run can be checked.
		var avatars = UnityEngine.Object.FindObjectsOfType<MonoBehaviour>()
			.Where(b => b != null && b.GetType().Name.IndexOf("Avatar", StringComparison.OrdinalIgnoreCase) >= 0)
			.GroupBy(b => b.GetType().FullName)
			.Select(g => g.Key + "=" + g.Count());
		Debug.Log("[KordOnline] avatars: " + string.Join(", ", avatars));
		Debug.Log("[KordOnline] done");
		EditorApplication.Exit(0);
	}
}
