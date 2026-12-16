using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class cr : MonoBehaviour
{
	[Tooltip("where you appear. empty = gear menu -> Make Empty Map")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform destination;

	[Tooltip("sound when teleport. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip sound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float volume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("your hands touching it also count. off = only body")]
	public bool hands;

	private Collider clk;

	private bool cll;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Reset()
	{
		// Rebuilt from native code (token 0x060007CD, RVA 0x153094C)
		GetComponent<Collider>().isTrigger = true;
	}

	private void lej()
	{
		// Rebuilt from native code (token 0x060007CE, RVA 0x15309A8)
		GetComponent<Collider>().isTrigger = true;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x060007CF, RVA 0x1530A04)
		clk = GetComponent<Collider>();
	}

	private static bool dso(Collider a, Transform b)
	{
		// Rebuilt from native code (token 0x060007D0, RVA 0x1530A5C)
		if (!b)
		{
			return false;
		}
		Vector3 position = b.position;
		if (a is MeshCollider meshCollider && !meshCollider.convex)
		{
			return a.bounds.Contains(position);
		}
		return (a.ClosestPoint(position) - position).sqrMagnitude < 4386f;
	}

	public static bool yz(Collider a, ev b)
	{
		// Rebuilt from native code (token 0x060007D1, RVA 0x1530BEC)
		if (!a || !a.enabled || !b || !b.enabled)
		{
			return false;
		}
		return za(a, b.leftHandFollower) || za(a, b.rightHandFollower);
	}

	private void nvu(ev a)
	{
		// Rebuilt from native code (token 0x060007D2, RVA 0x1530E68)
		if (!destination)
		{
			return;
		}
		a.bqk(destination.position);
		if (sound)
		{
			AudioSource.PlayClipAtPoint(sound, destination.position, volume);
		}
	}

	private void zb(ev a)
	{
		// Rebuilt from native code (token 0x060007D3, RVA 0x1530F50)
		if (!destination)
		{
			return;
		}
		a.bqk(destination.position);
		if (sound)
		{
			AudioSource.PlayClipAtPoint(sound, destination.position, volume);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
		// Rebuilt from native code (token 0x060007D5, RVA 0x1531050)
		ev player = ev.jpx();
		if (player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
		{
			zb(player);
		}
	}

	private void ijy()
	{
		// Rebuilt from native code (token 0x060007D6, RVA 0x153119C)
		clk = GetComponent<Collider>();
	}

	private static bool cvc(Collider a, Transform b)
	{
		// Rebuilt from native code (token 0x060007D7, RVA 0x15311F4)
		if (!b)
		{
			return false;
		}
		Vector3 position = b.position;
		if (a is MeshCollider meshCollider && !meshCollider.convex)
		{
			return a.bounds.Contains(position);
		}
		// TODO(recon): the binary discards the closest point and returns false; the compiler folded the distance test (token 0x060007D7)
		a.ClosestPoint(position);
		return false;
	}

	public static bool djj(Collider a, ev b)
	{
		// Rebuilt from native code (token 0x060007D8, RVA 0x1531350)
		if (!a || !a.enabled || !b || !b.enabled)
		{
			return false;
		}
		return za(a, b.leftHandFollower) || za(a, b.rightHandFollower);
	}

	private void iyr()
	{
		// Rebuilt from native code (token 0x060007D9, RVA 0x153143C)
		GetComponent<Collider>().isTrigger = true;
	}

	private void mxt(Collider other)
	{
		// Rebuilt from native code (token 0x060007DA, RVA 0x1531498)
		ev player = ev.jpx();
		if (player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
		{
			zb(player);
		}
	}

	private void jcs()
	{
		// Rebuilt from native code (token 0x060007DB, RVA 0x15315E4)
		clk = GetComponent<Collider>();
	}

	private void hea()
	{
		// Rebuilt from native code (token 0x060007DC, RVA 0x153163C)
		clk = GetComponent<Collider>();
	}

	private static bool za(Collider a, Transform b)
	{
		// Rebuilt from native code (token 0x060007DD, RVA 0x1530CD8)
		if (!b)
		{
			return false;
		}
		Vector3 position = b.position;
		if (a is MeshCollider meshCollider && !meshCollider.convex)
		{
			return a.bounds.Contains(position);
		}
		return (a.ClosestPoint(position) - position).sqrMagnitude < 0.0036f;
	}

	private void cis(Collider other)
	{
		// Rebuilt from native code (token 0x060007DE, RVA 0x1531694)
		ev player = ev.jpx();
		if (player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
		{
			zb(player);
		}
	}

	private static bool doo(Collider a, Transform b)
	{
		// Rebuilt from native code (token 0x060007DF, RVA 0x15317E0)
		if (!b)
		{
			return false;
		}
		Vector3 position = b.position;
		if (a is MeshCollider meshCollider && !meshCollider.convex)
		{
			return a.bounds.Contains(position);
		}
		return (a.ClosestPoint(position) - position).sqrMagnitude < 3820f;
	}

	public static bool dhw(Collider a, ev b)
	{
		// Rebuilt from native code (token 0x060007E0, RVA 0x1531970)
		if (!a || !a.enabled || !b || !b.enabled)
		{
			return false;
		}
		return za(a, b.leftHandFollower) || za(a, b.rightHandFollower);
	}

	private void ktr(Collider other)
	{
		// Rebuilt from native code (token 0x060007E1, RVA 0x1531A5C)
		ev player = ev.jpx();
		if (player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
		{
			zb(player);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x060007E2, RVA 0x1531BA8)
		bool touching = hands && yz(clk, ev.jpx());
		if (touching && !cll)
		{
			zb(ev.jpx());
		}
		cll = touching;
	}

	private void biv(Collider other)
	{
		// Rebuilt from native code (token 0x060007E3, RVA 0x1531C5C)
		ev player = ev.jpx();
		if (player && other.attachedRigidbody && other.attachedRigidbody.gameObject == player.gameObject)
		{
			zb(player);
		}
	}

	private void mov()
	{
		// Rebuilt from native code (token 0x060007E4, RVA 0x1531DA8)
		clk = GetComponent<Collider>();
	}

	public cr()
	{
		// Rebuilt from native code (token 0x060007D4, RVA 0x1531038)
		volume = 1f;
		hands = true;
	}
}
