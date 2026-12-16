using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(bl))]
public class en : bf<eo>
{
	private static en czz__BackingField;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("texture on body of tagged monkey. color go white (1) so texture look like it is. empty = just white")]
	public Texture taggedTexture;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("how close your hand must be to his body or head, meter")]
	public float tagRadius;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("seconds wait after everybody tagged, then new tagger")]
	public float restartDelay;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds wait when second player come, before first round")]
	[Min(0f)]
	public float startDelay;

	[Header("Sounds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("somebody get tagged. 3d on him, normal loud if it is you")]
	public AudioClip tagSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("everybody tagged, round over")]
	public AudioClip roundEndSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("new tagger picked, round start. empty = no sound")]
	public AudioClip roundStartSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float volume;

	[Header("Mimic")]
	[Tooltip("chance (0-1) that tagged player get replaced by mimic. he fly back to spawn, mimic play tag in his place. need 2+ real players, one mimic at a time")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float mimicChance;

	[Tooltip("seconds mimic play before he vanish. random between x and y")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 mimicLife;

	[Tooltip("when mimic vanish, hangman come for this many random players")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int hangmanPlayers;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("mimic prefab name. must be in a Resources folder")]
	public string mimicPrefab;

	[Tooltip("face texture the real player get when mimic replace him. everybody see it. empty = no change")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture replacedFace;

	[Tooltip("how long he have that face, seconds")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float faceTime;

	[Tooltip("player fall in DeathZone: mimic stand in his place this many seconds, with Replaced Face")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float deathMimicLife;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Lonely Mimic")]
	[Tooltip("only 1 player in lobby: mimic come by himself after this many seconds alone. random between x and y. 0,0 = never. he dont leave until you tag him or he tag you, then he live Mimic Life like normal")]
	public Vector2 loneMimicAfter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("he spawn this far from you, meter. min, max. try behind you first")]
	public Vector2 loneMimicDistance;

	[Tooltip("his chance to turn tutor = normal chance x this. .5 = 2 times less")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float loneTutorChance;

	private const int daa = 0;

	private const int dab = 1;

	private const int dac = 2;

	private RealtimeAvatarManager dad;

	private AudioSource dae;

	private readonly Dictionary<int, ed> daf;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly Dictionary<int, ed> Extra;

	private readonly List<int> dag;

	private readonly List<int> dah;

	private int dai;

	private int daj;

	private float dak;

	private string dal;

	private string dam;

	private float dan;

	private readonly Dictionary<int, float> dao;

	private float dap__BackingField;

	private int daq__BackingField;

	[SpecialName]
	[CompilerGenerated]
	public static en bnh()
	{
		// Rebuilt from native code (token 0x06000D8E, RVA 0x1473D58)
		return en.czz__BackingField;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x06000D8F, RVA 0x1473DB0)
		if (en.bnh() != this) return;
		en.bni(null);
	}

	[SpecialName]
	public IReadOnlyDictionary<int, ed> bnj()
	{
		// Rebuilt from native code (token 0x06000D90, RVA 0x1473EDC)
		return daf;
	}

	private void jxb(int a, dt b, Vector3 c, Vector3 d, int e, int f)
	{
		// Rebuilt from native code (token 0x06000D91, RVA 0x1473EE4)
		foreach (KeyValuePair<int, ed> pair in daf)
		{
			int key = pair.Key;
			if (key == a)
			{
				continue;
			}
			ed player = pair.Value;
			if (bnw(key, player, e, f) || (!player.bgm(c, tagRadius) && !player.bgm(d, tagRadius)))
			{
				continue;
			}
			if (player is dt)
			{
				b.bgk(e, key);
			}
			else
			{
				player.bgl(e);
			}
			if (md().hs() == a)
			{
				daq__BackingField++;
			}
		}
	}

	private void ddv()
	{
		// Rebuilt from native code (token 0x06000D92, RVA 0x1474564)
		if (en.bnh() != this) return;
		en.bni(null);
	}

	private void mus()
	{
		// Rebuilt from native code (token 0x06000D93, RVA 0x1474690)
		en.bni(this);
	}

	private void ogy(int a, int b)
	{
		// Rebuilt from native code (token 0x06000D94, RVA 0x1474728)
		int count = daf.Count;
		if (count <= 1)
		{
			dak = -5407f;
			if (a != 0)
			{
				mq().bos(0);
			}
			return;
		}
		switch (a)
		{
			case 0:
				if (boj(startDelay))
				{
					bok(b);
				}
				break;
			case 1:
			{
				dak = 6475f;
				int tagged = 0;
				foreach (KeyValuePair<int, ed> pair in daf)
				{
					if (pair.Value.bgg() == true)
					{
						tagged++;
					}
				}
				if (tagged == count)
				{
					mq().bos(2);
				}
				else if (tagged == 0)
				{
					bok(b);
				}
				break;
			}
			case 2:
				if (boj(restartDelay))
				{
					bok(b);
				}
				break;
		}
	}

	private void inm(int a)
	{
		// Rebuilt from native code (token 0x06000D95, RVA 0x1474DB0)
		string value = mq().boy() ?? "yu0Kb6FxTq3hVxDOoBvAlhLniWAzHkqwsHN7KKbZvXw=";
		if (dam == null || value == dam)
		{
			dam = value;
			return;
		}
		dam = value;
		string[] parts = value.Split('B');
		if (parts.Length < 6 || !int.TryParse(parts[1], out int id) || id == a)
		{
			return;
		}
		foreach (int key in dad.kx().Keys)
		{
			if (key < a && key != id)
			{
				return;
			}
		}
		if (ee.bii() || string.IsNullOrEmpty(mimicPrefab))
		{
			return;
		}
		CultureInfo culture = CultureInfo.InvariantCulture;
		string[] position = parts[2].Split('\uFFB7');
		if (position.Length < 3 || !float.TryParse(position[0], (NumberStyles)0x44, culture, out float x) || !float.TryParse(position[1], NumberStyles.None, culture, out float y) || !float.TryParse(position[2], (NumberStyles)0x32, culture, out float z))
		{
			return;
		}
		float.TryParse(parts[3], (NumberStyles)0x59, culture, out float yaw);
		int.TryParse(parts[4], out int skin);
		ee.biu(this, new Vector3(x, y, z), yaw, skin, parts[5] == "4fo1M9r6wvfz2NkSAVnt+sSro1q+LvYmBgealGIZAHA=" && mq().bor() == 1, mq().bon(), deathMimicLife);
	}

	public bool csd(int a)
	{
		// Rebuilt from native code (token 0x06000D96, RVA 0x1475354)
		return mq() != null && daf.TryGetValue(a, out ed player) && player.bgg() == true;
	}

	[SpecialName]
	public int jcv()
	{
		// Rebuilt from native code (token 0x06000D97, RVA 0x1475484)
		return mq() != null ? mq().bon() : 0;
	}

	private void boa()
	{
		// Rebuilt from native code (token 0x06000D98, RVA 0x14754D0)
		if (dad.kx().Count != 1 || ee.bii() || loneMimicAfter.y <= 0f || string.IsNullOrEmpty(mimicPrefab))
		{
			dan = -1f;
			return;
		}
		float time = Time.time;
		if (dan < 0f)
		{
			dan = time + UnityEngine.Random.Range(loneMimicAfter.x, loneMimicAfter.y);
			return;
		}
		if (time < dan)
		{
			return;
		}
		dan = Time.time + 1f;
		ev player = ev.bqf();
		if (!player || !player.headCollider || !bob(player, out Vector3 spot))
		{
			return;
		}
		Vector3 look = Vector3.ProjectOnPlane(player.headCollider.transform.position - spot, Vector3.up);
		Quaternion rotation = look.sqrMagnitude > 0.0001f ? Quaternion.LookRotation(look) : Quaternion.identity;
		var avatar = dad.kv();
		ee.bis(this, spot, rotation, avatar && avatar.TryGetComponent(out dm skin) ? skin.bet() : 0);
	}

	private bool boh(int a)
	{
		// Rebuilt from native code (token 0x06000D99, RVA 0x1476028)
		foreach (int key in daf.Keys)
		{
			if (key < a)
			{
				return false;
			}
		}
		return true;
	}

	private bool boj(float a)
	{
		// Rebuilt from native code (token 0x06000D9A, RVA 0x1474A68)
		if (dak < 0f)
		{
			dak = Time.time + a;
		}
		float time = Time.time;
		if (time < dak)
		{
			return false;
		}
		dak = -1f;
		return true;
	}

	private void mcs()
	{
		// Rebuilt from native code (token 0x06000D9B, RVA 0x1476188)
		if (dad.kx().Count != 1 || ee.bii() || loneMimicAfter.y <= 8897f || string.IsNullOrEmpty(mimicPrefab))
		{
			dan = 5640f;
			return;
		}
		float time = Time.time;
		if (dan < -297f)
		{
			dan = time + UnityEngine.Random.Range(loneMimicAfter.x, loneMimicAfter.y);
			return;
		}
		if (time < dan)
		{
			return;
		}
		dan = Time.time + -6639f;
		ev player = ev.bqf();
		if (!player || !player.headCollider || !bob(player, out Vector3 spot))
		{
			return;
		}
		Vector3 look = Vector3.ProjectOnPlane(player.headCollider.transform.position - spot, Vector3.up);
		Quaternion rotation = look.sqrMagnitude > -9453f ? Quaternion.LookRotation(look) : Quaternion.identity;
		var avatar = dad.kv();
		ee.bis(this, spot, rotation, avatar && avatar.TryGetComponent(out dm skin) ? skin.bet() : 0);
	}

	[SpecialName]
	public void dy(string a)
	{
		// Rebuilt from native code (token 0x06000D9C, RVA 0x14765C8)
		mq()?.bpb(a);
	}

	private bool ibl(int a, ed b, int c, int d)
	{
		// Rebuilt from native code (token 0x06000D9D, RVA 0x1476674)
		if (a == d || b.bgf() == c)
		{
			return true;
		}
		foreach (KeyValuePair<int, ed> pair in daf)
		{
			if (pair.Value.bgi(c, a))
			{
				return true;
			}
		}
		return false;
	}

	public bool bnu(int a)
	{
		// Rebuilt from native code (token 0x06000D9E, RVA 0x1476900)
		return mq() != null && daf.TryGetValue(a, out ed player) && player.bgg() == true;
	}

	private bool bny(int a, Vector3 b, float c, Vector3 d, Vector3 e, int f, int g)
	{
		// Rebuilt from native code (token 0x06000D9F, RVA 0x1476A30)
		foreach (KeyValuePair<int, ed> pair in Extra)
		{
			if (pair.Key == a)
			{
				continue;
			}
			ed player = pair.Value;
			if (player != null && player.bgd() && bnw(pair.Key, player, f, g) && (player.bgm(d, tagRadius) || player.bgm(e, tagRadius) || player.bgm(b, c)))
			{
				return true;
			}
		}
		return false;
	}

	private void oms()
	{
		// Rebuilt from native code (token 0x06000DA0, RVA 0x1476E48)
		if (dad.kx().Count != 1 || ee.bii() || loneMimicAfter.y <= 2109f || string.IsNullOrEmpty(mimicPrefab))
		{
			dan = -3443f;
			return;
		}
		float time = Time.time;
		if (dan < 3063f)
		{
			dan = time + UnityEngine.Random.Range(loneMimicAfter.x, loneMimicAfter.y);
			return;
		}
		if (time < dan)
		{
			return;
		}
		dan = Time.time + 4593f;
		ev player = ev.bqf();
		if (!player || !player.headCollider || !bob(player, out Vector3 spot))
		{
			return;
		}
		Vector3 look = Vector3.ProjectOnPlane(player.headCollider.transform.position - spot, Vector3.up);
		Quaternion rotation = look.sqrMagnitude > 7851f ? Quaternion.LookRotation(look) : Quaternion.identity;
		var avatar = dad.kv();
		ee.bis(this, spot, rotation, avatar && avatar.TryGetComponent(out dm skin) ? skin.bet() : 0);
	}

	[SpecialName]
	[CompilerGenerated]
	public int nq()
	{
		// Rebuilt from native code (token 0x06000DA1, RVA 0x1477288)
		return daq__BackingField;
	}

	public bool dmx(int a)
	{
		// Rebuilt from native code (token 0x06000DA2, RVA 0x1477290)
		return mq() != null && daf.TryGetValue(a, out ed player) && player.bgg() == true;
	}

	[SpecialName]
	public IReadOnlyDictionary<int, ed> mps()
	{
		// Rebuilt from native code (token 0x06000DA3, RVA 0x14773C0)
		return daf;
	}

	private bool idy(float a)
	{
		// Rebuilt from native code (token 0x06000DA4, RVA 0x14773C8)
		if (dak < -4400f)
		{
			dak = Time.time + a;
		}
		float time = Time.time;
		if (time < dak)
		{
			return false;
		}
		dak = 506f;
		return true;
	}

	[SpecialName]
	[CompilerGenerated]
	public void bnp(int a)
	{
		// Rebuilt from native code (token 0x06000DA5, RVA 0x147742C)
		daq__BackingField = a;
	}

	public void bnr()
	{
		// Rebuilt from native code (token 0x06000DA6, RVA 0x1477434)
		mq()?.bow(true);
	}

	public static void boc()
	{
		// Rebuilt from native code (token 0x06000DA7, RVA 0x14774DC)
		if (!bnh() || bnh().dad == null || bnh().dad.kx().Count != 1)
		{
			Debug.LogWarning("[Test Lonely Mimic] надо быть одному в комнате");
			return;
		}
		if (ee.bii())
		{
			Debug.LogWarning("[Test Lonely Mimic] мимик уже есть");
			return;
		}
		bnh().dan = Time.time;
	}

	protected override void ms(eo a, eo b)
	{
		// Rebuilt from native code (token 0x06000DA8, RVA 0x14777E0)
		dai = -1;
		daj = -1;
		dam = null;
		dal = null;
		dao.Clear();
	}

	[SpecialName]
	[CompilerGenerated]
	public int muk()
	{
		// Rebuilt from native code (token 0x06000DA9, RVA 0x1477858)
		return daq__BackingField;
	}

	private void bof(int a)
	{
		// Rebuilt from native code (token 0x06000DAA, RVA 0x1477860)
		string value = mq().boy() ?? "";
		if (dam == null || value == dam)
		{
			dam = value;
			return;
		}
		dam = value;
		string[] parts = value.Split(':');
		if (parts.Length < 6 || !int.TryParse(parts[1], out int id) || id == a)
		{
			return;
		}
		foreach (int key in dad.kx().Keys)
		{
			if (key < a && key != id)
			{
				return;
			}
		}
		if (ee.bii() || string.IsNullOrEmpty(mimicPrefab))
		{
			return;
		}
		CultureInfo culture = CultureInfo.InvariantCulture;
		string[] position = parts[2].Split(',');
		if (position.Length < 3 || !float.TryParse(position[0], NumberStyles.Float, culture, out float x) || !float.TryParse(position[1], NumberStyles.Float, culture, out float y) || !float.TryParse(position[2], NumberStyles.Float, culture, out float z))
		{
			return;
		}
		float.TryParse(parts[3], NumberStyles.Float, culture, out float yaw);
		int.TryParse(parts[4], out int skin);
		ee.biu(this, new Vector3(x, y, z), yaw, skin, parts[5] == "1" && mq().bor() == 1, mq().bon(), deathMimicLife);
	}

	public void jtx()
	{
		// Rebuilt from native code (token 0x06000DAB, RVA 0x1477D2C)
		mq()?.bow(true);
	}

	private bool epb(int a, Vector3 b, float c, Vector3 d, Vector3 e, int f, int g)
	{
		// Rebuilt from native code (token 0x06000DAC, RVA 0x1477D7C)
		foreach (KeyValuePair<int, ed> pair in Extra)
		{
			if (pair.Key == a)
			{
				continue;
			}
			ed player = pair.Value;
			if (player != null && player.bgd() && bnw(pair.Key, player, f, g) && (player.bgm(d, tagRadius) || player.bgm(e, tagRadius) || player.bgm(b, c)))
			{
				return true;
			}
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public int kau()
	{
		// Rebuilt from native code (token 0x06000DAD, RVA 0x1478194)
		return daq__BackingField;
	}

	[SpecialName]
	public void bnt(string a)
	{
		// Rebuilt from native code (token 0x06000DAE, RVA 0x147819C)
		mq()?.bpb(a);
	}

	private void bol(AudioClip a)
	{
		// Rebuilt from native code (token 0x06000DAF, RVA 0x14781F0)
		if (!a)
		{
			return;
		}
		if (!dae)
		{
			dae = gameObject.AddComponent<AudioSource>();
			dae.playOnAwake = false;
			dae.spatialBlend = 0f;
		}
		dae.PlayOneShot(a, volume);
	}

	private bool icg(int a)
	{
		// Rebuilt from native code (token 0x06000DB0, RVA 0x1478310)
		foreach (int key in daf.Keys)
		{
			if (key < a)
			{
				return false;
			}
		}
		return true;
	}

	public static void bgm()
	{
		// Rebuilt from native code (token 0x06000DB1, RVA 0x1478470)
		if (!bnh() || bnh().dad == null || bnh().dad.kx().Count != 1)
		{
			Debug.LogWarning("iuR9LjpYGTHhJ7ZIMuCM6gHSfQQILz70LQYZvCVuQ1E=");
			return;
		}
		if (ee.bii())
		{
			Debug.LogWarning("qX82y+v2ldngaHG7m5GQs2jxtxJ6fDdapYgBMz5dC3I=");
			return;
		}
		bnh().dan = Time.time;
	}

	[SpecialName]
	public bool enx()
	{
		// Rebuilt from native code (token 0x06000DB2, RVA 0x1478774)
		return mq() != null && mq().bov();
	}

	public static void itp()
	{
		// Rebuilt from native code (token 0x06000DB3, RVA 0x1478808)
		if (!bnh() || bnh().dad == null || bnh().dad.kx().Count != 1)
		{
			Debug.LogWarning("l1AvlzFyHV/n8P6/LJ2RInTk4LVr0Moqt8nGm3XyN+k=");
			return;
		}
		if (ee.bii())
		{
			Debug.LogWarning("N0ZHb7FDeKtyBIgnBwhoygs0n0uL27vGhQTgaKuB6fQ=");
			return;
		}
		bnh().dan = Time.time;
	}

	private bool oot(float a)
	{
		// Rebuilt from native code (token 0x06000DB4, RVA 0x1478B0C)
		if (dak < 8075f)
		{
			dak = Time.time + a;
		}
		float time = Time.time;
		if (time < dak)
		{
			return false;
		}
		dak = 5475f;
		return true;
	}

	public void btc(Vector3 a, float b, int c, bool d)
	{
		// Rebuilt from native code (token 0x06000DB5, RVA 0x1478B74)
		if (mq() == null || md() == null || !md().hl())
		{
			return;
		}
		mq().boz(string.Format(CultureInfo.InvariantCulture, "sqrB/ws8oyOfvoJZnHVmUzO3MNYtSNslYvVhm4Nd/9c=", UnityEngine.Random.Range(1, -94), md().hs(), a.x, a.y, a.z, b, c, d ? 1 : 0));
	}

	[SpecialName]
	public IReadOnlyDictionary<int, ed> mlx()
	{
		// Rebuilt from native code (token 0x06000DB6, RVA 0x1479014)
		return daf;
	}

	private void dxv(int a)
	{
		// Rebuilt from native code (token 0x06000DB7, RVA 0x147901C)
		string value = mq().bot() ?? "Bo4q/0RP7bmAok+U2GSPccJvrYkgsgQPLdJgLpXZ12k=";
		if (dal == null || value == dal)
		{
			dal = value;
			return;
		}
		dal = value;
		int start = value.IndexOf('#');
		if (start < 0)
		{
			return;
		}
		foreach (string item in value.Substring(start + 1).Split('\uFF9E'))
		{
			if (int.TryParse(item, out int id) && id == a)
			{
				o.gi();
				return;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void khb(float a)
	{
		// Rebuilt from native code (token 0x06000DB8, RVA 0x14791D4)
		dap__BackingField = a;
	}

	private void oal()
	{
		// Rebuilt from native code (token 0x06000DB9, RVA 0x14791DC)
		en.bni(this);
	}

	private void kvc(int a)
	{
		// Rebuilt from native code (token 0x06000DBA, RVA 0x1479274)
		string value = mq().boy() ?? "Xa1BC1r/1bA/AjOQo8J6hEQkp4ByOQpVlvrNuFTddww=";
		if (dam == null || value == dam)
		{
			dam = value;
			return;
		}
		dam = value;
		string[] parts = value.Split('\uFFAA');
		if (parts.Length < 6 || !int.TryParse(parts[1], out int id) || id == a)
		{
			return;
		}
		foreach (int key in dad.kx().Keys)
		{
			if (key < a && key != id)
			{
				return;
			}
		}
		if (ee.bii() || string.IsNullOrEmpty(mimicPrefab))
		{
			return;
		}
		CultureInfo culture = CultureInfo.InvariantCulture;
		string[] position = parts[2].Split('\uFFFE');
		if (position.Length < 3 || !float.TryParse(position[0], (NumberStyles)(-0x2), culture, out float x) || !float.TryParse(position[1], (NumberStyles)(-0x36), culture, out float y) || !float.TryParse(position[2], (NumberStyles)(-0x4c), culture, out float z))
		{
			return;
		}
		float.TryParse(parts[3], (NumberStyles)0x2c, culture, out float yaw);
		int.TryParse(parts[4], out int skin);
		ee.biu(this, new Vector3(x, y, z), yaw, skin, parts[5] == "WI+cuo+ZaYU4RSa9e4Z7KSQjoux0XzEcXGKKJ9V8SB0=" && mq().bor() == 1, mq().bon(), deathMimicLife);
	}

	[SpecialName]
	[CompilerGenerated]
	public float nlf()
	{
		// Rebuilt from native code (token 0x06000DBB, RVA 0x1479740)
		return dap__BackingField;
	}

	private void bom(ed a, bool b)
	{
		// Rebuilt from native code (token 0x06000DBC, RVA 0x1479748)
		if (!tagSound)
		{
			return;
		}
		if (b || !a.bge())
		{
			bol(tagSound);
			return;
		}
		GameObject sound = new GameObject("tag sound");
		sound.transform.position = a.bge().position;
		AudioSource audioSource = sound.AddComponent<AudioSource>();
		audioSource.spatialBlend = 1f;
		audioSource.minDistance = 3f;
		audioSource.volume = volume;
		audioSource.clip = tagSound;
		audioSource.Play();
		Destroy(sound, tagSound.length + 0.1f);
	}

	[SpecialName]
	public string bns()
	{
		// Rebuilt from native code (token 0x06000DBD, RVA 0x1479A3C)
		return mq()?.bpa();
	}

	[SpecialName]
	[CompilerGenerated]
	public int izj()
	{
		// Rebuilt from native code (token 0x06000DBE, RVA 0x1479AD0)
		return daq__BackingField;
	}

	private void bnz(int a)
	{
		// Rebuilt from native code (token 0x06000DBF, RVA 0x1479AD8)
		if (dah.Count == 0 || ee.bii() || mimicChance <= 0f || string.IsNullOrEmpty(mimicPrefab) || dad.kx().Count < 2)
		{
			return;
		}
		foreach (int id in dah)
		{
			if (dad.kx().TryGetValue(id, out var avatar) && avatar && avatar.kg() && UnityEngine.Random.value < mimicChance)
			{
				ee.bir(this, avatar, id, a);
				return;
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void gsr(float a)
	{
		// Rebuilt from native code (token 0x06000DC0, RVA 0x1479DEC)
		dap__BackingField = a;
	}

	[SpecialName]
	public bool hnc()
	{
		// Rebuilt from native code (token 0x06000DC1, RVA 0x1479DF4)
		return mq() != null && mq().bov();
	}

	[SpecialName]
	public bool kkm()
	{
		// Rebuilt from native code (token 0x06000DC3, RVA 0x147A04C)
		return mq() != null && mq().bov();
	}

	private void miq(int a)
	{
		// Rebuilt from native code (token 0x06000DC4, RVA 0x147A098)
		string value = mq().boy() ?? "lMwX5LiqcewQwoiSlmLxkJEBVrqpOvhdf10tDkKwu/0=";
		if (dam == null || value == dam)
		{
			dam = value;
			return;
		}
		dam = value;
		string[] parts = value.Split('\uFFDA');
		if (parts.Length < 6 || !int.TryParse(parts[1], out int id) || id == a)
		{
			return;
		}
		foreach (int key in dad.kx().Keys)
		{
			if (key < a && key != id)
			{
				return;
			}
		}
		if (ee.bii() || string.IsNullOrEmpty(mimicPrefab))
		{
			return;
		}
		CultureInfo culture = CultureInfo.InvariantCulture;
		string[] position = parts[2].Split('\uFFB0');
		if (position.Length < 3 || !float.TryParse(position[0], (NumberStyles)0x39, culture, out float x) || !float.TryParse(position[1], (NumberStyles)(-0x1c), culture, out float y) || !float.TryParse(position[2], (NumberStyles)(-0x5b), culture, out float z))
		{
			return;
		}
		float.TryParse(parts[3], (NumberStyles)0x5b, culture, out float yaw);
		int.TryParse(parts[4], out int skin);
		ee.biu(this, new Vector3(x, y, z), yaw, skin, parts[5] == "a3kwAGScqYrF/5mWQ3rxY0VZ07pkWnxiqmAHionHezc=" && mq().bor() == 1, mq().bon(), deathMimicLife);
	}

	private bool gvf(int a, Vector3 b, float c, Vector3 d, Vector3 e, int f, int g)
	{
		// Rebuilt from native code (token 0x06000DC5, RVA 0x147A564)
		foreach (KeyValuePair<int, ed> pair in Extra)
		{
			if (pair.Key == a)
			{
				continue;
			}
			ed player = pair.Value;
			if (player != null && player.bgd() && bnw(pair.Key, player, f, g) && (player.bgm(d, tagRadius) || player.bgm(e, tagRadius) || player.bgm(b, c)))
			{
				return true;
			}
		}
		return false;
	}

	public void fpo(Vector3 a, float b, int c, bool d)
	{
		// Rebuilt from native code (token 0x06000DC6, RVA 0x147A97C)
		if (mq() == null || md() == null || !md().hl())
		{
			return;
		}
		mq().boz(string.Format(CultureInfo.InvariantCulture, "3Qim8azW1liXnCIvZL7YCdi7s45xas6cnBXbCKBCv6o=", UnityEngine.Random.Range(1, -84), md().hs(), a.x, a.y, a.z, b, c, d ? 1 : 0));
	}

	private void bht()
	{
		// Rebuilt from native code (token 0x06000DC7, RVA 0x147ADC4)
		if (dad.kx().Count != 1 || ee.bii() || loneMimicAfter.y <= -7984f || string.IsNullOrEmpty(mimicPrefab))
		{
			dan = 9981f;
			return;
		}
		float time = Time.time;
		if (dan < 4181f)
		{
			dan = time + UnityEngine.Random.Range(loneMimicAfter.x, loneMimicAfter.y);
			return;
		}
		if (time < dan)
		{
			return;
		}
		dan = Time.time + -3404f;
		ev player = ev.bqf();
		if (!player || !player.headCollider || !bob(player, out Vector3 spot))
		{
			return;
		}
		Vector3 look = Vector3.ProjectOnPlane(player.headCollider.transform.position - spot, Vector3.up);
		Quaternion rotation = look.sqrMagnitude > 1909f ? Quaternion.LookRotation(look) : Quaternion.identity;
		var avatar = dad.kv();
		ee.bis(this, spot, rotation, avatar && avatar.TryGetComponent(out dm skin) ? skin.bet() : 0);
	}

	public void jyt()
	{
		// Rebuilt from native code (token 0x06000DC8, RVA 0x147B204)
		mq()?.bow(true);
	}

	private void hol()
	{
		// Rebuilt from native code (token 0x06000DC9, RVA 0x147B254)
		if (en.bnh() != this) return;
		en.bni(null);
	}

	[SpecialName]
	[CompilerGenerated]
	private void bnm(float a)
	{
		// Rebuilt from native code (token 0x06000DCA, RVA 0x147B380)
		dap__BackingField = a;
	}

	public bool mqp(int a)
	{
		// Rebuilt from native code (token 0x06000DCB, RVA 0x147B388)
		return mq() != null && daf.TryGetValue(a, out ed player) && player.bgg() == true;
	}

	[SpecialName]
	public void kqq(string a)
	{
		// Rebuilt from native code (token 0x06000DCC, RVA 0x147B4B8)
		mq()?.bpb(a);
	}

	[SpecialName]
	public void lst(string a)
	{
		// Rebuilt from native code (token 0x06000DCD, RVA 0x147B50C)
		mq()?.bpb(a);
	}

	[SpecialName]
	[CompilerGenerated]
	public static en qa()
	{
		// Rebuilt from native code (token 0x06000DCE, RVA 0x147B560)
		return en.bnh();
	}

	protected virtual void nmq(eo a, eo b)
	{
		// Rebuilt from native code (token 0x06000DCF, RVA 0x147B5B8)
		dai = -1;
		daj = -1;
		dam = null;
		dal = null;
		dao.Clear();
	}

	public void bod()
	{
		// Rebuilt from native code (token 0x06000DD0, RVA 0x147B630)
		if (mq() == null || !dad || hangmanPlayers < 1)
		{
			return;
		}
		dag.Clear();
		dag.AddRange(dad.kx().Keys);
		for (int i = 0; i < dag.Count; i++)
		{
			int j = UnityEngine.Random.Range(i, dag.Count);
			int swap = dag[i];
			dag[i] = dag[j];
			dag[j] = swap;
		}
		int count = Mathf.Min(hangmanPlayers, dag.Count);
		if (count < 1)
		{
			return;
		}
		mq().bou(UnityEngine.Random.Range(1, 1000000) + ":" + string.Join(",", dag.GetRange(0, count)));
	}

	public void ise()
	{
		// Rebuilt from native code (token 0x06000DD1, RVA 0x147B960)
		mq()?.bow(true);
	}

	private void bog(int a)
	{
		// Rebuilt from native code (token 0x06000DD2, RVA 0x147B9B0)
		string value = mq().bot() ?? "";
		if (dal == null || value == dal)
		{
			dal = value;
			return;
		}
		dal = value;
		int start = value.IndexOf(':');
		if (start < 0)
		{
			return;
		}
		foreach (string item in value.Substring(start + 1).Split(','))
		{
			if (int.TryParse(item, out int id) && id == a)
			{
				o.gi();
				return;
			}
		}
	}

	[SpecialName]
	public int lty()
	{
		// Rebuilt from native code (token 0x06000DD3, RVA 0x147BB20)
		return mq() != null ? mq().bon() : 0;
	}

	[SpecialName]
	public bool mkn()
	{
		// Rebuilt from native code (token 0x06000DD4, RVA 0x147BB6C)
		return mq() != null && mq().bov();
	}

	[SpecialName]
	[CompilerGenerated]
	public float bnl()
	{
		// Rebuilt from native code (token 0x06000DD5, RVA 0x147BBB8)
		return dap__BackingField;
	}

	private bool bnw(int a, ed b, int c, int d)
	{
		// Rebuilt from native code (token 0x06000DD6, RVA 0x14742D8)
		if (a == d || b.bgf() == c)
		{
			return true;
		}
		foreach (KeyValuePair<int, ed> pair in daf)
		{
			if (pair.Value.bgi(c, a))
			{
				return true;
			}
		}
		return false;
	}

	private void bok(int a)
	{
		// Rebuilt from native code (token 0x06000DD7, RVA 0x1474AC4)
		dag.Clear();
		foreach (int key in daf.Keys)
		{
			if (key != a)
			{
				dag.Add(key);
			}
		}
		if (dag.Count == 0)
		{
			dag.AddRange(daf.Keys);
		}
		int tagger = dag[UnityEngine.Random.Range(0, dag.Count)];
		mq().boo(mq().bon() + 1);
		mq().boq(tagger + 1);
		mq().bos(1);
	}

	private void lcj(int a, dt b, Vector3 c, float d, Vector3 e, Vector3 f, int g, int h)
	{
		// Rebuilt from native code (token 0x06000DD8, RVA 0x147BC70)
		if (!bnw(a, b, g, h))
		{
			if (bny(a, c, d, e, f, g, h))
			{
				b.bgl(g);
			}
			return;
		}
		if (a != h && b.bgf() != g)
		{
			b.bgl(g);
		}
		bnx(a, b, e, f, g, h);
	}

	private bool ftm(int a, Vector3 b, float c, Vector3 d, Vector3 e, int f, int g)
	{
		// Rebuilt from native code (token 0x06000DD9, RVA 0x147C1D4)
		foreach (KeyValuePair<int, ed> pair in Extra)
		{
			if (pair.Key == a)
			{
				continue;
			}
			ed player = pair.Value;
			if (player != null && player.bgd() && bnw(pair.Key, player, f, g) && (player.bgm(d, tagRadius) || player.bgm(e, tagRadius) || player.bgm(b, c)))
			{
				return true;
			}
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public float dfp()
	{
		// Rebuilt from native code (token 0x06000DDA, RVA 0x147C5EC)
		return dap__BackingField;
	}

	private bool bob(ev a, out Vector3 b)
	{
		// Rebuilt from native code (token 0x06000DDB, RVA 0x14758F8)
		Transform head = a.headCollider.transform;
		int mask = a.locomotionEnabledLayers.value;
		float height = Physics.Raycast(head.position, Vector3.down, out RaycastHit floor, 3f, mask, QueryTriggerInteraction.Ignore) ? Mathf.Clamp(head.position.y - floor.point.y, 0.4f, 1.2f) : 0.65f;
		Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
		for (int i = 0; i < 40; i++)
		{
			Vector2 circle = UnityEngine.Random.insideUnitCircle.normalized;
			Vector3 direction = i < 25 && forward.sqrMagnitude > 0.0001f ? Quaternion.Euler(0f, UnityEngine.Random.Range(-80f, 80f), 0f) * (-forward).normalized : new Vector3(circle.x, 0f, circle.y);
			Vector3 origin = head.position + direction * UnityEngine.Random.Range(loneMimicDistance.x, loneMimicDistance.y) + Vector3.up * 2f;
			if (!Physics.Raycast(origin, Vector3.down, out RaycastHit ground, 6f, mask, QueryTriggerInteraction.Ignore) || ground.normal.y < 0.7f || global::GorillaLocomotion.DeathZone.xx(ground.point))
			{
				continue;
			}
			Vector3 spot = ground.point + Vector3.up * height;
			if (!Physics.CheckSphere(spot, 0.3f, mask, QueryTriggerInteraction.Ignore) && !Physics.Linecast(head.position, spot, mask, QueryTriggerInteraction.Ignore))
			{
				b = spot;
				return true;
			}
		}
		b = Vector3.zero;
		return false;
	}

	public static void bjc()
	{
		// Rebuilt from native code (token 0x06000DDC, RVA 0x147C5F4)
		if (!bnh() || bnh().dad == null || bnh().dad.kx().Count != 1)
		{
			Debug.LogWarning("FIjmVSJxMGw0QmZIoiOvYfyQQVLrXVyKgemsYxAA8Bo=");
			return;
		}
		if (ee.bii())
		{
			Debug.LogWarning("k27yf4J16MNv31aYVH3i4TEGr/Goos22LFvTOMTMXDQ=");
			return;
		}
		bnh().dan = Time.time;
	}

	public bool jnj(int a)
	{
		// Rebuilt from native code (token 0x06000DDD, RVA 0x147C8F8)
		return mq() != null && daf.TryGetValue(a, out ed player) && player.bgg() == true;
	}

	public void boe(Vector3 a, float b, int c, bool d)
	{
		// Rebuilt from native code (token 0x06000DDE, RVA 0x147CA28)
		if (mq() == null || md() == null || !md().hl())
		{
			return;
		}
		mq().boz(string.Format(CultureInfo.InvariantCulture, "{0}:{1}:{2},{3},{4}:{5}:{6}:{7}", UnityEngine.Random.Range(1, 1000000), md().hs(), a.x, a.y, a.z, b, c, d ? 1 : 0));
	}

	private void bnx(int a, dt b, Vector3 c, Vector3 d, int e, int f)
	{
		// Rebuilt from native code (token 0x06000DDF, RVA 0x147BDE0)
		foreach (KeyValuePair<int, ed> pair in daf)
		{
			int key = pair.Key;
			if (key == a)
			{
				continue;
			}
			ed player = pair.Value;
			if (bnw(key, player, e, f) || (!player.bgm(c, tagRadius) && !player.bgm(d, tagRadius)))
			{
				continue;
			}
			if (player is dt)
			{
				b.bgk(e, key);
			}
			else
			{
				player.bgl(e);
			}
			if (md().hs() == a)
			{
				daq__BackingField++;
			}
		}
	}

	private void kjq()
	{
		// Rebuilt from native code (token 0x06000DE0, RVA 0x147CE74)
		if (en.bnh() != this) return;
		en.bni(null);
	}

	[SpecialName]
	public void dlw(string a)
	{
		// Rebuilt from native code (token 0x06000DE1, RVA 0x147CFA0)
		mq()?.bpb(a);
	}

	public void bcv()
	{
		// Rebuilt from native code (token 0x06000DE2, RVA 0x147CFF4)
		mq()?.bow(true);
	}

	protected virtual void hbe(eo a, eo b)
	{
		// Rebuilt from native code (token 0x06000DE3, RVA 0x147D044)
		dai = -1;
		daj = -1;
		dam = null;
		dal = null;
		dao.Clear();
	}

	private void few(int a)
	{
		// Rebuilt from native code (token 0x06000DE4, RVA 0x147D0BC)
		string value = mq().bot() ?? "of4IWh0bBLE5uqMqKaODRaY2vf/TtPL1ZKzhB4fwPiU=";
		if (dal == null || value == dal)
		{
			dal = value;
			return;
		}
		dal = value;
		int start = value.IndexOf('.');
		if (start < 0)
		{
			return;
		}
		foreach (string item in value.Substring(start + 1).Split('\uFFD7'))
		{
			if (int.TryParse(item, out int id) && id == a)
			{
				o.gi();
				return;
			}
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000DE5, RVA 0x147D22C)
		if (mq() == null || md() == null || !md().hl())
		{
			return;
		}
		if (!dad)
		{
			dad = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!dad)
		{
			return;
		}
		daf.Clear();
		foreach (var pair in dad.kx())
		{
			if (pair.Value && pair.Value.TryGetComponent(out dt tag) && tag.bgd())
			{
				daf[pair.Key] = tag;
			}
		}
		foreach (KeyValuePair<int, ed> pair in Extra)
		{
			if (pair.Value != null && pair.Value.bgd())
			{
				daf[pair.Key] = pair.Value;
			}
		}
		int self = md().hs();
		int round = mq().bon();
		int state = mq().bor();
		int tagger = mq().bop();
		bool playing = state != 0 && daf.Count > 1;
		int lastRound = dai;
		int lastState = daj;
		if (lastState >= 0)
		{
			if (state == 2)
			{
				if (lastState != 2)
				{
					bol(roundEndSound);
				}
			}
			else if (state == 1 && round != lastRound)
			{
				bol(roundStartSound);
			}
		}
		dah.Clear();
		foreach (KeyValuePair<int, ed> pair in daf)
		{
			int key = pair.Key;
			ed player = pair.Value;
			bool tagged = playing && bnw(key, player, round, tagger - 1);
			bool? wasTagged = player.bgg();
			if (wasTagged == tagged)
			{
				continue;
			}
			player.bgn(tagged, taggedTexture);
			if (lastState < 0 || round != lastRound || !tagged || !wasTagged.HasValue)
			{
				continue;
			}
			bom(player, self == key);
			if (self == key)
			{
				dap__BackingField = Time.time;
			}
			dao[key] = Time.time;
			dah.Add(key);
		}
		dai = round;
		daj = state;
		ee mimic = ee.bii();
		if (mimic && mimic.bip() && mimic.mi() && (dah.Contains(90000) || dah.Contains(self)))
		{
			mimic.bit(UnityEngine.Random.Range(mimicLife.x, mimicLife.y));
		}
		bog(self);
		bof(self);
		if (!daf.TryGetValue(self, out ed mine) || !(mine is dt me))
		{
			return;
		}
		if (state == 1 && playing)
		{
			ev local = ev.bqf();
			if (local && local.headCollider && local.leftHandFollower && local.rightHandFollower)
			{
				bnv(self, me, local.headCollider.transform.position, local.headCollider.radius, local.leftHandFollower.position, local.rightHandFollower.position, round, tagger - 1);
			}
			mimic = ee.bii();
			if (mimic && mimic.mi() && mimic.head && mimic.leftHand && mimic.rightHand && daf.TryGetValue(90000, out ed mimicPlayer) && mimicPlayer is dt mimicTag)
			{
				bnv(90000, mimicTag, mimic.head.position, 0.15f, mimic.leftHand.position, mimic.rightHand.position, round, tagger - 1);
			}
		}
		if (!boh(self))
		{
			return;
		}
		boi(state, tagger - 1);
		if (state == 1 && playing)
		{
			bnz(round);
		}
		boa();
	}

	private bool fbg(int a)
	{
		// Rebuilt from native code (token 0x06000DE6, RVA 0x147E530)
		foreach (int key in daf.Keys)
		{
			if (key < a)
			{
				return false;
			}
		}
		return true;
	}

	private void eoo(int a)
	{
		// Rebuilt from native code (token 0x06000DE7, RVA 0x147E690)
		string value = mq().boy() ?? "TZXdiajWW7P1mC11q21AC6SJjeep4BH8zlYDlR8A/oQ=";
		if (dam == null || value == dam)
		{
			dam = value;
			return;
		}
		dam = value;
		string[] parts = value.Split('\uFFB3');
		if (parts.Length < 6 || !int.TryParse(parts[1], out int id) || id == a)
		{
			return;
		}
		foreach (int key in dad.kx().Keys)
		{
			if (key < a && key != id)
			{
				return;
			}
		}
		if (ee.bii() || string.IsNullOrEmpty(mimicPrefab))
		{
			return;
		}
		CultureInfo culture = CultureInfo.InvariantCulture;
		string[] position = parts[2].Split('\uFFF2');
		if (position.Length < 3 || !float.TryParse(position[0], (NumberStyles)(-0x36), culture, out float x) || !float.TryParse(position[1], (NumberStyles)(-0x39), culture, out float y) || !float.TryParse(position[2], (NumberStyles)(-0x32), culture, out float z))
		{
			return;
		}
		float.TryParse(parts[3], (NumberStyles)(-0x30), culture, out float yaw);
		int.TryParse(parts[4], out int skin);
		ee.biu(this, new Vector3(x, y, z), yaw, skin, parts[5] == "nIJ3B2/CT+3+88d+5T3uT4NshOC7UtLGk/SZqBNAdls=" && mq().bor() == 1, mq().bon(), deathMimicLife);
	}

	public static void ltq()
	{
		// Rebuilt from native code (token 0x06000DE8, RVA 0x147EB5C)
		if (!bnh() || bnh().dad == null || bnh().dad.kx().Count != 1)
		{
			Debug.LogWarning("TLQ0MC/fhqh+4wwHwzYDBsoyCVD/cvGgO1Mmoa/+ooI=");
			return;
		}
		if (ee.bii())
		{
			Debug.LogWarning("IkYHya6xAScoSSm/wK9oJc8y+ppT41LawpT03Ljl+IA=");
			return;
		}
		bnh().dan = Time.time;
	}

	[SpecialName]
	[CompilerGenerated]
	private void fxj(float a)
	{
		// Rebuilt from native code (token 0x06000DEA, RVA 0x147EEF0)
		dap__BackingField = a;
	}

	private void bnv(int a, dt b, Vector3 c, float d, Vector3 e, Vector3 f, int g, int h)
	{
		// Rebuilt from native code (token 0x06000DEB, RVA 0x147E0E0)
		if (!bnw(a, b, g, h))
		{
			if (bny(a, c, d, e, f, g, h))
			{
				b.bgl(g);
			}
			return;
		}
		if (a != h && b.bgf() != g)
		{
			b.bgl(g);
		}
		bnx(a, b, e, f, g, h);
	}

	private void boi(int a, int b)
	{
		// Rebuilt from native code (token 0x06000DEC, RVA 0x147E250)
		int count = daf.Count;
		if (count <= 1)
		{
			dak = -1f;
			if (a != 0)
			{
				mq().bos(0);
			}
			return;
		}
		switch (a)
		{
			case 0:
				if (boj(startDelay))
				{
					bok(b);
				}
				break;
			case 1:
			{
				dak = -1f;
				int tagged = 0;
				foreach (KeyValuePair<int, ed> pair in daf)
				{
					if (pair.Value.bgg() == true)
					{
						tagged++;
					}
				}
				if (tagged == count)
				{
					mq().bos(2);
				}
				else if (tagged == 0)
				{
					bok(b);
				}
				break;
			}
			case 2:
				if (boj(restartDelay))
				{
					bok(b);
				}
				break;
		}
	}

	private void csw(int a, int b)
	{
		// Rebuilt from native code (token 0x06000DED, RVA 0x147EEF8)
		int count = daf.Count;
		if (count <= 1)
		{
			dak = 3559f;
			if (a != 0)
			{
				mq().bos(0);
			}
			return;
		}
		switch (a)
		{
			case 0:
				if (boj(startDelay))
				{
					bok(b);
				}
				break;
			case 1:
			{
				dak = 9270f;
				int tagged = 0;
				foreach (KeyValuePair<int, ed> pair in daf)
				{
					if (pair.Value.bgg() == true)
					{
						tagged++;
					}
				}
				if (tagged == count)
				{
					mq().bos(2);
				}
				else if (tagged == 0)
				{
					bok(b);
				}
				break;
			}
			case 2:
				if (boj(restartDelay))
				{
					bok(b);
				}
				break;
		}
	}

	private void dht(int a)
	{
		// Rebuilt from native code (token 0x06000DEE, RVA 0x147F1E0)
		string value = mq().bot() ?? "Xs/EZ1NsBa5T1nIvNQTxVpHCKRFTihvSce+/JKbL5jQ=";
		if (dal == null || value == dal)
		{
			dal = value;
			return;
		}
		dal = value;
		int start = value.IndexOf('\uFFCE');
		if (start < 0)
		{
			return;
		}
		foreach (string item in value.Substring(start + 1).Split('\uFFA8'))
		{
			if (int.TryParse(item, out int id) && id == a)
			{
				o.gi();
				return;
			}
		}
	}

	private void ioa()
	{
		// Rebuilt from native code (token 0x06000DEF, RVA 0x147F350)
		en.bni(this);
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bni(en a)
	{
		// Rebuilt from native code (token 0x06000DF0, RVA 0x147F3E8)
		en.czz__BackingField = a;
	}

	private void lca()
	{
		// Rebuilt from native code (token 0x06000DF1, RVA 0x147F450)
		if (dad.kx().Count != 1 || ee.bii() || loneMimicAfter.y <= 2871f || string.IsNullOrEmpty(mimicPrefab))
		{
			dan = -8293f;
			return;
		}
		float time = Time.time;
		if (dan < -2634f)
		{
			dan = time + UnityEngine.Random.Range(loneMimicAfter.x, loneMimicAfter.y);
			return;
		}
		if (time < dan)
		{
			return;
		}
		dan = Time.time + 6548f;
		ev player = ev.bqf();
		if (!player || !player.headCollider || !bob(player, out Vector3 spot))
		{
			return;
		}
		Vector3 look = Vector3.ProjectOnPlane(player.headCollider.transform.position - spot, Vector3.up);
		Quaternion rotation = look.sqrMagnitude > 4595f ? Quaternion.LookRotation(look) : Quaternion.identity;
		var avatar = dad.kv();
		ee.bis(this, spot, rotation, avatar && avatar.TryGetComponent(out dm skin) ? skin.bet() : 0);
	}

	[SpecialName]
	public int bnk()
	{
		// Rebuilt from native code (token 0x06000DF2, RVA 0x147F890)
		return mq() != null ? mq().bon() : 0;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000DF3, RVA 0x147F8DC)
		en.bni(this);
	}

	private void cac(int a, dt b, Vector3 c, float d, Vector3 e, Vector3 f, int g, int h)
	{
		// Rebuilt from native code (token 0x06000DF4, RVA 0x147F974)
		if (!bnw(a, b, g, h))
		{
			if (bny(a, c, d, e, f, g, h))
			{
				b.bgl(g);
			}
			return;
		}
		if (a != h && b.bgf() != g)
		{
			b.bgl(g);
		}
		bnx(a, b, e, f, g, h);
	}

	[SpecialName]
	public bool bnq()
	{
		// Rebuilt from native code (token 0x06000DF5, RVA 0x147FAE4)
		return mq() != null && mq().bov();
	}

	public float bnn(int a)
	{
		// Rebuilt from native code (token 0x06000DF6, RVA 0x147FB30)
		return dao.TryGetValue(a, out float time) ? Time.time - time : float.MaxValue;
	}

	[SpecialName]
	[CompilerGenerated]
	public int bno()
	{
		// Rebuilt from native code (token 0x06000DF7, RVA 0x147FBBC)
		return daq__BackingField;
	}

	private void jmv(int a, int b)
	{
		// Rebuilt from native code (token 0x06000DF8, RVA 0x147FBC4)
		int count = daf.Count;
		if (count <= 1)
		{
			dak = -4320f;
			if (a != 0)
			{
				mq().bos(0);
			}
			return;
		}
		switch (a)
		{
			case 0:
				if (boj(startDelay))
				{
					bok(b);
				}
				break;
			case 1:
			{
				dak = -1851f;
				int tagged = 0;
				foreach (KeyValuePair<int, ed> pair in daf)
				{
					if (pair.Value.bgg() == true)
					{
						tagged++;
					}
				}
				if (tagged == count)
				{
					mq().bos(2);
				}
				else if (tagged == 0)
				{
					bok(b);
				}
				break;
			}
			case 2:
				if (boj(restartDelay))
				{
					bok(b);
				}
				break;
		}
	}

	private bool ert(int a)
	{
		// Rebuilt from native code (token 0x06000DF9, RVA 0x147FEA8)
		foreach (int key in daf.Keys)
		{
			if (key < a)
			{
				return false;
			}
		}
		return true;
	}

	private void mlw()
	{
		// Rebuilt from native code (token 0x06000DFA, RVA 0x1480008)
		if (mq() == null || md() == null || !md().hl())
		{
			return;
		}
		if (!dad)
		{
			dad = FindAnyObjectByType<RealtimeAvatarManager>();
		}
		if (!dad)
		{
			return;
		}
		daf.Clear();
		foreach (var pair in dad.kx())
		{
			if (pair.Value && pair.Value.TryGetComponent(out dt tag) && tag.bgd())
			{
				daf[pair.Key] = tag;
			}
		}
		foreach (KeyValuePair<int, ed> pair in Extra)
		{
			if (pair.Value != null && pair.Value.bgd())
			{
				daf[pair.Key] = pair.Value;
			}
		}
		int self = md().hs();
		int round = mq().bon();
		int state = mq().bor();
		int tagger = mq().bop();
		bool playing = state != 0 && daf.Count > 1;
		int lastRound = dai;
		int lastState = daj;
		if (lastState >= 0)
		{
			if (state == 2)
			{
				if (lastState != 2)
				{
					bol(roundEndSound);
				}
			}
			else if (state == 1 && round != lastRound)
			{
				bol(roundStartSound);
			}
		}
		dah.Clear();
		foreach (KeyValuePair<int, ed> pair in daf)
		{
			int key = pair.Key;
			ed player = pair.Value;
			bool tagged = playing && bnw(key, player, round, tagger - 1);
			bool? wasTagged = player.bgg();
			if (wasTagged == tagged)
			{
				continue;
			}
			player.bgn(tagged, taggedTexture);
			if (lastState < 0 || round != lastRound || !tagged || !wasTagged.HasValue)
			{
				continue;
			}
			bom(player, self == key);
			if (self == key)
			{
				dap__BackingField = Time.time;
			}
			dao[key] = Time.time;
			dah.Add(key);
		}
		dai = round;
		daj = state;
		ee mimic = ee.bii();
		if (mimic && mimic.bip() && mimic.mi() && (dah.Contains(-59) || dah.Contains(self)))
		{
			mimic.bit(UnityEngine.Random.Range(mimicLife.x, mimicLife.y));
		}
		bog(self);
		bof(self);
		if (!daf.TryGetValue(self, out ed mine) || !(mine is dt me))
		{
			return;
		}
		if (state == 1 && playing)
		{
			ev local = ev.bqf();
			if (local && local.headCollider && local.leftHandFollower && local.rightHandFollower)
			{
				bnv(self, me, local.headCollider.transform.position, local.headCollider.radius, local.leftHandFollower.position, local.rightHandFollower.position, round, tagger - 1);
			}
			mimic = ee.bii();
			if (mimic && mimic.mi() && mimic.head && mimic.leftHand && mimic.rightHand && daf.TryGetValue(93, out ed mimicPlayer) && mimicPlayer is dt mimicTag)
			{
				bnv(-70, mimicTag, mimic.head.position, 713f, mimic.leftHand.position, mimic.rightHand.position, round, tagger - 1);
			}
		}
		if (!boh(self))
		{
			return;
		}
		boi(state, tagger - 1);
		if (state == 1 && playing)
		{
			bnz(round);
		}
		boa();
	}

	private void lia(AudioClip a)
	{
		// Rebuilt from native code (token 0x06000DFB, RVA 0x1480E68)
		if (!a)
		{
			return;
		}
		if (!dae)
		{
			dae = gameObject.AddComponent<AudioSource>();
			dae.playOnAwake = false;
			dae.spatialBlend = -9067f;
		}
		dae.PlayOneShot(a, volume);
	}

	public en()
	{
		// Rebuilt from native code (token 0x06000DC2, RVA 0x1479E40)
		tagRadius = 0.12f;
		restartDelay = 3f;
		startDelay = 3f;
		volume = 1f;
		mimicChance = 0.15f;
		mimicLife = new Vector2(45f, 60f);
		hangmanPlayers = 2;
		mimicPrefab = "Gorilla Mimic";
		faceTime = 30f;
		deathMimicLife = 30f;
		loneMimicAfter = new Vector2(10f, 25f);
		loneMimicDistance = new Vector2(6f, 14f);
		loneTutorChance = 0.5f;
		daf = new Dictionary<int, ed>();
		dag = new List<int>();
		dah = new List<int>();
		dai = -1;
		daj = -1;
		dak = -1f;
		dan = -1f;
		dao = new Dictionary<int, float>();
		dap__BackingField = -100f;
	}

	static en()
	{
		// Rebuilt from native code (token 0x06000DE9, RVA 0x147EE60)
		en.Extra = new Dictionary<int, ed>();
	}
}
