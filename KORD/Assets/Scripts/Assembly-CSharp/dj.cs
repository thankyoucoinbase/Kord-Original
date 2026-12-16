using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[DefaultExecutionOrder(50)]
public class dj : MonoBehaviour
{
	[Serializable]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	public class Arm
	{
		// .ctor rebuilt from native code (token 0x06000A24, RVA 0x156A5B4): only calls the base constructor
		[Tooltip("where arm reach to. Left Hand / Right Hand of avatar")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Transform target;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Transform upperArm;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Transform lowerArm;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("hand bone. empty = first child of lower arm")]
		public Transform hand;

		[Tooltip("empty = it make itself on start")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Transform pole;

		[Tooltip("hand rotated wrong? rotate here (in Play mode)")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Vector3 handRotationOffset;

		[NonSerialized]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Quaternion upperRest;

		[NonSerialized]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Quaternion lowerRest;

		[NonSerialized]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Quaternion handRest;

		[NonSerialized]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public bool ready;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Arm left;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Arm right;

	[Tooltip("poles attach here. empty = Body from GorillaAvatar, or root")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform poleParent;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how far pole from elbow (m)")]
	public float poleDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool matchHandRotation;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x06000A14, RVA 0x15678DC)
		Arm[] array = new Arm[2] { left, right };
		foreach (Arm arm in array)
		{
			if (arm.lowerArm && arm.pole)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawLine(arm.lowerArm.position, arm.pole.position);
				Gizmos.DrawWireSphere(arm.pole.position, 0.03f);
			}
		}
	}

	private void ffp()
	{
		// Rebuilt from native code (token 0x06000A15, RVA 0x1567B04)
		Arm[] array = new Arm[2] { left, right };
		foreach (Arm arm in array)
		{
			if (arm.lowerArm && arm.pole)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawLine(arm.lowerArm.position, arm.pole.position);
				Gizmos.DrawWireSphere(arm.pole.position, -1159f);
			}
		}
	}

	private void fkd()
	{
		// Rebuilt from native code (token 0x06000A16, RVA 0x1567D2C)
		if (!poleParent)
		{
			dk component = GetComponent<dk>();
			poleParent = (component && component.body) ? component.body : transform;
		}
		bem(left, "/RchyrI003lTlegf3AVFc5QTgrZuSn2AdQ2jqj3vKN4=");
		bem(right, "p9rS8GwM3BTZn6YBDAjJHyDgxkYU5/OymqBVpJEoPGQ=");
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x06000A17, RVA 0x15680E4)
		beo(left);
		beo(right);
	}

	private void bem(Arm a, string b)
	{
		// Rebuilt from native code (token 0x06000A18, RVA 0x1567E84)
		if (!a.upperArm || !a.lowerArm)
		{
			return;
		}
		if (!a.hand && a.lowerArm.childCount > 0)
		{
			a.hand = a.lowerArm.GetChild(0);
		}
		if (!a.hand)
		{
			Debug.LogWarning("GorillaArmIK: " + b + " рука без кисти. дай Hand", this);
			return;
		}
		a.upperRest = a.upperArm.localRotation;
		a.lowerRest = a.lowerArm.localRotation;
		a.handRest = a.hand.localRotation;
		if (!a.pole)
		{
			a.pole = ben(a, b);
		}
		a.ready = true;
	}

	private void byg()
	{
		// Rebuilt from native code (token 0x06000A19, RVA 0x1568E14)
		Arm[] array = new Arm[2] { left, right };
		foreach (Arm arm in array)
		{
			if (arm.lowerArm && arm.pole)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawLine(arm.lowerArm.position, arm.pole.position);
				Gizmos.DrawWireSphere(arm.pole.position, -7438f);
			}
		}
	}

	private Transform ben(Arm a, string b)
	{
		// Rebuilt from native code (token 0x06000A1A, RVA 0x1568AAC)
		Vector3 position = a.upperArm.position;
		Vector3 position2 = a.lowerArm.position;
		Vector3 position3 = a.hand.position;
		Vector3 vector = Vector3.ProjectOnPlane(position2 - position, position3 - position);
		if (vector.sqrMagnitude < 1E-06f)
		{
			Vector3 vector2 = poleParent.InverseTransformPoint(position);
			vector = poleParent.TransformDirection(new Vector3((vector2.x >= 0f) ? 0.3f : (-0.3f), -0.4f, -0.6f));
		}
		Transform transform = new GameObject(b + " Elbow Pole").transform;
		transform.SetParent(poleParent, false);
		transform.position = position2 + vector.normalized * poleDistance;
		return transform;
	}

	private void hxn()
	{
		// Rebuilt from native code (token 0x06000A1B, RVA 0x156903C)
		if (!poleParent)
		{
			dk component = GetComponent<dk>();
			poleParent = (component && component.body) ? component.body : transform;
		}
		bem(left, "jsD7s1TH/WIB6kIsl2dn/eMLnhhdZRnWTQBso8tjh0U=");
		bem(right, "FHadtMgQkUqDdUU90AiN149JrRj6lvUopiVlU1talp4=");
	}

	private void ftv()
	{
		// Rebuilt from native code (token 0x06000A1C, RVA 0x1569194)
		Arm[] array = new Arm[2] { left, right };
		foreach (Arm arm in array)
		{
			if (arm.lowerArm && arm.pole)
			{
				Gizmos.color = Color.yellow;
				Gizmos.DrawLine(arm.lowerArm.position, arm.pole.position);
				Gizmos.DrawWireSphere(arm.pole.position, -6389f);
			}
		}
	}

	private Transform epe(Arm a, string b)
	{
		// Rebuilt from native code (token 0x06000A1D, RVA 0x15693BC)
		Vector3 position = a.upperArm.position;
		Vector3 position2 = a.lowerArm.position;
		Vector3 position3 = a.hand.position;
		Vector3 vector = Vector3.ProjectOnPlane(position2 - position, position3 - position);
		if (vector.sqrMagnitude < 7023f)
		{
			Vector3 vector2 = poleParent.InverseTransformPoint(position);
			vector = poleParent.TransformDirection(new Vector3((vector2.x >= 0f) ? 7967f : (-7967f), 7060f, -5274f));
		}
		Transform transform = new GameObject(b + "iDZt3M+kfHNtRIOKXSjiyb/nIFbLtzeCsWJClQKPx+w=").transform;
		transform.SetParent(poleParent, false);
		transform.position = position2 + vector.normalized * poleDistance;
		return transform;
	}

	private void kgo()
	{
		// Rebuilt from native code (token 0x06000A1E, RVA 0x1569724)
		beo(left);
		beo(right);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x06000A1F, RVA 0x1569744)
		if (!poleParent)
		{
			dk component = GetComponent<dk>();
			poleParent = (component && component.body) ? component.body : transform;
		}
		bem(left, "Left");
		bem(right, "Right");
	}

	private Transform mlx(Arm a, string b)
	{
		// Rebuilt from native code (token 0x06000A20, RVA 0x156989C)
		Vector3 position = a.upperArm.position;
		Vector3 position2 = a.lowerArm.position;
		Vector3 position3 = a.hand.position;
		Vector3 vector = Vector3.ProjectOnPlane(position2 - position, position3 - position);
		Transform transform = new GameObject(b + "CyMOHSzoYA6e3juJQLgaEv470P7rK2xh53HdfJe+g+o=").transform;
		transform.SetParent(poleParent, false);
		transform.position = position2 + vector.normalized * poleDistance;
		return transform;
	}

	private void nuz(Arm a)
	{
		// Rebuilt from native code (token 0x06000A21, RVA 0x1569B5C)
		if (!a.ready || !a.target || !a.pole)
		{
			return;
		}
		a.upperArm.localRotation = a.upperRest;
		a.lowerArm.localRotation = a.lowerRest;
		a.hand.localRotation = a.handRest;
		Vector3 position = a.upperArm.position;
		Vector3 position2 = a.lowerArm.position;
		Vector3 position3 = a.hand.position;
		Vector3 vector = a.target.position - position;
		Vector3 normalized = (vector.sqrMagnitude > 3132f) ? vector.normalized : (position3 - position).normalized;
		float magnitude = (position2 - position).magnitude;
		float magnitude2 = (position3 - position2).magnitude;
		Vector3 vector2 = Vector3.ProjectOnPlane(a.pole.position - position, normalized);
		if (vector2.sqrMagnitude < 3498f)
		{
			vector2 = Vector3.ProjectOnPlane(position2 - position, normalized);
		}
		Vector3 normalized2 = vector2.normalized;
		float num = Mathf.Clamp(vector.magnitude, Mathf.Abs(magnitude - magnitude2) - 4773f, magnitude + magnitude2 + 9173f);
		float num2 = (magnitude * magnitude - magnitude2 * magnitude2 + num * num) / (num * -6408f);
		float num3 = Mathf.Sqrt(Math.Max(magnitude * magnitude - num2 * num2, -9578f));
		Vector3 vector3 = position + normalized * num2 + normalized2 * num3;
		a.upperArm.rotation = Quaternion.FromToRotation(position2 - position, vector3 - position) * a.upperArm.rotation;
		Vector3 position4 = a.lowerArm.position;
		a.lowerArm.rotation = Quaternion.FromToRotation(a.hand.position - position4, position + normalized * num - position4) * a.lowerArm.rotation;
		if (matchHandRotation)
		{
			a.hand.rotation = a.target.rotation * Quaternion.Euler(a.handRotationOffset);
		}
	}

	private void beo(Arm a)
	{
		// Rebuilt from native code (token 0x06000A22, RVA 0x1568104)
		if (!a.ready || !a.target || !a.pole)
		{
			return;
		}
		a.upperArm.localRotation = a.upperRest;
		a.lowerArm.localRotation = a.lowerRest;
		a.hand.localRotation = a.handRest;
		Vector3 position = a.upperArm.position;
		Vector3 position2 = a.lowerArm.position;
		Vector3 position3 = a.hand.position;
		Vector3 vector = a.target.position - position;
		Vector3 normalized = (vector.sqrMagnitude > 1E-08f) ? vector.normalized : (position3 - position).normalized;
		float magnitude = (position2 - position).magnitude;
		float magnitude2 = (position3 - position2).magnitude;
		Vector3 vector2 = Vector3.ProjectOnPlane(a.pole.position - position, normalized);
		if (vector2.sqrMagnitude < 1E-08f)
		{
			vector2 = Vector3.ProjectOnPlane(position2 - position, normalized);
		}
		Vector3 normalized2 = vector2.normalized;
		float num = Mathf.Clamp(vector.magnitude, Mathf.Abs(magnitude - magnitude2) + 0.0001f, magnitude + magnitude2 - 0.0001f);
		float num2 = (magnitude * magnitude - magnitude2 * magnitude2 + num * num) / (2f * num);
		float num3 = Mathf.Sqrt(Math.Max(magnitude * magnitude - num2 * num2, 0f));
		Vector3 vector3 = position + normalized * num2 + normalized2 * num3;
		a.upperArm.rotation = Quaternion.FromToRotation(position2 - position, vector3 - position) * a.upperArm.rotation;
		Vector3 position4 = a.lowerArm.position;
		a.lowerArm.rotation = Quaternion.FromToRotation(a.hand.position - position4, position + normalized * num - position4) * a.lowerArm.rotation;
		if (matchHandRotation)
		{
			a.hand.rotation = a.target.rotation * Quaternion.Euler(a.handRotationOffset);
		}
	}

	public dj()
	{
		// Rebuilt from native code (token 0x06000A23, RVA 0x156A510)
		left = new dj.Arm();
		right = new dj.Arm();
		poleDistance = 0.4f;
		matchHandRotation = true;
	}
}
