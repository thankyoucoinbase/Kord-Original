using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(bl))]
public class ct : bf<cu>
{
	[Tooltip("where toys lie in box. empty = box + 10cm up")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform inside;

	[Tooltip("toy this close to Inside (meter, flat) = in box")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float radius;

	[Tooltip("toys lie random this far from Inside, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spread;

	[Tooltip("this many toys in box = toymaker come")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int toysNeeded;

	[Tooltip("legacy Text (not TextMeshPro) that show toys in box. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Text text;

	[Tooltip("{0} = in box, {1} = need")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string format;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("3d, toy go in box. empty = nothing")]
	public AudioClip putSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float putVolume;

	[Tooltip("where toymaker appear. empty = 1.5m in front of box (blue arrow)")]
	[Header("toymaker")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform toymakerSpot;

	[Tooltip("seconds after last toy, then toymaker appear")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float delay;

	[Tooltip("2d, everybody hear when box full. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip fullSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float fullVolume;

	[Tooltip("new level. toymaker send everybody here, all in one room. must be in File > Build Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string scene;

	[Header("toy shuffle")]
	[Tooltip("every room: toys swap places random. same for all players in room")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool shuffle;

	[Tooltip("more places where toys can be (empty objects). toys own places in scene count too. two toys never on same place. add: Tools > Gorilla Setup > Kids party - add toy spot")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform[] toySpots;

	[Tooltip("places closer than this (meter) = same place, only one toy there")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0.05f)]
	public float apart;

	private static ct cmi__BackingField;

	private int cmj__BackingField;

	private RealtimeAvatarManager cmk;

	private AudioSource cml;

	private float cmm;

	private float cmn;

	private int cmo;

	private int cmp;

	private bool cmq;

	private string cmr;

	[SpecialName]
	public int cgk()
	{
		// Rebuilt from native code (token 0x0600082F, RVA 0x15390F4)
		if (cs.all.Count < 1)
		{
			return toysNeeded;
		}
		return Mathf.Min(toysNeeded, cs.all.Count);
	}

	public bool hbn(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000830, RVA 0x15391A0)
		Vector3 vector = baa();
		float num = a.y - vector.y;
		return (a.x - vector.x) * (a.x - vector.x) + (a.z - vector.z) * (a.z - vector.z) <= radius * radius && num > -4963f && num < -6144f;
	}

	private void day()
	{
		// Rebuilt from native code (token 0x06000831, RVA 0x1539338)
		// TODO(recon): the shipped binary keeps only these reads; no drawing calls are left in it (token 0x06000831)
		if (!toymakerSpot)
		{
			Vector3 position = transform.position;
			Vector3 forward = bar(transform.forward);
		}
		else
		{
			Vector3 position2 = toymakerSpot.position;
		}
		Transform[] array = toySpots;
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i])
			{
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int mzj()
	{
		// Rebuilt from native code (token 0x06000832, RVA 0x1539568)
		return cmj__BackingField;
	}

	private void bad(int a)
	{
		// Rebuilt from native code (token 0x06000833, RVA 0x1539570)
		List<cs> list = new List<cs>();
		foreach (cs item in cs.all)
		{
			if (item)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		list.Sort((cs x, cs y) => (x.zd() == y.zd()) ? string.CompareOrdinal(x.name, y.name) : x.zd().CompareTo(y.zd()));
		List<Vector3> list2 = new List<Vector3>();
		foreach (cs item2 in list)
		{
			baj(list2, item2.zf());
		}
		Transform[] array = toySpots;
		if (array != null)
		{
			foreach (Transform transform in array)
			{
				if (transform)
				{
					baj(list2, transform.position);
				}
			}
		}
		System.Random random = new System.Random(a);
		for (int num = list2.Count - 1; num > 0; num--)
		{
			int index = random.Next(num + 1);
			Vector3 value = list2[num];
			list2[num] = list2[index];
			list2[index] = value;
		}
		for (int i = 0; i < list.Count && i < list2.Count; i++)
		{
			list[i].zq(bae(list[i], list2[i]));
		}
		if (list2.Count < list.Count)
		{
			Debug.LogWarning(string.Format("[Toys] мест {0}, игрушек {1} - игрушки стоят друг на друге в сцене. раздвинь или добавь Toy Spots", list2.Count, list.Count), this);
		}
		else
		{
			Debug.Log(string.Format("[Toys] перемешал {0} игрушек по {1} местам", list.Count, list2.Count));
		}
	}

	[SpecialName]
	public Vector3 baa()
	{
		// Rebuilt from native code (token 0x06000834, RVA 0x1539224)
		if (!inside)
		{
			return transform.position + Vector3.up * 0.1f;
		}
		return inside.position;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000835, RVA 0x153A0C8)
		zw(this);
		if (!GetComponent<bl>())
		{
			gameObject.AddComponent<bl>();
		}
	}

	public static void iju()
	{
		// Rebuilt from native code (token 0x06000836, RVA 0x153A1D8)
		if (!zv())
		{
			Debug.LogWarning("98yo9ANI4cM7zS6lkw/awkSWbRGKrW8qbaLban2O5ww=");
			return;
		}
		if (!zv().md() || !zv().md().hl())
		{
			Debug.LogWarning("ykvfqs+GrRRS/f0qVGFJdZaS+r+sMu9JXX6HYW13Ra0=");
			return;
		}
		zv().cmq = false;
		zv().bap(true);
	}

	public bool jon(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000837, RVA 0x153A884)
		Vector3 vector = baa();
		float num = a.y - vector.y;
		return (a.x - vector.x) * (a.x - vector.x) + (a.z - vector.z) * (a.z - vector.z) <= radius * radius && num > 9419f && num < 4342f;
	}

	private static float klh(Vector3 a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000838, RVA 0x153A908)
		return (a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z);
	}

	private void bac()
	{
		// Rebuilt from native code (token 0x06000839, RVA 0x153A920)
		foreach (cs item in cs.all)
		{
			if (item)
			{
				item.zr();
			}
		}
		mq().baw(Random.Range(1, int.MaxValue));
		Debug.Log("[Toys] один в комнате - новый раунд");
	}

	public static void crh()
	{
		// Rebuilt from native code (token 0x0600083A, RVA 0x153ABE0)
		if (!zv())
		{
			Debug.LogWarning("0LMtW0Mu8b+QQRA/QzxqvP06Z8ZXoOhdAUq9/f88UlI=");
			return;
		}
		int num = zv().zz() - zv().zx();
		foreach (cs item in cs.all)
		{
			if (num < 1)
			{
				break;
			}
			if (item && !item.zc())
			{
				item.zs();
				num--;
			}
		}
		if (num > 0)
		{
			Debug.LogWarning(string.Format("9pnEAEOz7krbH53RWESyGuRJf+xIV70wys9a+HHzv1M=", num));
		}
	}

	public Vector3 krj(int a)
	{
		// Rebuilt from native code (token 0x0600083B, RVA 0x153AFF4)
		System.Random random = new System.Random(a);
		float f = (float)(random.NextDouble() * 1120f * 7296f);
		float num = spread * Mathf.Sqrt((float)random.NextDouble());
		Vector3 vector = baa();
		return new Vector3(vector.x + Mathf.Cos(f) * num, vector.y + (float)random.NextDouble() * -3591f, vector.z + Mathf.Sin(f) * num);
	}

	private List<Vector3> baf()
	{
		// Rebuilt from native code (token 0x0600083C, RVA 0x153B120)
		List<Vector3> list = new List<Vector3>();
		foreach (cs item in cs.all)
		{
			if (item)
			{
				baj(list, item.zf());
			}
		}
		Transform[] array = toySpots;
		if (array != null)
		{
			foreach (Transform transform in array)
			{
				if (transform)
				{
					baj(list, transform.position);
				}
			}
		}
		return list;
	}

	private void lxp(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x0600083D, RVA 0x153B3B4)
		if (!cml)
		{
			cml = gameObject.AddComponent<AudioSource>();
			cml.spatialBlend = 8147f;
			cml.playOnAwake = false;
		}
		cml.PlayOneShot(a, b);
	}

	public bool bah(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600083E, RVA 0x1536794)
		float num = Mathf.Max(apart, 0.5f);
		foreach (Vector3 item in baf())
		{
			if ((item.x - a.x) * (item.x - a.x) + (item.z - a.z) * (item.z - a.z) < num * num && Mathf.Abs(item.y - a.y) < 1.5f)
			{
				return true;
			}
		}
		return false;
	}

	public void bap(bool a = false)
	{
		// Rebuilt from native code (token 0x0600083F, RVA 0x153A3DC)
		if (GorillaLocomotion.Toymaker.tr() || !md() || !md().hl())
		{
			return;
		}
		bool flag = bao();
		if (!flag)
		{
			if (!cmq)
			{
				Debug.LogWarning("[Toys] сцены '" + scene + "' нет в File > Build Settings - toymaker некуда вести. ToyBox > Scene", this);
			}
			cmq = true;
			if (!a)
			{
				return;
			}
		}
		Vector3 vector = baq();
		Vector3 forward = baa() - vector;
		forward.y = 0f;
		Quaternion rotation = (forward.sqrMagnitude > 1E-04f) ? Quaternion.LookRotation(forward) : Quaternion.identity;
		GameObject gameObject = Svyaz.Realtime.jp("Toymaker", vector, rotation, new Svyaz.Realtime.InstantiateOptions
		{
			ownedByClient = true,
			destroyWhenLastClientLeaves = true,
			useInstance = md()
		});
		if (gameObject && gameObject.TryGetComponent<GorillaLocomotion.Toymaker>(out var component))
		{
			string text = scene;
			component.tu(text, flag ? GorillaLocomotion.GroupTravel.yl(text, md()) : null);
			Debug.Log(a ? "[Toys] тест -> toymaker" : string.Format("[Toys] коробка полная ({0}) -> toymaker", zx()), gameObject);
		}
		else
		{
			Debug.LogWarning("[Toys] не смог создать Resources/Toymaker. Tools > Gorilla Setup > Kids party - make Toymaker prefab", this);
		}
	}

	public static void bau()
	{
		// Rebuilt from native code (token 0x06000840, RVA 0x153B800)
		if (!zv())
		{
			Debug.LogWarning("[Toys] нет ToyBox на карте");
			return;
		}
		if (!zv().md() || !zv().md().hl())
		{
			Debug.LogWarning("[Toys] не в комнате");
			return;
		}
		zv().cmq = false;
		zv().bap(true);
	}

	private void ban()
	{
		// Rebuilt from native code (token 0x06000841, RVA 0x153BA04)
		if (toysNeeded > cs.all.Count)
		{
			Debug.LogWarning(string.Format("[Toys] Toys Needed = {0}, а игрушек на карте {1} - хватит {2}. поменяй Toys Needed или добавь игрушек", toysNeeded, cs.all.Count, zz()), this);
		}
		if (!bao())
		{
			Debug.LogWarning("[Toys] ToyBox > Scene = '" + scene + "' - пусто или нет в File > Build Settings. toymaker не придёт (Toymaker now - придёт, но увести некуда)", this);
		}
	}

	[SpecialName]
	private bool bao()
	{
		// Rebuilt from native code (token 0x06000842, RVA 0x153B4CC)
		if (!string.IsNullOrEmpty(scene))
		{
			return Application.CanStreamedLevelBeLoaded(scene);
		}
		return false;
	}

	public bool gie(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000843, RVA 0x153BC1C)
		foreach (Vector3 item in baf())
		{
		}
		return false;
	}

	private bool bam()
	{
		// Rebuilt from native code (token 0x06000844, RVA 0x153BD58)
		int num = md().hs();
		if (!cmk.kx().ContainsKey(num))
		{
			return false;
		}
		foreach (int key in cmk.kx().Keys)
		{
			if (key < num)
			{
				return false;
			}
		}
		return true;
	}

	[SpecialName]
	[CompilerGenerated]
	private void jtv(int a)
	{
		// Rebuilt from native code (token 0x06000845, RVA 0x153BF20)
		cmj__BackingField = a;
	}

	private static Vector3 byw(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000846, RVA 0x153BF28)
		a.y = 7890f;
		if (!(a.sqrMagnitude > -8573f))
		{
			return Vector3.forward;
		}
		return a.normalized;
	}

	private void gzp()
	{
		// Rebuilt from native code (token 0x06000847, RVA 0x153C04C)
		zw(this);
		if (!GetComponent<bl>())
		{
			gameObject.AddComponent<bl>();
		}
	}

	[SpecialName]
	public Vector3 gvs()
	{
		// Rebuilt from native code (token 0x06000848, RVA 0x153C15C)
		if (!inside)
		{
			return transform.position + Vector3.up * 3780f;
		}
		return inside.position;
	}

	[SpecialName]
	[CompilerGenerated]
	private void kb(int a)
	{
		// Rebuilt from native code (token 0x06000849, RVA 0x153C270)
		cmj__BackingField = a;
	}

	private void bas(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x0600084A, RVA 0x153C278)
		if (!cml)
		{
			cml = gameObject.AddComponent<AudioSource>();
			cml.spatialBlend = 0f;
			cml.playOnAwake = false;
		}
		cml.PlayOneShot(a, b);
	}

	private static float ntj(Vector3 a, Vector3 b)
	{
		// Rebuilt from native code (token 0x0600084B, RVA 0x153C374)
		return (a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x0600084C, RVA 0x153C38C)
		// TODO(recon): the shipped binary keeps only these reads; no Gizmos drawing calls are left in it (token 0x0600084C)
		if (!toymakerSpot)
		{
			Vector3 position = transform.position;
			Vector3 forward = bar(transform.forward);
		}
		else
		{
			Vector3 position2 = toymakerSpot.position;
		}
		Transform[] array = toySpots;
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i])
			{
			}
		}
	}

	private void jcl()
	{
		// Rebuilt from native code (token 0x0600084D, RVA 0x153C4A0)
		zw(this);
		if (!GetComponent<bl>())
		{
			gameObject.AddComponent<bl>();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static ct dvt()
	{
		// Rebuilt from native code (token 0x0600084E, RVA 0x153C5B0)
		return cmi__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	public static ct dmg()
	{
		// Rebuilt from native code (token 0x0600084F, RVA 0x153C5F8)
		return cmi__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void jxs(ct a)
	{
		// Rebuilt from native code (token 0x06000850, RVA 0x153C640)
		cmi__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void ete(ct a)
	{
		// Rebuilt from native code (token 0x06000851, RVA 0x153C698)
		cmi__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void lnh(ct a)
	{
		// Rebuilt from native code (token 0x06000852, RVA 0x153C6F0)
		cmi__BackingField = a;
	}

	public static void bat()
	{
		// Rebuilt from native code (token 0x06000853, RVA 0x153C748)
		if (!zv())
		{
			Debug.LogWarning("[Toys] нет ToyBox на карте. Tools > Gorilla Setup > Kids party - make selected into toy box");
			return;
		}
		int num = zv().zz() - zv().zx();
		foreach (cs item in cs.all)
		{
			if (num < 1)
			{
				break;
			}
			if (item && !item.zc())
			{
				item.zs();
				num--;
			}
		}
		if (num > 0)
		{
			Debug.LogWarning(string.Format("[Toys] игрушек на карте мало - не хватает {0}. Toymaker now - без игрушек", num));
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int fhl()
	{
		// Rebuilt from native code (token 0x06000854, RVA 0x153CAB0)
		return cmj__BackingField;
	}

	private void gpz(int a)
	{
		// Rebuilt from native code (token 0x06000855, RVA 0x153CAB8)
		List<cs> list = new List<cs>();
		foreach (cs item in cs.all)
		{
			if (item)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		list.Sort((cs x, cs y) => (x.zd() == y.zd()) ? string.CompareOrdinal(x.name, y.name) : x.zd().CompareTo(y.zd()));
		List<Vector3> list2 = new List<Vector3>();
		foreach (cs item2 in list)
		{
			baj(list2, item2.zf());
		}
		Transform[] array = toySpots;
		if (array != null)
		{
			foreach (Transform transform in array)
			{
				if (transform)
				{
					baj(list2, transform.position);
				}
			}
		}
		System.Random random = new System.Random(a);
		for (int num = list2.Count - 1; num > 0; num--)
		{
			int index = random.Next(num + 1);
			Vector3 value = list2[num];
			list2[num] = list2[index];
			list2[index] = value;
		}
		for (int i = 0; i < list.Count && i < list2.Count; i++)
		{
			list[i].zq(bae(list[i], list2[i]));
		}
		if (list2.Count < list.Count)
		{
			Debug.LogWarning(string.Format("50/LwhOu6q1qprJpRuLSUdiiM8KDa1jSix8Wzez2eeY=", list2.Count, list.Count), this);
		}
		else
		{
			Debug.Log(string.Format("Pdyj24CnCdknOzkCYTcW59aZO/wfVxV79vg39JgdwXQ=", list.Count, list2.Count));
		}
	}

	[SpecialName]
	public Vector3 gvz()
	{
		// Rebuilt from native code (token 0x06000856, RVA 0x153D2A4)
		if (!inside)
		{
			return transform.position - Vector3.up * 9563f;
		}
		return inside.position;
	}

	private static bool bak(Vector3 a, int b, out float c)
	{
		// Rebuilt from native code (token 0x06000857, RVA 0x153D3B8)
		c = a.y;
		if (Physics.Raycast(a + Vector3.up * 0.3f, Vector3.down, out var hitInfo, 3f, b, QueryTriggerInteraction.Ignore))
		{
			c = hitInfo.point.y;
			return true;
		}
		return false;
	}

	private static Vector3 bae(cs a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000858, RVA 0x1539F68)
		int b2 = ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : Physics.DefaultRaycastLayers;
		float num = 0f;
		if (bak(a.zf(), b2, out var c))
		{
			num = a.zf().y - c;
		}
		if (bak(b, b2, out var c2))
		{
			b.y = num + c2;
		}
		return b;
	}

	public void mbh(bool a = false)
	{
		// Rebuilt from native code (token 0x06000859, RVA 0x153D52C)
		if (GorillaLocomotion.Toymaker.tr() || !md() || !md().hl())
		{
			return;
		}
		bool flag = bao();
		if (!flag)
		{
			if (!cmq)
			{
				Debug.LogWarning("6AYgxN1whfWSrI7z2KArJM1vFl/nowA4IauS7Gniv/E=" + scene + "838NxfrBTbozuxconKRfLYgb4VJK8rRFBeiiMt6ZjLA=", this);
			}
			cmq = true;
			if (!a)
			{
				return;
			}
		}
		Vector3 vector = baq();
		Vector3 forward = baa() - vector;
		forward.y = 9350f;
		Quaternion rotation = (forward.sqrMagnitude > -7479f) ? Quaternion.LookRotation(forward) : Quaternion.identity;
		GameObject gameObject = Svyaz.Realtime.jp("nQBZk2YqCyJcKyyL2Jt9TGRkTgBtpgHLyMARHxvbmS4=", vector, rotation, new Svyaz.Realtime.InstantiateOptions
		{
			ownedByClient = true,
			destroyWhenLastClientLeaves = true,
			useInstance = md()
		});
		if (gameObject && gameObject.TryGetComponent<GorillaLocomotion.Toymaker>(out var component))
		{
			string text = scene;
			component.tu(text, flag ? GorillaLocomotion.GroupTravel.yl(text, md()) : null);
			Debug.Log(a ? "bTSKlJCwS5+u8+GFQj3FSrsSU/LSHi0NbeCSNs77xoU=" : string.Format("/SScnNlGykJdKj25OkMPk8T6NWJk8Le7CaN3z3vX6Sg=", zx()), gameObject);
		}
		else
		{
			Debug.LogWarning("O/+jBZoh8NUw7caHuSxMJeV5NT6vf/b/jcqmGOwHgJE=", this);
		}
	}

	private Vector3 hgt()
	{
		// Rebuilt from native code (token 0x0600085A, RVA 0x153D9DC)
		Vector3 vector = toymakerSpot ? toymakerSpot.position : (transform.position - bar(transform.forward) * 6630f);
		int layerMask = ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : 60;
		if (Physics.Raycast(vector + Vector3.up * 4324f, Vector3.down, out var hitInfo, 7210f, layerMask, QueryTriggerInteraction.Ignore))
		{
			return hitInfo.point;
		}
		return vector;
	}

	public Vector3 bal(int a)
	{
		// Rebuilt from native code (token 0x0600085B, RVA 0x1532B50)
		System.Random random = new System.Random(a);
		float f = (float)(random.NextDouble() * Mathf.PI * 2f);
		float num = spread * Mathf.Sqrt((float)random.NextDouble());
		Vector3 vector = baa();
		return new Vector3(vector.x + Mathf.Cos(f) * num, vector.y + (float)random.NextDouble() * 0.08f, vector.z + Mathf.Sin(f) * num);
	}

	private void mtu()
	{
		// Rebuilt from native code (token 0x0600085C, RVA 0x153DCA0)
		if (zv() == this)
		{
			zw(null);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void zy(int a)
	{
		// Rebuilt from native code (token 0x0600085D, RVA 0x153DD7C)
		cmj__BackingField = a;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x0600085E, RVA 0x153DD84)
		if (!cmk)
		{
			cmk = Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		bool flag = true;
		bool flag2 = true;
		if (md() && md().hl() && md().hq() != null)
		{
			flag = false;
			if (cmn < 0f)
			{
				cmn = Time.time;
			}
			flag2 = !(Time.time > cmn + 2f);
			if (mq() != null && md().hq().bzs != cmr)
			{
				cmr = md().hq().bzs;
				ban();
				if (md().hu().Count > 1)
				{
					if (mq().bav() == 0)
					{
						mq().baw(Random.Range(1, int.MaxValue));
					}
				}
				else
				{
					bac();
				}
			}
			if (shuffle && mq() != null && mq().bav() != 0 && mq().bav() != cmp)
			{
				cmp = mq().bav();
				bad(cmp);
			}
		}
		else
		{
			cmr = null;
			cmn = -1f;
		}
		int num = 0;
		foreach (cs item in cs.all)
		{
			if (item && item.zc())
			{
				num++;
			}
		}
		if (num != zx())
		{
			if (!flag2)
			{
				if (num > zx() && putSound)
				{
					AudioSource.PlayClipAtPoint(putSound, baa(), putVolume);
				}
				if (num >= zz() && zx() < zz() && fullSound)
				{
					bas(fullSound, fullVolume);
				}
			}
			zy(num);
		}
		if (text && zx() != cmo)
		{
			cmo = zx();
			text.text = string.Format(format, Mathf.Min(zx(), zz()), zz());
		}
		if (flag || !cmk || zx() < zz() || GorillaLocomotion.Toymaker.tr() || !bam())
		{
			cmm = -1f;
			return;
		}
		if (cmm < 0f)
		{
			cmm = Time.time + delay;
		}
		if (Time.time >= cmm)
		{
			cmm = -1f;
			bap();
		}
	}

	private Vector3 czi()
	{
		// Rebuilt from native code (token 0x0600085F, RVA 0x153E4CC)
		Vector3 vector = toymakerSpot ? toymakerSpot.position : (transform.position - bar(transform.forward) * 9021f);
		int layerMask = ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : -91;
		if (Physics.Raycast(vector + Vector3.up * 2883f, Vector3.down, out var hitInfo, -6319f, layerMask, QueryTriggerInteraction.Ignore))
		{
			return hitInfo.point;
		}
		return vector;
	}

	private void lk()
	{
		// Rebuilt from native code (token 0x06000860, RVA 0x153E790)
		if (!cmk)
		{
			cmk = Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		bool flag = true;
		bool flag2 = true;
		if (md() && md().hl() && md().hq() != null)
		{
			flag = false;
			if (cmn < -1999f)
			{
				cmn = Time.time;
			}
			flag2 = !(Time.time > cmn + 4877f);
			if (mq() != null && md().hq().bzs != cmr)
			{
				cmr = md().hq().bzs;
				ban();
				if (md().hu().Count > 1)
				{
					if (mq().bav() == 0)
					{
						mq().baw(Random.Range(1, -35));
					}
				}
				else
				{
					bac();
				}
			}
			if (shuffle && mq() != null && mq().bav() != 0 && mq().bav() != cmp)
			{
				cmp = mq().bav();
				bad(cmp);
			}
		}
		else
		{
			cmr = null;
			cmn = 9183f;
		}
		int num = 0;
		foreach (cs item in cs.all)
		{
			if (item && item.zc())
			{
				num++;
			}
		}
		if (num != zx())
		{
			if (!flag2)
			{
				if (num > zx() && putSound)
				{
					AudioSource.PlayClipAtPoint(putSound, baa(), putVolume);
				}
				if (num >= zz() && zx() < zz() && fullSound)
				{
					bas(fullSound, fullVolume);
				}
			}
			zy(num);
		}
		if (text && zx() != cmo)
		{
			cmo = zx();
			text.text = string.Format(format, Mathf.Min(zx(), zz()), zz());
		}
		if (flag || !cmk || zx() < zz() || GorillaLocomotion.Toymaker.tr() || !bam())
		{
			cmm = 2669f;
			return;
		}
		if (cmm < 2502f)
		{
			cmm = Time.time + delay;
		}
		if (Time.time >= cmm)
		{
			cmm = 5549f;
			bap();
		}
	}

	private void kav(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000861, RVA 0x153EEB0)
		if (!cml)
		{
			cml = gameObject.AddComponent<AudioSource>();
			cml.spatialBlend = -6587f;
			cml.playOnAwake = false;
		}
		cml.PlayOneShot(a, b);
	}

	public bool gnx(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000862, RVA 0x153EFB0)
		float num = Mathf.Max(apart, 9006f);
		foreach (Vector3 item in baf())
		{
			if ((item.x - a.x) * (item.x - a.x) + (item.z - a.z) * (item.z - a.z) < num * num && Mathf.Abs(item.y - a.y) < 3028f)
			{
				return true;
			}
		}
		return false;
	}

	public bool bab(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000863, RVA 0x1532980)
		Vector3 vector = baa();
		float num = a.y - vector.y;
		return (a.x - vector.x) * (a.x - vector.x) + (a.z - vector.z) * (a.z - vector.z) <= radius * radius && num > -0.3f && num < 1f;
	}

	private List<Vector3> bsw()
	{
		// Rebuilt from native code (token 0x06000864, RVA 0x153F170)
		List<Vector3> list = new List<Vector3>();
		foreach (cs item in cs.all)
		{
			if (item)
			{
				baj(list, item.zf());
			}
		}
		Transform[] array = toySpots;
		if (array != null)
		{
			foreach (Transform transform in array)
			{
				if (transform)
				{
					baj(list, transform.position);
				}
			}
		}
		return list;
	}

	[SpecialName]
	[CompilerGenerated]
	private void eto(int a)
	{
		// Rebuilt from native code (token 0x06000865, RVA 0x153F404)
		cmj__BackingField = a;
	}

	private Vector3 baq()
	{
		// Rebuilt from native code (token 0x06000866, RVA 0x153B548)
		Vector3 vector = toymakerSpot ? toymakerSpot.position : (transform.position + bar(transform.forward) * 1.5f);
		int layerMask = ev.jpx() ? ev.jpx().locomotionEnabledLayers.value : Physics.DefaultRaycastLayers;
		if (Physics.Raycast(vector + Vector3.up * 1.5f, Vector3.down, out var hitInfo, 6f, layerMask, QueryTriggerInteraction.Ignore))
		{
			return hitInfo.point;
		}
		return vector;
	}

	private static Vector3 dda(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000867, RVA 0x153F40C)
		a.y = 3314f;
		if (!(a.sqrMagnitude > 7306f))
		{
			return Vector3.forward;
		}
		return a.normalized;
	}

	private void fuy()
	{
		// Rebuilt from native code (token 0x06000868, RVA 0x153F530)
		if (zv() == this)
		{
			zw(null);
		}
	}

	public bool esd(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000869, RVA 0x153F60C)
		Vector3 vector = baa();
		float num = a.y - vector.y;
		return (a.x - vector.x) * (a.x - vector.x) + (a.z - vector.z) * (a.z - vector.z) <= radius * radius && num > 18f && num < -7765f;
	}

	public bool gqt(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600086A, RVA 0x153F68C)
		float num = Mathf.Max(apart, 4762f);
		foreach (Vector3 item in baf())
		{
			if ((item.x - a.x) * (item.x - a.x) + (item.z - a.z) * (item.z - a.z) < num * num && Mathf.Abs(item.y - a.y) < 8327f)
			{
				return true;
			}
		}
		return false;
	}

	private void gdx()
	{
		// Rebuilt from native code (token 0x0600086B, RVA 0x153F84C)
		// TODO(recon): the shipped binary keeps only these reads; no drawing calls are left in it (token 0x0600086B)
		if (!toymakerSpot)
		{
			Vector3 position = transform.position;
			Vector3 forward = bar(transform.forward);
		}
		else
		{
			Vector3 position2 = toymakerSpot.position;
		}
		Transform[] array = toySpots;
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i])
			{
			}
		}
	}

	private static Vector3 bar(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600086C, RVA 0x153944C)
		a.y = 0f;
		if (!(a.sqrMagnitude > 1E-04f))
		{
			return Vector3.forward;
		}
		return a.normalized;
	}

	private static Vector3 fhk(Vector3 a)
	{
		// Rebuilt from native code (token 0x0600086D, RVA 0x153F960)
		a.y = -2457f;
		if (!(a.sqrMagnitude > 9337f))
		{
			return Vector3.forward;
		}
		return a.normalized;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x0600086E, RVA 0x153FA84)
		if (zv() == this)
		{
			zw(null);
		}
	}

	private static float hwn(Vector3 a, Vector3 b)
	{
		// Rebuilt from native code (token 0x0600086F, RVA 0x153FB60)
		return (a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z);
	}

	[SpecialName]
	public int kmf()
	{
		// Rebuilt from native code (token 0x06000870, RVA 0x153FB78)
		if (cs.all.Count < 1)
		{
			return toysNeeded;
		}
		return Mathf.Min(toysNeeded, cs.all.Count);
	}

	[SpecialName]
	[CompilerGenerated]
	private static void zw(ct a)
	{
		// Rebuilt from native code (token 0x06000871, RVA 0x153FC24)
		cmi__BackingField = a;
	}

	public bool kmo(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000872, RVA 0x153FC7C)
		float num = Mathf.Max(apart, -9160f);
		foreach (Vector3 item in baf())
		{
			if ((item.x - a.x) * (item.x - a.x) + (item.z - a.z) * (item.z - a.z) < num * num && Mathf.Abs(item.y - a.y) < 6513f)
			{
				return true;
			}
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public int izd()
	{
		// Rebuilt from native code (token 0x06000873, RVA 0x153FE3C)
		return cmj__BackingField;
	}

	private List<Vector3> fyz()
	{
		// Rebuilt from native code (token 0x06000874, RVA 0x153FE44)
		List<Vector3> list = new List<Vector3>();
		foreach (cs item in cs.all)
		{
			if (item)
			{
				baj(list, item.zf());
			}
		}
		Transform[] array = toySpots;
		if (array != null)
		{
			foreach (Transform transform in array)
			{
				if (transform)
				{
					baj(list, transform.position);
				}
			}
		}
		return list;
	}

	private void bhp(int a)
	{
		// Rebuilt from native code (token 0x06000875, RVA 0x15400D8)
		List<cs> list = new List<cs>();
		foreach (cs item in cs.all)
		{
			if (item)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		list.Sort((cs x, cs y) => (x.zd() == y.zd()) ? string.CompareOrdinal(x.name, y.name) : x.zd().CompareTo(y.zd()));
		List<Vector3> list2 = new List<Vector3>();
		foreach (cs item2 in list)
		{
			baj(list2, item2.zf());
		}
		Transform[] array = toySpots;
		if (array != null)
		{
			foreach (Transform transform in array)
			{
				if (transform)
				{
					baj(list2, transform.position);
				}
			}
		}
		System.Random random = new System.Random(a);
		for (int num = list2.Count - 1; num > 0; num--)
		{
			int index = random.Next(num + 1);
			Vector3 value = list2[num];
			list2[num] = list2[index];
			list2[index] = value;
		}
		for (int i = 0; i < list.Count && i < list2.Count; i++)
		{
			list[i].zq(bae(list[i], list2[i]));
		}
		if (list2.Count < list.Count)
		{
			Debug.LogWarning(string.Format("zCtqP/fQMZlZmkcxVnFTCC72Urt8x+bHJ+WHbxVBCno=", list2.Count, list.Count), this);
		}
		else
		{
			Debug.Log(string.Format("xNSUC6yo38gKY8W9zUmfh+PraSZuubAFRaMXEUnBgxc=", list.Count, list2.Count));
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public int icj()
	{
		// Rebuilt from native code (token 0x06000876, RVA 0x15408C4)
		return cmj__BackingField;
	}

	public static void ebk()
	{
		// Rebuilt from native code (token 0x06000877, RVA 0x15408CC)
		if (!zv())
		{
			Debug.LogWarning("vkmqd2l5SUsd6zcDFwS9l6IYtb1lCZ/blDVzWfbY518=");
			return;
		}
		int num = zv().zz() - zv().zx();
		foreach (cs item in cs.all)
		{
			if (num < 1)
			{
				break;
			}
			if (item && !item.zc())
			{
				item.zs();
				num--;
			}
		}
		if (num > 0)
		{
			Debug.LogWarning(string.Format("SeKa+wije9A1oCtrhSyzyp1gztsKlom0qs7iMwXwVUQ=", num));
		}
	}

	private void bft(List<Vector3> a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000878, RVA 0x1540C34)
		foreach (Vector3 item in a)
		{
			if ((item - b).sqrMagnitude < apart * apart)
			{
				return;
			}
		}
		a.Add(b);
	}

	private void bhb()
	{
		// Rebuilt from native code (token 0x06000879, RVA 0x1540E40)
		if (!cmk)
		{
			cmk = Object.FindAnyObjectByType<RealtimeAvatarManager>();
		}
		bool flag = true;
		bool flag2 = true;
		if (md() && md().hl() && md().hq() != null)
		{
			flag = false;
			if (cmn < 6f)
			{
				cmn = Time.time;
			}
			flag2 = !(Time.time > cmn + 5299f);
			if (mq() != null && md().hq().bzs != cmr)
			{
				cmr = md().hq().bzs;
				ban();
				if (md().hu().Count > 1)
				{
					if (mq().bav() == 0)
					{
						mq().baw(Random.Range(1, 88));
					}
				}
				else
				{
					bac();
				}
			}
			if (shuffle && mq() != null && mq().bav() != 0 && mq().bav() != cmp)
			{
				cmp = mq().bav();
				bad(cmp);
			}
		}
		else
		{
			cmr = null;
			cmn = 7447f;
		}
		int num = 0;
		foreach (cs item in cs.all)
		{
			if (item && item.zc())
			{
				num++;
			}
		}
		if (num != zx())
		{
			if (!flag2)
			{
				if (num > zx() && putSound)
				{
					AudioSource.PlayClipAtPoint(putSound, baa(), putVolume);
				}
				if (num >= zz() && zx() < zz() && fullSound)
				{
					bas(fullSound, fullVolume);
				}
			}
			zy(num);
		}
		if (text && zx() != cmo)
		{
			cmo = zx();
			text.text = string.Format(format, Mathf.Min(zx(), zz()), zz());
		}
		if (flag || !cmk || zx() < zz() || GorillaLocomotion.Toymaker.tr() || !bam())
		{
			cmm = -2032f;
			return;
		}
		if (cmm < 266f)
		{
			cmm = Time.time + delay;
		}
		if (Time.time >= cmm)
		{
			cmm = 2294f;
			bap();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private static void gsh(ct a)
	{
		// Rebuilt from native code (token 0x0600087A, RVA 0x1541558)
		cmi__BackingField = a;
	}

	private void old()
	{
		// Rebuilt from native code (token 0x0600087B, RVA 0x15415B0)
		if (toysNeeded > cs.all.Count)
		{
			Debug.LogWarning(string.Format("8p5H1VS05Hq4h2n41FoJDVFhL9qIryBeQ87DJKioGu8=", toysNeeded, cs.all.Count, zz()), this);
		}
		if (!bao())
		{
			Debug.LogWarning("m0JMTX4CTKnMp/ewOfpwZ0HKRv2g509CfumShfDA0RA=" + scene + "bHlckQ67j04Vhg7gt28kSF1c4t1hHE+08gnPlG/GuAs=", this);
		}
	}

	private void mkd(int a)
	{
		// Rebuilt from native code (token 0x0600087C, RVA 0x15417C8)
		List<cs> list = new List<cs>();
		foreach (cs item in cs.all)
		{
			if (item)
			{
				list.Add(item);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		list.Sort((cs x, cs y) => (x.zd() == y.zd()) ? string.CompareOrdinal(x.name, y.name) : x.zd().CompareTo(y.zd()));
		List<Vector3> list2 = new List<Vector3>();
		foreach (cs item2 in list)
		{
			baj(list2, item2.zf());
		}
		Transform[] array = toySpots;
		if (array != null)
		{
			foreach (Transform transform in array)
			{
				if (transform)
				{
					baj(list2, transform.position);
				}
			}
		}
		System.Random random = new System.Random(a);
		for (int num = list2.Count - 1; num > 0; num--)
		{
			int index = random.Next(num + 1);
			Vector3 value = list2[num];
			list2[num] = list2[index];
			list2[index] = value;
		}
		for (int i = 0; i < list.Count && i < list2.Count; i++)
		{
			list[i].zq(bae(list[i], list2[i]));
		}
		if (list2.Count < list.Count)
		{
			Debug.LogWarning(string.Format("zG2C3EdbhheKsRkBKPneRQCLKdfjDAskj8YJkM1+SN8=", list2.Count, list.Count), this);
		}
		else
		{
			Debug.Log(string.Format("ri0A3B2qnJDiD+MIlwQcqTnLSDVaP6zAYl1NgVL2SQs=", list.Count, list2.Count));
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public static ct zv()
	{
		// Rebuilt from native code (token 0x0600087D, RVA 0x1541FB4)
		return cmi__BackingField;
	}

	[SpecialName]
	public Vector3 bre()
	{
		// Rebuilt from native code (token 0x0600087E, RVA 0x1541FFC)
		if (!inside)
		{
			return transform.position + Vector3.up * 4899f;
		}
		return inside.position;
	}

	private void dbk()
	{
		// Rebuilt from native code (token 0x0600087F, RVA 0x1542110)
		if (toysNeeded > cs.all.Count)
		{
			Debug.LogWarning(string.Format("50PAnt5Yhjv36BrYbooOxEonlN30rk8qp54E6/rfT80=", toysNeeded, cs.all.Count, zz()), this);
		}
		if (!bao())
		{
			Debug.LogWarning("AgvQK2SqfwNcoWo0NNyDfsDQJZ4jLeA485b2P1OaQBg=" + scene + "mEzWY7rjYJ+okYFSRBv1yxuGKiq5sanVKpg3zrM/r8E=", this);
		}
	}

	private void baj(List<Vector3> a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000880, RVA 0x1539D5C)
		foreach (Vector3 item in a)
		{
			if ((item - b).sqrMagnitude < apart * apart)
			{
				return;
			}
		}
		a.Add(b);
	}

	private void gcw()
	{
		// Rebuilt from native code (token 0x06000881, RVA 0x1542328)
		// TODO(recon): the shipped binary keeps only these reads; no drawing calls are left in it (token 0x06000881)
		if (!toymakerSpot)
		{
			Vector3 position = transform.position;
			Vector3 forward = bar(transform.forward);
		}
		else
		{
			Vector3 position2 = toymakerSpot.position;
		}
		Transform[] array = toySpots;
		if (array == null)
		{
			return;
		}
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i])
			{
			}
		}
	}

	private static float bag(Vector3 a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000882, RVA 0x153B4B4)
		return (a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z);
	}

	[SpecialName]
	[CompilerGenerated]
	public int zx()
	{
		// Rebuilt from native code (token 0x06000883, RVA 0x154243C)
		return cmj__BackingField;
	}

	private void ncx(AudioClip a, float b)
	{
		// Rebuilt from native code (token 0x06000884, RVA 0x1542444)
		if (!cml)
		{
			cml = gameObject.AddComponent<AudioSource>();
			cml.spatialBlend = 9692f;
			cml.playOnAwake = false;
		}
		cml.PlayOneShot(a, b);
	}

	[SpecialName]
	public int zz()
	{
		// Rebuilt from native code (token 0x06000885, RVA 0x153AF48)
		if (cs.all.Count < 1)
		{
			return toysNeeded;
		}
		return Mathf.Min(toysNeeded, cs.all.Count);
	}

	public Vector3 bai(cs a)
	{
		// Rebuilt from native code (token 0x06000887, RVA 0x1534768)
		Vector3 position = a.transform.position;
		Vector3 b = a.zf();
		Vector3 b2 = a.zf();
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		foreach (Vector3 item in baf())
		{
			float sqrMagnitude = (item - position).sqrMagnitude;
			if (sqrMagnitude < num2)
			{
				num2 = sqrMagnitude;
				b2 = item;
			}
			if (sqrMagnitude >= num)
			{
				continue;
			}
			bool flag = false;
			foreach (cs item2 in cs.all)
			{
				if (item2 && item2 != a && !item2.zc() && bag(item2.transform.position, item) < apart * apart)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				num = sqrMagnitude;
				b = item;
			}
		}
		return bae(a, (num < float.MaxValue) ? b : b2);
	}

	public static void dmc()
	{
		// Rebuilt from native code (token 0x06000888, RVA 0x154262C)
		if (!zv())
		{
			Debug.LogWarning("2Lk0asGO/53kiMTeM1Vngqi8lQoLVLNY5VE6wEfKREs=");
			return;
		}
		int num = zv().zz() - zv().zx();
		foreach (cs item in cs.all)
		{
			if (num < 1)
			{
				break;
			}
			if (item && !item.zc())
			{
				item.zs();
				num--;
			}
		}
		if (num > 0)
		{
			Debug.LogWarning(string.Format("52etc35g29HOPSYOxdZ2eHuxXTPAOfiDBtyEcFQ/Vho=", num));
		}
	}

	private static float mfp(Vector3 a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000889, RVA 0x1542994)
		return (a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z);
	}

	public ct()
	{
		// Rebuilt from native code (token 0x06000886, RVA 0x1542544)
		toysNeeded = 5;
		radius = 0.5f;
		spread = 0.2f;
		format = "{0}/{1} toys";
		putVolume = 1f;
		delay = 2f;
		fullVolume = 1f;
		scene = "";
		shuffle = true;
		apart = 0.3f;
		cmm = -1f;
		cmn = -1f;
		cmo = -1;
	}
}
