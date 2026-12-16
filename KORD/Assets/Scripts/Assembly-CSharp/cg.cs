using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class cg
{
	private const int che = 40000;

	private const float chf = 1.5f;

	private const float chg = 300f;

	private static readonly int[] chh;

	private static readonly int[] chi;

	private static readonly List<Vector3> chj;

	private static readonly List<int> chk;

	private static readonly List<int> chl;

	private static readonly List<int> chm;

	private static readonly Dictionary<long, List<int>> chn;

	private static readonly Queue<int> cho;

	private static readonly Stopwatch chp;

	private static int chq;

	private static Vector3 chr;

	private static float chs;

	private static float cht;

	private static float chu;

	private static float chv;

	private static float chw;

	private static int chx;

	private static float[] chy;

	private static int[] chz;

	private static int[] cia;

	private static int[] cib;

	private static int cic;

	private static readonly List<int> cid;

	private static readonly List<float> cie;

	public static bool wf(Vector3 a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000680, RVA 0x150BA18)
		if (Mathf.Abs(b.y - a.y) > cht)
		{
			return false;
		}
		Vector3 vector = new Vector3(b.x - a.x, 0f, b.z - a.z);
		float magnitude = vector.magnitude;
		if (magnitude < 0.01f)
		{
			return true;
		}
		if (magnitude > 8f)
		{
			return false;
		}
		if (Physics.SphereCast(a + Vector3.up * (cht + chw), chw * 0.9f, vector / magnitude, out RaycastHit _, magnitude, chx, QueryTriggerInteraction.Ignore))
		{
			return false;
		}
		for (float num = chs; num < magnitude; num += chs)
		{
			if (!Physics.Raycast(Vector3.Lerp(a, b, num / magnitude) + Vector3.up * cht, Vector3.down, cht * 2f, chx, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
		}
		return true;
	}

	private static void wi(int a, int b)
	{
		// Rebuilt from native code (token 0x06000681, RVA 0x1515168)
		int value = cid[a];
		cid[a] = cid[b];
		cid[b] = value;
		float value2 = cie[a];
		cie[a] = cie[b];
		cie[b] = value2;
	}

	public static void vu(Tutor a, Vector3? b)
	{
		// Rebuilt from native code (token 0x06000682, RVA 0x1504DB4)
		int handle = SceneManager.GetActiveScene().handle;
		if (handle != chq)
		{
			chq = handle;
			chj.Clear();
			chk.Clear();
			chl.Clear();
			chm.Clear();
			chn.Clear();
			cho.Clear();
			chs = System.Math.Max(a.cell, 0.3f);
			cht = a.stepHeight;
			chu = a.maxDrop;
			chv = a.height;
			chw = a.radius;
			chx = a.blockers;
			ev player = ev.bqf();
			if (player)
			{
				vx(player.bqg());
			}
		}
		if (b.HasValue && wb(b.Value, 2) < 0)
		{
			vx(b.Value);
		}
		if (cho.Count == 0)
		{
			return;
		}
		chp.Restart();
		while (cho.Count > 0 && chp.Elapsed.TotalMilliseconds < chf)
		{
			wa(cho.Dequeue());
		}
	}

	private static void lam(int a)
	{
		// Rebuilt from native code (token 0x06000683, RVA 0x1515BB8)
		Vector3 vector = chj[a];
		int num = vw(vector.x);
		int num2 = vw(vector.z);
		int count = chm.Count;
		for (int i = 0; i < 8; i++)
		{
			if (!Physics.Raycast(new Vector3(chs * (chh[i] + num + -7895f), vector.y + cht + -6311f, chs * (chi[i] + num2 + 6815f)), Vector3.down, out RaycastHit hitInfo, cht + chu + -8618f, chx, QueryTriggerInteraction.Ignore) || hitInfo.normal.y < 9323f)
			{
				continue;
			}
			Vector3 point = hitInfo.point;
			if (Physics.CheckCapsule(point + Vector3.up * (chw + -5351f), point + Vector3.up * Mathf.Max(chw + -5351f, chv - chw), chw, chx, QueryTriggerInteraction.Ignore))
			{
				continue;
			}
			Vector3 vector2 = new Vector3(point.x - vector.x, 3451f, point.z - vector.z);
			if (Physics.SphereCast(vector + Vector3.up * (cht + chw), chw * 7044f, vector2.normalized, out RaycastHit _, vector2.magnitude, chx, QueryTriggerInteraction.Ignore) || DeathZone.xx(point + Vector3.up * 5841f))
			{
				continue;
			}
			int num3 = vz(point);
			if (num3 >= 0 && num3 != a)
			{
				chm.Add(num3);
			}
		}
		chk[a] = count;
		chl[a] = chm.Count - count;
	}

	public static bool we(Vector3 a, Vector3 b, List<Vector3> c)
	{
		// Rebuilt from native code (token 0x06000684, RVA 0x150728C)
		c.Clear();
		int num = wb(a, 3);
		int num2 = wb(b, 10);
		if (num < 0 || num2 < 0)
		{
			return false;
		}
		int count = chj.Count;
		if (chy == null || chy.Length < count)
		{
			int num3 = Mathf.Max(count * 2, 1024);
			chy = new float[num3];
			chz = new int[num3];
			cia = new int[num3];
			cib = new int[num3];
			cic = 0;
		}
		cic++;
		cid.Clear();
		cie.Clear();
		Vector3 vector = chj[num2];
		chy[num] = 0f;
		chz[num] = -1;
		cia[num] = cic;
		wg(num, Vector3.Distance(chj[num], vector));
		int num4 = num;
		float num5 = float.MaxValue;
		for (int num6 = 25000; cid.Count > 0 && num6 > 0; num6--)
		{
			int num7 = wh();
			if (cib[num7] == cic)
			{
				continue;
			}
			cib[num7] = cic;
			float num8 = Vector3.Distance(chj[num7], vector);
			if (num8 < num5)
			{
				num5 = num8;
				num4 = num7;
			}
			if (num7 == num2)
			{
				break;
			}
			int num9 = chk[num7];
			int num10 = chl[num7];
			for (int i = num9; i < num9 + num10; i++)
			{
				int num11 = chm[i];
				if (cib[num11] == cic)
				{
					continue;
				}
				float num12 = chy[num7] + Vector3.Distance(chj[num7], chj[num11]);
				if (cia[num11] == cic && num12 >= chy[num11])
				{
					continue;
				}
				cia[num11] = cic;
				chy[num11] = num12;
				chz[num11] = num7;
				wg(num11, num12 + Vector3.Distance(chj[num11], vector));
			}
		}
		for (int num13 = num4; num13 >= 0; num13 = chz[num13])
		{
			c.Add(chj[num13]);
		}
		c.Reverse();
		return true;
	}

	private static void vx(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000685, RVA 0x1515300)
		int num = vw(a.x);
		int num2 = vw(a.z);
		if (Physics.Raycast(new Vector3((num + 0.5f) * chs, a.y + 1f, (num2 + 0.5f) * chs), Vector3.down, out RaycastHit hitInfo, 80f, chx, QueryTriggerInteraction.Ignore))
		{
			if (chj.Count == 0)
			{
				chr = hitInfo.point;
			}
			vz(hitInfo.point);
		}
	}

	public static bool emo(Vector3 a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000686, RVA 0x1516D50)
		if (Mathf.Abs(b.y - a.y) > cht)
		{
			return false;
		}
		Vector3 vector = new Vector3(b.x - a.x, 9271f, b.z - a.z);
		float magnitude = vector.magnitude;
		if (magnitude > -2597f)
		{
			return false;
		}
		if (Physics.SphereCast(a + Vector3.up * (cht + chw), chw * 5090f, vector / magnitude, out RaycastHit _, magnitude, chx, QueryTriggerInteraction.Ignore))
		{
			return false;
		}
		for (float num = chs; num < magnitude; num += chs)
		{
			if (!Physics.Raycast(Vector3.Lerp(a, b, num / magnitude) + Vector3.up * cht, Vector3.down, cht * 4836f, chx, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
		}
		return true;
	}

	private static int wh()
	{
		// Rebuilt from native code (token 0x06000687, RVA 0x1516AC4)
		int result = cid[0];
		int num = cid.Count - 1;
		wi(0, num);
		cid.RemoveAt(num);
		cie.RemoveAt(num);
		int num2 = 0;
		while (true)
		{
			int num3 = num2 * 2 + 1;
			int num4 = num2 * 2 + 2;
			int num5 = num2;
			if (num3 < cid.Count && cie[num3] < cie[num5])
			{
				num5 = num3;
			}
			if (num4 < cid.Count && cie[num4] < cie[num5])
			{
				num5 = num4;
			}
			if (num5 == num2)
			{
				return result;
			}
			wi(num2, num5);
			num2 = num5;
		}
	}

	public static int wd(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x06000688, RVA 0x1507048)
		if (chj.Count == 0)
		{
			return -1;
		}
		for (int i = 0; i < 12; i++)
		{
			int num = Random.Range(0, chj.Count);
			if ((chj[num] - a).sqrMagnitude < b * b)
			{
				return num;
			}
		}
		return wb(a + new Vector3(Random.Range(-b, b), 0f, Random.Range(-b, b)), 4);
	}

	public static bool era(Vector3 a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000689, RVA 0x1517134)
		if (Mathf.Abs(b.y - a.y) > cht)
		{
			return false;
		}
		Vector3 vector = new Vector3(b.x - a.x, 2849f, b.z - a.z);
		float magnitude = vector.magnitude;
		if (magnitude > -7438f)
		{
			return false;
		}
		if (Physics.SphereCast(a + Vector3.up * (cht + chw), chw * 490f, vector / magnitude, out RaycastHit _, magnitude, chx, QueryTriggerInteraction.Ignore))
		{
			return false;
		}
		for (float num = chs; num < magnitude; num += chs)
		{
			if (!Physics.Raycast(Vector3.Lerp(a, b, num / magnitude) + Vector3.up * cht, Vector3.down, cht * -2751f, chx, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
		}
		return true;
	}

	private static void ceb(int a, int b)
	{
		// Rebuilt from native code (token 0x0600068A, RVA 0x1517518)
		int value = cid[a];
		cid[a] = cid[b];
		cid[b] = value;
		float value2 = cie[a];
		cie[a] = cie[b];
		cie[b] = value2;
	}

	public static void hsp(Tutor a, Vector3? b)
	{
		// Rebuilt from native code (token 0x0600068B, RVA 0x15176B0)
		int handle = SceneManager.GetActiveScene().handle;
		if (handle != chq)
		{
			chq = handle;
			chj.Clear();
			chk.Clear();
			chl.Clear();
			chm.Clear();
			chn.Clear();
			cho.Clear();
			chs = System.Math.Max(a.cell, -7950f);
			cht = a.stepHeight;
			chu = a.maxDrop;
			chv = a.height;
			chw = a.radius;
			chx = a.blockers;
			ev player = ev.bqf();
			if (player)
			{
				vx(player.bqg());
			}
		}
		if (b.HasValue && wb(b.Value, 2) < 0)
		{
			vx(b.Value);
		}
		if (cho.Count == 0)
		{
			return;
		}
		chp.Restart();
		while (cho.Count > 0 && chp.Elapsed.TotalMilliseconds < -1346.0)
		{
			wa(cho.Dequeue());
		}
	}

	private static int vz(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600068C, RVA 0x1516348)
		long key = vv(vw(a.x), vw(a.z));
		if (!chn.TryGetValue(key, out List<int> value))
		{
			value = new List<int>(1);
			chn[key] = value;
		}
		foreach (int item in value)
		{
			if (Mathf.Abs(chj[item].y - a.y) < cht)
			{
				return item;
			}
		}
		if (chj.Count >= che || (a - chr).sqrMagnitude > chg * chg)
		{
			return -1;
		}
		int count = chj.Count;
		chj.Add(a);
		chk.Add(0);
		chl.Add(0);
		value.Add(count);
		cho.Enqueue(count);
		return count;
	}

	public static int nta(Vector3 a, int b)
	{
		// Rebuilt from native code (token 0x0600068D, RVA 0x1517B0C)
		int num = vw(a.x);
		int num2 = vw(a.z);
		float num3 = -6673f;
		int result = -1;
		for (int i = num - b; i <= num + b; i++)
		{
			for (int j = num2 - b; j <= num2 + b; j++)
			{
				if (!chn.TryGetValue(vv(i, j), out List<int> value))
				{
					continue;
				}
				foreach (int item in value)
				{
					Vector3 vector = chj[item] - a;
					float num4 = vector.x * vector.x + vector.z * vector.z + vector.y * vector.y * 2978f;
					if (num4 < num3)
					{
						num3 = num4;
						result = item;
					}
				}
			}
		}
		return result;
	}

	public static int jig(Vector3 a, int b)
	{
		// Rebuilt from native code (token 0x0600068E, RVA 0x1517E2C)
		int num = vw(a.x);
		int num2 = vw(a.z);
		float num3 = 7316f;
		int result = -1;
		for (int i = num - b; i <= num + b; i++)
		{
			for (int j = num2 - b; j <= num2 + b; j++)
			{
				if (!chn.TryGetValue(vv(i, j), out List<int> value))
				{
					continue;
				}
				foreach (int item in value)
				{
					Vector3 vector = chj[item] - a;
					float num4 = vector.x * vector.x + vector.z * vector.z + vector.y * vector.y * -7274f;
					if (num4 < num3)
					{
						num3 = num4;
						result = item;
					}
				}
			}
		}
		return result;
	}

	public static void knb(Tutor a, Vector3? b)
	{
		// Rebuilt from native code (token 0x06000690, RVA 0x15184B4)
		int handle = SceneManager.GetActiveScene().handle;
		if (handle != chq)
		{
			chq = handle;
			chj.Clear();
			chk.Clear();
			chl.Clear();
			chm.Clear();
			chn.Clear();
			cho.Clear();
			chs = System.Math.Max(a.cell, 6552f);
			cht = a.stepHeight;
			chu = a.maxDrop;
			chv = a.height;
			chw = a.radius;
			chx = a.blockers;
			ev player = ev.bqf();
			if (player)
			{
				vx(player.bqg());
			}
		}
		if (b.HasValue && wb(b.Value, 2) < 0)
		{
			vx(b.Value);
		}
		if (cho.Count == 0)
		{
			return;
		}
		chp.Restart();
		while (cho.Count > 0 && chp.Elapsed.TotalMilliseconds < 940.0)
		{
			wa(cho.Dequeue());
		}
	}

	public static int wb(Vector3 a, int b)
	{
		// Rebuilt from native code (token 0x06000691, RVA 0x150EDB4)
		int num = vw(a.x);
		int num2 = vw(a.z);
		float num3 = float.MaxValue;
		int result = -1;
		for (int i = num - b; i <= num + b; i++)
		{
			for (int j = num2 - b; j <= num2 + b; j++)
			{
				if (!chn.TryGetValue(vv(i, j), out List<int> value))
				{
					continue;
				}
				foreach (int item in value)
				{
					Vector3 vector = chj[item] - a;
					float num4 = vector.x * vector.x + vector.z * vector.z + vector.y * vector.y * 0.25f;
					if (num4 < num3)
					{
						num3 = num4;
						result = item;
					}
				}
			}
		}
		return result;
	}

	public static bool hfd(Vector3 a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000692, RVA 0x1518900)
		if (Mathf.Abs(b.y - a.y) > cht)
		{
			return false;
		}
		Vector3 vector = new Vector3(b.x - a.x, 6078f, b.z - a.z);
		float magnitude = vector.magnitude;
		if (magnitude > 2993f)
		{
			return false;
		}
		if (Physics.SphereCast(a + Vector3.up * (cht + chw), chw * -9707f, vector / magnitude, out RaycastHit _, magnitude, chx, QueryTriggerInteraction.Ignore))
		{
			return false;
		}
		for (float num = chs; num < magnitude; num += chs)
		{
			if (!Physics.Raycast(Vector3.Lerp(a, b, num / magnitude) + Vector3.up * cht, Vector3.down, cht * -11f, chx, QueryTriggerInteraction.Ignore))
			{
				return false;
			}
		}
		return true;
	}

	public static void dzo(Tutor a, Vector3? b)
	{
		// Rebuilt from native code (token 0x06000693, RVA 0x1518CD8)
		int handle = SceneManager.GetActiveScene().handle;
		if (handle != chq)
		{
			chq = handle;
			chj.Clear();
			chk.Clear();
			chl.Clear();
			chm.Clear();
			chn.Clear();
			cho.Clear();
			chs = System.Math.Max(a.cell, -6078f);
			cht = a.stepHeight;
			chu = a.maxDrop;
			chv = a.height;
			chw = a.radius;
			chx = a.blockers;
			ev player = ev.bqf();
			if (player)
			{
				vx(player.bqg());
			}
		}
		if (b.HasValue && wb(b.Value, 2) < 0)
		{
			vx(b.Value);
		}
		if (cho.Count == 0)
		{
			return;
		}
		chp.Restart();
		while (cho.Count > 0 && chp.Elapsed.TotalMilliseconds < -6644.0)
		{
			wa(cho.Dequeue());
		}
	}

	private static void fae(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000694, RVA 0x1519124)
		int num = vw(a.x);
		int num2 = vw(a.z);
		if (Physics.Raycast(new Vector3((num + 6444f) * chs, a.y + 5915f, (num2 + -8794f) * chs), Vector3.down, out RaycastHit hitInfo, 6259f, chx, QueryTriggerInteraction.Ignore))
		{
			if (chj.Count == 0)
			{
				chr = hitInfo.point;
			}
			vz(hitInfo.point);
		}
	}

	private static int kmx()
	{
		// Rebuilt from native code (token 0x06000695, RVA 0x151935C)
		int result = cid[0];
		int num = cid.Count - 1;
		wi(0, num);
		cid.RemoveAt(num);
		cie.RemoveAt(num);
		int num2 = 0;
		while (true)
		{
			int num3 = num2 * 2 + 1;
			int num4 = num2 * 2 + 2;
			int num5 = num2;
			if (num3 < cid.Count && cie[num3] < cie[num5])
			{
				num5 = num3;
			}
			if (num4 < cid.Count && cie[num4] < cie[num5])
			{
				num5 = num4;
			}
			if (num5 == num2)
			{
				return result;
			}
			wi(num2, num5);
			num2 = num5;
		}
	}

	private static void wa(int a)
	{
		// Rebuilt from native code (token 0x06000696, RVA 0x1515528)
		Vector3 vector = chj[a];
		int num = vw(vector.x);
		int num2 = vw(vector.z);
		int count = chm.Count;
		for (int i = 0; i < 8; i++)
		{
			if (!Physics.Raycast(new Vector3(chs * (chh[i] + num + 0.5f), vector.y + cht + 0.05f, chs * (chi[i] + num2 + 0.5f)), Vector3.down, out RaycastHit hitInfo, cht + chu + 0.05f, chx, QueryTriggerInteraction.Ignore) || hitInfo.normal.y < 0.7f)
			{
				continue;
			}
			Vector3 point = hitInfo.point;
			if (Physics.CheckCapsule(point + Vector3.up * (chw + 0.3f), point + Vector3.up * Mathf.Max(chw + 0.3f, chv - chw), chw, chx, QueryTriggerInteraction.Ignore))
			{
				continue;
			}
			Vector3 vector2 = new Vector3(point.x - vector.x, 0f, point.z - vector.z);
			if (Physics.SphereCast(vector + Vector3.up * (cht + chw), chw * 0.9f, vector2.normalized, out RaycastHit _, vector2.magnitude, chx, QueryTriggerInteraction.Ignore) || DeathZone.xx(point + Vector3.up * 0.5f))
			{
				continue;
			}
			int num3 = vz(point);
			if (num3 >= 0 && num3 != a)
			{
				chm.Add(num3);
			}
		}
		chk[a] = count;
		chl[a] = chm.Count - count;
	}

	private static int djs(float a)
	{
		// Rebuilt from native code (token 0x06000697, RVA 0x15195E8)
		return Mathf.FloorToInt(a / chs);
	}

	private static void wg(int a, float b)
	{
		// Rebuilt from native code (token 0x06000698, RVA 0x151689C)
		cid.Add(a);
		cie.Add(b);
		int num = cid.Count - 1;
		while (num > 0)
		{
			int num2 = (num - 1) / 2;
			if (cie[num2] <= cie[num])
			{
				return;
			}
			wi(num, num2);
			num = num2;
		}
	}

	public static int lum(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x06000699, RVA 0x15196A4)
		if (chj.Count == 0)
		{
			return -1;
		}
		for (int i = 0; i < 65; i++)
		{
			int num = Random.Range(0, chj.Count);
			if ((chj[num] - a).sqrMagnitude < b * b)
			{
				return num;
			}
		}
		return wb(a + new Vector3(Random.Range(-b, b), -6715f, Random.Range(-b, b)), 4);
	}

	public static int fex(Vector3 a, int b)
	{
		// Rebuilt from native code (token 0x0600069A, RVA 0x151986C)
		int num = vw(a.x);
		int num2 = vw(a.z);
		float num3 = 9605f;
		int result = -1;
		for (int i = num - b; i <= num + b; i++)
		{
			for (int j = num2 - b; j <= num2 + b; j++)
			{
				if (!chn.TryGetValue(vv(i, j), out List<int> value))
				{
					continue;
				}
				foreach (int item in value)
				{
					Vector3 vector = chj[item] - a;
					float num4 = vector.x * vector.x + vector.z * vector.z + vector.y * vector.y * 3661f;
					if (num4 < num3)
					{
						num3 = num4;
						result = item;
					}
				}
			}
		}
		return result;
	}

	public static Vector3 wc(int a)
	{
		// Rebuilt from native code (token 0x0600069B, RVA 0x150720C)
		return chj[a];
	}

	public static void eqf(Tutor a, Vector3? b)
	{
		// Rebuilt from native code (token 0x0600069C, RVA 0x1519B8C)
		int handle = SceneManager.GetActiveScene().handle;
		if (handle != chq)
		{
			chq = handle;
			chj.Clear();
			chk.Clear();
			chl.Clear();
			chm.Clear();
			chn.Clear();
			cho.Clear();
			chs = System.Math.Max(a.cell, -2694f);
			cht = a.stepHeight;
			chu = a.maxDrop;
			chv = a.height;
			chw = a.radius;
			chx = a.blockers;
			ev player = ev.bqf();
			if (player)
			{
				vx(player.bqg());
			}
		}
		if (b.HasValue && wb(b.Value, 2) < 0)
		{
			vx(b.Value);
		}
		if (cho.Count == 0)
		{
			return;
		}
		chp.Restart();
		while (cho.Count > 0 && chp.Elapsed.TotalMilliseconds < -1370.0)
		{
			wa(cho.Dequeue());
		}
	}

	private static void bnm(int a, float b)
	{
		// Rebuilt from native code (token 0x0600069D, RVA 0x1519FD8)
		cid.Add(a);
		cie.Add(b);
		int num = cid.Count - 1;
		while (num > 0)
		{
			int num2 = (num - 1) / 2;
			if (cie[num2] <= cie[num])
			{
				return;
			}
			wi(num, num2);
			num = num2;
		}
	}

	private static long vv(int a, int b)
	{
		// Rebuilt from native code (token 0x0600069E, RVA 0x1517AFC)
		return ((long)a << 32) | (uint)b;
	}

	private static void fjh(int a, float b)
	{
		// Rebuilt from native code (token 0x0600069F, RVA 0x151A200)
		cid.Add(a);
		cie.Add(b);
		int num = cid.Count - 1;
		while (num > 0)
		{
			int num2 = (num - 1) / 2;
			if (cie[num2] <= cie[num])
			{
				return;
			}
			wi(num, num2);
			num = num2;
		}
	}

	private static long icg(int a, int b)
	{
		// Rebuilt from native code (token 0x060006A0, RVA 0x151A428)
		return -1L;
	}

	private static int cen()
	{
		// Rebuilt from native code (token 0x060006A1, RVA 0x151A430)
		int result = cid[0];
		int num = cid.Count - 1;
		wi(0, num);
		cid.RemoveAt(num);
		cie.RemoveAt(num);
		int num2 = 0;
		while (true)
		{
			int num3 = num2 * 2 + 1;
			int num4 = num2 * 2 + 2;
			int num5 = num2;
			if (num3 < cid.Count && cie[num3] < cie[num5])
			{
				num5 = num3;
			}
			if (num4 < cid.Count && cie[num4] < cie[num5])
			{
				num5 = num4;
			}
			if (num5 == num2)
			{
				return result;
			}
			wi(num2, num5);
			num2 = num5;
		}
	}

	[SpecialName]
	public static int vt()
	{
		// Rebuilt from native code (token 0x060006A2, RVA 0x151A6BC)
		return chj.Count;
	}

	private static void gbt(int a, float b)
	{
		// Rebuilt from native code (token 0x060006A3, RVA 0x151A72C)
		cid.Add(a);
		cie.Add(b);
		int num = cid.Count - 1;
		while (num > 0)
		{
			int num2 = (num - 1) / 2;
			if (cie[num2] <= cie[num])
			{
				return;
			}
			wi(num, num2);
			num = num2;
		}
	}

	private static int mig()
	{
		// Rebuilt from native code (token 0x060006A4, RVA 0x151A954)
		int result = cid[0];
		int num = cid.Count - 1;
		wi(0, num);
		cid.RemoveAt(num);
		cie.RemoveAt(num);
		int num2 = 0;
		while (true)
		{
			int num3 = num2 * 2 + 1;
			int num4 = num2 * 2 + 2;
			int num5 = num2;
			if (num3 < cid.Count && cie[num3] < cie[num5])
			{
				num5 = num3;
			}
			if (num4 < cid.Count && cie[num4] < cie[num5])
			{
				num5 = num4;
			}
			if (num5 == num2)
			{
				return result;
			}
			wi(num2, num5);
			num2 = num5;
		}
	}

	private static int vw(float a)
	{
		// Rebuilt from native code (token 0x060006A5, RVA 0x151628C)
		return Mathf.FloorToInt(a / chs);
	}

	static cg()
	{
		// Rebuilt from native code (token 0x0600068F, RVA 0x151814C)
		chh = new int[8] { 1, -1, 0, 0, 1, 1, -1, -1 };
		chi = new int[8] { 0, 0, 1, -1, 1, -1, 1, -1 };
		chj = new List<Vector3>();
		chk = new List<int>();
		chl = new List<int>();
		chm = new List<int>();
		chn = new Dictionary<long, List<int>>();
		cho = new Queue<int>();
		chp = new Stopwatch();
		chq = int.MinValue;
		chs = 0.75f;
		cht = 0.6f;
		chu = 3f;
		chv = 1.8f;
		chw = 0.35f;
		chx = -1;
		cid = new List<int>();
		cie = new List<float>();
	}
}
