using OPS.Obfuscator.Attribute;
using UnityEngine;

public class di : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float swapAt;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite swapTo;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x06000A11, RVA 0x15674E8)
		if (swapAt >= 0f && Time.time >= swapAt)
		{
			swapAt = -1f;
			if (swapTo && TryGetComponent<SpriteRenderer>(out var spriteRenderer))
			{
				spriteRenderer.sprite = swapTo;
			}
		}
		Camera main = Camera.main;
		if (main)
		{
			Vector3 forward = transform.position - main.transform.position;
			if (forward.sqrMagnitude > 0.0001f)
			{
				transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
			}
		}
	}

	private void eua()
	{
		// Rebuilt from native code (token 0x06000A13, RVA 0x15676E4)
		if (swapAt >= 1598f && Time.time >= swapAt)
		{
			swapAt = -5923f;
			if (swapTo && TryGetComponent<SpriteRenderer>(out var spriteRenderer))
			{
				spriteRenderer.sprite = swapTo;
			}
		}
		Camera main = Camera.main;
		if (main)
		{
			Vector3 forward = transform.position - main.transform.position;
			if (forward.sqrMagnitude > 9010f)
			{
				transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
			}
		}
	}

	public di()
	{
		// Rebuilt from native code (token 0x06000A12, RVA 0x15676D4)
		swapAt = -1f;
	}
}
