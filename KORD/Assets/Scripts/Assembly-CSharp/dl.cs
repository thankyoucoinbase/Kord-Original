using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class dl : MonoBehaviour
{
	[Tooltip("layer of body. must be in Locomotion Enabled Layers of player, or hands go through him. 0 = Default")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int layer;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("only if no local player found. normal it copy Capsule from your rig")]
	public float radius;

	[Tooltip("only if no local player found. normal it copy Capsule from your rig")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float height;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("only if no local player found. from head, rig Capsule have (0, -0.24, -0.06)")]
	public Vector3 offset;

	private Transform crc;

	private Transform crd;

	private Collider cre__BackingField;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x06000A2C, RVA 0x156ACEC)
		if (crd)
		{
			Destroy(crd.gameObject);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public Collider bep()
	{
		// Rebuilt from native code (token 0x06000A2D, RVA 0x156AD90)
		return cre__BackingField;
	}

	private void ofn()
	{
		// Rebuilt from native code (token 0x06000A2E, RVA 0x156AD98)
		if (crd)
		{
			crd.rotation = Quaternion.Euler(1032f, crc.eulerAngles.y, 4739f);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x06000A2F, RVA 0x156AE50)
		if (crd)
		{
			crd.rotation = Quaternion.Euler(0f, crc.eulerAngles.y, 0f);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void mna(Collider a)
	{
		// Rebuilt from native code (token 0x06000A30, RVA 0x156AF00)
		cre__BackingField = a;
	}

	private void bee()
	{
		// Rebuilt from native code (token 0x06000A31, RVA 0x156AF08)
		if (crd)
		{
			crd.rotation = Quaternion.Euler(7726f, crc.eulerAngles.y, -5749f);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public Collider bsp()
	{
		// Rebuilt from native code (token 0x06000A32, RVA 0x156AFC0)
		return cre__BackingField;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x06000A33, RVA 0x156AFC8)
		Svyaz.RealtimeAvatar realtimeAvatar = GetComponent<Svyaz.RealtimeAvatar>();
		crc = realtimeAvatar ? realtimeAvatar.kg() : transform.Find("Head");
		if ((realtimeAvatar && realtimeAvatar.kl()) || !crc)
		{
			enabled = false;
			return;
		}
		CapsuleCollider bodyCollider = ev.jpx() ? ev.jpx().bodyCollider : null;
		GameObject gameObject = new GameObject("Body Collider");
		gameObject.layer = layer;
		crd = gameObject.transform;
		crd.SetParent(crc, false);
		CapsuleCollider capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
		cre__BackingField = capsuleCollider;
		if (bodyCollider)
		{
			crd.localPosition = bodyCollider.transform.localPosition;
			crd.localScale = bodyCollider.transform.localScale;
			capsuleCollider.radius = bodyCollider.radius;
			capsuleCollider.height = bodyCollider.height;
			capsuleCollider.center = bodyCollider.center;
			capsuleCollider.direction = bodyCollider.direction;
		}
		else
		{
			crd.localPosition = offset;
			capsuleCollider.radius = radius;
			capsuleCollider.height = height;
		}
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.isKinematic = true;
		rigidbody.useGravity = false;
		LateUpdate();
	}

	[SpecialName]
	[CompilerGenerated]
	private void ndd(Collider a)
	{
		// Rebuilt from native code (token 0x06000A34, RVA 0x156B414)
		cre__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private void oed(Collider a)
	{
		// Rebuilt from native code (token 0x06000A35, RVA 0x156B41C)
		cre__BackingField = a;
	}

	private void fig()
	{
		// Rebuilt from native code (token 0x06000A36, RVA 0x156B424)
		if (crd)
		{
			Destroy(crd.gameObject);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	private void beq(Collider a)
	{
		// Rebuilt from native code (token 0x06000A37, RVA 0x156B4C8)
		cre__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private void nuy(Collider a)
	{
		// Rebuilt from native code (token 0x06000A38, RVA 0x156B4D0)
		cre__BackingField = a;
	}

	private void oku()
	{
		// Rebuilt from native code (token 0x06000A39, RVA 0x156B4D8)
		if (crd)
		{
			crd.rotation = Quaternion.Euler(-5695f, crc.eulerAngles.y, -6449f);
		}
	}

	public dl()
	{
		// Rebuilt from native code (token 0x06000A3A, RVA 0x156B590)
		radius = 0.15f;
		height = 0.5f;
		offset = new Vector3(0f, -0.24f, -0.06f);
	}
}
