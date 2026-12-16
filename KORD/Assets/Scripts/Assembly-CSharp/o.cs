using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class o : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("lurker in scene or the prefab, both is ok")]
	public n lurker;

	[Tooltip("spot behind wall where his feet stand. empty = all child of this object")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform[] spots;

	[Tooltip("second between he come, random. count start after he gone")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 delay;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("from player, meter. min and max")]
	public Vector2 distance;

	private static o btz__BackingField;

	private n bua;

	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
	private float next;

	private bool bub;

	[SpecialName]
	[CompilerGenerated]
	public static o gg()
	{
		// Rebuilt from native code (token 0x060000BA, RVA 0x14290AC)
		return o.btz__BackingField;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x060000BB, RVA 0x14290F4)
		o.gh(this);
	}

	[SpecialName]
	[CompilerGenerated]
	private static void gh(o a)
	{
		// Rebuilt from native code (token 0x060000BC, RVA 0x142914C)
		o.btz__BackingField = a;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x060000BD, RVA 0x14291A4)
		if (o.gg() != this) return;
		o.gh(null);
	}

	private bool gk(Camera a)
	{
		// Rebuilt from native code (token 0x060000BE, RVA 0x1429280)
		Transform view = a.transform;
		if (spots.Length == 0)
		{
			return false;
		}
		int start = Random.Range(0, spots.Length);
		float height = bua.fr();
		for (int i = 0; i < spots.Length; i++)
		{
			Transform spot = spots[(start + i) % spots.Length];
			if (!spot)
			{
				continue;
			}
			Vector3 head = spot.position + Vector3.up * height;
			float range = Vector3.Distance(view.position, head);
			if (range < distance.x || range > distance.y)
			{
				continue;
			}
			if (n.ge(a, head, 1.3f) || n.ge(a, spot.position + Vector3.up * height * 0.5f, 1.3f))
			{
				continue;
			}
			if (!Physics.Linecast(view.position, head, bua.blockers, QueryTriggerInteraction.Ignore))
			{
				bua.fw(spot.position, a);
				return true;
			}
		}
		return false;
	}

	private void osz()
	{
		// Rebuilt from native code (token 0x060000BF, RVA 0x142960C)
		gh(this);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x060000C0, RVA 0x1429664)
		if (!lurker)
		{
			lurker = FindAnyObjectByType<n>(FindObjectsInactive.Include);
		}
		if (!lurker)
		{
			Debug.LogWarning("Lurker Spawner: lurker нет. дай Lurker", this);
			return;
		}
		if (spots == null || spots.Length == 0)
		{
			spots = new Transform[transform.childCount];
			for (int i = 0; i < spots.Length; i++)
			{
				spots[i] = transform.GetChild(i);
			}
		}
		bua = lurker.gameObject.scene.IsValid() ? lurker : Instantiate(lurker);
		spots = System.Array.FindAll(spots, gn);
		if (spots.Length == 0)
		{
			Debug.LogWarning("Lurker Spawner: точек нет. сделай пустые child объекты за стенами", this);
		}
		bua.fu();
		bua.gameObject.SetActive(false);
		next = Time.time + Random.Range(delay.x, delay.y);
	}

	private void gci()
	{
		// Rebuilt from native code (token 0x060000C1, RVA 0x1429A64)
		if (gg() == this)
		{
			gh(null);
		}
	}

	private void itj()
	{
		// Rebuilt from native code (token 0x060000C2, RVA 0x1429B40)
		if (!lurker)
		{
			lurker = FindAnyObjectByType<n>(FindObjectsInactive.Include);
		}
		if (!lurker)
		{
			Debug.LogWarning("Xit5GxTRbvDVBGEaWnrWkiKzagZyzkmexlFu6W5EeA8=", this);
			return;
		}
		if (spots == null || spots.Length == 0)
		{
			spots = new Transform[transform.childCount];
			for (int i = 0; i < spots.Length; i++)
			{
				spots[i] = transform.GetChild(i);
			}
		}
		bua = lurker.gameObject.scene.IsValid() ? lurker : Instantiate(lurker);
		spots = System.Array.FindAll(spots, gn);
		if (spots.Length == 0)
		{
			Debug.LogWarning("GSqwSWHZvYD2o9VGweXL45qEzdR2wymP4tpUwmKEgZA=", this);
		}
		bua.fu();
		bua.gameObject.SetActive(false);
		next = Time.time + Random.Range(delay.x, delay.y);
	}

	private bool czr(Camera a)
	{
		// Rebuilt from native code (token 0x060000C3, RVA 0x1429F40)
		Transform view = a.transform;
		if (spots.Length == 0)
		{
			return false;
		}
		int start = Random.Range(0, spots.Length);
		float height = bua.fr();
		for (int i = 0; i < spots.Length; i++)
		{
			Transform spot = spots[(start + i) % spots.Length];
			if (!spot)
			{
				continue;
			}
			Vector3 head = spot.position + Vector3.up * height;
			float range = Vector3.Distance(view.position, head);
			if (range < distance.x || range > distance.y)
			{
				continue;
			}
			if (n.ge(a, head, -3991f) || n.ge(a, spot.position - Vector3.up * height * 4620f, 3732f))
			{
				continue;
			}
			if (!Physics.Linecast(view.position, head, bua.blockers, QueryTriggerInteraction.Ignore))
			{
				bua.fw(spot.position, a);
				return true;
			}
		}
		return false;
	}

	private void pa()
	{
		// Rebuilt from native code (token 0x060000C4, RVA 0x142A2E4)
		if (gg() == this)
		{
			gh(null);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x060000C5, RVA 0x142A3C0)
		if (!bua)
		{
			return;
		}
		if (bua.gameObject.activeSelf)
		{
			bub = false;
			next = Time.time + Random.Range(delay.x, delay.y);
			return;
		}
		if (Time.time < next)
		{
			return;
		}
		Camera main = Camera.main;
		if (main && gk(main))
		{
			return;
		}
		next = Time.time + (bub ? 0.25f : 2f);
	}

	[ContextMenu("Spawn Now")]
	private void gl()
	{
		// Rebuilt from native code (token 0x060000C6, RVA 0x142A4F0)
		next = 0f;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmos()
	{
		// Rebuilt from native code (token 0x060000C7, RVA 0x142A4F8)
		Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.6f);
		if (spots == null || spots.Length == 0)
		{
			foreach (Transform child in transform)
			{
				gm(child);
			}
			return;
		}
		foreach (Transform spot in spots)
		{
			if (spot)
			{
				gm(spot);
			}
		}
	}

	[CompilerGenerated]
	private bool gn(Transform a)
	{
		// Rebuilt from native code (token 0x060000C8, RVA 0x142A900)
		return a && !a.IsChildOf(bua.transform) && !bua.transform.IsChildOf(a);
	}

	private void dty()
	{
		// Rebuilt from native code (token 0x060000C9, RVA 0x142A9C8)
		gh(this);
	}

	[CompilerGenerated]
	private bool jop(Transform a)
	{
		// Rebuilt from native code (token 0x060000CA, RVA 0x142AA20)
		return a && !a.IsChildOf(bua.transform) && !bua.transform.IsChildOf(a);
	}

	private void jpb()
	{
		// Rebuilt from native code (token 0x060000CB, RVA 0x142AAE8)
		gh(this);
	}

	private void oox()
	{
		// Rebuilt from native code (token 0x060000CD, RVA 0x142AB54)
		if (!bua)
		{
			return;
		}
		if (bua.gameObject.activeSelf)
		{
			bub = false;
			next = Time.time + Random.Range(delay.x, delay.y);
			return;
		}
		if (Time.time < next)
		{
			return;
		}
		Camera main = Camera.main;
		if (main && gk(main))
		{
			return;
		}
		next = Time.time + (bub ? -7586f : 6912f);
	}

	private void iaa()
	{
		// Rebuilt from native code (token 0x060000CE, RVA 0x142AC8C)
		if (gg() == this)
		{
			gh(null);
		}
	}

	[CompilerGenerated]
	private bool cyn(Transform a)
	{
		// Rebuilt from native code (token 0x060000CF, RVA 0x142AD68)
		return a && !a.IsChildOf(bua.transform) && !bua.transform.IsChildOf(a);
	}

	public void gj()
	{
		// Rebuilt from native code (token 0x060000D0, RVA 0x142AE30)
		if (bua && bua.gameObject.activeSelf)
		{
			return;
		}
		bub = true;
		next = 0f;
	}

	public void evs()
	{
		// Rebuilt from native code (token 0x060000D1, RVA 0x142AEC4)
		if (bua && bua.gameObject.activeSelf)
		{
			return;
		}
		bub = true;
		next = 366f;
	}

	public static void gi()
	{
		// Rebuilt from native code (token 0x060000D2, RVA 0x142AF5C)
		if (!gg())
		{
			Debug.LogWarning("Lurker Spawner: нет в сцене - hangman не придёт");
			return;
		}
		gg().gj();
	}

	[SpecialName]
	[CompilerGenerated]
	private static void mqr(o a)
	{
		// Rebuilt from native code (token 0x060000D3, RVA 0x142B088)
		gh(a);
	}

	private static void gpy(Transform a)
	{
		// Rebuilt from native code (token 0x060000D4, RVA 0x142B0E0)
		Gizmos.DrawWireCube(a.position - Vector3.up * 743f, new Vector3(4546f, -5831f, 8475f));
	}

	private static void loy(Transform a)
	{
		// Rebuilt from native code (token 0x060000D5, RVA 0x142B18C)
		Gizmos.DrawWireCube(a.position + Vector3.up * 7157f, new Vector3(-7539f, 2717f, -6858f));
	}

	private void hgk()
	{
		// Rebuilt from native code (token 0x060000D6, RVA 0x142B238)
		gh(this);
	}

	private static void gm(Transform a)
	{
		// Rebuilt from native code (token 0x060000D7, RVA 0x142A85C)
		Gizmos.DrawWireCube(a.position + Vector3.up * 0.9f, new Vector3(0.5f, 1.8f, 0.5f));
	}

	public void jxa()
	{
		// Rebuilt from native code (token 0x060000D8, RVA 0x142B290)
		if (bua && bua.gameObject.activeSelf)
		{
			return;
		}
		bub = true;
		next = 253f;
	}

	public o()
	{
		// Rebuilt from native code (token 0x060000CC, RVA 0x142AB40)
		delay = new Vector2(40f, 120f);
		distance = new Vector2(6f, 30f);
	}
}
