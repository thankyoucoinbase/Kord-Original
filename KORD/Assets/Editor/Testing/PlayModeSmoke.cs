#if UNITY_EDITOR
// Not in the shipped game. Offline Play mode smoke test for every scene in the build settings, run in batchmode:
//   Unity.exe -batchmode -projectPath KORD -executeMethod PlayModeSmoke.Run [-smokeSeconds 15] -logFile <log>
// (no -quit: the script exits the editor itself). It opens build scene 0, enters Play mode, stays in each build scene
// for -smokeSeconds of real time (loading the next one with SceneManager.LoadScene), and records every error,
// exception and assert, with counts and the first stack line, per scene. The report goes to
// ../Docs/Reports/PlayMode/smoke.md (relative to the project). The editor offline guard stays active, so no
// connection is made unless KORD_ALLOW_ONLINE=1 is set; do not set it. State survives the domain reload on entering
// Play mode through SessionState. Exit code: 0 when it ran to the end (errors or not), 1 when it could not run.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class PlayModeSmoke
{
	private const string KeyRunning = "Kord.PlayModeSmoke.Running";
	private const string KeySeconds = "Kord.PlayModeSmoke.Seconds";

	private sealed class Entry
	{
		public string Type;
		public string Message;
		public string Where;
		public int Count;
	}

	private static readonly List<string> scenes = new List<string>();
	private static readonly Dictionary<string, Dictionary<string, Entry>> found = new Dictionary<string, Dictionary<string, Entry>>();
	private static readonly Dictionary<string, int> warnings = new Dictionary<string, int>();
	private static readonly Dictionary<string, int> guardBlocks = new Dictionary<string, int>();
	private static readonly Dictionary<string, string> reached = new Dictionary<string, string>();
	private static string current = "(entering Play mode)";
	private static int index = -1;
	private static double sceneStart;
	private static double seconds;
	private static double playStart;

	static PlayModeSmoke()
	{
		if (!SessionState.GetBool(KeyRunning, false))
		{
			return;
		}
		seconds = SessionState.GetFloat(KeySeconds, 15f);
		Application.logMessageReceivedThreaded += OnLog;
		EditorApplication.update += Tick;
	}

	public static void Run()
	{
		string[] args = Environment.GetCommandLineArgs();
		int i = Array.IndexOf(args, "-smokeSeconds");
		float s = 15f;
		if (i >= 0 && i + 1 < args.Length)
		{
			float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out s);
		}
		if (EditorBuildSettings.scenes.Length == 0)
		{
			Debug.LogError("[PlayModeSmoke] no scenes in the build settings");
			EditorApplication.Exit(1);
			return;
		}
		if (Environment.GetEnvironmentVariable("KORD_ALLOW_ONLINE") == "1")
		{
			Debug.LogError("[PlayModeSmoke] KORD_ALLOW_ONLINE=1 is set; refusing to run online");
			EditorApplication.Exit(1);
			return;
		}
		EditorSceneManager.OpenScene(EditorBuildSettings.scenes[0].path, OpenSceneMode.Single);
		EditorUtility.audioMasterMute = true;
		SessionState.SetBool(KeyRunning, true);
		SessionState.SetFloat(KeySeconds, s);
		Debug.Log("[PlayModeSmoke] entering Play mode, " + s + " s per scene");
		EditorApplication.EnterPlaymode();
	}

	private static void Tick()
	{
		if (!EditorApplication.isPlaying)
		{
			return;
		}
		double now = EditorApplication.timeSinceStartup;
		if (index < 0)
		{
			foreach (EditorBuildSettingsScene s in EditorBuildSettings.scenes)
			{
				scenes.Add(Path.GetFileNameWithoutExtension(s.path));
			}
			playStart = now;
			index = 0;
			current = scenes[0];
			sceneStart = now;
			Debug.Log("[PlayModeSmoke] scene " + current);
			return;
		}
		if (now - sceneStart < seconds)
		{
			return;
		}
		reached[current] = SceneManager.GetActiveScene().name;
		index++;
		if (index >= scenes.Count)
		{
			Finish(now - playStart);
			return;
		}
		current = scenes[index];
		sceneStart = now;
		Debug.Log("[PlayModeSmoke] scene " + current);
		try
		{
			SceneManager.LoadScene(index);
		}
		catch (Exception e)
		{
			Record("Exception", "LoadScene failed: " + e.Message, e.StackTrace);
		}
	}

	private static void OnLog(string message, string stack, LogType type)
	{
		if (message.StartsWith("[PlayModeSmoke]"))
		{
			return;
		}
		string scene = current;
		if (message.Contains("[OfflineGuard]"))
		{
			lock (guardBlocks)
			{
				guardBlocks[scene] = (guardBlocks.TryGetValue(scene, out int g) ? g : 0) + 1;
			}
			return;
		}
		if (type == LogType.Warning)
		{
			lock (warnings)
			{
				warnings[scene] = (warnings.TryGetValue(scene, out int w) ? w : 0) + 1;
			}
			return;
		}
		if (type == LogType.Log)
		{
			return;
		}
		Record(type.ToString(), message, stack);
	}

	private static void Record(string type, string message, string stack)
	{
		string first = (message ?? "").Split('\n')[0].Trim();
		string where = (stack ?? "").Split('\n').Select(l => l.Trim()).FirstOrDefault(l => l.Length > 0 && !l.StartsWith("UnityEngine.Debug")) ?? "";
		lock (found)
		{
			if (!found.TryGetValue(current, out Dictionary<string, Entry> d))
			{
				d = new Dictionary<string, Entry>();
				found[current] = d;
			}
			string key = type + "|" + first + "|" + where;
			if (d.TryGetValue(key, out Entry e))
			{
				e.Count++;
			}
			else
			{
				d[key] = new Entry { Type = type, Message = first, Where = where, Count = 1 };
			}
		}
	}

	private static void Finish(double total)
	{
		EditorApplication.update -= Tick;
		Application.logMessageReceivedThreaded -= OnLog;
		SessionState.EraseBool(KeyRunning);
		var sb = new StringBuilder();
		sb.AppendLine("# Play mode smoke test (offline)");
		sb.AppendLine();
		sb.AppendLine("Generated by `KORD/Assets/Editor/Testing/PlayModeSmoke.cs` on " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") +
			", Unity " + Application.unityVersion + ", batchmode, " + seconds + " s per scene, " + Math.Round(total) + " s in Play mode.");
		sb.AppendLine("Re-run it to refresh this file; do not edit it by hand.");
		sb.AppendLine();
		sb.AppendLine("| Scene | Active scene at the end | Errors / exceptions (distinct) | Total | Warnings | Offline-guard blocks |");
		sb.AppendLine("|---|---|---|---|---|---|");
		foreach (string s in scenes)
		{
			found.TryGetValue(s, out Dictionary<string, Entry> d);
			int distinct = d?.Count ?? 0;
			int sum = d?.Values.Sum(e => e.Count) ?? 0;
			sb.AppendLine("| " + s + " | " + (reached.TryGetValue(s, out string r) ? r : "?") + " | " + distinct + " | " + sum + " | " +
				(warnings.TryGetValue(s, out int w) ? w : 0) + " | " + (guardBlocks.TryGetValue(s, out int g) ? g : 0) + " |");
		}
		foreach (string s in new[] { "(entering Play mode)" }.Concat(scenes))
		{
			if (!found.TryGetValue(s, out Dictionary<string, Entry> d) || d.Count == 0)
			{
				continue;
			}
			sb.AppendLine();
			sb.AppendLine("## " + s);
			sb.AppendLine();
			sb.AppendLine("| Type | Count | Message | First stack line |");
			sb.AppendLine("|---|---|---|---|");
			foreach (Entry e in d.Values.OrderByDescending(e => e.Count))
			{
				sb.AppendLine("| " + e.Type + " | " + e.Count + " | " + Cell(e.Message) + " | " + Cell(e.Where) + " |");
			}
		}
		string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "Docs", "Reports", "PlayMode"));
		Directory.CreateDirectory(dir);
		File.WriteAllText(Path.Combine(dir, "smoke.md"), sb.ToString().Replace("\r\n", "\n"), new UTF8Encoding(false));
		Debug.Log("[PlayModeSmoke] done; report " + Path.Combine(dir, "smoke.md"));
		EditorApplication.Exit(0);
	}

	private static string Cell(string s)
	{
		s = (s ?? "").Replace("|", "\\|").Replace("\r", "").Replace("\n", " ");
		return s.Length > 300 ? s.Substring(0, 300) + "…" : s;
	}
}
#endif
