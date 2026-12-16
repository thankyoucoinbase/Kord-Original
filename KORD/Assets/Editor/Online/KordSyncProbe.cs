// Not in the shipped game: the two-client voice and toy check run by KordOnline.Test (-onlineRole grab|watch).
//
// Both clients log, every two seconds, the people in the room, the first toy (holder, owner, position) and the
// voices: "[Probe] ..." lines. Once two players are in the room, the "grab" client
//   - plays a 440 Hz test tone through its own voice component (bd.lt, the path the microphone feeds; KORD_TEST_TONE=1
//     keeps the microphone closed), and
//   - grabs the first toy with the game's own test input (dq.TestInput, right grip), holds it while walking its
//     player 2 m along x, then lets go.
// "grabsolo" does the same without waiting for a second player (late-join check). The "watch" client only logs. Compare the logs: the watcher should see the grabber as holder, the toy moving and
// resting where the grabber left it, and decoded voice (write position growing, level above -100 dB).
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class KordSyncProbe
{
	private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	private static string role;
	private static double nextLog;
	private static double pairedAt = -1;
	private static double aloneAt = -1;
	private static double lastFeed = -1;
	private static double tonePhase;
	private static Action<float> feed;
	private static int step;
	private static double stepAt;
	private static cs toy;
	private static Vector3 playerStart;

	public static void Begin(string whichRole)
	{
		role = whichRole;
		Debug.Log("[Probe] role " + role);
	}

	/// <summary>Called from KordOnline's editor tick while in Play mode.</summary>
	public static void Tick()
	{
		if (role == null || !EditorApplication.isPlaying)
		{
			return;
		}
		double now = EditorApplication.timeSinceStartup;
		int people = UnityEngine.Object.FindObjectsOfType<Svyaz.RealtimeAvatar>().Length;
		if (people >= 2 && pairedAt < 0)
		{
			pairedAt = now;
			Debug.Log("[Probe] two players in the room");
		}
		if (people >= 1 && aloneAt < 0)
		{
			aloneAt = now;
		}
		// "grab" waits for the second player; "grabsolo" grabs alone, so a later joiner must get the toy's state from
		// the room snapshot.
		bool go = role == "grab" ? pairedAt >= 0 && now - pairedAt > 4 : role == "grabsolo" && aloneAt >= 0 && now - aloneAt > 4;
		if (go)
		{
			FeedTone(now);
			Grab(now);
		}
		if (now >= nextLog)
		{
			nextLog = now + 2;
			Log(people);
		}
	}

	private static void FeedTone(double now)
	{
		if (feed == null)
		{
			var local = UnityEngine.Object.FindObjectsOfType<bd>().FirstOrDefault(v => v.mh());
			if (local == null)
			{
				return;
			}
			feed = (Action<float>)Delegate.CreateDelegate(typeof(Action<float>), local, typeof(bd).GetMethod("lt", Any));
			lastFeed = now;
			Debug.Log("[Probe] tone on " + local.name);
			return;
		}
		int samples = Mathf.Min((int)((now - lastFeed) * 16000), 16000);
		lastFeed += samples / 16000.0;
		for (int i = 0; i < samples; i++)
		{
			tonePhase += 2 * Math.PI * 440 / 16000;
			feed((float)(0.3 * Math.Sin(tonePhase)));
		}
	}

	private static void Grab(double now)
	{
		ev player = ev.jpx();
		if (player == null || cs.all.Count == 0)
		{
			return;
		}
		toy = toy ?? cs.all[0];
		switch (step)
		{
			case 0:
				// Teleport the player (ev.bqk, the game's teleport) so its right hand is at the toy (the toy may be another player's, so it is not moved);
				// the grip press below then grabs it the game's way.
				player.bqk(player.transform.position + toy.transform.position - player.rightHandFollower.position);
				dq.TestInput[1] = 0f;
				step = 1;
				stepAt = now;
				Debug.Log("[Probe] right hand moved to toy " + toy.name + " at " + V(toy.transform.position));
				break;
			case 1:
				if (now - stepAt > 0.5)
				{
					Debug.Log("[Probe] hand to toy " + Vector3.Distance(player.rightHandFollower.position, toy.transform.position).ToString("0.00") + " m");
					dq.TestInput[1] = 1f;
					step = 2;
					stepAt = now;
					playerStart = player.transform.position;
					Debug.Log("[Probe] grip pressed; holder " + Holder(toy));
				}
				break;
			case 2:
				// Walk the player (and so the hand and the held toy) 2 m along x over 4 s.
				player.transform.position = playerStart + Vector3.right * (float)Math.Min((now - stepAt) / 2.0, 2.0);
				if (now - stepAt > 6)
				{
					dq.TestInput[1] = 0f;
					step = 3;
					Debug.Log("[Probe] grip released at " + V(toy.transform.position));
				}
				break;
		}
	}

	private static void Log(int people)
	{
		var realtime = UnityEngine.Object.FindObjectsOfType<bd>().Select(v => v.md()).FirstOrDefault(r => r != null);
		string me = realtime != null && realtime.hl() ? "#" + realtime.hs() : "offline";
		string toyText = "no toys";
		if (cs.all.Count > 0)
		{
			cs t = toy ?? cs.all[0];
			var view = t.GetComponent<bk>();
			toyText = t.name + " holder " + Holder(t) + " owner " + (view != null ? view.nn().ToString() : "?") + " at " + V(t.transform.position);
		}
		var voices = UnityEngine.Object.FindObjectsOfType<bd>().Select(v =>
		{
			if (v.mh())
			{
				return "local(level " + v.ll().ToString("0.00") + ")";
			}
			long written = (long)typeof(bd).GetField("byh", Any).GetValue(v);
			float[] levels = (float[])typeof(bd).GetField("byg", Any).GetValue(v);
			return "remote(written " + written + ", loudest " + levels.Max().ToString("0") + " dB)";
		});
		Debug.Log("[Probe] me " + me + ", people " + people + "; toy " + toyText + "; voices " + string.Join(" ", voices));
	}

	private static int Holder(cs t)
	{
		var model = t.mq();
		return model != null ? model.bax() : -1;
	}

	private static string V(Vector3 v)
	{
		return v.x.ToString("0.00") + "," + v.y.ToString("0.00") + "," + v.z.ToString("0.00");
	}
}
