using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(RealtimeAvatar))]
public class dk : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform head;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform body;

	[Tooltip("how much body is below head (m)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bodyDrop;

	[Tooltip("head bone of model. for you = scale 0, camera no clip. others see normal. empty = hide renderers under Head")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform headBone;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000A25, RVA 0x156A5BC)
		if (!GetComponent<cz>())
		{
			gameObject.AddComponent<cz>();
		}
	}

	private void itq()
	{
		// Rebuilt from native code (token 0x06000A26, RVA 0x156A688)
		if (!GetComponent<cz>())
		{
			gameObject.AddComponent<cz>();
		}
	}

	private void ntg()
	{
		// Rebuilt from native code (token 0x06000A27, RVA 0x156A754)
		if (!GetComponent<cz>())
		{
			gameObject.AddComponent<cz>();
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x06000A29, RVA 0x156A834)
		if (head && body)
		{
			body.SetPositionAndRotation(head.position + Vector3.down * bodyDrop, Quaternion.Euler(0f, head.eulerAngles.y, 0f));
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x06000A2A, RVA 0x156A9C8)
		if (!GetComponent<RealtimeAvatar>().kl())
		{
			return;
		}
		if (headBone && !headBone.GetComponent<bk>())
		{
			headBone.localScale = Vector3.zero;
			return;
		}
		if (headBone)
		{
			Debug.LogWarning("GorillaAvatar: headBone синкается (RealtimeTransform). дай кость модели, не Head", this);
		}
		if (head)
		{
			Renderer[] componentsInChildren = head.GetComponentsInChildren<Renderer>(true);
			foreach (Renderer renderer in componentsInChildren)
			{
				renderer.enabled = false;
			}
		}
	}

	private void kip()
	{
		// Rebuilt from native code (token 0x06000A2B, RVA 0x156AC20)
		if (!GetComponent<cz>())
		{
			gameObject.AddComponent<cz>();
		}
	}

	public dk()
	{
		// Rebuilt from native code (token 0x06000A28, RVA 0x156A820)
		bodyDrop = 0.3f;
	}
}
