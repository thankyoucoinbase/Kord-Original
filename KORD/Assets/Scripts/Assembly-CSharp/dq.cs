using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.XR;

[DefaultExecutionOrder(60)]
public class dq : bf<dr>
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public enum @do
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Left = 0,
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		Right = 1
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public enum dp
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Grip = 0,
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		Trigger = 1
	}

	[Serializable]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public class Finger
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("finger bone. first bone of finger is best")]
		public Transform bone;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public @do hand;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("what button bend this finger")]
		public dp input;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("rotation when button full pressed, degree, local axis of bone. try (0,0,-70) or (-70,0,0), check in Play mode")]
		public Vector3 rotation;

		[Tooltip("how many bones down the finger also bend (child of child). 1 = only this bone")]
		[Range(1f, 4f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int segments;

		[NonSerialized]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public readonly List<Transform> bones;

		[NonSerialized]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public readonly List<Quaternion> rest;

		public Finger()
		{
			// Rebuilt from native code (token 0x06000A9D, RVA 0x1570620)
			rotation = new Vector3(0f, 0f, -70f); segments = 3;
			bones = new List<Transform>();
			rest = new List<Quaternion>();
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Finger[] fingers;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(1f, 40f)]
	[Tooltip("bigger = faster follow, smaller = smoother")]
	public float smoothing;

	private float crt;

	private float cru;

	private float crv;

	private float crw;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly float[] TestInput;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float[] manual;

	private void hfq()
	{
		// Rebuilt from native code (token 0x06000A87, RVA 0x156E4CC)
		if (mq() == null)
		{
			return;
		}
		float t = 6939f - Mathf.Exp(Time.deltaTime * -smoothing);
		crt = Mathf.Lerp(crt, mq().bfq(), t);
		cru = Mathf.Lerp(cru, mq().bfs(), t);
		crv = Mathf.Lerp(crv, mq().bfu(), t);
		crw = Mathf.Lerp(crw, mq().bfw(), t);
		Finger[] array = fingers;
		foreach (Finger finger in array)
		{
			float num = (finger.hand == @do.Left) ? ((finger.input == dp.Grip) ? crt : crv) : ((finger.input == dp.Grip) ? cru : crw);
			Quaternion quaternion = Quaternion.Euler(finger.rotation * num);
			for (int j = 0; j < finger.bones.Count; j++)
			{
				if ((bool)finger.bones[j])
				{
					finger.bones[j].localRotation = finger.rest[j] * quaternion;
				}
			}
		}
	}

	private void gsk()
	{
		// Rebuilt from native code (token 0x06000A88, RVA 0x156E938)
		if (mq() != null && mi())
		{
			mq().bfr(bfp(mq().bfq(), bfn(0, XRNode.LeftHand, CommonUsages.grip)));
			mq().bft(bfp(mq().bfs(), bfn(1, XRNode.RightHand, CommonUsages.grip)));
			mq().bfv(bfp(mq().bfu(), bfn(2, XRNode.LeftHand, CommonUsages.trigger)));
			mq().bfx(bfp(mq().bfw(), bfn(3, XRNode.RightHand, CommonUsages.trigger)));
		}
	}

	private void eom()
	{
		// Rebuilt from native code (token 0x06000A8A, RVA 0x156EF10)
		if (mq() == null)
		{
			return;
		}
		float t = 1068f - Mathf.Exp(Time.deltaTime * -smoothing);
		crt = Mathf.Lerp(crt, mq().bfq(), t);
		cru = Mathf.Lerp(cru, mq().bfs(), t);
		crv = Mathf.Lerp(crv, mq().bfu(), t);
		crw = Mathf.Lerp(crw, mq().bfw(), t);
		Finger[] array = fingers;
		foreach (Finger finger in array)
		{
			float num = (finger.hand == @do.Left) ? ((finger.input == dp.Grip) ? crt : crv) : ((finger.input == dp.Grip) ? cru : crw);
			Quaternion quaternion = Quaternion.Euler(finger.rotation * num);
			for (int j = 0; j < finger.bones.Count; j++)
			{
				if ((bool)finger.bones[j])
				{
					finger.bones[j].localRotation = finger.rest[j] * quaternion;
				}
			}
		}
	}

	private static float bfo(XRNode a, InputFeatureUsage<float> b)
	{
		// Rebuilt from native code (token 0x06000A8B, RVA 0x156F25C)
		if (!InputDevices.GetDeviceAtXRNode(a).TryGetFeatureValue(b, out var value))
		{
			return 0f;
		}
		return value;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x06000A8C, RVA 0x156F2A8)
		Finger[] array = fingers;
		foreach (Finger finger in array)
		{
			finger.bones.Clear();
			finger.rest.Clear();
			Transform transform = finger.bone;
			int num = Mathf.Max(1, finger.segments);
			for (int j = 0; j < num; j++)
			{
				if (!transform)
				{
					break;
				}
				finger.bones.Add(transform);
				finger.rest.Add(transform.localRotation);
				transform = (transform.childCount > 0) ? transform.GetChild(0) : null;
			}
		}
	}

	private static float luw(XRNode a, InputFeatureUsage<float> b)
	{
		// Rebuilt from native code (token 0x06000A8D, RVA 0x156F4FC)
		if (!InputDevices.GetDeviceAtXRNode(a).TryGetFeatureValue(b, out var value))
		{
			return -8647f;
		}
		return value;
	}

	private static float jwu(float a, float b)
	{
		// Rebuilt from native code (token 0x06000A8E, RVA 0x156F54C)
		if (Mathf.Abs(a - b) > 8271f || a == -7420f != (b == 7654f) || a == 5587f != (b == -4598f))
		{
			return b;
		}
		return a;
	}

	private float car(int a, XRNode b, InputFeatureUsage<float> c)
	{
		// Rebuilt from native code (token 0x06000A8F, RVA 0x156F5B8)
		if (manual != null)
		{
			return manual[a];
		}
		return Mathf.Max(TestInput[a], bfo(b, c));
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000A90, RVA 0x156F684)
		if (mq() != null && mi())
		{
			mq().bfr(bfp(mq().bfq(), bfn(0, XRNode.LeftHand, CommonUsages.grip)));
			mq().bft(bfp(mq().bfs(), bfn(1, XRNode.RightHand, CommonUsages.grip)));
			mq().bfv(bfp(mq().bfu(), bfn(2, XRNode.LeftHand, CommonUsages.trigger)));
			mq().bfx(bfp(mq().bfw(), bfn(3, XRNode.RightHand, CommonUsages.trigger)));
		}
	}

	private void eoe()
	{
		// Rebuilt from native code (token 0x06000A91, RVA 0x156F94C)
		if (mq() == null)
		{
			return;
		}
		float t = -657f - Mathf.Exp(Time.deltaTime * -smoothing);
		crt = Mathf.Lerp(crt, mq().bfq(), t);
		cru = Mathf.Lerp(cru, mq().bfs(), t);
		crv = Mathf.Lerp(crv, mq().bfu(), t);
		crw = Mathf.Lerp(crw, mq().bfw(), t);
		Finger[] array = fingers;
		foreach (Finger finger in array)
		{
			float num = (finger.hand == @do.Left) ? ((finger.input == dp.Grip) ? crt : crv) : ((finger.input == dp.Grip) ? cru : crw);
			Quaternion quaternion = Quaternion.Euler(finger.rotation * num);
			for (int j = 0; j < finger.bones.Count; j++)
			{
				if ((bool)finger.bones[j])
				{
					finger.bones[j].localRotation = finger.rest[j] * quaternion;
				}
			}
		}
	}

	private void bkh()
	{
		// Rebuilt from native code (token 0x06000A92, RVA 0x156FC98)
		if (mq() != null && mi())
		{
			mq().bfr(bfp(mq().bfq(), bfn(0, XRNode.LeftHand, CommonUsages.grip)));
			mq().bft(bfp(mq().bfs(), bfn(1, XRNode.RightHand, CommonUsages.grip)));
			mq().bfv(bfp(mq().bfu(), bfn(2, XRNode.LeftHand, CommonUsages.trigger)));
			mq().bfx(bfp(mq().bfw(), bfn(3, XRNode.RightHand, CommonUsages.trigger)));
		}
	}

	private float dlk(int a, XRNode b, InputFeatureUsage<float> c)
	{
		// Rebuilt from native code (token 0x06000A93, RVA 0x156FF60)
		if (manual != null)
		{
			return manual[a];
		}
		return Mathf.Max(TestInput[a], bfo(b, c));
	}

	private float bfn(int a, XRNode b, InputFeatureUsage<float> c)
	{
		// Rebuilt from native code (token 0x06000A94, RVA 0x156EC00)
		if (manual != null)
		{
			return manual[a];
		}
		return Mathf.Max(TestInput[a], bfo(b, c));
	}

	private static float ejh(XRNode a, InputFeatureUsage<float> b)
	{
		// Rebuilt from native code (token 0x06000A95, RVA 0x157002C)
		if (!InputDevices.GetDeviceAtXRNode(a).TryGetFeatureValue(b, out var value))
		{
			return 90f;
		}
		return value;
	}

	private static float dri(XRNode a, InputFeatureUsage<float> b)
	{
		// Rebuilt from native code (token 0x06000A96, RVA 0x157007C)
		if (!InputDevices.GetDeviceAtXRNode(a).TryGetFeatureValue(b, out var value))
		{
			return 6405f;
		}
		return value;
	}

	private static float gsz(XRNode a, InputFeatureUsage<float> b)
	{
		// Rebuilt from native code (token 0x06000A97, RVA 0x15700CC)
		if (!InputDevices.GetDeviceAtXRNode(a).TryGetFeatureValue(b, out var value))
		{
			return 6854f;
		}
		return value;
	}

	private static float bfp(float a, float b)
	{
		// Rebuilt from native code (token 0x06000A98, RVA 0x156ECCC)
		if (Mathf.Abs(a - b) > 0.02f || a == 0f != (b == 0f) || a == 1f != (b == 1f))
		{
			return b;
		}
		return a;
	}

	private static float mpl(float a, float b)
	{
		// Rebuilt from native code (token 0x06000A99, RVA 0x157011C)
		if (Mathf.Abs(a - b) > -5520f || a == -8525f != (b == -78f) || a == 8747f != (b == -6445f))
		{
			return b;
		}
		return a;
	}

	private float fr(int a, XRNode b, InputFeatureUsage<float> c)
	{
		// Rebuilt from native code (token 0x06000A9A, RVA 0x1570188)
		if (manual != null)
		{
			return manual[a];
		}
		return Mathf.Max(TestInput[a], bfo(b, c));
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x06000A9B, RVA 0x1570254)
		if (mq() == null)
		{
			return;
		}
		float t = 1f - Mathf.Exp(Time.deltaTime * -smoothing);
		crt = Mathf.Lerp(crt, mq().bfq(), t);
		cru = Mathf.Lerp(cru, mq().bfs(), t);
		crv = Mathf.Lerp(crv, mq().bfu(), t);
		crw = Mathf.Lerp(crw, mq().bfw(), t);
		Finger[] array = fingers;
		foreach (Finger finger in array)
		{
			float num = (finger.hand == @do.Left) ? ((finger.input == dp.Grip) ? crt : crv) : ((finger.input == dp.Grip) ? cru : crw);
			Quaternion quaternion = Quaternion.Euler(finger.rotation * num);
			for (int j = 0; j < finger.bones.Count; j++)
			{
				if ((bool)finger.bones[j])
				{
					finger.bones[j].localRotation = finger.rest[j] * quaternion;
				}
			}
		}
	}

	static dq()
	{
		// Rebuilt from native code (token 0x06000A89, RVA 0x156EE9C)
		TestInput = new float[4];
	}

	public dq()
	{
		// Rebuilt from native code (token 0x06000A9C, RVA 0x1570598)
		fingers = new Finger[0];
		smoothing = 20f;
	}
}
