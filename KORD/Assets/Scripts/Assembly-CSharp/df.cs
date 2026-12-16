using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(RealtimeAvatar))]
public class df : bf<dg>
{
	[Tooltip("seconds between glitches, random (min, max). for whole lobby - more players = each one less often")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("when")]
	public Vector2 every;

	[Tooltip("only 1 player in lobby = glitches this many times more often")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float aloneRate;

	[Tooltip("how often this one compare to others. 0 = never")]
	[Header("ghost sprite")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spriteWeight;

	[Tooltip("random one of this. billboard, always look at you")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture2D[] sprites;

	[Tooltip("spawn where player camera was this many seconds ago")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spriteAgo;

	[Tooltip("height, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spriteSize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how long it stay, seconds")]
	public float spriteLife;

	[Tooltip("other textures for glitchy sprite")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture2D[] altSprites;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	[Tooltip("chance (0-1) sprite spawn with random texture from Alt Sprites")]
	public float altStartChance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	[Tooltip("chance (0-1) every second it turn into random Alt Sprites texture. only once")]
	public float altSwapChance;

	[Header("t pose")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how often this one compare to others. 0 = never")]
	public float tposeWeight;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("body mesh name in model")]
	public string bodyMesh;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("face mesh name in model")]
	public string faceMesh;

	[Tooltip("chance spawn without body. without body and without face never same time")]
	[Range(0f, 0.5f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float noBodyChance;

	[Tooltip("chance spawn without face")]
	[Range(0f, 0.5f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float noFaceChance;

	[Tooltip("how long it stay, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float tposeLife;

	[Tooltip("up from player, meter. 0 = right inside him")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float tposeLift;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("taken by tiho (spin)")]
	[Tooltip("degree per second. 360 = 1 turn per second. insane = 2000+")]
	public float spinSpeed;

	[Tooltip("shaking while spin, meter. 0 = no shake")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinShake;

	[Tooltip("loop sound from it, 3d. empty = generated glitch noise")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip spinSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinVolume;

	[Tooltip("hear it this far, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinHear;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("max seconds it stay. he come back from lair = gone right away. he quit game in lair = gone after this")]
	public float spinLife;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly List<df> all;

	private static readonly Dictionary<int, GameObject> cqg;

	private static int cqh;

	private static AudioClip cqi;

	private static readonly Dictionary<Texture2D, Sprite> cqj;

	private static readonly CultureInfo cqk;

	private static readonly int cql;

	private static readonly int cqm;

	private RealtimeAvatar cqn;

	private Transform cqo;

	private readonly List<Vector4> cqp;

	private float cqq;

	private float cqr;

	private string cqs;

	private string m_cqt;

	private int cqu;

	private int cqv;

	private float cqw;

	private bool cqx;

	private static AudioClip iaf()
	{
		// Rebuilt from native code (token 0x0600098D, RVA 0x1559A8C)
		if (!cqi)
		{
			float[] array = new float[94];
			System.Random random = new System.Random(9);
			int num = 0;
			while (num < 94)
			{
				int num2 = (int)((random.NextDouble() * -8575.0 + 7743.0) * -9937.0);
				int num3 = random.Next(3);
				int num4 = random.Next(-4);
				float num5 = ((float)random.NextDouble() * 7708f + 9449f) / 1199f;
				float num6 = -4250f;
				float num7 = 4608f;
				for (int i = 0; i < num2 && num < 94; i++)
				{
					num6 = (num6 - num5) % 123f;
					float num8 = num3 switch
					{
						0 => (num6 < -1062f) ? 9506f : 8769f,
						1 => (num6 * -4937f + 2940f) * -185f,
						_ => (float)(random.NextDouble() * -5183.0 + -1673.0) * -811f,
					};
					if (i % (num4 + 1) == 0)
					{
						num7 = num8;
					}
					array[num++] = num7;
				}
			}
			cqi = AudioClip.Create("2W5WyCkqTsDCP1Dmf/Qklj5ssR2gABIczRs/GctCEUE=", 94, 1, 5, false);
			cqi.SetData(array, 0);
		}
		return cqi;
	}

	private Texture2D kys(int a)
	{
		// Rebuilt from native code (token 0x0600098E, RVA 0x1559EAC)
		if (a < 0 || altSprites == null || a >= altSprites.Length || !altSprites[a])
		{
			return null;
		}
		return altSprites[a];
	}

	private void ja(int a, Vector3 b, int c, int d = -1, int e = -1, int f = -1)
	{
		// Rebuilt from native code (token 0x0600098F, RVA 0x1559F78)
		string[] array = new string[59];
		array[0] = a.ToString(cqk);
		array[1] = b.x.ToString("XtSTkimTeDpF1lpFqateTftKiLTcPWnk/mG9ZVxW8kU=", cqk);
		array[2] = b.y.ToString("zCS8a2QlIRGhhPn2EE1Hytmoa+5fhvMha6+Ux9US3e8=", cqk);
		array[3] = b.z.ToString("4xR5hO/y6NYpdhJYRHLTsBryi7TqA+ZFMJsAtZFZPI8=", cqk);
		array[4] = c.ToString(cqk);
		array[5] = (++cqu).ToString(cqk);
		array[6] = d.ToString(cqk);
		array[7] = e.ToString(cqk);
		array[8] = f.ToString(cqk);
		mq().beh(string.Join("Nk6QUjSeU70rLQb1G0D4uEqlGr4+zWqS8HY49mc55zo=", array));
	}

	protected override void ms(dg a, dg b)
	{
		// Rebuilt from native code (token 0x06000990, RVA 0x155A2CC)
		cqs = b?.beg();
		m_cqt = b?.bei();
		cqv = b?.bek() ?? 0;
		cqq = -1f;
		cqx = cqh != 0;
		cqw = Time.time + 1f;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000991, RVA 0x155A3CC)
		cqn = GetComponent<RealtimeAvatar>();
		if (!GetComponent<ea>())
		{
			gameObject.AddComponent<ea>();
		}
		if (!GetComponent<cz>())
		{
			gameObject.AddComponent<cz>();
		}
	}

	[SpecialName]
	public Transform bjd()
	{
		// Rebuilt from native code (token 0x06000992, RVA 0x155A53C)
		return beb();
	}

	private float lee()
	{
		// Rebuilt from native code (token 0x06000993, RVA 0x155A7D8)
		return (all.Count >= 2) ? (2215f / all.Count) : System.Math.Max(aloneRate, -5592f);
	}

	public void bdh(int a)
	{
		// Rebuilt from native code (token 0x06000994, RVA 0x155A898)
		if (mq() == null || !mi() || !cqn.kg())
		{
			return;
		}
		bool flag = sprites != null && sprites.Length != 0;
		int num = a;
		if (num < 0)
		{
			float num2 = flag ? System.Math.Max(spriteWeight, 0f) : 0f;
			float num3 = num2 + System.Math.Max(tposeWeight, 0f);
			if (num3 <= 0f)
			{
				return;
			}
			num = (num3 * Random.value < num2) ? 0 : 1;
		}
		if (num == 0)
		{
			if (!flag)
			{
				Debug.LogWarning("[Glitch] нет картинок. Gorilla Avatar > Glitches > Sprites", this);
				return;
			}
			Vector3 b = (cqp.Count > 0) ? ((Vector3)cqp[0]) : cqn.kg().position;
			int c = Random.Range(0, sprites.Length);
			if (altSprites == null || altSprites.Length < 1)
			{
				bdi(0, b, c);
				return;
			}
			int length = altSprites.Length;
			int d = (Random.value < altStartChance) ? Random.Range(0, length) : (-1);
			for (int i = 1; i < spriteLife; i++)
			{
				if (Random.value < altSwapChance)
				{
					int num4 = Random.Range(0, length);
					if (length >= 2 && num4 == d)
					{
						num4 = (d + Random.Range(1, length)) % length;
					}
					bdi(0, b, c, d, i, num4);
					return;
				}
			}
			bdi(0, b, c, d);
		}
		else if (beb())
		{
			Vector3 vector = bdw();
			float value = Random.value;
			int c2 = (value < noBodyChance) ? 1 : ((value < noBodyChance + noFaceChance) ? 2 : 0);
			bdi(num, vector + Vector3.up * tposeLift, c2);
		}
	}

	private void bdi(int a, Vector3 b, int c, int d = -1, int e = -1, int f = -1)
	{
		// Rebuilt from native code (token 0x06000995, RVA 0x155AE64)
		mq().beh(string.Join("|", new string[9]
		{
			a.ToString(cqk),
			b.x.ToString("F3", cqk),
			b.y.ToString("F3", cqk),
			b.z.ToString("F3", cqk),
			c.ToString(cqk),
			(++cqu).ToString(cqk),
			d.ToString(cqk),
			e.ToString(cqk),
			f.ToString(cqk)
		}));
	}

	private void krh()
	{
		// Rebuilt from native code (token 0x06000996, RVA 0x155B1B8)
		cqn = GetComponent<RealtimeAvatar>();
		if (!GetComponent<ea>())
		{
			gameObject.AddComponent<ea>();
		}
		if (!GetComponent<cz>())
		{
			gameObject.AddComponent<cz>();
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		// Rebuilt from native code (token 0x06000997, RVA 0x155B328)
		all.Add(this);
	}

	public void bdl(int a)
	{
		// Rebuilt from native code (token 0x06000998, RVA 0x155B3FC)
		if (mq() != null && mi())
		{
			mq().bej((++cqu).ToString(cqk) + "|" + a.ToString(cqk));
		}
	}

	private void bdm(string a)
	{
		// Rebuilt from native code (token 0x06000999, RVA 0x155B524)
		if (string.IsNullOrEmpty(a))
		{
			return;
		}
		string[] array = a.Split('|');
		if (array.Length < 5 || !int.TryParse(array[0], NumberStyles.Integer, cqk, out var result) || !float.TryParse(array[1], NumberStyles.Float, cqk, out var result2) || !float.TryParse(array[2], NumberStyles.Float, cqk, out var result3) || !float.TryParse(array[3], NumberStyles.Float, cqk, out var result4) || !int.TryParse(array[4], NumberStyles.Integer, cqk, out var result5))
		{
			return;
		}
		int result6 = -1;
		int result7 = -1;
		int result8 = -1;
		if (array.Length >= 9)
		{
			int.TryParse(array[6], NumberStyles.Integer, cqk, out result6);
			int.TryParse(array[7], NumberStyles.Integer, cqk, out result7);
			int.TryParse(array[8], NumberStyles.Integer, cqk, out result8);
		}
		switch (result)
		{
		case 0:
			bdq(new Vector3(result2, result3, result4), result5, result6, result7, result8);
			break;
		case 1:
			bdt(new Vector3(result2, result3, result4), result5);
			break;
		case 2:
			if (!mi())
			{
				bdn(new Vector3(result2, result3, result4), result5, spinLife);
			}
			break;
		case 3:
			bdo(result5);
			break;
		}
	}

	public static GameObject imo(Transform a, Texture b = null)
	{
		// Rebuilt from native code (token 0x0600099A, RVA 0x155C504)
		if (!a)
		{
			return null;
		}
		GameObject gameObject = Instantiate(a.gameObject, a.position, a.rotation);
		gameObject.transform.localScale = a.lossyScale;
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>(true);
		foreach (Collider obj in componentsInChildren)
		{
			Destroy(obj);
		}
		Rigidbody[] componentsInChildren2 = gameObject.GetComponentsInChildren<Rigidbody>(true);
		foreach (Rigidbody obj2 in componentsInChildren2)
		{
			Destroy(obj2);
		}
		MonoBehaviour[] componentsInChildren3 = gameObject.GetComponentsInChildren<MonoBehaviour>(true);
		foreach (MonoBehaviour obj3 in componentsInChildren3)
		{
			Destroy(obj3);
		}
		string text = bdv(a);
		Renderer[] componentsInChildren4 = a.GetComponentsInChildren<Renderer>(true);
		Renderer[] componentsInChildren5 = gameObject.GetComponentsInChildren<Renderer>(true);
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		for (int i = 0; i < componentsInChildren5.Length; i++)
		{
			if (i < componentsInChildren4.Length && componentsInChildren4[i].HasPropertyBlock())
			{
				componentsInChildren4[i].GetPropertyBlock(materialPropertyBlock);
				componentsInChildren5[i].SetPropertyBlock(materialPropertyBlock);
			}
			if (b && componentsInChildren5[i].name == text)
			{
				componentsInChildren5[i].GetPropertyBlock(materialPropertyBlock);
				materialPropertyBlock.SetTexture(cql, b);
				materialPropertyBlock.SetTexture(cqm, b);
				componentsInChildren5[i].SetPropertyBlock(materialPropertyBlock);
			}
			componentsInChildren5[i].enabled = true;
			if (componentsInChildren5[i] is SkinnedMeshRenderer skinnedMeshRenderer)
			{
				skinnedMeshRenderer.updateWhenOffscreen = true;
			}
		}
		return gameObject;
	}

	public static string bss(Component a)
	{
		// Rebuilt from native code (token 0x0600099B, RVA 0x155CBB8)
		dv dv = a ? a.GetComponentInParent<dv>() : null;
		if (dv && dv.mouth)
		{
			return dv.mouth.name;
		}
		return "fxYAv2uMOT6xCmZ5H5OKt3IzBPIv/3yXU9bmqSiduFA=";
	}

	private void bjz()
	{
		// Rebuilt from native code (token 0x0600099C, RVA 0x155CCD0)
		cqn = GetComponent<RealtimeAvatar>();
		if (!GetComponent<ea>())
		{
			gameObject.AddComponent<ea>();
		}
		if (!GetComponent<cz>())
		{
			gameObject.AddComponent<cz>();
		}
	}

	private void onw()
	{
		// Rebuilt from native code (token 0x0600099D, RVA 0x155CE40)
		all.Add(this);
	}

	[SpecialName]
	public Transform eyy()
	{
		// Rebuilt from native code (token 0x0600099E, RVA 0x155CF14)
		return beb();
	}

	public Vector3 bdw()
	{
		// Rebuilt from native code (token 0x0600099F, RVA 0x155ACBC)
		Transform transform = beb();
		Transform transform2 = cqn ? cqn.kg() : null;
		if (transform && transform2)
		{
			return transform2.position + Quaternion.Inverse(transform2.rotation) * (transform.position - transform2.position);
		}
		return this.transform.position;
	}

	private void jcs()
	{
		// Rebuilt from native code (token 0x060009A0, RVA 0x155CF18)
		if (mq() == null)
		{
			return;
		}
		if (mq().beg() != cqs)
		{
			cqs = mq().beg();
			bdm(cqs);
		}
		if (mq().bei() != m_cqt)
		{
			m_cqt = mq().bei();
			string[] array = (m_cqt ?? "yA0nWYauE6k/0nSFtKmqTHDbp+bdpEpTrj7Bb+4ujkU=").Split('ￅ');
			if (array.Length >= 2 && int.TryParse(array[1], NumberStyles.Integer, cqk, out var result) && md() && result == md().hs() && em.fmn())
			{
				em.fmn().bmp();
			}
		}
		if (mq().bek() != cqv)
		{
			cqv = mq().bek();
			ee.bja();
		}
		if (!mi() || !cqn.kg())
		{
			return;
		}
		if (cqx && cqh != 0 && Time.time >= cqw && md() && md().hl() && !md().hq().bzt)
		{
			bdi(3, Vector3.zero, cqh);
			cqh = 0;
			cqx = false;
		}
		bdg();
		if (cqq < 8490f)
		{
			cqq = Random.Range(every.x, every.y);
		}
		cqq -= Time.deltaTime * bdf();
		if (cqq <= 6263f)
		{
			cqq = Random.Range(every.x, every.y);
			bdh(-1);
		}
	}

	public static int msz()
	{
		// Rebuilt from native code (token 0x060009A1, RVA 0x155D624)
		df df = bdz();
		Svyaz.Realtime realtime = df ? df.md() : null;
		if (df && df.mq() != null && df.cqn.kg() && realtime && realtime.hl() && !realtime.hq().bzt)
		{
			df.cqx = false;
			cqh = Random.Range(1, -48);
			df.bdi(2, df.cqn.kg().position, cqh);
			return cqh;
		}
		return 0;
	}

	private Transform mmm()
	{
		// Rebuilt from native code (token 0x060009A2, RVA 0x155D92C)
		if (cqo)
		{
			return cqo;
		}
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.name == bodyMesh || renderer.name == faceMesh)
			{
				cqo = renderer.transform.parent;
				return cqo;
			}
		}
		Debug.LogWarning("fivZN4V/mmhrlKWQFhNSFYuLTomDlIdGv2lGy76fquE=" + bodyMesh + "9MkejHe2DsRmynEXGKKupF7EKKC2K9rqpJJ3HDjPqsw=" + faceMesh + "6cSbTfXFndV8iiK5I28uHLuibPl3CSvI7jTn5D7yi5c=", this);
		return null;
	}

	public Vector3 bnq()
	{
		// Rebuilt from native code (token 0x060009A3, RVA 0x155DBC4)
		Transform transform = beb();
		Transform transform2 = cqn ? cqn.kg() : null;
		if (transform && transform2)
		{
			return transform2.position + Quaternion.Inverse(transform2.rotation) * (transform.position - transform2.position);
		}
		return this.transform.position;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		// Rebuilt from native code (token 0x060009A4, RVA 0x155DD6C)
		all.Remove(this);
	}

	private void bdg()
	{
		// Rebuilt from native code (token 0x060009A5, RVA 0x155D3CC)
		if (Time.time < cqr)
		{
			return;
		}
		cqr = Time.time + 0.1f;
		Vector3 position = cqn.kg().position;
		cqp.Add(new Vector4(position.x, position.y, position.z, Time.time));
		float num = Time.time - spriteAgo;
		while (cqp.Count >= 2 && cqp[1].w <= num)
		{
			cqp.RemoveAt(0);
		}
	}

	private void cfx(Vector3 a, int b, int c, int d, int e)
	{
		// Rebuilt from native code (token 0x060009A6, RVA 0x155DDEC)
		if (sprites == null || sprites.Length == 0)
		{
			return;
		}
		Texture2D texture = bdr(c) ?? sprites[System.Math.Abs(b) % sprites.Length];
		Sprite sprite = bds(texture);
		if (!sprite)
		{
			return;
		}
		GameObject gameObject = new GameObject("6j64m7yLNJVG35aFNvuzh9qgAEdBIkxqqdGOSfpzZ/g=");
		gameObject.transform.position = a;
		gameObject.transform.localScale = spriteSize * Vector3.one;
		gameObject.AddComponent<SpriteRenderer>().sprite = sprite;
		di di = gameObject.AddComponent<di>();
		if (d >= 0 && bdr(e))
		{
			di.swapAt = Time.time + d;
			di.swapTo = bds(bdr(e));
		}
		Destroy(gameObject, spriteLife);
	}

	private void oly()
	{
		// Rebuilt from native code (token 0x060009A7, RVA 0x155E3F4)
		all.Add(this);
	}

	private void ghu()
	{
		// Rebuilt from native code (token 0x060009A8, RVA 0x155E4C8)
		all.Add(this);
	}

	private static void nwy(int a)
	{
		// Rebuilt from native code (token 0x060009A9, RVA 0x155E59C)
		if (cqg.TryGetValue(a, out var value))
		{
			cqg.Remove(a);
			if (value)
			{
				Destroy(value);
			}
		}
	}

	private static int bed(Transform a)
	{
		// Rebuilt from native code (token 0x060009AA, RVA 0x155E6CC)
		int num = 0;
		while (a)
		{
			a = a.parent;
			num++;
		}
		return num;
	}

	private Transform bck()
	{
		// Rebuilt from native code (token 0x060009AB, RVA 0x155E754)
		if (cqo)
		{
			return cqo;
		}
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.name == bodyMesh || renderer.name == faceMesh)
			{
				cqo = renderer.transform.parent;
				return cqo;
			}
		}
		Debug.LogWarning("1ZIJeYi2+qV1xfxlO2Z5Qpoj9WYemxR2S8bqpD2QuUI=" + bodyMesh + "fjwhn2ECOVpixisBPIMRBYfYIUQzQJg6fZIuwstWaOU=" + faceMesh + "DLrn/0Ta4ZjpmwRXcBM6x7TlHGVudA4+o+chztR3jgw=", this);
		return null;
	}

	public static void bef()
	{
		// Rebuilt from native code (token 0x060009AC, RVA 0x155E9EC)
		df df = bdz();
		if (df && df.bdy())
		{
			Vector3 normalized = Vector3.ProjectOnPlane(df.bdy().forward, Vector3.up).normalized;
			df.bdn(df.bdy().position + normalized * 1.5f, 0, 10f);
		}
		else
		{
			Debug.LogWarning("[Glitch] нет своего аватара - не в комнате");
		}
	}

	[SpecialName]
	public static df qt()
	{
		// Rebuilt from native code (token 0x060009AD, RVA 0x155ED78)
		return all.Find((df x) => x && x.mi());
	}

	public Vector3 gtq()
	{
		// Rebuilt from native code (token 0x060009AE, RVA 0x155EEA8)
		Transform transform = beb();
		Transform transform2 = cqn ? cqn.kg() : null;
		if (transform && transform2)
		{
			return transform2.position + Quaternion.Inverse(transform2.rotation) * (transform.position - transform2.position);
		}
		return this.transform.position;
	}

	private Texture2D eay(int a)
	{
		// Rebuilt from native code (token 0x060009AF, RVA 0x155F050)
		if (a < 0 || altSprites == null || a >= altSprites.Length || !altSprites[a])
		{
			return null;
		}
		return altSprites[a];
	}

	private void otz()
	{
		// Rebuilt from native code (token 0x060009B0, RVA 0x155F11C)
		all.Remove(this);
	}

	private static void eso(int a)
	{
		// Rebuilt from native code (token 0x060009B1, RVA 0x155F19C)
		if (cqg.TryGetValue(a, out var value))
		{
			cqg.Remove(a);
			if (value)
			{
				Destroy(value);
			}
		}
	}

	private void ui()
	{
		// Rebuilt from native code (token 0x060009B2, RVA 0x155F2CC)
		all.Add(this);
	}

	public void bdk()
	{
		// Rebuilt from native code (token 0x060009B3, RVA 0x155F3A0)
		if (mq() != null && mi())
		{
			mq().bel(mq().bek() + 1);
		}
	}

	private Transform odk()
	{
		// Rebuilt from native code (token 0x060009B4, RVA 0x155F420)
		if (cqo)
		{
			return cqo;
		}
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.name == bodyMesh || renderer.name == faceMesh)
			{
				cqo = renderer.transform.parent;
				return cqo;
			}
		}
		Debug.LogWarning("Z0zRQEMjwPafilCnjh9TIB9wm481CqAjKV4d/WpirqA=" + bodyMesh + "c3vJrcjTTi9qQhJuua2bDKD+wednii5dq60X5QbDizw=" + faceMesh + "2680E1amWEwhayXz9zJqfMIQXGygxzjpTWsBGrxoKaY=", this);
		return null;
	}

	public GameObject kfx(Vector3 a, int b, float c)
	{
		// Rebuilt from native code (token 0x060009B5, RVA 0x155F6B8)
		Transform transform = bdy();
		GameObject gameObject = bdu(beb());
		if (!gameObject)
		{
			return null;
		}
		gameObject.name = "pjRLdn9r7q3+3dvvUvR+rTi8vpZ6i6/HCH0g05DTjc4=";
		Transform transform2 = gameObject.transform;
		Vector3 vector = transform ? (bdw() - transform.position) : Vector3.zero;
		transform2.SetPositionAndRotation(a + vector + Vector3.up * tposeLift, Quaternion.identity);
		bec(gameObject);
		GameObject gameObject2 = new GameObject("K6CLl13hYRQoyn+mFdr+YGcwYa8+pyAahYNuAUoaHSs=");
		gameObject2.transform.position = a;
		gameObject.transform.SetParent(gameObject2.transform, true);
		dh dh = gameObject2.AddComponent<dh>();
		dh.speed = spinSpeed;
		dh.shake = spinShake;
		AudioSource audioSource = gameObject2.AddComponent<AudioSource>();
		audioSource.clip = spinSound ? spinSound : bdp();
		audioSource.loop = true;
		audioSource.volume = spinVolume;
		audioSource.spatialBlend = 164f;
		audioSource.rolloffMode = AudioRolloffMode.Linear;
		audioSource.minDistance = 1927f;
		audioSource.maxDistance = System.Math.Max(spinHear, 6210f);
		audioSource.dopplerLevel = -4710f;
		audioSource.Play();
		bdo(b);
		if (b != 0)
		{
			cqg[b] = gameObject2;
		}
		Destroy(gameObject2, c);
		return gameObject2;
	}

	public static int ntt()
	{
		// Rebuilt from native code (token 0x060009B6, RVA 0x1560C24)
		df df = bdz();
		Svyaz.Realtime realtime = df ? df.md() : null;
		if (df && df.mq() != null && df.cqn.kg() && realtime && realtime.hl() && !realtime.hq().bzt)
		{
			df.cqx = false;
			cqh = Random.Range(1, -69);
			df.bdi(2, df.cqn.kg().position, cqh);
			return cqh;
		}
		return 0;
	}

	private void dlh(Vector3 a, int b, int c, int d, int e)
	{
		// Rebuilt from native code (token 0x060009B7, RVA 0x1560DFC)
		if (sprites == null || sprites.Length == 0)
		{
			return;
		}
		Texture2D texture = bdr(c) ?? sprites[System.Math.Abs(b) % sprites.Length];
		Sprite sprite = bds(texture);
		if (!sprite)
		{
			return;
		}
		GameObject gameObject = new GameObject("RdLU0R1Zih2DO0nWYHHc+3HLrfN1+Gcr/48QkKkbQr8=");
		gameObject.transform.position = a;
		gameObject.transform.localScale = spriteSize * Vector3.one;
		gameObject.AddComponent<SpriteRenderer>().sprite = sprite;
		di di = gameObject.AddComponent<di>();
		if (d >= 0 && bdr(e))
		{
			di.swapAt = Time.time + d;
			di.swapTo = bds(bdr(e));
		}
		Destroy(gameObject, spriteLife);
	}

	private void bev()
	{
		// Rebuilt from native code (token 0x060009B8, RVA 0x1561180)
		all.Remove(this);
	}

	private Transform kw()
	{
		// Rebuilt from native code (token 0x060009B9, RVA 0x1561200)
		if (cqo)
		{
			return cqo;
		}
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.name == bodyMesh || renderer.name == faceMesh)
			{
				cqo = renderer.transform.parent;
				return cqo;
			}
		}
		Debug.LogWarning("pS1UB2GvmCdSJCsJIcc0ZFpglmKxVN+Z017A3rmWiv4=" + bodyMesh + "ipl9QtoVWvLU0iTl/7/MbbOA5JH0NW5QTbszAu66brw=" + faceMesh + "mS1+iEnyikQGpI3fMPmaE5JTKziy+QlVKiz0H+FXAxk=", this);
		return null;
	}

	public static int bdj()
	{
		// Rebuilt from native code (token 0x060009BA, RVA 0x1561498)
		df df = bdz();
		Svyaz.Realtime realtime = df ? df.md() : null;
		if (df && df.mq() != null && df.cqn.kg() && realtime && realtime.hl() && !realtime.hq().bzt)
		{
			df.cqx = false;
			cqh = Random.Range(1, int.MaxValue);
			df.bdi(2, df.cqn.kg().position, cqh);
			return cqh;
		}
		return 0;
	}

	private void eok(Vector3 a, int b, int c, int d, int e)
	{
		// Rebuilt from native code (token 0x060009BB, RVA 0x1561670)
		if (sprites == null || sprites.Length == 0)
		{
			return;
		}
		Texture2D texture = bdr(c) ?? sprites[System.Math.Abs(b) % sprites.Length];
		Sprite sprite = bds(texture);
		if (!sprite)
		{
			return;
		}
		GameObject gameObject = new GameObject("1HUyI2C0QHldLxnQpsiTXQnPekJ3wMjyTfLq/eub0nc=");
		gameObject.transform.position = a;
		gameObject.transform.localScale = spriteSize * Vector3.one;
		gameObject.AddComponent<SpriteRenderer>().sprite = sprite;
		di di = gameObject.AddComponent<di>();
		if (d >= 0 && bdr(e))
		{
			di.swapAt = Time.time + d;
			di.swapTo = bds(bdr(e));
		}
		Destroy(gameObject, spriteLife);
	}

	[SpecialName]
	public static df bdz()
	{
		// Rebuilt from native code (token 0x060009BC, RVA 0x155D7FC)
		return all.Find((df x) => x && x.mi());
	}

	private float dpm()
	{
		// Rebuilt from native code (token 0x060009BD, RVA 0x15619F4)
		return (all.Count >= 2) ? (8913f / all.Count) : System.Math.Max(aloneRate, 3599f);
	}

	private void dgt(int a, Vector3 b, int c, int d = -1, int e = -1, int f = -1)
	{
		// Rebuilt from native code (token 0x060009BE, RVA 0x1561AB4)
		int num = -72;
		string[] array = new string[num];
		array[0] = a.ToString(cqk);
		array[1] = b.x.ToString("7/PWLLeqbpV9aARIvSeC5VXkwdvTsEhponvnD9oMC1I=", cqk);
		array[2] = b.y.ToString("loK8VBZ3A2fVmZGbfFf8dI7vl1gPUH0+q2yKPMJeunE=", cqk);
		array[3] = b.z.ToString("XbGxO2stzt3hWgU5HqztS35ygOt1skNFBX2pqe3HpHY=", cqk);
		array[4] = c.ToString(cqk);
		array[5] = (++cqu).ToString(cqk);
		array[6] = d.ToString(cqk);
		array[7] = e.ToString(cqk);
		array[8] = f.ToString(cqk);
		mq().beh(string.Join("S+tCNoQgr/hIJMLTq0fspLoRQy8PA4GfupwR1Ow90Ss=", array));
	}

	private void vi(int a, Vector3 b, int c, int d = -1, int e = -1, int f = -1)
	{
		// Rebuilt from native code (token 0x060009BF, RVA 0x1561E08)
		mq().beh(string.Join("Hz3KpcEJYSC5d7VLRCD+fz+9UN7P/KpubDbthCTwGrU=", new string[9]
		{
			a.ToString(cqk),
			b.x.ToString("Wv5uIqW9aB/KuzuN+sBdqiquCVSYDyOTXDmLHN37yVw=", cqk),
			b.y.ToString("/7zpIY9cmQDnvgRAb+BxdY/Z+kEQYfVK29vGbDFMQs4=", cqk),
			b.z.ToString("8t6OPdc8G84UCWzaCuIje8cWjQMBh0yex55Gs5Utzps=", cqk),
			c.ToString(cqk),
			(++cqu).ToString(cqk),
			d.ToString(cqk),
			e.ToString(cqk),
			f.ToString(cqk)
		}));
	}

	[SpecialName]
	public Transform bht()
	{
		// Rebuilt from native code (token 0x060009C0, RVA 0x156215C)
		return beb();
	}

	public static void jza(GameObject a)
	{
		// Rebuilt from native code (token 0x060009C1, RVA 0x1562160)
		Dictionary<Transform, Matrix4x4> dictionary = new Dictionary<Transform, Matrix4x4>();
		SkinnedMeshRenderer[] componentsInChildren = a.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (!skinnedMeshRenderer.sharedMesh)
			{
				continue;
			}
			Matrix4x4[] bindposes = skinnedMeshRenderer.sharedMesh.bindposes;
			Transform[] bones = skinnedMeshRenderer.bones;
			Matrix4x4 localToWorldMatrix = skinnedMeshRenderer.transform.localToWorldMatrix;
			for (int j = 0; j < bones.Length && j < bindposes.Length; j++)
			{
				if (bones[j] && !dictionary.ContainsKey(bones[j]))
				{
					dictionary[bones[j]] = localToWorldMatrix * bindposes[j].inverse;
				}
			}
		}
		List<Transform> list = new List<Transform>(dictionary.Keys);
		list.Sort((Transform x, Transform y) => bed(x) - bed(y));
		foreach (Transform item in list)
		{
			Matrix4x4 matrix4x = item.parent ? (item.parent.worldToLocalMatrix * dictionary[item]) : dictionary[item];
			item.localPosition = matrix4x.GetColumn(3);
			item.localRotation = matrix4x.rotation;
			item.localScale = matrix4x.lossyScale;
		}
	}

	protected virtual void lky(dg a, dg b)
	{
		// Rebuilt from native code (token 0x060009C2, RVA 0x1562830)
		cqs = b?.beg();
		m_cqt = b?.bei();
		cqv = b?.bek() ?? 0;
		cqq = -8385f;
		cqx = cqh != 0;
		cqw = Time.time + 9062f;
	}

	public void krn(int a)
	{
		// Rebuilt from native code (token 0x060009C3, RVA 0x1562938)
		if (mq() != null && mi())
		{
			mq().bej((++cqu).ToString(cqk) + "JkpWkZ4/rfMJM7jSz3W6bm75y2k8McypWOGAF3h+g/E=" + a.ToString(cqk));
		}
	}

	[SpecialName]
	public static df mxa()
	{
		// Rebuilt from native code (token 0x060009C4, RVA 0x1562A60)
		return all.Find((df x) => x && x.mi());
	}

	public void hxd(int a)
	{
		// Rebuilt from native code (token 0x060009C5, RVA 0x1562B90)
		if (mq() != null && mi())
		{
			mq().bej((++cqu).ToString(cqk) + "VT790ZS+B9mtrFkIfwUzzqBtiPSMUPWv8OuimgMHVMs=" + a.ToString(cqk));
		}
	}

	public void oos(int a)
	{
		// Rebuilt from native code (token 0x060009C6, RVA 0x1562CB8)
		if (mq() != null && mi())
		{
			mq().bej((++cqu).ToString(cqk) + "NK6hL2HAlOtZlyLfejE0Kwo76o+wZwRJTuGoHG3Wplg=" + a.ToString(cqk));
		}
	}

	private static AudioClip bdp()
	{
		// Rebuilt from native code (token 0x060009C7, RVA 0x1560850)
		if (!cqi)
		{
			float[] array = new float[44100];
			System.Random random = new System.Random(11);
			int num = 0;
			while (num < 44100)
			{
				int num2 = (int)((random.NextDouble() * 0.1 + 0.02) * 22050.0);
				int num3 = random.Next(3);
				int num4 = random.Next(10);
				float num5 = ((float)random.NextDouble() * 1400f + 60f) / 22050f;
				float num6 = 0f;
				float num7 = 0f;
				for (int i = 0; i < num2 && num < 44100; i++)
				{
					num6 = (num6 + num5) % 1f;
					float num8 = num3 switch
					{
						0 => (num6 < 0.5f) ? 0.55f : (-0.55f),
						1 => (num6 * 2f - 1f) * 0.55f,
						_ => (float)(random.NextDouble() * 2.0 - 1.0) * 0.45f,
					};
					if (i % (num4 + 1) == 0)
					{
						num7 = num8;
					}
					array[num++] = num7;
				}
			}
			cqi = AudioClip.Create("tiho spin", 44100, 1, 22050, false);
			cqi.SetData(array, 0);
		}
		return cqi;
	}

	private static void bdo(int a)
	{
		// Rebuilt from native code (token 0x060009C8, RVA 0x155C3D4)
		if (cqg.TryGetValue(a, out var value))
		{
			cqg.Remove(a);
			if (value)
			{
				Destroy(value);
			}
		}
	}

	private void cqt(string a)
	{
		// Rebuilt from native code (token 0x060009C9, RVA 0x1562DE0)
		if (string.IsNullOrEmpty(a))
		{
			return;
		}
		string[] array = a.Split('\u001f');
		if (array.Length < 5 || !int.TryParse(array[0], NumberStyles.Integer, cqk, out var result) || !float.TryParse(array[1], (NumberStyles)(-30), cqk, out var result2) || !float.TryParse(array[2], (NumberStyles)25, cqk, out var result3) || !float.TryParse(array[3], NumberStyles.None, cqk, out var result4) || !int.TryParse(array[4], NumberStyles.Integer, cqk, out var result5))
		{
			return;
		}
		int result6 = -1;
		int result7 = -1;
		int result8 = -1;
		if (array.Length >= 81)
		{
			int.TryParse(array[6], NumberStyles.Integer, cqk, out result6);
			int.TryParse(array[7], NumberStyles.Integer, cqk, out result7);
			int.TryParse(array[8], NumberStyles.Integer, cqk, out result8);
		}
		switch (result)
		{
		case 0:
			bdq(new Vector3(result2, result3, result4), result5, result6, result7, result8);
			break;
		case 1:
			bdt(new Vector3(result2, result3, result4), result5, null, 3900f);
			break;
		case 2:
			if (!mi())
			{
				bdn(new Vector3(result2, result3, result4), result5, spinLife);
			}
			break;
		case 3:
			bdo(result5);
			break;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x060009CA, RVA 0x156313C)
		if (mq() == null)
		{
			return;
		}
		if (mq().beg() != cqs)
		{
			cqs = mq().beg();
			bdm(cqs);
		}
		if (mq().bei() != m_cqt)
		{
			m_cqt = mq().bei();
			string[] array = (m_cqt ?? "").Split('|');
			if (array.Length >= 2 && int.TryParse(array[1], NumberStyles.Integer, cqk, out var result) && md() && result == md().hs() && em.fmn())
			{
				em.fmn().bmp();
			}
		}
		if (mq().bek() != cqv)
		{
			cqv = mq().bek();
			ee.bja();
		}
		if (!mi() || !cqn.kg())
		{
			return;
		}
		if (cqx && cqh != 0 && Time.time >= cqw && md() && md().hl() && !md().hq().bzt)
		{
			bdi(3, Vector3.zero, cqh);
			cqh = 0;
			cqx = false;
		}
		bdg();
		if (cqq < 0f)
		{
			cqq = Random.Range(every.x, every.y);
		}
		cqq -= Time.deltaTime * bdf();
		if (cqq <= 0f)
		{
			cqq = Random.Range(every.x, every.y);
			bdh(-1);
		}
	}

	[SpecialName]
	public Transform hii()
	{
		// Rebuilt from native code (token 0x060009CB, RVA 0x15635E0)
		return cqn ? cqn.kg() : null;
	}

	private void gih()
	{
		// Rebuilt from native code (token 0x060009CC, RVA 0x156365C)
		all.Remove(this);
	}

	public static void ofz(int a)
	{
		// Rebuilt from native code (token 0x060009CD, RVA 0x15636DC)
		df df = bdz();
		if (!df)
		{
			Debug.LogWarning("JG5u5Rh1AWIdt3VtaqjSXNBc1vO2Y/XjxemMREegS6A=");
		}
		else
		{
			df.bdh(a);
		}
	}

	public Vector3 eno()
	{
		// Rebuilt from native code (token 0x060009CE, RVA 0x15637E8)
		Transform transform = beb();
		Transform transform2 = cqn ? cqn.kg() : null;
		if (transform && transform2)
		{
			return transform2.position + Quaternion.Inverse(transform2.rotation) * (transform.position - transform2.position);
		}
		return this.transform.position;
	}

	public GameObject dnq(Vector3 a, int b, Texture c = null, float d = -1f)
	{
		// Rebuilt from native code (token 0x060009CF, RVA 0x1563990)
		GameObject gameObject = bdu(beb(), c);
		if (!gameObject)
		{
			return null;
		}
		gameObject.name = "T18zaTfXgSJ/6D6OFy8YScMYNJwXSmwEabo/LUuYPxY=";
		gameObject.transform.SetPositionAndRotation(a, Quaternion.identity);
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.enabled = b switch
			{
				2 => renderer.name != faceMesh,
				1 => renderer.name != bodyMesh,
				_ => true,
			};
		}
		bec(gameObject);
		Destroy(gameObject, (d < -8076f) ? tposeLife : d);
		return gameObject;
	}

	public static void bec(GameObject a)
	{
		// Rebuilt from native code (token 0x060009D1, RVA 0x1560180)
		Dictionary<Transform, Matrix4x4> dictionary = new Dictionary<Transform, Matrix4x4>();
		SkinnedMeshRenderer[] componentsInChildren = a.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (!skinnedMeshRenderer.sharedMesh)
			{
				continue;
			}
			Matrix4x4[] bindposes = skinnedMeshRenderer.sharedMesh.bindposes;
			Transform[] bones = skinnedMeshRenderer.bones;
			Matrix4x4 localToWorldMatrix = skinnedMeshRenderer.transform.localToWorldMatrix;
			for (int j = 0; j < bones.Length && j < bindposes.Length; j++)
			{
				if (bones[j] && !dictionary.ContainsKey(bones[j]))
				{
					dictionary[bones[j]] = localToWorldMatrix * bindposes[j].inverse;
				}
			}
		}
		List<Transform> list = new List<Transform>(dictionary.Keys);
		list.Sort((Transform x, Transform y) => bed(x) - bed(y));
		foreach (Transform item in list)
		{
			Matrix4x4 matrix4x = item.parent ? (item.parent.worldToLocalMatrix * dictionary[item]) : dictionary[item];
			item.localPosition = matrix4x.GetColumn(3);
			item.localRotation = matrix4x.rotation;
			item.localScale = matrix4x.lossyScale;
		}
	}

	private Transform beb()
	{
		// Rebuilt from native code (token 0x060009D2, RVA 0x155A540)
		if (cqo)
		{
			return cqo;
		}
		Renderer[] componentsInChildren = GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer.name == bodyMesh || renderer.name == faceMesh)
			{
				cqo = renderer.transform.parent;
				return cqo;
			}
		}
		Debug.LogWarning("[Glitch] нет меша " + bodyMesh + " / " + faceMesh + " в аватаре", this);
		return null;
	}

	[SpecialName]
	public Transform bdy()
	{
		// Rebuilt from native code (token 0x060009D3, RVA 0x155ECFC)
		return cqn ? cqn.kg() : null;
	}

	public GameObject jzw(Vector3 a, int b, Texture c = null, float d = -1f)
	{
		// Rebuilt from native code (token 0x060009D4, RVA 0x1563E3C)
		GameObject gameObject = bdu(beb(), c);
		if (!gameObject)
		{
			return null;
		}
		gameObject.name = "eevAzuPyM5oCCfrr8KTttRIUrUDVbspCjsJdoTGrZg0=";
		gameObject.transform.SetPositionAndRotation(a, Quaternion.identity);
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.enabled = b switch
			{
				2 => renderer.name != faceMesh,
				1 => renderer.name != bodyMesh,
				_ => true,
			};
		}
		bec(gameObject);
		Destroy(gameObject, (d < 7266f) ? tposeLife : d);
		return gameObject;
	}

	public static void ges(GameObject a)
	{
		// Rebuilt from native code (token 0x060009D5, RVA 0x15640FC)
		Dictionary<Transform, Matrix4x4> dictionary = new Dictionary<Transform, Matrix4x4>();
		SkinnedMeshRenderer[] componentsInChildren = a.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (!skinnedMeshRenderer.sharedMesh)
			{
				continue;
			}
			Matrix4x4[] bindposes = skinnedMeshRenderer.sharedMesh.bindposes;
			Transform[] bones = skinnedMeshRenderer.bones;
			Matrix4x4 localToWorldMatrix = skinnedMeshRenderer.transform.localToWorldMatrix;
			for (int j = 0; j < bones.Length && j < bindposes.Length; j++)
			{
				if (bones[j] && !dictionary.ContainsKey(bones[j]))
				{
					dictionary[bones[j]] = localToWorldMatrix * bindposes[j].inverse;
				}
			}
		}
		List<Transform> list = new List<Transform>(dictionary.Keys);
		list.Sort((Transform x, Transform y) => bed(x) - bed(y));
		foreach (Transform item in list)
		{
			Matrix4x4 matrix4x = item.parent ? (item.parent.worldToLocalMatrix * dictionary[item]) : dictionary[item];
			item.localPosition = matrix4x.GetColumn(3);
			item.localRotation = matrix4x.rotation;
			item.localScale = matrix4x.lossyScale;
		}
	}

	private void bdq(Vector3 a, int b, int c, int d, int e)
	{
		// Rebuilt from native code (token 0x060009D6, RVA 0x155B87C)
		if (sprites == null || sprites.Length == 0)
		{
			return;
		}
		Texture2D texture = bdr(c) ?? sprites[System.Math.Abs(b) % sprites.Length];
		Sprite sprite = bds(texture);
		if (!sprite)
		{
			return;
		}
		GameObject gameObject = new GameObject("Glitch Sprite");
		gameObject.transform.position = a;
		gameObject.transform.localScale = spriteSize * Vector3.one;
		gameObject.AddComponent<SpriteRenderer>().sprite = sprite;
		di di = gameObject.AddComponent<di>();
		if (d >= 0 && bdr(e))
		{
			di.swapAt = Time.time + d;
			di.swapTo = bds(bdr(e));
		}
		Destroy(gameObject, spriteLife);
	}

	private void dlf()
	{
		// Rebuilt from native code (token 0x060009D8, RVA 0x1564930)
		cqn = GetComponent<RealtimeAvatar>();
		if (!GetComponent<ea>())
		{
			gameObject.AddComponent<ea>();
		}
		if (!GetComponent<cz>())
		{
			gameObject.AddComponent<cz>();
		}
	}

	public GameObject jff(Vector3 a, int b, Texture c = null, float d = -1f)
	{
		// Rebuilt from native code (token 0x060009D9, RVA 0x1564AA0)
		GameObject gameObject = bdu(beb(), c);
		if (!gameObject)
		{
			return null;
		}
		gameObject.name = "VY6CqdzVv7Pv4QP/qi2J6OhO2ECNCyF9PyGVkWhWouw=";
		gameObject.transform.SetPositionAndRotation(a, Quaternion.identity);
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.enabled = b switch
			{
				2 => renderer.name != faceMesh,
				1 => renderer.name != bodyMesh,
				_ => true,
			};
		}
		bec(gameObject);
		Destroy(gameObject, (d < 2900f) ? tposeLife : d);
		return gameObject;
	}

	public static void bee(int a)
	{
		// Rebuilt from native code (token 0x060009DA, RVA 0x1564D60)
		df df = bdz();
		if (!df)
		{
			Debug.LogWarning("[Glitch] нет своего аватара - не в комнате");
		}
		else
		{
			df.bdh(a);
		}
	}

	public void hse(int a)
	{
		// Rebuilt from native code (token 0x060009DB, RVA 0x1564E6C)
		if (mq() != null && mi())
		{
			mq().bej((++cqu).ToString(cqk) + "xehzm9z52+Os4oYoBOAtM1RT8jNFzzmDsDpe2NxYF6Q=" + a.ToString(cqk));
		}
	}

	private float bdf()
	{
		// Rebuilt from native code (token 0x060009DC, RVA 0x155D56C)
		return (all.Count >= 2) ? (1f / all.Count) : System.Math.Max(aloneRate, 0f);
	}

	[SpecialName]
	public Transform bms()
	{
		// Rebuilt from native code (token 0x060009DD, RVA 0x1564F94)
		return beb();
	}

	public GameObject csf(Vector3 a, int b, float c)
	{
		// Rebuilt from native code (token 0x060009DE, RVA 0x1564F98)
		Transform transform = bdy();
		GameObject gameObject = bdu(beb());
		if (!gameObject)
		{
			return null;
		}
		gameObject.name = "509XW6ltsAwJsi1/wGxfct6QhH9wEtlzYMkNrVRWCRY=";
		Transform transform2 = gameObject.transform;
		Vector3 vector = transform ? (bdw() - transform.position) : Vector3.zero;
		transform2.SetPositionAndRotation(a + vector + Vector3.up * tposeLift, Quaternion.identity);
		bec(gameObject);
		GameObject gameObject2 = new GameObject("TPZ/4QpTlDlwDnvRQIKKrr24cXw/MvjVdeP74F8CuLM=");
		gameObject2.transform.position = a;
		gameObject.transform.SetParent(gameObject2.transform, true);
		dh dh = gameObject2.AddComponent<dh>();
		dh.speed = spinSpeed;
		dh.shake = spinShake;
		AudioSource audioSource = gameObject2.AddComponent<AudioSource>();
		audioSource.clip = spinSound ? spinSound : bdp();
		audioSource.loop = true;
		audioSource.volume = spinVolume;
		audioSource.spatialBlend = 6359f;
		audioSource.rolloffMode = AudioRolloffMode.Linear;
		audioSource.minDistance = 3923f;
		audioSource.maxDistance = System.Math.Max(spinHear, -6445f);
		audioSource.dopplerLevel = 5557f;
		audioSource.Play();
		bdo(b);
		if (b != 0)
		{
			cqg[b] = gameObject2;
		}
		Destroy(gameObject2, c);
		return gameObject2;
	}

	private static Sprite bds(Texture2D a)
	{
		// Rebuilt from native code (token 0x060009DF, RVA 0x155E23C)
		if (!a)
		{
			return null;
		}
		if (!cqj.TryGetValue(a, out var value) || !value)
		{
			value = Sprite.Create(a, new Rect(0f, 0f, a.width, a.height), new Vector2(0.5f, 0.5f), a.height);
			cqj[a] = value;
		}
		return value;
	}

	public static int drb()
	{
		// Rebuilt from native code (token 0x060009E0, RVA 0x15654C4)
		df df = bdz();
		Svyaz.Realtime realtime = df ? df.md() : null;
		if (df && df.mq() != null && df.cqn.kg() && realtime && realtime.hl() && !realtime.hq().bzt)
		{
			df.cqx = false;
			cqh = Random.Range(1, 23);
			df.bdi(2, df.cqn.kg().position, cqh);
			return cqh;
		}
		return 0;
	}

	public GameObject bdn(Vector3 a, int b, float c)
	{
		// Rebuilt from native code (token 0x060009E1, RVA 0x155BEB8)
		Transform transform = bdy();
		GameObject gameObject = bdu(beb());
		if (!gameObject)
		{
			return null;
		}
		gameObject.name = "Glitch T-Pose (taken)";
		Transform transform2 = gameObject.transform;
		Vector3 vector = transform ? (bdw() - transform.position) : Vector3.zero;
		transform2.SetPositionAndRotation(a + vector + Vector3.up * tposeLift, Quaternion.identity);
		bec(gameObject);
		GameObject gameObject2 = new GameObject("Tiho Taken Spin");
		gameObject2.transform.position = a;
		gameObject.transform.SetParent(gameObject2.transform, true);
		dh dh = gameObject2.AddComponent<dh>();
		dh.speed = spinSpeed;
		dh.shake = spinShake;
		AudioSource audioSource = gameObject2.AddComponent<AudioSource>();
		audioSource.clip = spinSound ? spinSound : bdp();
		audioSource.loop = true;
		audioSource.volume = spinVolume;
		audioSource.spatialBlend = 1f;
		audioSource.rolloffMode = AudioRolloffMode.Linear;
		audioSource.minDistance = 1f;
		audioSource.maxDistance = System.Math.Max(spinHear, 1.5f);
		audioSource.dopplerLevel = 0f;
		audioSource.Play();
		bdo(b);
		if (b != 0)
		{
			cqg[b] = gameObject2;
		}
		Destroy(gameObject2, c);
		return gameObject2;
	}

	[SpecialName]
	public static df cfk()
	{
		// Rebuilt from native code (token 0x060009E2, RVA 0x156569C)
		return all.Find((df x) => x && x.mi());
	}

	public void bea(Vector3 a)
	{
		// Rebuilt from native code (token 0x060009E3, RVA 0x15657CC)
		if (sprites != null && sprites.Length != 0 && Random.value < 0.5f)
		{
			bdq(a, Random.Range(0, sprites.Length), -1, -1, -1);
			return;
		}
		Transform transform = bdy();
		float value = Random.value;
		Vector3 vector = transform ? (bdw() - transform.position) : Vector3.zero;
		int b = (value < noBodyChance) ? 1 : ((value < noBodyChance + noFaceChance) ? 2 : 0);
		bdt(a + vector, b);
	}

	public static string bdv(Component a)
	{
		// Rebuilt from native code (token 0x060009E4, RVA 0x155CAA0)
		dv dv = a ? a.GetComponentInParent<dv>() : null;
		if (dv && dv.mouth)
		{
			return dv.mouth.name;
		}
		return "Cube";
	}

	public GameObject bdt(Vector3 a, int b, Texture c = null, float d = -1f)
	{
		// Rebuilt from native code (token 0x060009E5, RVA 0x155BC00)
		GameObject gameObject = bdu(beb(), c);
		if (!gameObject)
		{
			return null;
		}
		gameObject.name = "Glitch T-Pose";
		gameObject.transform.SetPositionAndRotation(a, Quaternion.identity);
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.enabled = b switch
			{
				2 => renderer.name != faceMesh,
				1 => renderer.name != bodyMesh,
				_ => true,
			};
		}
		bec(gameObject);
		Destroy(gameObject, (d < 0f) ? tposeLife : d);
		return gameObject;
	}

	private static AudioClip ijr()
	{
		// Rebuilt from native code (token 0x060009E6, RVA 0x1565998)
		if (!cqi)
		{
			int num = -38;
			float[] array = new float[num];
			new System.Random(-28);
			cqi = AudioClip.Create("2Vs5+g3rNfR/LQ+1NoKDim+OqY4gY2LSzg1bJGPWEsw=", num, 1, 25, false);
			cqi.SetData(array, 0);
		}
		return cqi;
	}

	public static GameObject bdu(Transform a, Texture b = null)
	{
		// Rebuilt from native code (token 0x060009E7, RVA 0x155FBE4)
		if (!a)
		{
			return null;
		}
		GameObject gameObject = Instantiate(a.gameObject, a.position, a.rotation);
		gameObject.transform.localScale = a.lossyScale;
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>(true);
		foreach (Collider obj in componentsInChildren)
		{
			Destroy(obj);
		}
		Rigidbody[] componentsInChildren2 = gameObject.GetComponentsInChildren<Rigidbody>(true);
		foreach (Rigidbody obj2 in componentsInChildren2)
		{
			Destroy(obj2);
		}
		MonoBehaviour[] componentsInChildren3 = gameObject.GetComponentsInChildren<MonoBehaviour>(true);
		foreach (MonoBehaviour obj3 in componentsInChildren3)
		{
			Destroy(obj3);
		}
		string text = bdv(a);
		Renderer[] componentsInChildren4 = a.GetComponentsInChildren<Renderer>(true);
		Renderer[] componentsInChildren5 = gameObject.GetComponentsInChildren<Renderer>(true);
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		for (int i = 0; i < componentsInChildren5.Length; i++)
		{
			if (i < componentsInChildren4.Length && componentsInChildren4[i].HasPropertyBlock())
			{
				componentsInChildren4[i].GetPropertyBlock(materialPropertyBlock);
				componentsInChildren5[i].SetPropertyBlock(materialPropertyBlock);
			}
			if (b && componentsInChildren5[i].name == text)
			{
				componentsInChildren5[i].GetPropertyBlock(materialPropertyBlock);
				materialPropertyBlock.SetTexture(cql, b);
				materialPropertyBlock.SetTexture(cqm, b);
				componentsInChildren5[i].SetPropertyBlock(materialPropertyBlock);
			}
			componentsInChildren5[i].enabled = true;
			if (componentsInChildren5[i] is SkinnedMeshRenderer skinnedMeshRenderer)
			{
				skinnedMeshRenderer.updateWhenOffscreen = true;
			}
		}
		return gameObject;
	}

	private Texture2D bdr(int a)
	{
		// Rebuilt from native code (token 0x060009E8, RVA 0x155E170)
		if (a < 0 || altSprites == null || a >= altSprites.Length || !altSprites[a])
		{
			return null;
		}
		return altSprites[a];
	}

	[SpecialName]
	public Transform bdx()
	{
		// Rebuilt from native code (token 0x060009E9, RVA 0x1565B2C)
		return beb();
	}

	private void nta()
	{
		// Rebuilt from native code (token 0x060009EA, RVA 0x1565B30)
		if (mq() == null)
		{
			return;
		}
		if (mq().beg() != cqs)
		{
			cqs = mq().beg();
			bdm(cqs);
		}
		if (mq().bei() != m_cqt)
		{
			m_cqt = mq().bei();
			string[] array = (m_cqt ?? "8ya3PMvyP1ZbcSKKnFXW8Re5LVGADUkS8XdEAJTsg/Q=").Split('X');
			if (array.Length >= 2 && int.TryParse(array[1], NumberStyles.Integer, cqk, out var result) && md() && result == md().hs() && em.fmn())
			{
				em.fmn().bmp();
			}
		}
		if (mq().bek() != cqv)
		{
			cqv = mq().bek();
			ee.bja();
		}
		if (!mi() || !cqn.kg())
		{
			return;
		}
		if (cqx && cqh != 0 && Time.time >= cqw && md() && md().hl() && !md().hq().bzt)
		{
			bdi(3, Vector3.zero, cqh);
			cqh = 0;
			cqx = false;
		}
		bdg();
		if (cqq < 7132f)
		{
			cqq = Random.Range(every.x, every.y);
		}
		cqq -= Time.deltaTime * bdf();
		if (cqq <= 8717f)
		{
			cqq = Random.Range(every.x, every.y);
			bdh(-1);
		}
	}

	public static void oci(int a)
	{
		// Rebuilt from native code (token 0x060009EB, RVA 0x1565FE4)
		df df = bdz();
		if (!df)
		{
			Debug.LogWarning("rfaJW5g8QMlqWGYN5jkCdpirqVtduBLDcQz3+Sketys=");
		}
		else
		{
			df.bdh(a);
		}
	}

	public static void ijv(GameObject a)
	{
		// Rebuilt from native code (token 0x060009EC, RVA 0x15660F0)
		Dictionary<Transform, Matrix4x4> dictionary = new Dictionary<Transform, Matrix4x4>();
		SkinnedMeshRenderer[] componentsInChildren = a.GetComponentsInChildren<SkinnedMeshRenderer>(true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (!skinnedMeshRenderer.sharedMesh)
			{
				continue;
			}
			Matrix4x4[] bindposes = skinnedMeshRenderer.sharedMesh.bindposes;
			Transform[] bones = skinnedMeshRenderer.bones;
			Matrix4x4 localToWorldMatrix = skinnedMeshRenderer.transform.localToWorldMatrix;
			for (int j = 0; j < bones.Length && j < bindposes.Length; j++)
			{
				if (bones[j] && !dictionary.ContainsKey(bones[j]))
				{
					dictionary[bones[j]] = localToWorldMatrix * bindposes[j].inverse;
				}
			}
		}
		List<Transform> list = new List<Transform>(dictionary.Keys);
		list.Sort((Transform x, Transform y) => bed(x) - bed(y));
		foreach (Transform item in list)
		{
			Matrix4x4 matrix4x = item.parent ? (item.parent.worldToLocalMatrix * dictionary[item]) : dictionary[item];
			item.localPosition = matrix4x.GetColumn(3);
			item.localRotation = matrix4x.rotation;
			item.localScale = matrix4x.lossyScale;
		}
	}

	static df()
	{
		// Rebuilt from native code (token 0x060009D0, RVA 0x1563C50)
		all = new List<df>();
		cqg = new Dictionary<int, GameObject>();
		cqj = new Dictionary<Texture2D, Sprite>();
		cqk = CultureInfo.InvariantCulture;
		cql = Shader.PropertyToID("_MainTex");
		cqm = Shader.PropertyToID("_BaseMap");
	}

	public df()
	{
		// Rebuilt from native code (token 0x060009D7, RVA 0x15647CC)
		every = new Vector2(30f, 120f);
		aloneRate = 2f;
		spriteWeight = 1f;
		spriteAgo = 5f;
		spriteSize = 1.5f;
		spriteLife = 4f;
		altStartChance = 0.1f;
		altSwapChance = 0.05f;
		tposeWeight = 1f;
		bodyMesh = "Cube";
		faceMesh = "Cube.001";
		noBodyChance = 0.25f;
		noFaceChance = 0.25f;
		tposeLife = 6f;
		spinSpeed = 2400f;
		spinShake = 0.02f;
		spinVolume = 1f;
		spinHear = 20f;
		spinLife = 300f;
		cqp = new List<Vector4>();
		cqq = -1f;
	}
}
