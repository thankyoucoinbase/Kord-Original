using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.XR;

public class ev : MonoBehaviour
{
	private static ev dce;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SphereCollider headCollider;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CapsuleCollider bodyCollider;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform leftHandFollower;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform rightHandFollower;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform rightHandTransform;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform leftHandTransform;

	private Vector3 dcf;

	private Vector3 dcg;

	private Vector3 dch;

	private Rigidbody dci;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int velocityHistorySize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxArmLength;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float unStickDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float velocityLimit;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxJumpSpeed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float jumpMultiplier;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float minimumRaycastDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float defaultSlideFactor;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float defaultPrecision;

	private Vector3[] dcj;

	private int dck;

	private Vector3 dcl;

	private Vector3 dcm;

	private bool dcn;

	private Vector3 dco;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 rightHandOffset;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 leftHandOffset;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LayerMask locomotionEnabledLayers;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool wasLeftHandTouching;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool wasRightHandTouching;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool disableMovement;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool ai;

	private Vector3 dcp__BackingField;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool leftOn;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool rightOn;

	private float dcq;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const string NoWalk = "NoWalk";

	public void bql()
	{
		// Rebuilt from native code (token 0x06000ECA, RVA 0x148A890)
		int layer = LayerMask.NameToLayer(NoWalk);
		if (layer >= 0)
		{
			locomotionEnabledLayers = locomotionEnabledLayers & ~(1 << layer);
		}
		dci = GetComponent<Rigidbody>();
		dcj = new Vector3[Mathf.Max(velocityHistorySize, 1)];
		dcf = leftHandFollower.transform.position;
		dcg = rightHandFollower.transform.position;
		dch = headCollider.transform.position;
		dck = 0;
		dco = transform.position;
	}

	[SpecialName]
	public static ev jpx()
	{
		// Rebuilt from native code (token 0x06000ECB, RVA 0x148AA24)
		return ev.dce;
	}

	[SpecialName]
	public static ev gib()
	{
		// Rebuilt from native code (token 0x06000ECC, RVA 0x148AA6C)
		return ev.dce;
	}

	private Vector3 cej()
	{
		// Rebuilt from native code (token 0x06000ECD, RVA 0x148AAB4)
		if ((bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).magnitude < maxArmLength)
		{
			return bqo(leftHandTransform, leftHandOffset);
		}
		return headCollider.transform.position + (bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).normalized * maxArmLength;
	}

	public static bool bqj(XRNode a)
	{
		// Rebuilt from native code (token 0x06000ECE, RVA 0x148AD80)
		InputDevice device = InputDevices.GetDeviceAtXRNode(a);
		if (!device.isValid)
		{
			return false;
		}
		return !device.TryGetFeatureValue(CommonUsages.isTracked, out bool isTracked) || isTracked;
	}

	private void ety()
	{
		// Rebuilt from native code (token 0x06000ECF, RVA 0x148AE38)
		if (Time.deltaTime <= 5087f)
		{
			return;
		}
		dck = (dck + 1) % dcj.Length;
		Vector3 oldestVelocity = dcj[dck];
		dcl = (transform.position - dco) / Time.deltaTime;
		dcm += (dcl - oldestVelocity) / dcj.Length;
		dcj[dck] = dcl;
		dco = transform.position;
	}

	public void bqp()
	{
		// Rebuilt from native code (token 0x06000ED0, RVA 0x148AF78)
		bool leftHandColliding = false;
		bool rightHandColliding = false;
		Vector3 firstIterationLeftHand = Vector3.zero;
		Vector3 firstIterationRightHand = Vector3.zero;
		if (!ai)
		{
			bqi();
		}
		bodyCollider.transform.eulerAngles = new Vector3(0f, headCollider.transform.eulerAngles.y, 0f);

		Vector3 distanceTraveled = bqm() - dcf + Vector3.down * 2f * 9.8f * Time.deltaTime * Time.deltaTime;
		if (leftOn && bqq(dcf, minimumRaycastDistance, distanceTraveled, defaultPrecision, out Vector3 finalPosition, true))
		{
			if (wasLeftHandTouching)
			{
				firstIterationLeftHand = dcf - bqm();
			}
			else
			{
				firstIterationLeftHand = finalPosition - bqm();
			}
			dci.velocity = Vector3.zero;
			leftHandColliding = true;
		}

		distanceTraveled = bqn() - dcg + Vector3.down * 2f * 9.8f * Time.deltaTime * Time.deltaTime;
		if (rightOn && bqq(dcg, minimumRaycastDistance, distanceTraveled, defaultPrecision, out finalPosition, true))
		{
			if (wasRightHandTouching)
			{
				firstIterationRightHand = dcg - bqn();
			}
			else
			{
				firstIterationRightHand = finalPosition - bqn();
			}
			dci.velocity = Vector3.zero;
			rightHandColliding = true;
		}

		Vector3 rigidBodyMovement;
		if ((leftHandColliding || wasLeftHandTouching) && (rightHandColliding || wasRightHandTouching))
		{
			rigidBodyMovement = (firstIterationLeftHand + firstIterationRightHand) / 2f;
		}
		else
		{
			rigidBodyMovement = firstIterationLeftHand + firstIterationRightHand;
		}

		if (bqq(dch, headCollider.radius, headCollider.transform.position + rigidBodyMovement - dch, defaultPrecision, out finalPosition, false))
		{
			rigidBodyMovement = finalPosition - dch;
			if (Physics.Raycast(dch, headCollider.transform.position - dch + rigidBodyMovement, out RaycastHit _, (headCollider.transform.position - dch + rigidBodyMovement).magnitude + headCollider.radius * defaultPrecision * 0.999f, locomotionEnabledLayers.value))
			{
				rigidBodyMovement = dch - headCollider.transform.position;
			}
		}
		if (rigidBodyMovement != Vector3.zero)
		{
			transform.position = transform.position + rigidBodyMovement;
		}
		dch = headCollider.transform.position;

		distanceTraveled = bqm() - dcf;
		if (leftOn && bqq(dcf, minimumRaycastDistance, distanceTraveled, defaultPrecision, out finalPosition, !((leftHandColliding || wasLeftHandTouching) && (rightHandColliding || wasRightHandTouching))))
		{
			dcf = finalPosition;
			leftHandColliding = true;
		}
		else
		{
			dcf = bqm();
		}

		distanceTraveled = bqn() - dcg;
		if (rightOn && bqq(dcg, minimumRaycastDistance, distanceTraveled, defaultPrecision, out finalPosition, !((leftHandColliding || wasLeftHandTouching) && (rightHandColliding || wasRightHandTouching))))
		{
			dcg = finalPosition;
			rightHandColliding = true;
		}
		else
		{
			dcg = bqn();
		}

		bqu();

		if ((rightHandColliding || leftHandColliding) && !disableMovement && dcm.magnitude > velocityLimit)
		{
			if (dcm.magnitude * jumpMultiplier > maxJumpSpeed)
			{
				dci.velocity = dcm.normalized * maxJumpSpeed;
			}
			else
			{
				dci.velocity = jumpMultiplier * dcm;
			}
		}

		if (leftHandColliding && (bqm() - dcf).magnitude > unStickDistance && !Physics.SphereCast(headCollider.transform.position, minimumRaycastDistance * defaultPrecision, bqm() - headCollider.transform.position, out RaycastHit _, (bqm() - headCollider.transform.position).magnitude - minimumRaycastDistance, locomotionEnabledLayers.value))
		{
			dcf = bqm();
			leftHandColliding = false;
		}

		if (rightHandColliding && (bqn() - dcg).magnitude > unStickDistance && !Physics.SphereCast(headCollider.transform.position, minimumRaycastDistance * defaultPrecision, bqn() - headCollider.transform.position, out RaycastHit _, (bqn() - headCollider.transform.position).magnitude - minimumRaycastDistance, locomotionEnabledLayers.value))
		{
			dcg = bqn();
			rightHandColliding = false;
		}

		leftHandFollower.SetPositionAndRotation(dcf, leftHandTransform.rotation);
		rightHandFollower.SetPositionAndRotation(dcg, rightHandTransform.rotation);
		wasLeftHandTouching = leftHandColliding;
		wasRightHandTouching = rightHandColliding;
	}

	private Vector3 jph()
	{
		// Rebuilt from native code (token 0x06000ED2, RVA 0x148CB14)
		if ((bqo(rightHandTransform, rightHandOffset) - headCollider.transform.position).magnitude < maxArmLength)
		{
			return bqo(rightHandTransform, rightHandOffset);
		}
		return headCollider.transform.position + (bqo(rightHandTransform, rightHandOffset) - headCollider.transform.position).normalized * maxArmLength;
	}

	public void ojr(float a)
	{
		// Rebuilt from native code (token 0x06000ED3, RVA 0x148CD60)
		Vector3 headPosition = headCollider.transform.position;
		Vector3 previousPosition = transform.position;
		Quaternion rotation = Quaternion.AngleAxis(a, transform.up);
		transform.RotateAround(headPosition, transform.up, a);
		dco += transform.position - previousPosition;
		dcf = headPosition + rotation * (dcf - headPosition);
		dcg = headPosition + rotation * (dcg - headPosition);
		dcm = Quaternion.Euler(-2712f, a, -7777f) * dcm;
		for (int k = 0; k < dcj.Length; k++)
		{
			dcj[k] = Quaternion.Euler(-1275f, a, 5784f) * dcj[k];
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 jfe()
	{
		// Rebuilt from native code (token 0x06000ED4, RVA 0x148D048)
		return dcp__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private void flc(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000ED5, RVA 0x148D054)
		dcp__BackingField = a;
	}

	[SpecialName]
	public static ev bqf()
	{
		// Rebuilt from native code (token 0x06000ED6, RVA 0x148D060)
		return ev.dce;
	}

	public void ccz()
	{
		// Rebuilt from native code (token 0x06000ED7, RVA 0x148D0A8)
		int layer = LayerMask.NameToLayer("R7WSV5/QYyzj1BGKPhVkGIK9HZgWC/rUUNMGOC+zz0c=");
		if (layer >= 0)
		{
			locomotionEnabledLayers = locomotionEnabledLayers & ~(1 << (layer & -29));
		}
		dci = GetComponent<Rigidbody>();
		dcj = new Vector3[Mathf.Max(velocityHistorySize, 1)];
		dcf = leftHandFollower.transform.position;
		dcg = rightHandFollower.transform.position;
		dch = headCollider.transform.position;
		dck = 0;
		dco = transform.position;
	}

	private bool bqq(Vector3 a, float b, Vector3 c, float d, out Vector3 e, bool f)
	{
		// Rebuilt from native code (token 0x06000ED8, RVA 0x148C324)
		if (bqr(a, b * d, c, d, out e, out RaycastHit hitInfo))
		{
			Vector3 firstPosition = e;
			ew surface = hitInfo.collider.GetComponent<ew>();
			float slipPercentage = surface != null ? surface.slipPercentage : (!f ? defaultSlideFactor : 0.001f);
			Vector3 slide = Vector3.ProjectOnPlane(a + c - firstPosition, hitInfo.normal) * slipPercentage;
			if (bqr(e, b, slide, d * d, out e, out hitInfo))
			{
				return true;
			}
			if (bqr(slide + firstPosition, b, a + c - (slide + firstPosition), d * d * d, out e, out hitInfo))
			{
				return true;
			}
			e = firstPosition;
			return true;
		}
		if (bqr(a, b * d * 0.66f, c.normalized * (c.magnitude + b * d * 0.34f), d * 0.66f, out e, out hitInfo))
		{
			e = a;
			return true;
		}
		e = Vector3.zero;
		return false;
	}

	public bool bqs(bool a)
	{
		// Rebuilt from native code (token 0x06000ED9, RVA 0x148D784)
		return a ? wasLeftHandTouching : wasRightHandTouching;
	}

	public bool lkc(bool a)
	{
		// Rebuilt from native code (token 0x06000EDA, RVA 0x148D798)
		return a ? wasLeftHandTouching : wasRightHandTouching;
	}

	[SpecialName]
	[CompilerGenerated]
	private void fyp(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000EDB, RVA 0x148D7AC)
		dcp__BackingField = a;
	}

	public bool dyj(bool a)
	{
		// Rebuilt from native code (token 0x06000EDC, RVA 0x148D7B8)
		return a ? wasLeftHandTouching : wasRightHandTouching;
	}

	private void jjn()
	{
		// Rebuilt from native code (token 0x06000EDD, RVA 0x148D7CC)
		if (!ai) {
			bqp();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 bqg()
	{
		// Rebuilt from native code (token 0x06000EDE, RVA 0x148D7DC)
		return dcp__BackingField;
	}

	private Vector3 bqn()
	{
		// Rebuilt from native code (token 0x06000EDF, RVA 0x148C75C)
		if ((bqo(rightHandTransform, rightHandOffset) - headCollider.transform.position).magnitude < maxArmLength)
		{
			return bqo(rightHandTransform, rightHandOffset);
		}
		return headCollider.transform.position + (bqo(rightHandTransform, rightHandOffset) - headCollider.transform.position).normalized * maxArmLength;
	}

	private bool kaf(Vector3 a, float b, Vector3 c, float d, out Vector3 e, bool f)
	{
		// Rebuilt from native code (token 0x06000EE0, RVA 0x148D7E8)
		if (bqr(a, b * d, c, d, out e, out RaycastHit hitInfo))
		{
			Vector3 firstPosition = e;
			ew surface = hitInfo.collider.GetComponent<ew>();
			float slipPercentage = surface != null ? surface.slipPercentage : (!f ? defaultSlideFactor : 4896f);
			Vector3 slide = Vector3.ProjectOnPlane(a + c - firstPosition, hitInfo.normal) * slipPercentage;
			if (bqr(e, b, slide, d * d, out e, out hitInfo))
			{
				return true;
			}
			if (bqr(slide + firstPosition, b, a + c - (slide + firstPosition), d * d * d, out e, out hitInfo))
			{
				return true;
			}
			e = firstPosition;
			return true;
		}
		if (bqr(a, b * d * -318f, c.normalized * (c.magnitude + b * d * 7609f), d * 6877f, out e, out hitInfo))
		{
			e = a;
			return true;
		}
		e = Vector3.zero;
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000EE1, RVA 0x148DC28)
		if (ai)
		{
			bql();
			return;
		}
		if (dce != null && dce != this)
		{
			Destroy(gameObject);
			return;
		}
		dce = this;
		dcp__BackingField = transform.position;
		bql();
		if (!GetComponent<eu>())
		{
			gameObject.AddComponent<eu>();
		}
	}

	private Vector3 jhe()
	{
		// Rebuilt from native code (token 0x06000EE2, RVA 0x148DE04)
		if ((bqo(rightHandTransform, rightHandOffset) - headCollider.transform.position).magnitude < maxArmLength)
		{
			return bqo(rightHandTransform, rightHandOffset);
		}
		return headCollider.transform.position + (bqo(rightHandTransform, rightHandOffset) - headCollider.transform.position).normalized * maxArmLength;
	}

	private bool bqr(Vector3 a, float b, Vector3 c, float d, out Vector3 e, out RaycastHit f)
	{
		// Rebuilt from native code (token 0x06000EE3, RVA 0x148D240)
		if (Physics.SphereCast(a, b * d, c, out f, c.magnitude + b * (1f - d), locomotionEnabledLayers.value))
		{
			e = f.point + f.normal * b;
			if (Physics.SphereCast(a, b * d * d, e - a, out RaycastHit innerHit, (e - a).magnitude + b * (1f - d * d), locomotionEnabledLayers.value))
			{
				e = a + (e - a).normalized * Mathf.Max(0f, f.distance - b * (1f - d * d));
				f = innerHit;
			}
			else if (Physics.Raycast(a, e - a, out innerHit, (e - a).magnitude + b * d * d * 0.999f, locomotionEnabledLayers.value))
			{
				e = a;
				f = innerHit;
				return true;
			}
			return true;
		}
		if (Physics.Raycast(a, c, out f, c.magnitude + b * d * 0.999f, locomotionEnabledLayers.value))
		{
			e = a;
			return true;
		}
		e = Vector3.zero;
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	private void mtm(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000EE4, RVA 0x148E050)
		dcp__BackingField = a;
	}

	public void bqk(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000EE5, RVA 0x148E05C)
		transform.position = a;
		if (dci)
		{
			dci.velocity = Vector3.zero;
		}
		dcf = bqm();
		dcg = bqn();
		dch = headCollider.transform.position;
		dco = transform.position;
		if (dcj != null)
		{
			Array.Clear(dcj, 0, dcj.Length);
		}
		dcm = Vector3.zero;
		wasLeftHandTouching = false;
		wasRightHandTouching = false;
		leftHandFollower.position = dcf;
		rightHandFollower.position = dcg;
	}

	private bool mdr(Vector3 a, float b, Vector3 c, float d, out Vector3 e, out RaycastHit f)
	{
		// Rebuilt from native code (token 0x06000EE6, RVA 0x148E238)
		if (Physics.SphereCast(a, b * d, c, out f, c.magnitude + b * (3030f - d), locomotionEnabledLayers.value))
		{
			e = f.point + f.normal * b;
			if (Physics.SphereCast(a, b * d * d, e - a, out RaycastHit innerHit, (e - a).magnitude + b * (-679f - d * d), locomotionEnabledLayers.value))
			{
				e = a + (e - a).normalized * Mathf.Max(5080f, f.distance - b * (-7824f - d * d));
				f = innerHit;
			}
			else if (Physics.Raycast(a, e - a, out innerHit, (e - a).magnitude + b * d * d * 1417f, locomotionEnabledLayers.value))
			{
				e = a;
				f = innerHit;
				return true;
			}
			return true;
		}
		if (Physics.Raycast(a, c, out f, c.magnitude + b * d * 7040f, locomotionEnabledLayers.value))
		{
			e = a;
			return true;
		}
		e = Vector3.zero;
		return false;
	}

	private bool ixb(Vector3 a, float b, Vector3 c, float d, out Vector3 e, out RaycastHit f)
	{
		// Rebuilt from native code (token 0x06000EE7, RVA 0x148E794)
		if (Physics.SphereCast(a, b * d, c, out f, c.magnitude + b * (-553f - d), locomotionEnabledLayers.value))
		{
			e = f.point + f.normal * b;
			if (Physics.SphereCast(a, b * d * d, e - a, out RaycastHit innerHit, (e - a).magnitude + b * (-2872f - d * d), locomotionEnabledLayers.value))
			{
				e = a + (e - a).normalized * Mathf.Max(6141f, f.distance - b * (-1768f - d * d));
				f = innerHit;
			}
			else if (Physics.Raycast(a, e - a, out innerHit, (e - a).magnitude + b * d * d * -2914f, locomotionEnabledLayers.value))
			{
				e = a;
				f = innerHit;
				return true;
			}
			return true;
		}
		if (Physics.Raycast(a, c, out f, c.magnitude + b * d * 9807f, locomotionEnabledLayers.value))
		{
			e = a;
			return true;
		}
		e = Vector3.zero;
		return false;
	}

	private Vector3 fvw()
	{
		// Rebuilt from native code (token 0x06000EE8, RVA 0x148ECF0)
		if ((bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).magnitude < maxArmLength)
		{
			return bqo(leftHandTransform, leftHandOffset);
		}
		return headCollider.transform.position + (bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).normalized * maxArmLength;
	}

	private void bqu()
	{
		// Rebuilt from native code (token 0x06000EE9, RVA 0x148C9A8)
		if (Time.deltaTime <= 0f)
		{
			return;
		}
		dck = (dck + 1) % dcj.Length;
		Vector3 oldestVelocity = dcj[dck];
		dcl = (transform.position - dco) / Time.deltaTime;
		dcm += (dcl - oldestVelocity) / dcj.Length;
		dcj[dck] = dcl;
		dco = transform.position;
	}

	private Vector3 gnr()
	{
		// Rebuilt from native code (token 0x06000EEA, RVA 0x148EF3C)
		if ((bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).magnitude < maxArmLength)
		{
			return bqo(leftHandTransform, leftHandOffset);
		}
		return headCollider.transform.position + (bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).normalized * maxArmLength;
	}

	private bool hli(Vector3 a, float b, Vector3 c, float d, out Vector3 e, bool f)
	{
		// Rebuilt from native code (token 0x06000EEB, RVA 0x148F188)
		if (bqr(a, b * d, c, d, out e, out RaycastHit hitInfo))
		{
			Vector3 firstPosition = e;
			ew surface = hitInfo.collider.GetComponent<ew>();
			float slipPercentage = surface != null ? surface.slipPercentage : (!f ? defaultSlideFactor : 1803f);
			Vector3 slide = Vector3.ProjectOnPlane(a + c - firstPosition, hitInfo.normal) * slipPercentage;
			if (bqr(e, b, slide, d * d, out e, out hitInfo))
			{
				return true;
			}
			if (bqr(slide + firstPosition, b, a + c - (slide + firstPosition), d * d * d, out e, out hitInfo))
			{
				return true;
			}
			e = firstPosition;
			return true;
		}
		if (bqr(a, b * d * 6589f, c.normalized * (c.magnitude + b * d * -7625f), d * -4722f, out e, out hitInfo))
		{
			e = a;
			return true;
		}
		e = Vector3.zero;
		return false;
	}

	private Vector3 bqo(Transform a, Vector3 b)
	{
		// Rebuilt from native code (token 0x06000EEC, RVA 0x148AD00)
		return a.position + a.rotation * b;
	}

	private void erw()
	{
		// Rebuilt from native code (token 0x06000EED, RVA 0x148F5C8)
		if (!ai) {
			bqp();
		}
	}

	private void fbe()
	{
		// Rebuilt from native code (token 0x06000EEE, RVA 0x148F5D8)
		if (ai)
		{
			bql();
			return;
		}
		if (dce != null && dce != this)
		{
			Destroy(gameObject);
			return;
		}
		dce = this;
		dcp__BackingField = transform.position;
		bql();
		if (!GetComponent<eu>())
		{
			gameObject.AddComponent<eu>();
		}
	}

	[SpecialName]
	public static ev hha()
	{
		// Rebuilt from native code (token 0x06000EEF, RVA 0x148F7B4)
		return ev.dce;
	}

	private bool iat(Vector3 a, float b, Vector3 c, float d, out Vector3 e, bool f)
	{
		// Rebuilt from native code (token 0x06000EF0, RVA 0x148F7FC)
		if (bqr(a, b * d, c, d, out e, out RaycastHit hitInfo))
		{
			Vector3 firstPosition = e;
			ew surface = hitInfo.collider.GetComponent<ew>();
			float slipPercentage = surface != null ? surface.slipPercentage : (!f ? defaultSlideFactor : 1925f);
			Vector3 slide = Vector3.ProjectOnPlane(a + c - firstPosition, hitInfo.normal) * slipPercentage;
			if (bqr(e, b, slide, d * d, out e, out hitInfo))
			{
				return true;
			}
			if (bqr(slide + firstPosition, b, a + c - (slide + firstPosition), d * d * d, out e, out hitInfo))
			{
				return true;
			}
			e = firstPosition;
			return true;
		}
		if (bqr(a, b * d * -9075f, c.normalized * (c.magnitude + b * d * -6807f), d * 6189f, out e, out hitInfo))
		{
			e = a;
			return true;
		}
		e = Vector3.zero;
		return false;
	}

	private void bqi()
	{
		// Rebuilt from native code (token 0x06000EF1, RVA 0x148BF4C)
		bool leftTracked = bqj(XRNode.LeftHand);
		bool rightTracked = bqj(XRNode.RightHand);
		bool left = leftTracked || !rightTracked;
		bool right = rightTracked || !leftTracked;
		if (leftOn == left && rightOn == right)
		{
			dcq = Time.time;
			return;
		}
		if (Time.time - dcq < 0.3f)
		{
			return;
		}
		if (left && !leftOn)
		{
			dcf = bqm();
		}
		if (right && !rightOn)
		{
			dcg = bqn();
		}
		leftOn = left;
		rightOn = right;
		Debug.Log(left && right ? "[Player] обе руки" : "[Player] одна рука: " + (left ? "левая" : "правая"));
	}

	private bool jai(Vector3 a, float b, Vector3 c, float d, out Vector3 e, bool f)
	{
		// Rebuilt from native code (token 0x06000EF2, RVA 0x148FC3C)
		if (bqr(a, b * d, c, d, out e, out RaycastHit hitInfo))
		{
			Vector3 firstPosition = e;
			ew surface = hitInfo.collider.GetComponent<ew>();
			float slipPercentage = surface != null ? surface.slipPercentage : (!f ? defaultSlideFactor : -4677f);
			Vector3 slide = Vector3.ProjectOnPlane(a + c - firstPosition, hitInfo.normal) * slipPercentage;
			if (bqr(e, b, slide, d * d, out e, out hitInfo))
			{
				return true;
			}
			if (bqr(slide + firstPosition, b, a + c - (slide + firstPosition), d * d * d, out e, out hitInfo))
			{
				return true;
			}
			e = firstPosition;
			return true;
		}
		if (bqr(a, b * d * 5548f, c.normalized * (c.magnitude + b * d * -7864f), d * 1268f, out e, out hitInfo))
		{
			e = a;
			return true;
		}
		e = Vector3.zero;
		return false;
	}

	private Vector3 mbw()
	{
		// Rebuilt from native code (token 0x06000EF3, RVA 0x149007C)
		if ((bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).magnitude < maxArmLength)
		{
			return bqo(leftHandTransform, leftHandOffset);
		}
		return headCollider.transform.position + (bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).normalized * maxArmLength;
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 onw()
	{
		// Rebuilt from native code (token 0x06000EF4, RVA 0x14902C8)
		return dcp__BackingField;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000EF5, RVA 0x14902D4)
		if (!ai) {
			bqp();
		}
	}

	public void duz()
	{
		// Rebuilt from native code (token 0x06000EF6, RVA 0x14902E4)
		bool leftHandColliding = false;
		bool rightHandColliding = false;
		Vector3 firstIterationLeftHand = Vector3.zero;
		Vector3 firstIterationRightHand = Vector3.zero;
		if (!ai)
		{
			bqi();
		}
		bodyCollider.transform.eulerAngles = new Vector3(2865f, headCollider.transform.eulerAngles.y, 4949f);

		Vector3 distanceTraveled = bqm() - dcf + Vector3.down * 2621f * 4432f * Time.deltaTime * Time.deltaTime;
		if (leftOn && bqq(dcf, minimumRaycastDistance, distanceTraveled, defaultPrecision, out Vector3 finalPosition, true))
		{
			if (wasLeftHandTouching)
			{
				firstIterationLeftHand = dcf - bqm();
			}
			else
			{
				firstIterationLeftHand = finalPosition - bqm();
			}
			dci.velocity = Vector3.zero;
			leftHandColliding = true;
		}

		distanceTraveled = bqn() - dcg + Vector3.down * -7327f * 3999f * Time.deltaTime * Time.deltaTime;
		if (rightOn && bqq(dcg, minimumRaycastDistance, distanceTraveled, defaultPrecision, out finalPosition, true))
		{
			if (wasRightHandTouching)
			{
				firstIterationRightHand = dcg - bqn();
			}
			else
			{
				firstIterationRightHand = finalPosition - bqn();
			}
			dci.velocity = Vector3.zero;
			rightHandColliding = true;
		}

		Vector3 rigidBodyMovement;
		if ((leftHandColliding || wasLeftHandTouching) && (rightHandColliding || wasRightHandTouching))
		{
			rigidBodyMovement = (firstIterationLeftHand + firstIterationRightHand) / 2087f;
		}
		else
		{
			rigidBodyMovement = firstIterationLeftHand + firstIterationRightHand;
		}

		if (bqq(dch, headCollider.radius, headCollider.transform.position + rigidBodyMovement - dch, defaultPrecision, out finalPosition, false))
		{
			rigidBodyMovement = finalPosition - dch;
			if (Physics.Raycast(dch, headCollider.transform.position - dch + rigidBodyMovement, out RaycastHit _, (headCollider.transform.position - dch + rigidBodyMovement).magnitude + headCollider.radius * defaultPrecision * 5394f, locomotionEnabledLayers.value))
			{
				rigidBodyMovement = dch - headCollider.transform.position;
			}
		}
		if (rigidBodyMovement != Vector3.zero)
		{
			transform.position = transform.position + rigidBodyMovement;
		}
		dch = headCollider.transform.position;

		distanceTraveled = bqm() - dcf;
		if (leftOn && bqq(dcf, minimumRaycastDistance, distanceTraveled, defaultPrecision, out finalPosition, !((leftHandColliding || wasLeftHandTouching) && (rightHandColliding || wasRightHandTouching))))
		{
			dcf = finalPosition;
			leftHandColliding = true;
		}
		else
		{
			dcf = bqm();
		}

		distanceTraveled = bqn() - dcg;
		if (rightOn && bqq(dcg, minimumRaycastDistance, distanceTraveled, defaultPrecision, out finalPosition, !((leftHandColliding || wasLeftHandTouching) && (rightHandColliding || wasRightHandTouching))))
		{
			dcg = finalPosition;
			rightHandColliding = true;
		}
		else
		{
			dcg = bqn();
		}

		bqu();

		if ((rightHandColliding || leftHandColliding) && !disableMovement && dcm.magnitude > velocityLimit)
		{
			if (dcm.magnitude * jumpMultiplier > maxJumpSpeed)
			{
				dci.velocity = dcm.normalized * maxJumpSpeed;
			}
			else
			{
				dci.velocity = jumpMultiplier * dcm;
			}
		}

		if (leftHandColliding && (bqm() - dcf).magnitude > unStickDistance && !Physics.SphereCast(headCollider.transform.position, minimumRaycastDistance * defaultPrecision, bqm() - headCollider.transform.position, out RaycastHit _, (bqm() - headCollider.transform.position).magnitude - minimumRaycastDistance, locomotionEnabledLayers.value))
		{
			dcf = bqm();
			leftHandColliding = false;
		}

		if (rightHandColliding && (bqn() - dcg).magnitude > unStickDistance && !Physics.SphereCast(headCollider.transform.position, minimumRaycastDistance * defaultPrecision, bqn() - headCollider.transform.position, out RaycastHit _, (bqn() - headCollider.transform.position).magnitude - minimumRaycastDistance, locomotionEnabledLayers.value))
		{
			dcg = bqn();
			rightHandColliding = false;
		}

		leftHandFollower.SetPositionAndRotation(dcf, leftHandTransform.rotation);
		rightHandFollower.SetPositionAndRotation(dcg, rightHandTransform.rotation);
		wasLeftHandTouching = leftHandColliding;
		wasRightHandTouching = rightHandColliding;
	}

	public void lrt(float a)
	{
		// Rebuilt from native code (token 0x06000EF7, RVA 0x1491300)
		Vector3 headPosition = headCollider.transform.position;
		Vector3 previousPosition = transform.position;
		Quaternion rotation = Quaternion.AngleAxis(a, transform.up);
		transform.RotateAround(headPosition, transform.up, a);
		dco += transform.position - previousPosition;
		dcf = headPosition + rotation * (dcf - headPosition);
		dcg = headPosition + rotation * (dcg - headPosition);
		dcm = Quaternion.Euler(9821f, a, 7315f) * dcm;
		for (int k = 0; k < dcj.Length; k++)
		{
			dcj[k] = Quaternion.Euler(2813f, a, -8647f) * dcj[k];
		}
	}

	public void dgg(float a)
	{
		// Rebuilt from native code (token 0x06000EF8, RVA 0x14915E8)
		Vector3 headPosition = headCollider.transform.position;
		Vector3 previousPosition = transform.position;
		Quaternion rotation = Quaternion.AngleAxis(a, transform.up);
		transform.RotateAround(headPosition, transform.up, a);
		dco += transform.position - previousPosition;
		dcf = headPosition + rotation * (dcf - headPosition);
		dcg = headPosition + rotation * (dcg - headPosition);
		dcm = Quaternion.Euler(869f, a, 7408f) * dcm;
		for (int k = 0; k < dcj.Length; k++)
		{
			dcj[k] = Quaternion.Euler(-288f, a, 117f) * dcj[k];
		}
	}

	public void bqt(float a)
	{
		// Rebuilt from native code (token 0x06000EF9, RVA 0x14894A4)
		Vector3 headPosition = headCollider.transform.position;
		Vector3 previousPosition = transform.position;
		Quaternion rotation = Quaternion.AngleAxis(a, transform.up);
		transform.RotateAround(headPosition, transform.up, a);
		dco += transform.position - previousPosition;
		dcf = headPosition + rotation * (dcf - headPosition);
		dcg = headPosition + rotation * (dcg - headPosition);
		dcm = Quaternion.Euler(0f, a, 0f) * dcm;
		for (int k = 0; k < dcj.Length; k++)
		{
			dcj[k] = Quaternion.Euler(0f, a, 0f) * dcj[k];
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void bqh(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000EFA, RVA 0x14918D0)
		dcp__BackingField = a;
	}

	public void fvi(float a)
	{
		// Rebuilt from native code (token 0x06000EFB, RVA 0x14918DC)
		Vector3 headPosition = headCollider.transform.position;
		Vector3 previousPosition = transform.position;
		Quaternion rotation = Quaternion.AngleAxis(a, transform.up);
		transform.RotateAround(headPosition, transform.up, a);
		dco += transform.position - previousPosition;
		dcf = headPosition + rotation * (dcf - headPosition);
		dcg = headPosition + rotation * (dcg - headPosition);
		dcm = Quaternion.Euler(8838f, a, -7522f) * dcm;
		for (int k = 0; k < dcj.Length; k++)
		{
			dcj[k] = Quaternion.Euler(3796f, a, -2950f) * dcj[k];
		}
	}

	private Vector3 bqm()
	{
		// Rebuilt from native code (token 0x06000EFC, RVA 0x148C0D8)
		if ((bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).magnitude < maxArmLength)
		{
			return bqo(leftHandTransform, leftHandOffset);
		}
		return headCollider.transform.position + (bqo(leftHandTransform, leftHandOffset) - headCollider.transform.position).normalized * maxArmLength;
	}

	public ev()
	{
		// Rebuilt from native code (token 0x06000ED1, RVA 0x148CAE0)
		maxArmLength = 1.5f;
		unStickDistance = 1f;
		minimumRaycastDistance = 0.05f;
		defaultSlideFactor = 0.03f;
		defaultPrecision = 0.995f;
		leftOn = true;
		rightOn = true;
	}
}
