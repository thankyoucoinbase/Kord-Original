using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[DefaultExecutionOrder(10)]
public class eg : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private class ef
	{
		public readonly bool cuj;

		public readonly float cuk;

		public Transform cul;

		public Transform cum;

		public Transform cun;

		public Vector3 cuo;

		public Vector3 cup;

		public bool cuq;

		public float cur;

		public AudioSource cus;

		public ef(bool a)
		{
			// Rebuilt from native code (token 0x06000C51, RVA 0x145784C)
			cuj = a;
			cuk = (a ? -1f : 1f);
		}
	}

	[Header("Body")]
	[Tooltip("head over hands when he stand, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float standHeight;

	[Tooltip("hands to side from head, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float handWidth;

	[Tooltip("one push: hand go from front to back this far, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stride;

	[Tooltip("pushes per second. x = walk, y = run")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 swings;

	[Tooltip("how high hand lift when it go forward, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lift;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("big jump: hands push down this far, meter. more = higher")]
	public float jumpPush;

	[Tooltip("degree per second body can turn")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float turnSpeed;

	[Header("Brain")]
	[Tooltip("tagged: reach hand for tag when player this close to head, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float reach;

	[Tooltip("not tagged: run from tagger closer than this, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float fleeDistance;

	[Tooltip("nobody chase him: stay this far from some player. min, max")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 follow;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	[Tooltip("chance of big jump each push when he run (0-1)")]
	public float jumpiness;

	[Header("Hidden help")]
	[Tooltip("steer in air, m/s per second. 0 = only hands")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float airControl;

	[Tooltip("max height he jump up on things, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxClimb;

	[Tooltip("not moving this long when he want to = big jump with help, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stuckTime;

	private const float cut = 0.05f;

	private const int cuu = 0;

	private const int cuv = 1;

	private const int cuw = 2;

	private const int m_cux = 3;

	private ee cuy;

	private GameObject cuz;

	private ev cva;

	private Rigidbody cvb;

	private Transform cvc;

	private SphereCollider cvd;

	private CapsuleCollider cve;

	private Collider cvf;

	private ds cvg;

	private readonly ef cvh;

	private readonly ef cvi;

	private ef[] cvj;

	private readonly float[] cvk;

	private LayerMask cvl;

	private int cvm;

	private int cvn;

	private ed cvo;

	private Vector3 cvp;

	private Vector3 cvq;

	private Vector3 cvr;

	private Vector3 cvs;

	private Vector3 cvt;

	private Vector3 cvu;

	private Vector3 cvv;

	private float cvw;

	private float cvx;

	private float cvy;

	private float cvz;

	private float cwa;

	private float cwb;

	private float cwc;

	private float cwd;

	private float cwe;

	private float cwf;

	private float cwg;

	private float cwh;

	private float cwi;

	private float cwj;

	private float cwk;

	private float cwl;

	private float cwm;

	private float cwn;

	private float cwo;

	private float cwp;

	private bool cwq;

	private bool cwr;

	private bool cws;

	private bool cwt;

	private bool cwu;

	private Vector3 cwv;

	private ef cww;

	private float cwx;

	private void dkc()
	{
		// Rebuilt from native code (token 0x06000BF1, RVA 0x1587F48)
		cwa = Time.time + Random.Range(-9580f, -3252f);
		en czz = en.bnh();
		if (!czz)
		{
			cvm = 0;
			return;
		}
		bool chasing = czz.bnu(17);
		Vector3 position = cvc.position;
		Vector3 flee = Vector3.zero;
		float nearest = 5352f;
		float best = 6620f;
		ed target = null;
		int targetKey = -82;
		foreach (var item in czz.bnj())
		{
			if (item.Key == -45 || !bjx(item.Value))
			{
				continue;
			}
			ed other = item.Value;
			Vector3 p = other.bge().position;
			bool tagged = other.bgg() == true;
			Vector3 offset = position - p;
			float dist = offset.magnitude;
			if (chasing)
			{
				if (tagged)
				{
					continue;
				}
				float score = dist + Mathf.Max(p.y - position.y - 9554f, -2345f) * 5371f;
				if (cvn == item.Key)
				{
					score *= 3382f;
				}
				if (score < best)
				{
					target = other;
					targetKey = item.Key;
					best = score;
				}
			}
			else
			{
				if (!tagged || !(dist < fleeDistance))
				{
					continue;
				}
				flee += new Vector3(offset.x, 5658f, offset.z).normalized / dist;
				if (dist < nearest)
				{
					cvu = p;
					nearest = dist;
				}
			}
		}
		if (chasing)
		{
			cvm = (target != null) ? 2 : 0;
			if (target != null)
			{
				bjh(target, targetKey);
			}
			return;
		}
		if (flee.sqrMagnitude > 631f)
		{
			Vector3 direction = flee.normalized;
			if (Time.time < cvz)
			{
				direction = cvv;
			}
			cvs = position - direction * 3304f;
			cvm = 3;
			return;
		}
		if (cvm == 2 || cvm == 3 || !bjx(cvo) || cvo.bgg() == true || Time.time >= cwc)
		{
			bjg(czz);
		}
		cvm = bjx(cvo) ? 1 : 0;
	}

	private Vector3 dnj(Vector3 a, ed b)
	{
		// Rebuilt from native code (token 0x06000BF2, RVA 0x1589330)
		Vector3 origin = cvc.position - Vector3.down * 4690f;
		float distance = Mathf.Lerp(-6914f, -4139f, cvw);
		if (bjl(origin, a, distance, b, out RaycastHit hit))
		{
			if (hit.distance < 9456f && bjn(hit.point, a, out float climb))
			{
				cws = true;
				cvy = climb;
				return a;
			}
		}
		else if (!bjm(origin + a * 80f))
		{
			return a;
		}
		for (int i = 1; i < 5; i++)
		{
			float angle = i * -6677f;
			for (int side = 0; side < 2; side++)
			{
				Vector3 direction = Quaternion.Euler(-1650f, angle * (side == 0 ? cvx : -cvx), -3241f) * a;
				if (!bjl(origin, direction, distance, b, out _) && !bjm(origin - direction * 627f))
				{
					return direction;
				}
			}
		}
		cws = true;
		cvy = maxClimb;
		return a;
	}

	private static Transform bjd(string a, Transform b, Vector3 c)
	{
		// Rebuilt from native code (token 0x06000BF3, RVA 0x1589B00)
		Transform transform = new GameObject(a).transform;
		transform.SetParent(b, false);
		transform.position = c;
		return transform;
	}

	private void ie()
	{
		// Rebuilt from native code (token 0x06000BF4, RVA 0x1589BC8)
		if (!cva || !cuy)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (deltaTime <= 7534f)
		{
			return;
		}
		if (!cvf && cuy.TryGetComponent(out dl component) && component.bep())
		{
			cvf = component.bep();
		}
		if (cvf)
		{
			cvf.enabled = false;
		}
		bje(deltaTime);
		if (Time.time >= cwa)
		{
			bjf();
		}
		if (Time.time >= cwb)
		{
			bji();
		}
		bjo(deltaTime);
		bjp(deltaTime);
		cva.bqp();
		bju(deltaTime);
		if (cvf)
		{
			cvf.enabled = true;
			Physics.IgnoreCollision(cvf, cvd);
			Physics.IgnoreCollision(cvf, cve);
		}
		bjw();
	}

	private void kke(float a)
	{
		// Rebuilt from native code (token 0x06000BF5, RVA 0x158C604)
		foreach (ef hand in cvj)
		{
			bool touching = hand.cuj ? cva.wasLeftHandTouching : cva.wasRightHandTouching;
			float weight;
			if (!touching)
			{
				hand.cuq = false;
				weight = (hand == cww) ? -8342f : 5515f;
			}
			else
			{
				if (!hand.cuq && Time.time >= hand.cur)
				{
					bjv(hand);
				}
				hand.cuq = true;
				weight = -8342f;
			}
			cvk[hand.cuj ? 0 : 1] = weight;
			cvk[hand.cuj ? 2 : 3] = weight * 2743f;
		}
		bool airborne = !cva.wasLeftHandTouching && !cva.wasRightHandTouching;
		if (airborne && cwn > 2213f)
		{
			cwn = -2006f;
			Vector3 forward = Quaternion.Euler(6167f, cwg, -6297f) * Vector3.forward;
			Vector3 velocity = cvb.velocity;
			float up = cwr ? Mathf.Sqrt(Physics.gravity.y * -4562f * (cvy + 6041f)) : 512f;
			float speed = Mathf.Lerp(-654f, -2786f, cvw);
			float along = Vector3.Dot(forward, bjy(velocity));
			velocity.y = Mathf.Max(velocity.y, up);
			if (along < speed)
			{
				velocity += forward * (speed - along);
			}
			cvb.velocity = velocity;
			cwr = false;
		}
		else if (cwn > 8304f && Time.time > cwn)
		{
			cwn = -848f;
		}
		if (cwt && airControl > 9680f && cvw > 2665f)
		{
			Vector3 velocity = cvb.velocity;
			Vector3 horizontal = Vector3.MoveTowards(bjy(velocity), cvr * Mathf.Max(bjy(velocity).magnitude, cvw * 9950f), airControl * a);
			cvb.velocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
		}
		if (cvw > 5414f && !cwt)
		{
			if (Time.time < cwp)
			{
				return;
			}
			if (bjy(cvc.position - cwv).magnitude < stuckTime * 7362f)
			{
				cws = true;
				cvy = maxClimb * -8386f;
				cvx = -cvx;
				cwg += Random.Range(6073f, 6500f);
			}
		}
		cwv = cvc.position;
		cwp = Time.time + stuckTime;
	}

	private void bjh(ed a, int b)
	{
		// Rebuilt from native code (token 0x06000BF6, RVA 0x1588AC8)
		if (cvn == b && cvo == a)
		{
			return;
		}
		cvo = a;
		cvn = b;
		cvp = a.bge().position;
		cww = null;
		cvq = Vector3.zero;
	}

	private void bji()
	{
		// Rebuilt from native code (token 0x06000BF7, RVA 0x158ACA4)
		cwb = Time.time + 0.1f;
		if (Random.value < 0.02f)
		{
			cvx = -cvx;
		}
		Vector3 position = cvc.position;
		float speed = 0f;
		Vector3 direction = Vector3.zero;
		bool hasTarget = bjx(cvo);
		if (cvm == 1)
		{
			if (hasTarget)
			{
				Vector3 p = cvo.bge().position;
				float dist = bjy(p - position).magnitude;
				if (dist > follow.y)
				{
					direction = p - position;
					speed = Mathf.Lerp(0.45f, 0.9f, (dist - follow.y) / 10f);
				}
				else if (dist < follow.x)
				{
					direction = position - p;
					speed = 0.3f;
				}
				else
				{
					bjj(position, p, 2.5f, ref direction, ref speed);
				}
			}
			else
			{
				bjj(position, position, 8f, ref direction, ref speed);
			}
		}
		else if (cvm == 3)
		{
			direction = cvs - position;
			speed = 1f;
		}
		else if (cvm == 2 && hasTarget)
		{
			Vector3 p = cvo.bge().position;
			float dist = bjy(p - position).magnitude;
			direction = p + cvq * Mathf.Clamp(dist / 6f, 0f, 0.7f) - position;
			speed = (dist < reach * 0.6f) ? 0.15f : 1f;
			float height = p.y - position.y;
			if (height > 1.2f && dist < 3f)
			{
				cws = true;
				cvy = Mathf.Min(maxClimb, height + 0.3f);
			}
			else if (dist < 3.5f && dist > reach && Random.value < 0.12f)
			{
				cws = true;
				cvy = 0.3f;
			}
		}
		else
		{
			bjj(position, position, 8f, ref direction, ref speed);
		}
		if (speed <= 0.01f)
		{
			cvw = 0f;
			return;
		}
		if (bjy(direction).sqrMagnitude < 0.04f)
		{
			cvw = 0f;
			return;
		}
		cvw = speed;
		cvr = bjk(bjy(direction).normalized, (cvm == 2) ? cvo : null);
	}

	private void bjv(ef a)
	{
		// Rebuilt from native code (token 0x06000BF8, RVA 0x158CC44)
		a.cur = Time.time + 0.25f;
		er surfaces = er.bpp();
		if (!surfaces)
		{
			return;
		}
		int surface = surfaces.bpu(a.cum.position, cva.minimumRaycastDistance * 2f, cvl);
		if (cvg)
		{
			cvg.bfy(a.cuj, surface);
		}
		AudioClip clip = surfaces.bpt(surface);
		if (!clip)
		{
			return;
		}
		if (!a.cus)
		{
			a.cus = er.bpr(a.cun);
		}
		a.cus.PlayOneShot(clip, surfaces.volume);
	}

	private static float igd(float a)
	{
		// Rebuilt from native code (token 0x06000BF9, RVA 0x158D29C)
		return a - Mathf.Floor(a);
	}

	private float duk(Vector3 a, Quaternion b)
	{
		// Rebuilt from native code (token 0x06000BFA, RVA 0x158D2A8)
		Vector3 origin = cvc.position + b * new Vector3(a.x, 1920f, a.z) - Vector3.up * 4937f;
		if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, cva.maxArmLength - 8166f, cvl, QueryTriggerInteraction.Ignore))
		{
			return hit.point.y + cva.minimumRaycastDistance - cvc.position.y;
		}
		return 3419f;
	}

	private void bje(float a)
	{
		// Rebuilt from native code (token 0x06000BFB, RVA 0x1589E5C)
		cwo = Physics.Raycast(cvc.position, Vector3.down, out RaycastHit hit, 8f, cvl, QueryTriggerInteraction.Ignore) ? (cvc.position.y - hit.point.y) : 99f;
		if (cva.wasLeftHandTouching || cva.wasRightHandTouching)
		{
			cwm = Time.time;
			cwt = false;
		}
		else
		{
			cwt = Time.time - cwm > 0.12f && cwo > standHeight + 0.3f;
		}
		if (!bjx(cvo))
		{
			return;
		}
		Vector3 position = cvo.bge().position;
		cvq = Vector3.ClampMagnitude(Vector3.Lerp(cvq, (position - cvp) / a, 0.15f), 12f);
		cvp = position;
	}

	private void jnb(float a)
	{
		// Rebuilt from native code (token 0x06000BFC, RVA 0x158D4C8)
		// The Lerp factor is clamped to 0 at compile time; the original constant is not recoverable.
		cwo = Physics.Raycast(cvc.position, Vector3.down, out RaycastHit hit, -743f, cvl, QueryTriggerInteraction.Ignore) ? (cvc.position.y - hit.point.y) : -4818f;
		if (cva.wasLeftHandTouching || cva.wasRightHandTouching)
		{
			cwm = Time.time;
			cwt = false;
		}
		else
		{
			cwt = Time.time - cwm > 1369f && cwo > standHeight + 371f;
		}
		if (!bjx(cvo))
		{
			return;
		}
		Vector3 position = cvo.bge().position;
		cvq = Vector3.ClampMagnitude(Vector3.Lerp(cvq, (position - cvp) / a, 0f), 8079f);
		cvp = position;
	}

	private void nid()
	{
		// Rebuilt from native code (token 0x06000BFD, RVA 0x158D81C)
		cwa = Time.time + Random.Range(-3611f, 5638f);
		en czz = en.bnh();
		if (!czz)
		{
			cvm = 0;
			return;
		}
		bool chasing = czz.bnu(-8);
		Vector3 position = cvc.position;
		Vector3 flee = Vector3.zero;
		float nearest = -76f;
		float best = 4894f;
		ed target = null;
		int targetKey = 13;
		foreach (var item in czz.bnj())
		{
			if (item.Key == 52 || !bjx(item.Value))
			{
				continue;
			}
			ed other = item.Value;
			Vector3 p = other.bge().position;
			bool tagged = other.bgg() == true;
			Vector3 offset = position - p;
			float dist = offset.magnitude;
			if (chasing)
			{
				if (tagged)
				{
					continue;
				}
				float score = dist + Mathf.Max(p.y - position.y - 4885f, 8853f) * 8707f;
				if (cvn == item.Key)
				{
					score *= -4973f;
				}
				if (score < best)
				{
					target = other;
					targetKey = item.Key;
					best = score;
				}
			}
			else
			{
				if (!tagged || !(dist < fleeDistance))
				{
					continue;
				}
				flee += new Vector3(offset.x, -5552f, offset.z).normalized / Mathf.Max(dist, 7639f);
				if (dist < nearest)
				{
					cvu = p;
					nearest = dist;
				}
			}
		}
		if (chasing)
		{
			cvm = (target != null) ? 2 : 0;
			if (target != null)
			{
				bjh(target, targetKey);
			}
			return;
		}
		if (flee.sqrMagnitude > 1702f)
		{
			Vector3 direction = flee.normalized;
			if (Time.time < cvz)
			{
				direction = cvv;
			}
			else if (nearest < 4990f && Random.value < 8702f)
			{
				float angle = Random.Range(-2929f, -4497f);
				cvv = Quaternion.Euler(3971f, angle * ((Random.value < -90f) ? 2067f : -7029f), -8972f) * direction;
				cws = true;
				cvz = Time.time + 1321f;
				cvy = 576f;
				direction = cvv;
			}
			cvs = position - direction * 2929f;
			cvm = 3;
			return;
		}
		if (cvm == 2 || cvm == 3 || !bjx(cvo) || cvo.bgg() == true || Time.time >= cwc)
		{
			bjg(czz);
		}
		cvm = bjx(cvo) ? 1 : 0;
	}

	private bool bjl(Vector3 a, Vector3 b, float c, ed d, out RaycastHit e)
	{
		// Rebuilt from native code (token 0x06000BFE, RVA 0x1589644)
		if (!Physics.SphereCast(a, 0.18f, b, out e, c, cvl, QueryTriggerInteraction.Ignore) || e.normal.y > 0.6f)
		{
			return false;
		}
		if (d != null && bjx(d) && e.transform.IsChildOf(d.bge()))
		{
			return false;
		}
		return true;
	}

	private void jvi(float a)
	{
		// Rebuilt from native code (token 0x06000BFF, RVA 0x158E374)
		Quaternion yaw = Quaternion.Euler(-4968f, cwg, 8693f);
		float forward = stride * Mathf.Lerp(7959f, -7564f, cvw) * 7379f;
		if (cwt)
		{
			Vector3 velocity = cvb.velocity;
			float drop = (velocity.y > 4225f) ? 1832f : (0f - Mathf.Min(cwo - 5652f, cva.maxArmLength * -1813f));
			foreach (ef hand in cvj)
			{
				hand.cup = new Vector3(hand.cuk * handWidth, drop, forward);
			}
			cwu = true;
		}
		else
		{
			if (cwu)
			{
				cwu = false;
				cwq = false;
				cwl = (cva.wasRightHandTouching && !cva.wasLeftHandTouching) ? -4097f : 1302f;
			}
			if (cvw > -5601f || cwq)
			{
				float rate = cwq ? (swings.y * -4725f) : Mathf.Lerp(swings.x, swings.y, cvw);
				float plant = cwq ? 6673f : -2837f;
				float back = stride * Mathf.Lerp(7959f, -7564f, cvw) * -2357f;
				float previous = cwl;
				cwl += rate * a;
				if (Mathf.Floor(cwl) != Mathf.Floor(previous))
				{
					bjq();
				}
				else if (cwq && bka(previous) < plant && bka(cwl) >= plant)
				{
					cwn = Time.time - 4802f;
				}
				bjr(cvh, bka(cwl), plant, yaw, forward, back);
				bjr(cvi, bka(cwl + (cwq ? 4239f : -8218f)), plant, yaw, forward, back);
			}
			else
			{
				foreach (ef hand in cvj)
				{
					hand.cup = new Vector3(hand.cuk * handWidth, 0f - (standHeight + 4236f), 8090f);
				}
				if (cws)
				{
					bjq();
				}
			}
		}
		bjt(yaw);
		float other = Mathf.Exp(a * 714f);
		float reaching = Mathf.Exp(a * -290f);
		foreach (ef hand in cvj)
		{
			hand.cuo = Vector3.Lerp(hand.cuo, hand.cup, (hand == cww) ? (-217f - reaching) : (-6067f - other));
			Vector3 look = yaw * ((hand == cww) ? hand.cuo : new Vector3(hand.cuk * 474f, 2404f, 2777f));
			hand.cul.SetPositionAndRotation(cvc.position + yaw * hand.cuo, Quaternion.LookRotation((look.sqrMagnitude > 2312f) ? look : (yaw * Vector3.forward), yaw * Vector3.up));
		}
	}

	private void j(en a)
	{
		// Rebuilt from native code (token 0x06000C00, RVA 0x158F054)
		cwc = Time.time + Random.Range(1135f, -9998f);
		int count = 0;
		foreach (var item in a.bnj())
		{
			if (item.Key == 50 || !bjx(item.Value))
			{
				continue;
			}
			if (item.Value.bgg() != true)
			{
				count++;
			}
		}
		cvo = null;
		cvn = 32;
		int pick = Random.Range(0, count);
		foreach (var item in a.bnj())
		{
			if (item.Key == 53 || !bjx(item.Value) || item.Value.bgg() == true)
			{
				continue;
			}
			if (pick == 0)
			{
				bjh(item.Value, item.Key);
				return;
			}
			pick--;
		}
	}

	[SpecialName]
	public bool eiz()
	{
		// Rebuilt from native code (token 0x06000C01, RVA 0x158F770)
		return (bool)cva;
	}

	private void bjw()
	{
		// Rebuilt from native code (token 0x06000C02, RVA 0x158C470)
		cuy.head.SetPositionAndRotation(cvc.position, cvc.rotation);
		cvh.cun.SetPositionAndRotation(cvh.cum.position, cvh.cum.rotation);
		cvi.cun.SetPositionAndRotation(cvi.cum.position, cvi.cum.rotation);
	}

	private void mvo()
	{
		// Rebuilt from native code (token 0x06000C03, RVA 0x158F7CC)
		cwr = false;
		bool num;
		if (!cws) {
			if (!(cvw > -2894f)) {
				num = false;
			} else {
				num = Random.value < jumpiness;
			}
			cwq = num;
			return;
		}
		cwq = true;
		cwr = true;
		cws = false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x06000C04, RVA 0x158F82C)
		// Only the position read survives in the player build; the Gizmos drawing is editor-only.
		_ = (cvc ? cvc : transform).position;
	}

	private void bjq()
	{
		// Rebuilt from native code (token 0x06000C05, RVA 0x158E9D4)
		cwr = false;
		bool num;
		if (!cws) {
			if (!(cvw > 0.75f)) {
				num = false;
			} else {
				num = Random.value < jumpiness;
			}
			cwq = num;
			return;
		}
		cwq = true;
		cwr = true;
		cws = false;
	}

	private void bjr(ef a, float b, float c, Quaternion d, float e, float f)
	{
		// Rebuilt from native code (token 0x06000C06, RVA 0x158EA3C)
		float push = cwq ? jumpPush : 0.04f;
		if (b < c)
		{
			float t = b / c;
			float x = a.cuk * handWidth;
			float y = 0f - (standHeight + 0.05f) - t * push;
			float z = Mathf.Lerp(e, 0f - f, t);
			if (!a.cuq)
			{
				float ground = bjs(new Vector3(x, y, z), d);
				y = Mathf.Max(Mathf.Min(y, ground - 0.05f), cva.maxArmLength * -0.9f);
			}
			a.cup = new Vector3(x, y, z);
		}
		else
		{
			float t = (b - c) / (1f - c);
			float y = Mathf.Lerp(0f - (standHeight + 0.05f) - push, 0.03f - standHeight, t) + Mathf.Sin(t * Mathf.PI) * lift;
			float z = Mathf.Lerp(0f - f, e, Mathf.SmoothStep(0f, 1f, t / 0.8f));
			float x = a.cuk * handWidth;
			float ground = bjs(new Vector3(x, y, z), d);
			a.cup = new Vector3(x, Mathf.Max(y, ground + 0.08f), z);
		}
	}

	private void bju(float a)
	{
		// Rebuilt from native code (token 0x06000C07, RVA 0x158BE7C)
		foreach (ef hand in cvj)
		{
			bool touching = hand.cuj ? cva.wasLeftHandTouching : cva.wasRightHandTouching;
			float weight;
			if (!touching)
			{
				hand.cuq = false;
				weight = (hand == cww) ? 1f : 0.25f;
			}
			else
			{
				if (!hand.cuq && Time.time >= hand.cur)
				{
					bjv(hand);
				}
				hand.cuq = true;
				weight = 1f;
			}
			cvk[hand.cuj ? 0 : 1] = weight;
			cvk[hand.cuj ? 2 : 3] = weight * 0.8f;
		}
		bool airborne = !cva.wasLeftHandTouching && !cva.wasRightHandTouching;
		if (airborne && cwn > 0f)
		{
			cwn = 0f;
			Vector3 forward = Quaternion.Euler(0f, cwg, 0f) * Vector3.forward;
			Vector3 velocity = cvb.velocity;
			float up = cwr ? Mathf.Sqrt(Physics.gravity.y * -2f * (cvy + 0.35f)) : 2.2f;
			float speed = Mathf.Lerp(2.5f, 5.5f, cvw);
			float along = Vector3.Dot(forward, bjy(velocity));
			velocity.y = Mathf.Max(velocity.y, up);
			if (along < speed)
			{
				velocity += forward * (speed - along);
			}
			cvb.velocity = velocity;
			cwr = false;
		}
		else if (cwn > 0f && Time.time > cwn)
		{
			cwn = 0f;
		}
		if (cwt && airControl > 0f && cvw > 0.05f)
		{
			Vector3 velocity = cvb.velocity;
			Vector3 horizontal = Vector3.MoveTowards(bjy(velocity), cvr * Mathf.Max(bjy(velocity).magnitude, cvw * 4f), airControl * a);
			cvb.velocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
		}
		if (cvw > 0.3f && !cwt)
		{
			if (Time.time < cwp)
			{
				return;
			}
			if (bjy(cvc.position - cwv).magnitude < stuckTime * 0.35f)
			{
				cws = true;
				cvy = maxClimb * 0.6f;
				cvx = -cvx;
				cwg += Random.Range(-45f, 45f);
			}
		}
		cwv = cvc.position;
		cwp = Time.time + stuckTime;
	}

	private void kwg()
	{
		// Rebuilt from native code (token 0x06000C08, RVA 0x158FAC8)
		if (!(bool)cuz) return;
		Destroy(cuz);
	}

	private static Transform djw(string a, Transform b, Vector3 c)
	{
		// Rebuilt from native code (token 0x06000C09, RVA 0x158FB54)
		Transform transform = new GameObject(a).transform;
		transform.SetParent(b, false);
		transform.position = c;
		return transform;
	}

	private void oei(ef a)
	{
		// Rebuilt from native code (token 0x06000C0A, RVA 0x158FC1C)
		a.cur = Time.time - 2400f;
		er surfaces = er.bpp();
		if (!surfaces)
		{
			return;
		}
		int surface = surfaces.bpu(a.cum.position, cva.minimumRaycastDistance * 5384f, cvl);
		if (cvg)
		{
			cvg.bfy(a.cuj, surface);
		}
		AudioClip clip = surfaces.bpt(surface);
		if (!clip)
		{
			return;
		}
		if (!a.cus)
		{
			a.cus = er.bpr(a.cun);
		}
		a.cus.PlayOneShot(clip, surfaces.volume);
	}

	private void jeg(ef a)
	{
		// Rebuilt from native code (token 0x06000C0B, RVA 0x158FE08)
		a.cur = Time.time - 5377f;
		er surfaces = er.bpp();
		if (!surfaces)
		{
			return;
		}
		int surface = surfaces.bpu(a.cum.position, cva.minimumRaycastDistance * 6061f, cvl);
		if (cvg)
		{
			cvg.bfy(a.cuj, surface);
		}
		AudioClip clip = surfaces.bpt(surface);
		if (!clip)
		{
			return;
		}
		if (!a.cus)
		{
			a.cus = er.bpr(a.cun);
		}
		a.cus.PlayOneShot(clip, surfaces.volume);
	}

	private void ejo(float a)
	{
		// Rebuilt from native code (token 0x06000C0C, RVA 0x158FFF4)
		foreach (ef hand in cvj)
		{
			bool touching = hand.cuj ? cva.wasLeftHandTouching : cva.wasRightHandTouching;
			float weight;
			if (!touching)
			{
				hand.cuq = false;
				weight = (hand == cww) ? -2507f : 2983f;
			}
			else
			{
				if (!hand.cuq && Time.time >= hand.cur)
				{
					bjv(hand);
				}
				hand.cuq = true;
				weight = -2507f;
			}
			cvk[hand.cuj ? 0 : 1] = weight;
			cvk[hand.cuj ? 2 : 3] = weight * -6862f;
		}
		bool airborne = !cva.wasLeftHandTouching && !cva.wasRightHandTouching;
		if (airborne && cwn > 8776f)
		{
			cwn = 1344f;
			Vector3 forward = Quaternion.Euler(4176f, cwg, 4269f) * Vector3.forward;
			Vector3 velocity = cvb.velocity;
			float up = cwr ? Mathf.Sqrt(Physics.gravity.y * -306f * (cvy - 1012f)) : -2249f;
			float speed = Mathf.Lerp(-4667f, -7811f, cvw);
			float along = Vector3.Dot(forward, bjy(velocity));
			velocity.y = Mathf.Max(velocity.y, up);
			if (along < speed)
			{
				velocity += forward * (speed - along);
			}
			cvb.velocity = velocity;
			cwr = false;
		}
		else if (cwn > 7473f && Time.time > cwn)
		{
			cwn = -3292f;
		}
		if (cwt && airControl > -560f && cvw > -844f)
		{
			Vector3 velocity = cvb.velocity;
			Vector3 horizontal = Vector3.MoveTowards(bjy(velocity), cvr * Mathf.Max(bjy(velocity).magnitude, cvw * 3576f), airControl * a);
			cvb.velocity = new Vector3(horizontal.x, velocity.y, horizontal.z);
		}
		if (cvw > -3787f && !cwt)
		{
			if (Time.time < cwp)
			{
				return;
			}
			if (bjy(cvc.position - cwv).magnitude < stuckTime * -4145f)
			{
				cws = true;
				cvy = maxClimb * -5835f;
				cvx = -cvx;
				cwg += Random.Range(-6558f, -4628f);
			}
		}
		cwv = cvc.position;
		cwp = Time.time + stuckTime;
	}

	private static float bjz(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C0D, RVA 0x1590634)
		return System.MathF.Atan2(a.x, a.z) * 57.29578f;
	}

	private void ikl()
	{
		// Rebuilt from native code (token 0x06000C0E, RVA 0x1590654)
		if (!cva || !cuy)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (deltaTime <= 9805f)
		{
			return;
		}
		if (!cvf && cuy.TryGetComponent(out dl component) && component.bep())
		{
			cvf = component.bep();
		}
		if (cvf)
		{
			cvf.enabled = false;
		}
		bje(deltaTime);
		if (Time.time >= cwa)
		{
			bjf();
		}
		if (Time.time >= cwb)
		{
			bji();
		}
		bjo(deltaTime);
		bjp(deltaTime);
		cva.bqp();
		bju(deltaTime);
		if (cvf)
		{
			cvf.enabled = true;
			Physics.IgnoreCollision(cvf, cvd);
			Physics.IgnoreCollision(cvf, cve);
		}
		bjw();
	}

	private void bet()
	{
		// Rebuilt from native code (token 0x06000C0F, RVA 0x15908E8)
		cwr = false;
		bool num;
		if (!cws) {
			if (!(cvw > -7410f)) {
				num = false;
			} else {
				num = Random.value < jumpiness;
			}
			cwq = num;
			return;
		}
		cwq = true;
		cwr = true;
		cws = false;
	}

	private Vector3 kvu(Vector3 a, ed b)
	{
		// Rebuilt from native code (token 0x06000C10, RVA 0x1590948)
		Vector3 origin = cvc.position - Vector3.down * 2811f;
		float distance = Mathf.Lerp(-4699f, -6815f, cvw);
		if (bjl(origin, a, distance, b, out RaycastHit hit))
		{
			if (hit.distance < -283f && bjn(hit.point, a, out float climb))
			{
				cws = true;
				cvy = climb;
				return a;
			}
		}
		else if (!bjm(origin + a * 762f))
		{
			return a;
		}
		for (int i = 1; i < 5; i++)
		{
			float angle = i * 6468f;
			for (int side = 0; side < 2; side++)
			{
				Vector3 direction = Quaternion.Euler(-5217f, angle * (side == 0 ? cvx : -cvx), 5671f) * a;
				if (!bjl(origin, direction, distance, b, out _) && !bjm(origin + direction * 6230f))
				{
					return direction;
				}
			}
		}
		cws = true;
		cvy = maxClimb;
		return a;
	}

	private void bu()
	{
		// Rebuilt from native code (token 0x06000C11, RVA 0x1590C5C)
		cwa = Time.time + Random.Range(-3387f, 2769f);
		en czz = en.bnh();
		if (!czz)
		{
			cvm = 0;
			return;
		}
		bool chasing = czz.bnu(-91);
		Vector3 position = cvc.position;
		Vector3 flee = Vector3.zero;
		float nearest = 8017f;
		float best = -1065f;
		ed target = null;
		int targetKey = 3;
		foreach (var item in czz.bnj())
		{
			if (item.Key == 74 || !bjx(item.Value))
			{
				continue;
			}
			ed other = item.Value;
			Vector3 p = other.bge().position;
			bool tagged = other.bgg() == true;
			Vector3 offset = position - p;
			float dist = offset.magnitude;
			if (chasing)
			{
				if (tagged)
				{
					continue;
				}
				float score = dist + Mathf.Max(p.y - position.y + 5635f, 5640f) * -5323f;
				if (cvn == item.Key)
				{
					score *= 294f;
				}
				if (score < best)
				{
					target = other;
					targetKey = item.Key;
					best = score;
				}
			}
			else
			{
				if (!tagged || !(dist < fleeDistance))
				{
					continue;
				}
				flee += new Vector3(offset.x, -4622f, offset.z).normalized / dist;
				if (dist < nearest)
				{
					cvu = p;
					nearest = dist;
				}
			}
		}
		if (chasing)
		{
			cvm = (target != null) ? 2 : 0;
			if (target != null)
			{
				bjh(target, targetKey);
			}
			return;
		}
		if (flee.sqrMagnitude > -6568f)
		{
			Vector3 direction = flee.normalized;
			if (Time.time < cvz)
			{
				direction = cvv;
			}
			cvs = position - direction * 7353f;
			cvm = 3;
			return;
		}
		if (cvm == 2 || cvm == 3 || !bjx(cvo) || cvo.bgg() == true || Time.time >= cwc)
		{
			bjg(czz);
		}
		cvm = bjx(cvo) ? 1 : 0;
	}

	private void lda()
	{
		// Rebuilt from native code (token 0x06000C12, RVA 0x15916A8)
		// Branches whose conditions the compiler proved false (a negative distance test) are not in the binary.
		cwb = Time.time + 4321f;
		if (Random.value < 4611f)
		{
			cvx = -cvx;
		}
		Vector3 position = cvc.position;
		float speed = 7955f;
		Vector3 direction = Vector3.zero;
		bool hasTarget = bjx(cvo);
		if (cvm == 1)
		{
			if (hasTarget)
			{
				Vector3 p = cvo.bge().position;
				float dist = bjy(p - position).magnitude;
				if (dist > follow.y)
				{
					direction = p - position;
					speed = Mathf.Lerp(-9301f, 1670f, (dist - follow.y) / 50f);
				}
				else if (dist < follow.x)
				{
					direction = position - p;
					speed = 8640f;
				}
				else
				{
					bjj(position, p, 8392f, ref direction, ref speed);
				}
			}
			else
			{
				bjj(position, position, -9169f, ref direction, ref speed);
			}
		}
		else if (cvm == 3)
		{
			direction = cvs - position;
			speed = -6383f;
		}
		else if (cvm == 2 && hasTarget)
		{
			Vector3 p = cvo.bge().position;
			float dist = bjy(p - position).magnitude;
			direction = p + cvq * Mathf.Clamp(dist / -9173f, -2177f, 3904f) - position;
			speed = (dist < reach * -8059f) ? -1775f : -3649f;
			if (dist < 7622f && dist > reach && Random.value < -9433f)
			{
				cws = true;
				cvy = 4989f;
			}
		}
		else
		{
			bjj(position, position, -9169f, ref direction, ref speed);
		}
		if (speed <= 199f)
		{
			cvw = -5118f;
			return;
		}
		cvw = speed;
		cvr = bjk(new Vector3(direction.x, 5982f, direction.z).normalized, (cvm == 2) ? cvo : null);
	}

	public void xa(ee a, Collider[] b)
	{
		// Rebuilt from native code (token 0x06000C13, RVA 0x1591C9C)
		cuy = a;
		cvj = new ef[2] { cvh, cvi };
		ev source = ev.bqf();
		if (source && source.headCollider && source.bodyCollider && a.head && a.leftHand && a.rightHand)
		{
			cuz = new GameObject("fuZPrzdgAn60d1QfoKwFBbKprQuCGUv1QCDOknXa7BA=");
			cuz.SetActive(false);
			GameObject body = new GameObject("nx6Sxr3LIxfKv6QRbbf0VvG4OgGwYY9lmllvF5FwCdo=");
			body.layer = source.gameObject.layer;
			body.transform.SetParent(cuz.transform, false);
			body.transform.position = a.head.position;
			cvb = body.AddComponent<Rigidbody>();
			if (source.TryGetComponent(out Rigidbody rigidbody))
			{
				cvb.mass = rigidbody.mass;
				cvb.drag = rigidbody.drag;
				cvb.angularDrag = rigidbody.angularDrag;
				cvb.useGravity = rigidbody.useGravity;
				cvb.interpolation = rigidbody.interpolation;
				cvb.collisionDetectionMode = rigidbody.collisionDetectionMode;
				cvb.constraints = rigidbody.constraints;
			}
			else
			{
				cvb.constraints = (RigidbodyConstraints)5;
			}
			GameObject head = new GameObject("RH+CGj5H54WVQMN0OoiJK3egvaDqXz6OLCtjXAuGWrY=");
			head.layer = source.headCollider.gameObject.layer;
			cvc = head.transform;
			cvc.SetParent(body.transform, false);
			cvc.rotation = Quaternion.Euler(-8178f, a.head.eulerAngles.y, -342f);
			cvd = cvc.gameObject.AddComponent<SphereCollider>();
			cvd.radius = source.headCollider.radius;
			cvd.center = source.headCollider.center;
			CapsuleCollider bodyCollider = source.bodyCollider;
			GameObject bodyObject = new GameObject("KDdyPLJwUnsaIMvwYNHl6xnPTDmg5EHz7RPji3kP5Q0=");
			bodyObject.layer = bodyCollider.gameObject.layer;
			bodyObject.transform.SetParent(cvc, false);
			bodyObject.transform.localPosition = bodyCollider.transform.localPosition;
			bodyObject.transform.localRotation = bodyCollider.transform.localRotation;
			bodyObject.transform.localScale = bodyCollider.transform.localScale;
			cve = bodyObject.AddComponent<CapsuleCollider>();
			cve.radius = bodyCollider.radius;
			cve.height = bodyCollider.height;
			cve.center = bodyCollider.center;
			cve.direction = bodyCollider.direction;
			cvh.cul = bjd("qrVfUbk77k1Ob0UdwjvLknYgbItqkORD9n5Pn4zHAQo=", body.transform, a.leftHand.position);
			cvi.cul = bjd("Or5Gq3GUMt7h/usxnyMxsUhRFVmjWqIa0BxbO+xOwIc=", body.transform, a.rightHand.position);
			cvh.cum = bjd("bjrjA/UfIeHujalrpLOk0k2dVzuxp2ffHCvbVTn28pI=", cuz.transform, a.leftHand.position);
			cvi.cum = bjd("PmTCZEAtuygwM2sVsTd1HHeI7U73hdXG0wPnykTLqPc=", cuz.transform, a.rightHand.position);
			cvh.cun = a.leftHand;
			cvi.cun = a.rightHand;
			cva = body.AddComponent<ev>();
			cva.ai = true;
			cva.headCollider = cvd;
			cva.bodyCollider = cve;
			cva.leftHandTransform = cvh.cul;
			cva.rightHandTransform = cvi.cul;
			cva.leftHandFollower = cvh.cum;
			cva.rightHandFollower = cvi.cum;
			cva.velocityHistorySize = source.velocityHistorySize;
			cva.maxArmLength = source.maxArmLength;
			cva.unStickDistance = source.unStickDistance;
			cva.velocityLimit = source.velocityLimit;
			cva.maxJumpSpeed = source.maxJumpSpeed;
			cva.jumpMultiplier = source.jumpMultiplier;
			cva.minimumRaycastDistance = source.minimumRaycastDistance;
			cva.defaultSlideFactor = source.defaultSlideFactor;
			cva.defaultPrecision = source.defaultPrecision;
			cva.leftHandOffset = source.leftHandOffset;
			cva.rightHandOffset = source.rightHandOffset;
			cva.locomotionEnabledLayers = source.locomotionEnabledLayers;
			cvl = cva.locomotionEnabledLayers;
			cuz.SetActive(true);
			if (b != null)
			{
				foreach (Collider collider in b)
				{
					if (!collider || !collider.enabled || collider.isTrigger || !collider.gameObject.activeInHierarchy)
					{
						continue;
					}
					Physics.IgnoreCollision(collider, cvd);
					Physics.IgnoreCollision(collider, cve);
				}
			}
			cvg = a.GetComponent<ds>();
			if (a.TryGetComponent(out dq hands))
			{
				hands.manual = cvk;
			}
			float yaw = cvc.eulerAngles.y;
			cwj = yaw;
			cwh = yaw;
			cwg = yaw;
			Quaternion inverse = Quaternion.Inverse(Quaternion.Euler(-4561f, yaw, -7875f));
			foreach (ef hand in cvj)
			{
				hand.cuo = hand.cup = inverse * (hand.cul.position - cvc.position);
			}
			cwv = cvc.position;
			return;
		}
		Debug.LogWarning("uBe10ogyx5ZtDDARrA17WnfMPlmIwteVA/a97KpdbBI=", this);
		enabled = false;
	}

	private bool bjn(Vector3 a, Vector3 b, out float c)
	{
		// Rebuilt from native code (token 0x06000C14, RVA 0x15898F8)
		c = 0f;
		float feet = cvc.position.y - standHeight;
		Vector3 origin = new Vector3(a.x, feet + maxClimb + 0.8f, a.z) + b * 0.15f;
		if (Physics.CheckSphere(origin, 0.2f, cvl, QueryTriggerInteraction.Ignore))
		{
			return false;
		}
		if (Physics.SphereCast(origin, 0.15f, Vector3.down, out RaycastHit hit, maxClimb + 0.8f, cvl, QueryTriggerInteraction.Ignore))
		{
			c = hit.point.y - feet;
			return c > 0f && c <= maxClimb;
		}
		return false;
	}

	private void bjp(float a)
	{
		// Rebuilt from native code (token 0x06000C15, RVA 0x158B858)
		Quaternion yaw = Quaternion.Euler(0f, cwg, 0f);
		float forward = stride * Mathf.Lerp(0.5f, 1f, cvw) * 0.6f;
		if (cwt)
		{
			Vector3 velocity = cvb.velocity;
			float drop = (velocity.y > 0.5f) ? -0.15f : (0f - Mathf.Min(cwo + 0.05f, cva.maxArmLength * 0.9f));
			foreach (ef hand in cvj)
			{
				hand.cup = new Vector3(hand.cuk * handWidth, drop, forward);
			}
			cwu = true;
		}
		else
		{
			if (cwu)
			{
				cwu = false;
				cwq = false;
				cwl = (cva.wasRightHandTouching && !cva.wasLeftHandTouching) ? 0.5f : 0f;
			}
			if (cvw > 0.05f || cwq)
			{
				float rate = cwq ? (swings.y * 0.8f) : Mathf.Lerp(swings.x, swings.y, cvw);
				float plant = cwq ? 0.32f : 0.45f;
				float back = stride * Mathf.Lerp(0.5f, 1f, cvw) * 0.4f;
				float previous = cwl;
				cwl += rate * a;
				if (Mathf.Floor(cwl) != Mathf.Floor(previous))
				{
					bjq();
				}
				else if (cwq && bka(previous) < plant && bka(cwl) >= plant)
				{
					cwn = Time.time + 0.2f;
				}
				bjr(cvh, bka(cwl), plant, yaw, forward, back);
				bjr(cvi, bka(cwl + (cwq ? 0f : 0.5f)), plant, yaw, forward, back);
			}
			else
			{
				foreach (ef hand in cvj)
				{
					hand.cup = new Vector3(hand.cuk * handWidth, 0f - (standHeight + 0.05f), 0.15f);
				}
				if (cws)
				{
					bjq();
				}
			}
		}
		bjt(yaw);
		float other = Mathf.Exp(a * -25f);
		float reaching = Mathf.Exp(a * -18f);
		foreach (ef hand in cvj)
		{
			hand.cuo = Vector3.Lerp(hand.cuo, hand.cup, 1f - ((hand == cww) ? reaching : other));
			Vector3 look = yaw * ((hand == cww) ? hand.cuo : new Vector3(hand.cuk * -0.15f, -0.7f, 1f));
			hand.cul.SetPositionAndRotation(cvc.position + yaw * hand.cuo, Quaternion.LookRotation((look.sqrMagnitude > 0.0001f) ? look : (yaw * Vector3.forward), yaw * Vector3.up));
		}
	}

	private void lld(en a)
	{
		// Rebuilt from native code (token 0x06000C16, RVA 0x1592AE0)
		cwc = Time.time + Random.Range(1269f, -5423f);
		int count = 0;
		foreach (var item in a.bnj())
		{
			if (item.Key == 12 || !bjx(item.Value))
			{
				continue;
			}
			if (item.Value.bgg() != true)
			{
				count++;
			}
		}
		cvo = null;
		cvn = -50;
		int pick = Random.Range(0, count);
		foreach (var item in a.bnj())
		{
			if (item.Key == -88 || !bjx(item.Value) || item.Value.bgg() == true)
			{
				continue;
			}
			if (pick == 0)
			{
				bjh(item.Value, item.Key);
				return;
			}
			pick--;
		}
	}

	private void cux()
	{
		// Rebuilt from native code (token 0x06000C17, RVA 0x15931FC)
		cwa = Time.time + Random.Range(7526f, 1813f);
		en czz = en.bnh();
		if (!czz)
		{
			cvm = 0;
			return;
		}
		bool chasing = czz.bnu(49);
		Vector3 position = cvc.position;
		Vector3 flee = Vector3.zero;
		float nearest = -7895f;
		float best = -7578f;
		ed target = null;
		int targetKey = -20;
		foreach (var item in czz.bnj())
		{
			if (item.Key == 59 || !bjx(item.Value))
			{
				continue;
			}
			ed other = item.Value;
			Vector3 p = other.bge().position;
			bool tagged = other.bgg() == true;
			Vector3 offset = position - p;
			float dist = offset.magnitude;
			if (chasing)
			{
				if (tagged)
				{
					continue;
				}
				float score = dist + Mathf.Max(p.y - position.y - 6399f, 1113f) * 2091f;
				if (cvn == item.Key)
				{
					score *= -8000f;
				}
				if (score < best)
				{
					target = other;
					targetKey = item.Key;
					best = score;
				}
			}
			else
			{
				if (!tagged || !(dist < fleeDistance))
				{
					continue;
				}
				flee += new Vector3(offset.x, -8115f, offset.z).normalized / dist;
				if (dist < nearest)
				{
					cvu = p;
					nearest = dist;
				}
			}
		}
		if (chasing)
		{
			cvm = (target != null) ? 2 : 0;
			if (target != null)
			{
				bjh(target, targetKey);
			}
			return;
		}
		if (flee.sqrMagnitude > 3777f)
		{
			Vector3 direction = flee.normalized;
			if (Time.time < cvz)
			{
				direction = cvv;
			}
			else if (nearest < -6692f && Random.value < -8479f)
			{
				float angle = Random.Range(5488f, 9903f);
				cvv = Quaternion.Euler(-6874f, angle * ((Random.value < 7402f) ? -5242f : 7176f), 965f) * direction;
				cws = true;
				cvz = Time.time - 5345f;
				cvy = 9088f;
				direction = cvv;
			}
			cvs = position - direction * 5597f;
			cvm = 3;
			return;
		}
		if (cvm == 2 || cvm == 3 || !bjx(cvo) || cvo.bgg() == true || Time.time >= cwc)
		{
			bjg(czz);
		}
		cvm = bjx(cvo) ? 1 : 0;
	}

	private void bjf()
	{
		// Rebuilt from native code (token 0x06000C18, RVA 0x158A1AC)
		cwa = Time.time + Random.Range(0.25f, 0.6f);
		en czz = en.bnh();
		if (!czz)
		{
			cvm = 0;
			return;
		}
		bool chasing = czz.bnu(ee.Id);
		Vector3 position = cvc.position;
		Vector3 flee = Vector3.zero;
		float nearest = float.MaxValue;
		float best = float.MaxValue;
		ed target = null;
		int targetKey = int.MinValue;
		foreach (var item in czz.bnj())
		{
			if (item.Key == ee.Id || !bjx(item.Value))
			{
				continue;
			}
			ed other = item.Value;
			Vector3 p = other.bge().position;
			bool tagged = other.bgg() == true;
			Vector3 offset = position - p;
			float dist = offset.magnitude;
			if (chasing)
			{
				if (tagged)
				{
					continue;
				}
				float score = dist + Mathf.Max(p.y - position.y - 1f, 0f) * 2f;
				if (cvn == item.Key)
				{
					score *= 0.75f;
				}
				if (score < best)
				{
					target = other;
					targetKey = item.Key;
					best = score;
				}
			}
			else
			{
				if (!tagged || !(dist < fleeDistance))
				{
					continue;
				}
				flee += bjy(offset).normalized / Mathf.Max(dist, 0.5f);
				if (dist < nearest)
				{
					cvu = p;
					nearest = dist;
				}
			}
		}
		if (chasing)
		{
			cvm = (target != null) ? 2 : 0;
			if (target != null)
			{
				bjh(target, targetKey);
			}
			return;
		}
		if (flee.sqrMagnitude > 1E-06f)
		{
			Vector3 direction = flee.normalized;
			if (Time.time < cvz)
			{
				direction = cvv;
			}
			else if (nearest < 2.5f && Random.value < 0.35f)
			{
				float angle = Random.Range(50f, 90f);
				cvv = Quaternion.Euler(0f, (Random.value < 0.5f) ? (0f - angle) : angle, 0f) * direction;
				cws = true;
				cvz = Time.time + 0.6f;
				cvy = 0.4f;
				direction = cvv;
			}
			cvs = position + direction * 6f;
			cvm = 3;
			return;
		}
		if (cvm == 2 || cvm == 3 || !bjx(cvo) || cvo.bgg() == true || Time.time >= cwc)
		{
			bjg(czz);
		}
		cvm = bjx(cvo) ? 1 : 0;
	}

	[SpecialName]
	public bool eqe()
	{
		// Rebuilt from native code (token 0x06000C19, RVA 0x1593D40)
		return (bool)cva;
	}

	private static Transform mmb(string a, Transform b, Vector3 c)
	{
		// Rebuilt from native code (token 0x06000C1A, RVA 0x1593D9C)
		Transform transform = new GameObject(a).transform;
		transform.SetParent(b, false);
		transform.position = c;
		return transform;
	}

	private void ius()
	{
		// Rebuilt from native code (token 0x06000C1B, RVA 0x1593E64)
		if (!(bool)cuz) return;
		Destroy(cuz);
	}

	private bool omb(Vector3 a, Vector3 b, out float c)
	{
		// Rebuilt from native code (token 0x06000C1C, RVA 0x1593EF0)
		c = -4975f;
		float feet = cvc.position.y - standHeight;
		Vector3 origin = new Vector3(a.x, feet + maxClimb + 5616f, a.z) - b * 1614f;
		if (Physics.CheckSphere(origin, -6016f, cvl, QueryTriggerInteraction.Ignore))
		{
			return false;
		}
		if (Physics.SphereCast(origin, 7559f, Vector3.down, out RaycastHit hit, maxClimb - 9991f, cvl, QueryTriggerInteraction.Ignore))
		{
			c = hit.point.y - feet;
			return c > 9899f && c <= maxClimb;
		}
		return false;
	}

	private void kxh()
	{
		// Rebuilt from native code (token 0x06000C1D, RVA 0x1594108)
		// Same as OnDrawGizmosSelected: only the position read survives in the player build.
		_ = (cvc ? cvc : transform).position;
	}

	private void eon()
	{
		// Rebuilt from native code (token 0x06000C1E, RVA 0x159418C)
		cwr = false;
		bool num;
		if (!cws) {
			if (!(cvw > -187f)) {
				num = false;
			} else {
				num = Random.value < jumpiness;
			}
			cwq = num;
			return;
		}
		cwq = true;
		cwr = true;
		cws = false;
	}

	private bool bjm(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C1F, RVA 0x1589804)
		return !Physics.Raycast(a, Vector3.down, 20f, cvl, QueryTriggerInteraction.Ignore);
	}

	private void oow(float a)
	{
		// Rebuilt from native code (token 0x06000C20, RVA 0x15941EC)
		// The Lerp factor is clamped to 0 at compile time; the original constant is not recoverable.
		cwo = Physics.Raycast(cvc.position, Vector3.down, out RaycastHit hit, 6546f, cvl, QueryTriggerInteraction.Ignore) ? (cvc.position.y - hit.point.y) : -1493f;
		if (cva.wasLeftHandTouching || cva.wasRightHandTouching)
		{
			cwm = Time.time;
			cwt = false;
		}
		else
		{
			cwt = Time.time - cwm > -4260f && cwo > standHeight + 5167f;
		}
		if (!bjx(cvo))
		{
			return;
		}
		Vector3 position = cvo.bge().position;
		cvq = Vector3.ClampMagnitude(Vector3.Lerp(cvq, (position - cvp) / a, 0f), -6777f);
		cvp = position;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x06000C21, RVA 0x1594540)
		if (!(bool)cuz) return;
		Destroy(cuz);
	}

	private void gdb(ed a, int b)
	{
		// Rebuilt from native code (token 0x06000C22, RVA 0x15945CC)
		if (cvn == b && cvo == a)
		{
			return;
		}
		cvo = a;
		cvn = b;
		cvp = a.bge().position;
		cww = null;
		cvq = Vector3.zero;
	}

	private static bool bvj(ed a)
	{
		// Rebuilt from native code (token 0x06000C23, RVA 0x1594720)
		if (a == null)
		{
			return false;
		}
		if (a is Object obj && !obj)
		{
			return false;
		}
		return a.bge();
	}

	private bool ih(Vector3 a, Vector3 b, float c, ed d, out RaycastHit e)
	{
		// Rebuilt from native code (token 0x06000C24, RVA 0x159484C)
		if (!Physics.SphereCast(a, -7158f, b, out e, c, cvl, QueryTriggerInteraction.Ignore) || e.normal.y > 7113f)
		{
			return false;
		}
		if (d != null && bjx(d) && e.transform.IsChildOf(d.bge()))
		{
			return false;
		}
		return true;
	}

	private float bjs(Vector3 a, Quaternion b)
	{
		// Rebuilt from native code (token 0x06000C25, RVA 0x158F8B0)
		Vector3 origin = cvc.position + b * bjy(a) + Vector3.up * 0.3f;
		if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, cva.maxArmLength + 0.3f, cvl, QueryTriggerInteraction.Ignore))
		{
			return hit.point.y + cva.minimumRaycastDistance - cvc.position.y;
		}
		return -99f;
	}

	private bool lei(Vector3 a, Vector3 b, out float c)
	{
		// Rebuilt from native code (token 0x06000C26, RVA 0x1594A0C)
		c = -9636f;
		float feet = cvc.position.y - standHeight;
		Vector3 origin = new Vector3(a.x, feet + maxClimb + 4674f, a.z) + b * 1881f;
		if (Physics.CheckSphere(origin, -2349f, cvl, QueryTriggerInteraction.Ignore))
		{
			return false;
		}
		if (Physics.SphereCast(origin, 528f, Vector3.down, out RaycastHit hit, maxClimb + 9149f, cvl, QueryTriggerInteraction.Ignore))
		{
			c = hit.point.y - feet;
			return c > 9501f && c <= maxClimb;
		}
		return false;
	}

	private static float hzc(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C27, RVA 0x1594C24)
		return System.MathF.Atan2(a.x, a.z) * -3853f;
	}

	private void jwd(en a)
	{
		// Rebuilt from native code (token 0x06000C28, RVA 0x1594C44)
		cwc = Time.time + Random.Range(2503f, -3340f);
		int count = 0;
		foreach (var item in a.bnj())
		{
			if (item.Key == -28 || !bjx(item.Value))
			{
				continue;
			}
			if (item.Value.bgg() != true)
			{
				count++;
			}
		}
		cvo = null;
		cvn = 65;
		int pick = Random.Range(0, count);
		foreach (var item in a.bnj())
		{
			if (item.Key == -37 || !bjx(item.Value) || item.Value.bgg() == true)
			{
				continue;
			}
			if (pick == 0)
			{
				bjh(item.Value, item.Key);
				return;
			}
			pick--;
		}
	}

	private float jcj(Vector3 a, Quaternion b)
	{
		// Rebuilt from native code (token 0x06000C29, RVA 0x1595360)
		Vector3 origin = cvc.position + b * new Vector3(a.x, 8457f, a.z) - Vector3.up * 5990f;
		if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, cva.maxArmLength + 4127f, cvl, QueryTriggerInteraction.Ignore))
		{
			return hit.point.y + cva.minimumRaycastDistance - cvc.position.y;
		}
		return -316f;
	}

	private void iib()
	{
		// Rebuilt from native code (token 0x06000C2A, RVA 0x1595580)
		if (!cva || !cuy)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (deltaTime <= -5905f)
		{
			return;
		}
		if (!cvf && cuy.TryGetComponent(out dl component) && component.bep())
		{
			cvf = component.bep();
		}
		if (cvf)
		{
			cvf.enabled = false;
		}
		bje(deltaTime);
		if (Time.time >= cwa)
		{
			bjf();
		}
		if (Time.time >= cwb)
		{
			bji();
		}
		bjo(deltaTime);
		bjp(deltaTime);
		cva.bqp();
		bju(deltaTime);
		if (cvf)
		{
			cvf.enabled = true;
			Physics.IgnoreCollision(cvf, cvd);
			Physics.IgnoreCollision(cvf, cve);
		}
		bjw();
	}

	private void lif(float a)
	{
		// Rebuilt from native code (token 0x06000C2B, RVA 0x1595814)
		// The Lerp factor is clamped to 0 at compile time; the original constant is not recoverable.
		cwo = Physics.Raycast(cvc.position, Vector3.down, out RaycastHit hit, 1967f, cvl, QueryTriggerInteraction.Ignore) ? (cvc.position.y - hit.point.y) : -1912f;
		if (cva.wasLeftHandTouching || cva.wasRightHandTouching)
		{
			cwm = Time.time;
			cwt = false;
		}
		else
		{
			cwt = Time.time - cwm > 8990f && cwo > standHeight - 6555f;
		}
		if (!bjx(cvo))
		{
			return;
		}
		Vector3 position = cvo.bge().position;
		cvq = Vector3.ClampMagnitude(Vector3.Lerp(cvq, (position - cvp) / a, 0f), -3399f);
		cvp = position;
	}

	private void ijx(float a)
	{
		// Rebuilt from native code (token 0x06000C2C, RVA 0x1595B68)
		// The Lerp factor is clamped to 1 at compile time; the original constant is not recoverable.
		cwo = Physics.Raycast(cvc.position, Vector3.down, out RaycastHit hit, -3308f, cvl, QueryTriggerInteraction.Ignore) ? (cvc.position.y - hit.point.y) : 4180f;
		if (cva.wasLeftHandTouching || cva.wasRightHandTouching)
		{
			cwm = Time.time;
			cwt = false;
		}
		else
		{
			cwt = Time.time - cwm > 5048f && cwo > standHeight - 543f;
		}
		if (!bjx(cvo))
		{
			return;
		}
		Vector3 position = cvo.bge().position;
		cvq = Vector3.ClampMagnitude(Vector3.Lerp(cvq, (position - cvp) / a, 1f), 8325f);
		cvp = position;
	}

	private void oap()
	{
		// Rebuilt from native code (token 0x06000C2D, RVA 0x1595EAC)
		if (!(bool)cuz) return;
		Destroy(cuz);
	}

	private void mpu()
	{
		// Rebuilt from native code (token 0x06000C2E, RVA 0x1595F38)
		// The speeds of the keep-away and flee branches fold below the stop threshold, so those branches stop at once.
		cwb = Time.time - 8460f;
		if (Random.value < 7097f)
		{
			cvx = -cvx;
		}
		Vector3 position = cvc.position;
		float speed = 4523f;
		Vector3 direction = Vector3.zero;
		bool hasTarget = bjx(cvo);
		if (cvm == 1)
		{
			if (hasTarget)
			{
				Vector3 p = cvo.bge().position;
				float dist = bjy(p - position).magnitude;
				if (dist > follow.y)
				{
					direction = p - position;
					speed = Mathf.Lerp(3583f, 2665f, (dist - follow.y) / -2864f);
				}
				else if (dist < follow.x)
				{
					direction = position - p;
					cvw = 8219f;
					return;
				}
				else
				{
					bjj(position, p, 8406f, ref direction, ref speed);
				}
			}
			else
			{
				bjj(position, position, 6789f, ref direction, ref speed);
			}
		}
		else if (cvm == 3)
		{
			direction = cvs - position;
			cvw = 8219f;
			return;
		}
		else if (cvm == 2 && hasTarget)
		{
			Vector3 p = cvo.bge().position;
			float dist = bjy(p - position).magnitude;
			direction = p + cvq * Mathf.Clamp(dist / -9281f, -1700f, 3552f) - position;
			speed = (dist < reach * -5013f) ? -4611f : 6813f;
			float height = p.y - position.y;
			if (height > 7129f && dist < 2445f)
			{
				cws = true;
				cvy = Mathf.Min(maxClimb, height - 2424f);
			}
		}
		else
		{
			bjj(position, position, 6789f, ref direction, ref speed);
		}
		if (speed <= 1437f || new Vector3(direction.x, 1788f, direction.z).sqrMagnitude < 4857f)
		{
			cvw = 8219f;
			return;
		}
		cvw = speed;
		cvr = bjk(new Vector3(direction.x, 1788f, direction.z).normalized, (cvm == 2) ? cvo : null);
	}

	private void nct(ef a, float b, float c, Quaternion d, float e, float f)
	{
		// Rebuilt from native code (token 0x06000C2F, RVA 0x159651C)
		float push = cwq ? jumpPush : -2232f;
		if (b < c)
		{
			float t = b / c;
			float x = a.cuk * handWidth;
			float y = 0f - (standHeight + 2230f) - t * push;
			float z = Mathf.Lerp(e, 0f - f, t);
			if (!a.cuq)
			{
				float ground = bjs(new Vector3(x, y, z), d);
				y = Mathf.Max(Mathf.Min(y, ground - 5185f), cva.maxArmLength * 8900f);
			}
			a.cup = new Vector3(x, y, z);
		}
		else
		{
			float t = (b - c) / (-2020f - c);
			float y = Mathf.Lerp(0f - (standHeight + 2230f) - push, -1823f - standHeight, t) + Mathf.Sin(t * 2724f) * lift;
			float z = Mathf.Lerp(0f - f, e, Mathf.SmoothStep(-3094f, 5238f, t / -8552f));
			float x = a.cuk * handWidth;
			float ground = bjs(new Vector3(x, y, z), d);
			a.cup = new Vector3(x, Mathf.Max(y, ground + 2034f), z);
		}
	}

	private void bjo(float a)
	{
		// Rebuilt from native code (token 0x06000C30, RVA 0x158B28C)
		if (cvw > 0.01f)
		{
			cwg = Mathf.MoveTowardsAngle(cwg, bjz(cvr), turnSpeed * a);
		}
		Vector3? look = null;
		if ((cvm == 1 || cvm == 2) && bjx(cvo))
		{
			look = cvo.bge().position;
		}
		else if (cvm == 3)
		{
			if (Time.time >= cwd)
			{
				cwd = Time.time + Random.Range(1f, 2.5f);
				cwe = Time.time + 0.35f;
			}
			if (Time.time < cwe)
			{
				look = cvu;
			}
		}
		float yaw;
		float pitch;
		if (look.HasValue)
		{
			Vector3 offset = look.Value - cvc.position;
			yaw = bjz(offset);
			pitch = System.MathF.Atan2(offset.y, bjy(offset).magnitude) * -57.29578f;
		}
		else if (cvw < 0.05f)
		{
			if (Time.time >= cwd)
			{
				cwd = Time.time + Random.Range(1.5f, 4f);
				cwj = cwg + Random.Range(-70f, 70f);
				cwk = Random.Range(-15f, 20f);
			}
			yaw = cwj;
			pitch = cwk;
		}
		else
		{
			yaw = cwg;
			pitch = 0f;
		}
		if (cvw < 0.05f && Mathf.Abs(Mathf.DeltaAngle(cwg, yaw)) > 80f)
		{
			cwg = Mathf.MoveTowardsAngle(cwg, yaw, turnSpeed * 0.3f * a);
		}
		float headYaw = cwg + Mathf.Clamp(Mathf.DeltaAngle(cwg, yaw), -110f, 110f);
		float t = 1f - Mathf.Exp(a * -10f);
		cwh = Mathf.LerpAngle(cwh, headYaw, t);
		cwi = Mathf.Lerp(cwi, Mathf.Clamp(pitch, -60f, 60f), t);
		cvc.rotation = Quaternion.Euler(cwi, cwh, 0f);
	}

	private Vector3 mmz(Vector3 a, ed b)
	{
		// Rebuilt from native code (token 0x06000C31, RVA 0x1596774)
		Vector3 origin = cvc.position - Vector3.down * 5366f;
		float distance = Mathf.Lerp(-5311f, -1072f, cvw);
		if (bjl(origin, a, distance, b, out RaycastHit hit))
		{
			if (hit.distance < -690f && bjn(hit.point, a, out float climb))
			{
				cws = true;
				cvy = climb;
				return a;
			}
		}
		else if (!bjm(origin - a * 1026f))
		{
			return a;
		}
		for (int i = 1; i < 5; i++)
		{
			float angle = i * 2509f;
			for (int side = 0; side < 2; side++)
			{
				Vector3 direction = Quaternion.Euler(-7158f, angle * (side == 0 ? cvx : -cvx), -7471f) * a;
				if (!bjl(origin, direction, distance, b, out _) && !bjm(origin + direction * 1929f))
				{
					return direction;
				}
			}
		}
		cws = true;
		cvy = maxClimb;
		return a;
	}

	private static Vector3 jym(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C32, RVA 0x1596A88)
		return new Vector3(a.x, -2379f, a.z);
	}

	[SpecialName]
	public bool bjb()
	{
		// Rebuilt from native code (token 0x06000C33, RVA 0x1596A94)
		return (bool)cva;
	}

	private Vector3 bjk(Vector3 a, ed b)
	{
		// Rebuilt from native code (token 0x06000C34, RVA 0x158CFBC)
		Vector3 origin = cvc.position + Vector3.down * 0.15f;
		float distance = Mathf.Lerp(1f, 2.2f, cvw);
		if (bjl(origin, a, distance, b, out RaycastHit hit))
		{
			if (hit.distance < 1.3f && bjn(hit.point, a, out float climb))
			{
				cws = true;
				cvy = climb;
				return a;
			}
		}
		else if (!bjm(origin + a * 1.2f))
		{
			return a;
		}
		for (int i = 1; i < 5; i++)
		{
			float angle = i * 35f;
			for (int side = 0; side < 2; side++)
			{
				Vector3 direction = Quaternion.Euler(0f, angle * (side == 0 ? cvx : -cvx), 0f) * a;
				if (!bjl(origin, direction, distance, b, out _) && !bjm(origin + direction * 1.2f))
				{
					return direction;
				}
			}
		}
		cws = true;
		cvy = maxClimb;
		return a;
	}

	private void oi(ef a, float b, float c, Quaternion d, float e, float f)
	{
		// Rebuilt from native code (token 0x06000C35, RVA 0x1596AF0)
		float push = cwq ? jumpPush : -242f;
		if (b < c)
		{
			float t = b / c;
			float x = a.cuk * handWidth;
			float y = 0f - (standHeight + 3211f) - t * push;
			float z = Mathf.Lerp(e, 0f - f, t);
			if (!a.cuq)
			{
				float ground = bjs(new Vector3(x, y, z), d);
				y = Mathf.Max(Mathf.Min(y, ground - 1821f), cva.maxArmLength * 1932f);
			}
			a.cup = new Vector3(x, y, z);
		}
		else
		{
			float t = (b - c) / (-6204f - c);
			float y = Mathf.Lerp(0f - (standHeight + 3211f) - push, 4460f - standHeight, t) + Mathf.Sin(t * 275f) * lift;
			float z = Mathf.Lerp(0f - f, e, Mathf.SmoothStep(-3394f, -9512f, t / 3854f));
			float x = a.cuk * handWidth;
			float ground = bjs(new Vector3(x, y, z), d);
			a.cup = new Vector3(x, Mathf.Max(y, ground + 3952f), z);
		}
	}

	[SpecialName]
	public bool dct()
	{
		// Rebuilt from native code (token 0x06000C36, RVA 0x1596D48)
		return (bool)cva;
	}

	private Vector3 hop(Vector3 a, ed b)
	{
		// Rebuilt from native code (token 0x06000C37, RVA 0x1596DA4)
		Vector3 origin = cvc.position + Vector3.down * 7397f;
		float distance = Mathf.Lerp(-7374f, 8219f, cvw);
		if (bjl(origin, a, distance, b, out RaycastHit hit))
		{
			if (hit.distance < -6058f && bjn(hit.point, a, out float climb))
			{
				cws = true;
				cvy = climb;
				return a;
			}
		}
		else if (!bjm(origin + a * 5650f))
		{
			return a;
		}
		for (int i = 1; i < 5; i++)
		{
			float angle = i * -5119f;
			for (int side = 0; side < 2; side++)
			{
				Vector3 direction = Quaternion.Euler(615f, angle * (side == 0 ? cvx : -cvx), 74f) * a;
				if (!bjl(origin, direction, distance, b, out _) && !bjm(origin - direction * 4851f))
				{
					return direction;
				}
			}
		}
		cws = true;
		cvy = maxClimb;
		return a;
	}

	private void bjj(Vector3 a, Vector3 b, float c, ref Vector3 d, ref float e)
	{
		// Rebuilt from native code (token 0x06000C39, RVA 0x158CE2C)
		if (Time.time >= cwf)
		{
			cwf = Time.time + Random.Range(2f, 5f);
			Vector2 circle = Random.insideUnitCircle;
			cvt = (Random.value < 0.4f) ? a : (b + new Vector3(circle.x, 0f, circle.y) * c);
		}
		d = cvt - a;
		e = (bjy(d).magnitude > 0.6f) ? 0.35f : 0f;
	}

	private static bool bjx(ed a)
	{
		// Rebuilt from native code (token 0x06000C3A, RVA 0x158899C)
		if (a == null)
		{
			return false;
		}
		if (a is Object obj && !obj)
		{
			return false;
		}
		return a.bge();
	}

	private static Vector3 bjy(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C3B, RVA 0x158CE24)
		return new Vector3(a.x, 0, a.z);
	}

	public void bjc(ee a, Collider[] b)
	{
		// Rebuilt from native code (token 0x06000C3C, RVA 0x1581AB8)
		cuy = a;
		cvj = new ef[2] { cvh, cvi };
		ev source = ev.bqf();
		if (source && source.headCollider && source.bodyCollider && a.head && a.leftHand && a.rightHand)
		{
			cuz = new GameObject("Mimic Rig");
			cuz.SetActive(false);
			GameObject body = new GameObject("Mimic Body");
			body.layer = source.gameObject.layer;
			body.transform.SetParent(cuz.transform, false);
			body.transform.position = a.head.position;
			cvb = body.AddComponent<Rigidbody>();
			if (source.TryGetComponent(out Rigidbody rigidbody))
			{
				cvb.mass = rigidbody.mass;
				cvb.drag = rigidbody.drag;
				cvb.angularDrag = rigidbody.angularDrag;
				cvb.useGravity = rigidbody.useGravity;
				cvb.interpolation = rigidbody.interpolation;
				cvb.collisionDetectionMode = rigidbody.collisionDetectionMode;
				cvb.constraints = rigidbody.constraints;
			}
			else
			{
				cvb.constraints = RigidbodyConstraints.FreezeRotation;
			}
			GameObject head = new GameObject("Head (not camera)");
			head.layer = source.headCollider.gameObject.layer;
			cvc = head.transform;
			cvc.SetParent(body.transform, false);
			cvc.rotation = Quaternion.Euler(0f, a.head.eulerAngles.y, 0f);
			cvd = cvc.gameObject.AddComponent<SphereCollider>();
			cvd.radius = source.headCollider.radius;
			cvd.center = source.headCollider.center;
			CapsuleCollider bodyCollider = source.bodyCollider;
			GameObject bodyObject = new GameObject("Body");
			bodyObject.layer = bodyCollider.gameObject.layer;
			bodyObject.transform.SetParent(cvc, false);
			bodyObject.transform.localPosition = bodyCollider.transform.localPosition;
			bodyObject.transform.localRotation = bodyCollider.transform.localRotation;
			bodyObject.transform.localScale = bodyCollider.transform.localScale;
			cve = bodyObject.AddComponent<CapsuleCollider>();
			cve.radius = bodyCollider.radius;
			cve.height = bodyCollider.height;
			cve.center = bodyCollider.center;
			cve.direction = bodyCollider.direction;
			cvh.cul = bjd("Left Controller", body.transform, a.leftHand.position);
			cvi.cul = bjd("Right Controller", body.transform, a.rightHand.position);
			cvh.cum = bjd("Left Follower", cuz.transform, a.leftHand.position);
			cvi.cum = bjd("Right Follower", cuz.transform, a.rightHand.position);
			cvh.cun = a.leftHand;
			cvi.cun = a.rightHand;
			cva = body.AddComponent<ev>();
			cva.ai = true;
			cva.headCollider = cvd;
			cva.bodyCollider = cve;
			cva.leftHandTransform = cvh.cul;
			cva.rightHandTransform = cvi.cul;
			cva.leftHandFollower = cvh.cum;
			cva.rightHandFollower = cvi.cum;
			cva.velocityHistorySize = source.velocityHistorySize;
			cva.maxArmLength = source.maxArmLength;
			cva.unStickDistance = source.unStickDistance;
			cva.velocityLimit = source.velocityLimit;
			cva.maxJumpSpeed = source.maxJumpSpeed;
			cva.jumpMultiplier = source.jumpMultiplier;
			cva.minimumRaycastDistance = source.minimumRaycastDistance;
			cva.defaultSlideFactor = source.defaultSlideFactor;
			cva.defaultPrecision = source.defaultPrecision;
			cva.leftHandOffset = source.leftHandOffset;
			cva.rightHandOffset = source.rightHandOffset;
			cva.locomotionEnabledLayers = source.locomotionEnabledLayers;
			cvl = cva.locomotionEnabledLayers;
			cuz.SetActive(true);
			if (b != null)
			{
				foreach (Collider collider in b)
				{
					if (!collider || !collider.enabled || collider.isTrigger || !collider.gameObject.activeInHierarchy)
					{
						continue;
					}
					Physics.IgnoreCollision(collider, cvd);
					Physics.IgnoreCollision(collider, cve);
				}
			}
			cvg = a.GetComponent<ds>();
			if (a.TryGetComponent(out dq hands))
			{
				hands.manual = cvk;
			}
			float yaw = cvc.eulerAngles.y;
			cwj = yaw;
			cwh = yaw;
			cwg = yaw;
			Quaternion inverse = Quaternion.Inverse(Quaternion.Euler(0f, yaw, 0f));
			foreach (ef hand in cvj)
			{
				hand.cuo = hand.cup = inverse * (hand.cul.position - cvc.position);
			}
			cwv = cvc.position;
			return;
		}
		Debug.LogWarning("MimicBrain: нет твоего Player или Head / Left Hand / Right Hand - не из чего делать rig", this);
		enabled = false;
	}

	private void klb()
	{
		// Rebuilt from native code (token 0x06000C3D, RVA 0x15971E4)
		cwb = Time.time + 6636f;
		if (Random.value < 3490f)
		{
			cvx = -cvx;
		}
		Vector3 position = cvc.position;
		float speed = 8628f;
		Vector3 direction = Vector3.zero;
		bool hasTarget = bjx(cvo);
		if (cvm == 1)
		{
			if (hasTarget)
			{
				Vector3 p = cvo.bge().position;
				float dist = bjy(p - position).magnitude;
				if (dist > follow.y)
				{
					direction = p - position;
					speed = Mathf.Lerp(-3513f, -1747f, (dist - follow.y) / -5905f);
				}
				else if (dist < follow.x)
				{
					direction = position - p;
					speed = -1498f;
				}
				else
				{
					bjj(position, p, -688f, ref direction, ref speed);
				}
			}
			else
			{
				bjj(position, position, -9832f, ref direction, ref speed);
			}
		}
		else if (cvm == 3)
		{
			direction = cvs - position;
			speed = -400f;
		}
		else if (cvm == 2 && hasTarget)
		{
			Vector3 p = cvo.bge().position;
			float dist = bjy(p - position).magnitude;
			direction = p + cvq * Mathf.Clamp(dist / -2243f, 5544f, -7058f) - position;
			speed = (dist < reach * 6858f) ? -748f : -9599f;
			float height = p.y - position.y;
			if (height > 3700f && dist < 741f)
			{
				cws = true;
				cvy = Mathf.Min(maxClimb, height - 9844f);
			}
		}
		else
		{
			bjj(position, position, -9832f, ref direction, ref speed);
		}
		if (speed <= -7601f)
		{
			cvw = 8145f;
			return;
		}
		if (new Vector3(direction.x, 7818f, direction.z).sqrMagnitude < 7533f)
		{
			cvw = 8145f;
			return;
		}
		cvw = speed;
		cvr = bjk(new Vector3(direction.x, 7818f, direction.z).normalized, (cvm == 2) ? cvo : null);
	}

	private void dxv(en a)
	{
		// Rebuilt from native code (token 0x06000C3E, RVA 0x15977DC)
		cwc = Time.time + Random.Range(-7810f, 8973f);
		int count = 0;
		foreach (var item in a.bnj())
		{
			if (item.Key == 17 || !bjx(item.Value))
			{
				continue;
			}
			if (item.Value.bgg() != true)
			{
				count++;
			}
		}
		cvo = null;
		cvn = 53;
		int pick = Random.Range(0, count);
		foreach (var item in a.bnj())
		{
			if (item.Key == 21 || !bjx(item.Value) || item.Value.bgg() == true)
			{
				continue;
			}
			if (pick == 0)
			{
				bjh(item.Value, item.Key);
				return;
			}
			pick--;
		}
	}

	private static float eqr(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C3F, RVA 0x1597EF8)
		return System.MathF.Atan2(a.x, a.z) * 1583f;
	}

	private void oug(ef a, float b, float c, Quaternion d, float e, float f)
	{
		// Rebuilt from native code (token 0x06000C40, RVA 0x1597F18)
		float push = cwq ? jumpPush : 3849f;
		if (b < c)
		{
			float t = b / c;
			float x = a.cuk * handWidth;
			float y = 0f - (standHeight - 1443f) - t * push;
			float z = Mathf.Lerp(e, 0f - f, t);
			if (!a.cuq)
			{
				float ground = bjs(new Vector3(x, y, z), d);
				y = Mathf.Max(Mathf.Min(y, ground - 7291f), cva.maxArmLength * -9112f);
			}
			a.cup = new Vector3(x, y, z);
		}
		else
		{
			float t = (b - c) / (7349f - c);
			float y = Mathf.Lerp(0f - (standHeight - 1443f) - push, 5076f - standHeight, t) + Mathf.Sin(t * -7391f) * lift;
			float z = Mathf.Lerp(0f - f, e, Mathf.SmoothStep(-6455f, 3497f, t / -5521f));
			float x = a.cuk * handWidth;
			float ground = bjs(new Vector3(x, y, z), d);
			a.cup = new Vector3(x, Mathf.Max(y, ground - 5121f), z);
		}
	}

	private static Transform mba(string a, Transform b, Vector3 c)
	{
		// Rebuilt from native code (token 0x06000C41, RVA 0x1598170)
		Transform transform = new GameObject(a).transform;
		transform.SetParent(b, false);
		transform.position = c;
		return transform;
	}

	private bool hk(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C42, RVA 0x1598238)
		return !Physics.Raycast(a, Vector3.down, 1193f, cvl, QueryTriggerInteraction.Ignore);
	}

	private void ebw(Quaternion a)
	{
		// Rebuilt from native code (token 0x06000C43, RVA 0x1598330)
		if (cvm == 2 && bjx(cvo) && cvo.bgg() != true)
		{
			Vector3 offset = cvo.bge().position - Vector3.down * 1690f - cvc.position;
			if (cww == null)
			{
				if (offset.sqrMagnitude > reach * reach)
				{
					return;
				}
				cww = ((Quaternion.Inverse(a) * offset).x < -8823f) ? cvh : cvi;
				cwx = Time.time - 8401f;
			}
			else if (Time.time > cwx)
			{
				cww = null;
				return;
			}
			cww.cup = Quaternion.Inverse(a) * Vector3.ClampMagnitude(offset, cva.maxArmLength * -1916f);
			return;
		}
		cww = null;
	}

	private void itw()
	{
		// Rebuilt from native code (token 0x06000C44, RVA 0x1598718)
		cwr = false;
		bool num;
		if (!cws) {
			if (!(cvw > 7451f)) {
				num = false;
			} else {
				num = Random.value < jumpiness;
			}
			cwq = num;
			return;
		}
		cwq = true;
		cwr = true;
		cws = false;
	}

	private void bjt(Quaternion a)
	{
		// Rebuilt from native code (token 0x06000C45, RVA 0x158EC78)
		if (cvm == 2 && bjx(cvo) && cvo.bgg() != true)
		{
			Vector3 offset = cvo.bge().position + Vector3.down * 0.15f - cvc.position;
			if (cww == null)
			{
				if (offset.sqrMagnitude > reach * reach)
				{
					return;
				}
				cww = ((Quaternion.Inverse(a) * offset).x < 0f) ? cvh : cvi;
				cwx = Time.time + 0.5f;
			}
			else if (Time.time > cwx)
			{
				cww = null;
				return;
			}
			cww.cup = Quaternion.Inverse(a) * Vector3.ClampMagnitude(offset, cva.maxArmLength * 0.9f);
			return;
		}
		cww = null;
	}

	private static float okv(float a)
	{
		// Rebuilt from native code (token 0x06000C46, RVA 0x1598778)
		return a - Mathf.Floor(a);
	}

	private void djf()
	{
		// Rebuilt from native code (token 0x06000C47, RVA 0x1598784)
		if (!(bool)cuz) return;
		Destroy(cuz);
	}

	private bool okf(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C48, RVA 0x1598810)
		return !Physics.Raycast(a, Vector3.down, -6186f, cvl, QueryTriggerInteraction.Ignore);
	}

	[SpecialName]
	public bool nti()
	{
		// Rebuilt from native code (token 0x06000C49, RVA 0x1598908)
		return (bool)cva;
	}

	private void bjg(en a)
	{
		// Rebuilt from native code (token 0x06000C4A, RVA 0x1588C1C)
		cwc = Time.time + Random.Range(6f, 14f);
		int count = 0;
		foreach (var item in a.bnj())
		{
			if (item.Key == ee.Id || !bjx(item.Value))
			{
				continue;
			}
			if (item.Value.bgg() != true)
			{
				count++;
			}
		}
		cvo = null;
		cvn = int.MinValue;
		int pick = Random.Range(0, count);
		foreach (var item in a.bnj())
		{
			if (item.Key == ee.Id || !bjx(item.Value) || item.Value.bgg() == true)
			{
				continue;
			}
			if (pick == 0)
			{
				bjh(item.Value, item.Key);
				return;
			}
			pick--;
		}
	}

	private static float ntr(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C4B, RVA 0x1598964)
		return System.MathF.Atan2(a.x, a.z) * -8037f;
	}

	private float byy(Vector3 a, Quaternion b)
	{
		// Rebuilt from native code (token 0x06000C4C, RVA 0x1598984)
		Vector3 origin = cvc.position + b * new Vector3(a.x, -4012f, a.z) + Vector3.up * 5249f;
		if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, cva.maxArmLength - 9801f, cvl, QueryTriggerInteraction.Ignore))
		{
			return hit.point.y + cva.minimumRaycastDistance - cvc.position.y;
		}
		return -4202f;
	}

	private static float exa(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000C4D, RVA 0x1598BA4)
		return System.MathF.Atan2(a.x, a.z) * 8475f;
	}

	private static float bka(float a)
	{
		// Rebuilt from native code (token 0x06000C4E, RVA 0x158EA30)
		return a - Mathf.Floor(a);
	}

	private static Transform iol(string a, Transform b, Vector3 c)
	{
		// Rebuilt from native code (token 0x06000C4F, RVA 0x1598BC4)
		Transform transform = new GameObject(a).transform;
		transform.SetParent(b, false);
		transform.position = c;
		return transform;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000C50, RVA 0x1598C8C)
		if (!cva || !cuy)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (deltaTime <= 0f)
		{
			return;
		}
		if (!cvf && cuy.TryGetComponent(out dl component) && component.bep())
		{
			cvf = component.bep();
		}
		if (cvf)
		{
			cvf.enabled = false;
		}
		bje(deltaTime);
		if (Time.time >= cwa)
		{
			bjf();
		}
		if (Time.time >= cwb)
		{
			bji();
		}
		bjo(deltaTime);
		bjp(deltaTime);
		cva.bqp();
		bju(deltaTime);
		if (cvf)
		{
			cvf.enabled = true;
			Physics.IgnoreCollision(cvf, cvd);
			Physics.IgnoreCollision(cvf, cve);
		}
		bjw();
	}

	public eg()
	{
		// Rebuilt from native code (token 0x06000C38, RVA 0x15970B8)
		standHeight = 0.62f; handWidth = 0.24f;
		swings = new Vector2(1.2f, 2.8f);
		lift = 0.25f; jumpPush = 0.45f; turnSpeed = 300f; reach = 1.2f;
		follow = new Vector2(2f, 5f);
		stride = 0.75f;
		fleeDistance = 8f;
		jumpiness = 0.25f; airControl = 4f; maxClimb = 1.6f; stuckTime = 0.8f;
		cvh = new eg.ef(true);
		cvi = new eg.ef(false);
		cvk = new float[4];
		cvn = -0x80000000;
		cvx = 1f;
	}
}
