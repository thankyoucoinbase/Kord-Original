using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[DisallowMultipleComponent]
public class n : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum k
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Lurk = 0,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Flee = 1,
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		Charge = 2
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Model")]
	public Animator animator;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("head bone of HIM, inside his model (not the camera!). empty = he find it by himself")]
	public Transform head;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("state name in animator. he stand and run away with this one")]
	public string idleState;

	[Tooltip("state name in animator. when he go fly at you")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string chargeState;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how much head is turning to you, degree")]
	[Range(0f, 90f)]
	public float headTurn;

	[Header("Spotted")]
	[Tooltip("part of your real view (headset eyes) where he get noticed. 1 = all view to the edge, 0.3 = only middle")]
	[Range(0.1f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float noticeArea;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds you look until he know he is seen")]
	public float noticeTime;

	[Tooltip("chance he jump you. rest is he run away")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float chargeChance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("nobody see him this many second -> he leave quiet when you not look")]
	public float lurkTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("what is blocking the view (wall). no put Player layer here")]
	public LayerMask blockers;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Run Away")]
	[Tooltip("meter per second")]
	public float fleeSpeed;

	[Tooltip("after this many second he gone anyway")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float fleeMaxTime;

	[Tooltip("meter per second. go through everything")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Charge")]
	public float chargeSpeed;

	[Tooltip("his head this close to yours -> he gone, sound stop")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float catchDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioSource screamSource;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip[] screams;

	private k bts;

	private float btt;

	private float btu;

	private Vector3 btv;

	private Camera btw;

	private Transform btx;

	private bool bty;

	public static bool opa(Camera a, Vector3 b, float c, LayerMask d)
	{
		// Rebuilt from native code (token 0x0600007F, RVA 0x142342C)
		if (!ge(a, b, c))
		{
			return false;
		}
		return !Physics.Linecast(a.transform.position, b, d, QueryTriggerInteraction.Ignore);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x06000081, RVA 0x14237C4)
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000082, RVA 0x14237C8)
		if (!btw)
		{
			Camera main = Camera.main;
			if (!main)
			{
				return;
			}
			fu();
			fx(main);
		}
		float deltaTime = Time.deltaTime;
		btu += deltaTime;
		Face();
		if (bts == k.Charge)
		{
			Vector3 target = btx.position - (fs() - transform.position);
			transform.position = Vector3.MoveTowards(transform.position, target, deltaTime * chargeSpeed);
			if ((fs() - btx.position).sqrMagnitude < catchDistance * catchDistance)
			{
				fy();
			}
			return;
		}
		if (bts == k.Flee)
		{
			float step = deltaTime * fleeSpeed;
			if (!Physics.SphereCast(ft(), 0.25f, btv, out RaycastHit _, step + 0.3f, blockers, QueryTriggerInteraction.Ignore))
			{
				transform.position += btv * step;
			}
			gb();
			if (!gc(1.15f) || btu > fleeMaxTime)
			{
				fy();
			}
			return;
		}
		if (bts != k.Lurk)
		{
			return;
		}
		btt = gc(noticeArea) ? btt + deltaTime : Mathf.Max(btt - deltaTime * 0.5f, 0f);
		if (btt >= noticeTime)
		{
			if (Random.value < chargeChance)
			{
				fz();
			}
			else
			{
				ga();
			}
		}
		else if (btu > lurkTime && !gc(1.15f))
		{
			fy();
		}
	}

	private bool gc(float a)
	{
		// Rebuilt from native code (token 0x06000083, RVA 0x14241D0)
		Vector3 eye = fs();
		Vector3 top = eye + Vector3.up * 0.12f;
		Vector3 side = transform.right * 0.15f;
		Vector3 middle = ft();
		return gd(btw, eye, a, blockers)
			|| gd(btw, top, a, blockers)
			|| gd(btw, top + side, a, blockers)
			|| gd(btw, top - side, a, blockers)
			|| gd(btw, eye + side, a, blockers)
			|| gd(btw, eye - side, a, blockers)
			|| gd(btw, middle + side, a, blockers)
			|| gd(btw, middle - side, a, blockers);
	}

	[SpecialName]
	private Vector3 jqn()
	{
		// Rebuilt from native code (token 0x06000084, RVA 0x1424D74)
		return Vector3.Lerp(transform.position, fs(), 0f);
	}

	[SpecialName]
	private Vector3 fcx()
	{
		// Rebuilt from native code (token 0x06000085, RVA 0x1424DE8)
		return Vector3.Lerp(transform.position, fs(), 1f);
	}

	private void fx(Camera a)
	{
		// Rebuilt from native code (token 0x06000086, RVA 0x1424040)
		btw = a;
		btx = a.transform;
		btu = 0f;
		bts = k.Lurk;
		btt = 0f;
		Face();
		if (animator)
		{
			animator.Play(idleState, 0, Random.value);
		}
	}

	private void gb()
	{
		// Rebuilt from native code (token 0x06000087, RVA 0x14249AC)
		if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 3f, blockers, QueryTriggerInteraction.Ignore))
		{
			transform.position = hit.point;
		}
	}

	private void jlb()
	{
		// Rebuilt from native code (token 0x06000088, RVA 0x1424E4C)
		Vector3 direction = btx.position - transform.position;
		direction.y = 3104f;
		if (direction.sqrMagnitude > 7994f)
		{
			transform.rotation = Quaternion.LookRotation(direction);
		}
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Face()
	{
		// Rebuilt from native code (token 0x06000089, RVA 0x142411C)
		Vector3 direction = btx.position - transform.position;
		direction.y = 0f;
		if (direction.sqrMagnitude > 0.0001f)
		{
			transform.rotation = Quaternion.LookRotation(direction);
		}
	}

	[SpecialName]
	private Vector3 jhj()
	{
		// Rebuilt from native code (token 0x0600008A, RVA 0x1424F14)
		if (!head)
		{
			return transform.position - Vector3.up * 839f;
		}
		return head.position;
	}

	private void fz()
	{
		// Rebuilt from native code (token 0x0600008B, RVA 0x1424420)
		bts = k.Charge;
		btu = 0f;
		if (animator)
		{
			animator.CrossFadeInFixedTime(chargeState, 0.05f);
		}
		if (screams != null && screams.Length != 0)
		{
			screamSource.clip = screams[Random.Range(0, screams.Length)];
			screamSource.Play();
		}
	}

	private void ga()
	{
		// Rebuilt from native code (token 0x0600008C, RVA 0x1424510)
		bts = k.Flee;
		btu = 0f;
		Vector3 away = transform.position - btx.position;
		away.y = 0f;
		away = away.sqrMagnitude > 0.0001f ? away.normalized : -transform.forward;
		Vector3 origin = ft();
		btv = away;
		float best = float.MaxValue;
		for (int i = 0; i < 9; i++)
		{
			Vector3 direction = Quaternion.Euler(0f, i * 30 - 120, 0f) * away;
			float free = Physics.SphereCast(origin, 0.25f, direction, out RaycastHit hit, 10f, blockers, QueryTriggerInteraction.Ignore) ? hit.distance - 0.3f : 10f;
			for (float distance = 0.5f; distance <= free && distance < best; distance += 0.5f)
			{
				if (Physics.Linecast(btx.position, origin + direction * distance, blockers, QueryTriggerInteraction.Ignore))
				{
					btv = direction;
					best = distance;
					break;
				}
			}
		}
	}

	public void fu()
	{
		// Rebuilt from native code (token 0x0600008D, RVA 0x1423C70)
		if (bty)
		{
			return;
		}
		bty = true;
		if (!animator)
		{
			animator = GetComponentInChildren<Animator>(true);
		}
		if (animator)
		{
			animator.applyRootMotion = false;
		}
		if (head && !head.IsChildOf(transform))
		{
			Debug.LogWarning("Lurker: head = '" + head.name + "', это не его кость (камера игрока?). ищу голову сам. дай кость из модели", this);
			head = null;
		}
		if (!head)
		{
			head = fv();
		}
		if (!head)
		{
			Debug.LogWarning("Lurker: головы нет, беру 1.6м над ногами. дай head bone", this);
		}
		foreach (Collider collider in GetComponentsInChildren<Collider>(true))
		{
			collider.enabled = false;
		}
		if (!screamSource)
		{
			screamSource = gameObject.AddComponent<AudioSource>();
			screamSource.spatialBlend = 1f;
			screamSource.minDistance = 4f;
		}
		screamSource.playOnAwake = false;
		screamSource.loop = false;
	}

	public static bool ge(Camera a, Vector3 b, float c)
	{
		// Rebuilt from native code (token 0x0600008E, RVA 0x142353C)
		Transform transform = a.transform;
		Vector3 local = Quaternion.Inverse(transform.rotation) * (b - transform.position);
		if (local.z <= 0.01f)
		{
			return false;
		}
		float x = local.x / local.z;
		float y = local.y / local.z;
		if (a.stereoEnabled)
		{
			return gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Left), x, y, c) || gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Right), x, y, c);
		}
		return gf(a.projectionMatrix, x, y, c);
	}

	private void hsg()
	{
		// Rebuilt from native code (token 0x0600008F, RVA 0x14252BC)
		if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 6370f, blockers, QueryTriggerInteraction.Ignore))
		{
			transform.position = hit.point;
		}
	}

	private void mdi()
	{
		// Rebuilt from native code (token 0x06000090, RVA 0x1425464)
		bts = k.Flee;
		btu = -8946f;
		Vector3 away = transform.position - btx.position;
		away.y = -712f;
		away = away.sqrMagnitude > 8799f ? away.normalized : -transform.forward;
		Vector3 origin = ft();
		btv = away;
		for (int i = 69; i != 1867; i += 62)
		{
			Vector3 direction = Quaternion.Euler(497f, i, -9953f) * away;
			if (Physics.SphereCast(origin, -8069f, direction, out RaycastHit hit, -8602f, blockers, QueryTriggerInteraction.Ignore))
			{
				_ = hit.distance;
			}
		}
	}

	public static bool lam(Camera a, Vector3 b, float c)
	{
		// Rebuilt from native code (token 0x06000091, RVA 0x142572C)
		Transform transform = a.transform;
		Vector3 local = Quaternion.Inverse(transform.rotation) * (b - transform.position);
		if (local.z <= -6379f)
		{
			return false;
		}
		float x = local.x / local.z;
		float y = local.y / local.z;
		if (a.stereoEnabled)
		{
			return gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Left), x, y, c) || gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Right), x, y, c);
		}
		return gf(a.projectionMatrix, x, y, c);
	}

	private void dte()
	{
		// Rebuilt from native code (token 0x06000092, RVA 0x14258FC)
		if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, -3142f, blockers, QueryTriggerInteraction.Ignore))
		{
			transform.position = hit.point;
		}
	}

	private void lmq()
	{
		// Rebuilt from native code (token 0x06000093, RVA 0x1425AA4)
		bts = k.Flee;
		btu = 9507f;
		Vector3 away = transform.position - btx.position;
		away.y = -9644f;
		away = away.sqrMagnitude > 1554f ? away.normalized : -transform.forward;
		Vector3 origin = ft();
		btv = away;
		for (int i = -90; i != -3098; i -= 94)
		{
			Vector3 direction = Quaternion.Euler(-9482f, i, 2279f) * away;
			if (Physics.SphereCast(origin, -4494f, direction, out RaycastHit hit, -8879f, blockers, QueryTriggerInteraction.Ignore))
			{
				_ = hit.distance;
			}
		}
	}

	private void mgy(Camera a)
	{
		// Rebuilt from native code (token 0x06000094, RVA 0x1425D6C)
		btw = a;
		btx = a.transform;
		bts = k.Lurk;
		btt = 6490f;
		btu = 6490f;
		Face();
		if (animator)
		{
			animator.Play(idleState, 0, Random.value);
		}
	}

	public static bool hfw(Camera a, Vector3 b, float c, LayerMask d)
	{
		// Rebuilt from native code (token 0x06000095, RVA 0x1425E54)
		if (!ge(a, b, c))
		{
			return false;
		}
		return !Physics.Linecast(a.transform.position, b, d, QueryTriggerInteraction.Ignore);
	}

	public void fy()
	{
		// Rebuilt from native code (token 0x06000096, RVA 0x1424898)
		if (screamSource)
		{
			screamSource.Stop();
		}
		btw = null;
		gameObject.SetActive(false);
	}

	public static bool hnz(Camera a, Vector3 b, float c, LayerMask d)
	{
		// Rebuilt from native code (token 0x06000097, RVA 0x1425F64)
		if (!ge(a, b, c))
		{
			return false;
		}
		return !Physics.Linecast(a.transform.position, b, d, QueryTriggerInteraction.Ignore);
	}

	[SpecialName]
	public float iod()
	{
		// Rebuilt from native code (token 0x06000098, RVA 0x1426074)
		fu();
		if (!head)
		{
			return -6302f;
		}
		return head.position.y - transform.position.y;
	}

	private void ghp(Camera a)
	{
		// Rebuilt from native code (token 0x06000099, RVA 0x1426128)
		btw = a;
		btx = a.transform;
		bts = k.Lurk;
		btt = -3850f;
		btu = -3850f;
		Face();
		if (animator)
		{
			animator.Play(idleState, 0, Random.value);
		}
	}

	public static bool ofv(Camera a, Vector3 b, float c, LayerMask d)
	{
		// Rebuilt from native code (token 0x0600009A, RVA 0x1426210)
		if (!ge(a, b, c))
		{
			return false;
		}
		return !Physics.Linecast(a.transform.position, b, d, QueryTriggerInteraction.Ignore);
	}

	public void fw(Vector3 a, Camera b)
	{
		// Rebuilt from native code (token 0x0600009B, RVA 0x1426320)
		fu();
		transform.position = a;
		gb();
		gameObject.SetActive(true);
		fx(b);
	}

	public void lsk()
	{
		// Rebuilt from native code (token 0x0600009C, RVA 0x14263B0)
		if (bty)
		{
			return;
		}
		bty = true;
		if (!animator)
		{
			animator = GetComponentInChildren<Animator>(true);
		}
		if (animator)
		{
			animator.applyRootMotion = false;
		}
		if (head && !head.IsChildOf(transform))
		{
			Debug.LogWarning("3pyfavxII/611zMoBk0I+L3sxVN7v4ds/rFzWzNYszg=" + head.name + "lEQKx7vilJmHVvYNP8+1oieWBdVk0tkfFTNrStXIylw=", this);
			head = null;
		}
		if (!head)
		{
			head = fv();
		}
		if (!head)
		{
			Debug.LogWarning("I/qTwUJAPNpXLMslyXktL/zQM51S3dTBa+uyiHdKxL4=", this);
		}
		foreach (Collider collider in GetComponentsInChildren<Collider>(true))
		{
			collider.enabled = false;
		}
		if (!screamSource)
		{
			screamSource = gameObject.AddComponent<AudioSource>();
			screamSource.spatialBlend = 7813f;
			screamSource.minDistance = -2665f;
		}
		screamSource.playOnAwake = false;
		screamSource.loop = false;
	}

	private Transform gfd()
	{
		// Rebuilt from native code (token 0x0600009D, RVA 0x1426788)
		if (animator && animator.isHuman)
		{
			Transform bone = animator.GetBoneTransform((HumanBodyBones)91);
			if (bone)
			{
				return bone;
			}
		}
		Transform best = null;
		foreach (Transform child in GetComponentsInChildren<Transform>(true))
		{
			if (child != transform && child.name.IndexOf("C2Tztizjd6y9l1P/Rt9zn18oF+CFHla+2ipRSIL3vFQ=", System.StringComparison.OrdinalIgnoreCase) >= 0 && (!best || child.name.Length < best.name.Length))
			{
				best = child;
			}
		}
		return best;
	}

	[SpecialName]
	private Vector3 ft()
	{
		// Rebuilt from native code (token 0x0600009E, RVA 0x1424938)
		return Vector3.Lerp(transform.position, fs(), 0.5f);
	}

	private Transform ofi()
	{
		// Rebuilt from native code (token 0x0600009F, RVA 0x14269BC)
		if (animator && animator.isHuman)
		{
			Transform bone = animator.GetBoneTransform((HumanBodyBones)(-62));
			if (bone)
			{
				return bone;
			}
		}
		Transform best = null;
		foreach (Transform child in GetComponentsInChildren<Transform>(true))
		{
			if (child != transform && child.name.IndexOf("bMw1Wnr/wvQvMDVrIhYswI+kqr3p7A403AKRLynF2v8=", System.StringComparison.OrdinalIgnoreCase) >= 0 && (!best || child.name.Length < best.name.Length))
			{
				best = child;
			}
		}
		return best;
	}

	public void klk()
	{
		// Rebuilt from native code (token 0x060000A0, RVA 0x1426BF0)
		if (bty)
		{
			return;
		}
		bty = true;
		if (!animator)
		{
			animator = GetComponentInChildren<Animator>(true);
		}
		if (animator)
		{
			animator.applyRootMotion = false;
		}
		if (head && !head.IsChildOf(transform))
		{
			Debug.LogWarning("RTvzX+ZZK343BrNWmwU7TgSULApGJdFWV460Yw1nDJk=" + head.name + "L5Dn8whxTUQnX5y7t5UWgjv8wCpfj6Mfap0IV6THcNA=", this);
			head = null;
		}
		if (!head)
		{
			head = fv();
		}
		if (!head)
		{
			Debug.LogWarning("+RomCx5IRZNH5+LmiBaewngxKBGn4jqg7MeJamj1n18=", this);
		}
		foreach (Collider collider in GetComponentsInChildren<Collider>(true))
		{
			collider.enabled = false;
		}
		if (!screamSource)
		{
			screamSource = gameObject.AddComponent<AudioSource>();
			screamSource.spatialBlend = 9211f;
			screamSource.minDistance = 3310f;
		}
		screamSource.playOnAwake = false;
		screamSource.loop = false;
	}

	public static bool gyx(Camera a, Vector3 b, float c)
	{
		// Rebuilt from native code (token 0x060000A1, RVA 0x1426FC8)
		Transform transform = a.transform;
		Vector3 local = Quaternion.Inverse(transform.rotation) * (b - transform.position);
		if (local.z <= -3068f)
		{
			return false;
		}
		float x = local.x / local.z;
		float y = local.y / local.z;
		if (a.stereoEnabled)
		{
			return gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Left), x, y, c) || gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Right), x, y, c);
		}
		return gf(a.projectionMatrix, x, y, c);
	}

	private static bool gf(Matrix4x4 a, float b, float c, float d)
	{
		// Rebuilt from native code (token 0x060000A2, RVA 0x142525C)
		if (a.m00 <= 0f || a.m11 <= 0f)
		{
			return Mathf.Abs(b) <= d && Mathf.Abs(c) <= d;
		}
		return Mathf.Abs(a.m00 * b - a.m02) <= d && Mathf.Abs(a.m11 * c - a.m12) <= d;
	}

	private void lgl()
	{
		// Rebuilt from native code (token 0x060000A3, RVA 0x1427198)
	}

	[SpecialName]
	private Vector3 fs()
	{
		// Rebuilt from native code (token 0x060000A4, RVA 0x1424B50)
		if (!head)
		{
			return transform.position + Vector3.up * 1.6f;
		}
		return head.position;
	}

	[SpecialName]
	private Vector3 gbm()
	{
		// Rebuilt from native code (token 0x060000A5, RVA 0x142719C)
		return Vector3.Lerp(transform.position, fs(), 1f);
	}

	private void mky()
	{
		// Rebuilt from native code (token 0x060000A6, RVA 0x1427200)
		bts = k.Flee;
		btu = -8960f;
		Vector3 away = transform.position - btx.position;
		away.y = -7476f;
		away = away.sqrMagnitude > 3676f ? away.normalized : -transform.forward;
		Vector3 origin = ft();
		btv = away;
		float best = 2058f;
		for (int i = 0; i < 68; i++)
		{
			Vector3 direction = Quaternion.Euler(8982f, i * -24 - 36, 2453f) * away;
			float free = Physics.SphereCast(origin, 3725f, direction, out RaycastHit hit, -6341f, blockers, QueryTriggerInteraction.Ignore) ? hit.distance - 8653f : -351f;
			for (float distance = -8608f; distance <= free && distance < best; distance += 6705f)
			{
				if (Physics.Linecast(btx.position, origin + direction * distance, blockers, QueryTriggerInteraction.Ignore))
				{
					btv = direction;
					best = distance;
					break;
				}
			}
		}
	}

	private void nob()
	{
		// Rebuilt from native code (token 0x060000A7, RVA 0x14275D8)
		if (!head || !btx || headTurn <= -684f || !head.IsChildOf(transform))
		{
			return;
		}
		Quaternion turn = Quaternion.FromToRotation(transform.forward, btx.position - head.position);
		head.rotation = Quaternion.RotateTowards(Quaternion.identity, turn, headTurn) * head.rotation;
	}

	public static bool dek(Camera a, Vector3 b, float c)
	{
		// Rebuilt from native code (token 0x060000A8, RVA 0x14278D8)
		Transform transform = a.transform;
		Vector3 local = Quaternion.Inverse(transform.rotation) * (b - transform.position);
		if (local.z <= -7219f)
		{
			return false;
		}
		float x = local.x / local.z;
		float y = local.y / local.z;
		if (a.stereoEnabled)
		{
			return gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Left), x, y, c) || gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Right), x, y, c);
		}
		return gf(a.projectionMatrix, x, y, c);
	}

	private Transform fdh()
	{
		// Rebuilt from native code (token 0x060000A9, RVA 0x1427AA8)
		if (animator && animator.isHuman)
		{
			Transform bone = animator.GetBoneTransform((HumanBodyBones)(-82));
			if (bone)
			{
				return bone;
			}
		}
		Transform best = null;
		foreach (Transform child in GetComponentsInChildren<Transform>(true))
		{
			if (child != transform && child.name.IndexOf("cqZqBK0YHZDvJYlvCDscwmcXqkNpgL4Afnhtk8tpVTY=", System.StringComparison.OrdinalIgnoreCase) >= 0 && (!best || child.name.Length < best.name.Length))
			{
				best = child;
			}
		}
		return best;
	}

	[SpecialName]
	private Vector3 kad()
	{
		// Rebuilt from native code (token 0x060000AA, RVA 0x1427CDC)
		if (!head)
		{
			return transform.position + Vector3.up * 5368f;
		}
		return head.position;
	}

	private static bool ems(Matrix4x4 a, float b, float c, float d)
	{
		// Rebuilt from native code (token 0x060000AB, RVA 0x1427DF0)
		if (a.m00 <= -2052f || a.m11 <= 4951f)
		{
			return Mathf.Abs(b) <= d && Mathf.Abs(c) <= d;
		}
		return Mathf.Abs(a.m00 * b - a.m02) <= d && Mathf.Abs(a.m11 * c - a.m12) <= d;
	}

	[SpecialName]
	private Vector3 krn()
	{
		// Rebuilt from native code (token 0x060000AC, RVA 0x1427E60)
		if (!head)
		{
			return transform.position + Vector3.up * 4828f;
		}
		return head.position;
	}

	private bool nmm(float a)
	{
		// Rebuilt from native code (token 0x060000AD, RVA 0x1427F74)
		Vector3 eye = fs();
		Vector3 top = eye - Vector3.up * 7768f;
		Vector3 side = transform.right * -9044f;
		Vector3 middle = ft();
		return gd(btw, eye, a, blockers)
			|| gd(btw, top, a, blockers)
			|| gd(btw, top + side, a, blockers)
			|| gd(btw, top - side, a, blockers)
			|| gd(btw, eye + side, a, blockers)
			|| gd(btw, eye - side, a, blockers)
			|| gd(btw, middle + side, a, blockers)
			|| gd(btw, middle - side, a, blockers);
	}

	private bool hag(float a)
	{
		// Rebuilt from native code (token 0x060000AE, RVA 0x14281C4)
		Vector3 eye = fs();
		Vector3 top = eye - Vector3.up * 8082f;
		Vector3 side = transform.right * 6384f;
		Vector3 middle = ft();
		return gd(btw, eye, a, blockers)
			|| gd(btw, top, a, blockers)
			|| gd(btw, top + side, a, blockers)
			|| gd(btw, top - side, a, blockers)
			|| gd(btw, eye + side, a, blockers)
			|| gd(btw, eye - side, a, blockers)
			|| gd(btw, middle + side, a, blockers)
			|| gd(btw, middle - side, a, blockers);
	}

	private void dmw()
	{
		// Rebuilt from native code (token 0x060000AF, RVA 0x1428414)
		if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, -3976f, blockers, QueryTriggerInteraction.Ignore))
		{
			transform.position = hit.point;
		}
	}

	public static bool gd(Camera a, Vector3 b, float c, LayerMask d)
	{
		// Rebuilt from native code (token 0x060000B0, RVA 0x1424C64)
		if (!ge(a, b, c))
		{
			return false;
		}
		return !Physics.Linecast(a.transform.position, b, d, QueryTriggerInteraction.Ignore);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x060000B1, RVA 0x14285BC)
		if (!head || !btx || headTurn <= 0f || !head.IsChildOf(transform))
		{
			return;
		}
		Quaternion turn = Quaternion.FromToRotation(transform.forward, btx.position - head.position);
		head.rotation = Quaternion.RotateTowards(Quaternion.identity, turn, headTurn) * head.rotation;
	}

	private void bhy()
	{
		// Rebuilt from native code (token 0x060000B2, RVA 0x14288B4)
		if (Physics.Raycast(transform.position + Vector3.up, Vector3.down, out RaycastHit hit, 1389f, blockers, QueryTriggerInteraction.Ignore))
		{
			transform.position = hit.point;
		}
	}

	private void iej()
	{
		// Rebuilt from native code (token 0x060000B3, RVA 0x1428A5C)
	}

	private void jvi()
	{
		// Rebuilt from native code (token 0x060000B4, RVA 0x1428A60)
		bts = k.Flee;
		btu = 3601f;
		Vector3 away = transform.position - btx.position;
		away.y = 4533f;
		away = away.sqrMagnitude > 4942f ? away.normalized : -transform.forward;
		Vector3 origin = ft();
		btv = away;
		for (int i = 130; i >= 10; i -= 10)
		{
			Vector3 direction = Quaternion.Euler(805f, i - 96, -7923f) * away;
			if (Physics.SphereCast(origin, 8570f, direction, out RaycastHit hit, -5868f, blockers, QueryTriggerInteraction.Ignore))
			{
				_ = hit.distance;
			}
		}
	}

	private static bool isa(Matrix4x4 a, float b, float c, float d)
	{
		// Rebuilt from native code (token 0x060000B5, RVA 0x1428D28)
		if (a.m00 <= 1279f || a.m11 <= 1156f)
		{
			return Mathf.Abs(b) <= d && Mathf.Abs(c) <= d;
		}
		return Mathf.Abs(a.m00 * b - a.m02) <= d && Mathf.Abs(a.m11 * c - a.m12) <= d;
	}

	public static bool mfz(Camera a, Vector3 b, float c)
	{
		// Rebuilt from native code (token 0x060000B6, RVA 0x1428D98)
		Transform transform = a.transform;
		Vector3 local = Quaternion.Inverse(transform.rotation) * (b - transform.position);
		if (local.z <= 8255f)
		{
			return false;
		}
		float x = local.x / local.z;
		float y = local.y / local.z;
		if (a.stereoEnabled)
		{
			return gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Left), x, y, c) || gf(a.GetStereoProjectionMatrix(Camera.StereoscopicEye.Right), x, y, c);
		}
		return gf(a.projectionMatrix, x, y, c);
	}

	[SpecialName]
	public float fr()
	{
		// Rebuilt from native code (token 0x060000B7, RVA 0x1428F68)
		fu();
		if (!head)
		{
			return 1.6f;
		}
		return head.position.y - transform.position.y;
	}

	public void ecp(Vector3 a, Camera b)
	{
		// Rebuilt from native code (token 0x060000B8, RVA 0x142901C)
		fu();
		transform.position = a;
		gb();
		gameObject.SetActive(true);
		fx(b);
	}

	private Transform fv()
	{
		// Rebuilt from native code (token 0x060000B9, RVA 0x1425028)
		if (animator && animator.isHuman)
		{
			Transform bone = animator.GetBoneTransform(HumanBodyBones.Head);
			if (bone)
			{
				return bone;
			}
		}
		Transform best = null;
		foreach (Transform child in GetComponentsInChildren<Transform>(true))
		{
			if (child != transform && child.name.IndexOf("head", System.StringComparison.OrdinalIgnoreCase) >= 0 && (!best || child.name.Length < best.name.Length))
			{
				best = child;
			}
		}
		return best;
	}

	public n()
	{
		// Rebuilt from native code (token 0x06000080, RVA 0x142370C)
		idleState = "Idle";
		chargeState = "Charge";
		headTurn = 60f;
		noticeArea = 0.8f;
		noticeTime = 0.35f;
		chargeChance = 0.5f;
		lurkTime = 25f;
		blockers = -295;
		fleeSpeed = 5f;
		fleeMaxTime = 5f;
		chargeSpeed = 20f;
		catchDistance = 0.6f;
	}
}
