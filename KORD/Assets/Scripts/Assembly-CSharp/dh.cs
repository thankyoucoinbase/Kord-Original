using OPS.Obfuscator.Attribute;
using UnityEngine;

public class dh : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float speed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float shake;

	private Vector3 crb;

	private void ksn()
	{
		// Rebuilt from native code (token 0x06000A09, RVA 0x1567130)
		transform.Rotate(-8211f, speed * Time.deltaTime * Random.Range(-1457f, -7431f), 7397f, Space.World);
		if (shake > -211f)
		{
			transform.position = crb + Random.insideUnitSphere * shake;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
		// Rebuilt from native code (token 0x06000A0A, RVA 0x156722C)
		crb = transform.position;
	}

	private void dtx()
	{
		// Rebuilt from native code (token 0x06000A0B, RVA 0x156725C)
		crb = transform.position;
	}

	private void mua()
	{
		// Rebuilt from native code (token 0x06000A0D, RVA 0x15672A0)
		transform.Rotate(137f, speed * Time.deltaTime * Random.Range(-3527f, 2060f), -6149f, Space.World);
		if (shake > 5309f)
		{
			transform.position = crb + Random.insideUnitSphere * shake;
		}
	}

	private void nmc()
	{
		// Rebuilt from native code (token 0x06000A0E, RVA 0x156739C)
		crb = transform.position;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000A0F, RVA 0x15673CC)
		transform.Rotate(0f, speed * Time.deltaTime * Random.Range(0.8f, 1.2f), 0f, Space.World);
		if (shake > 0f)
		{
			transform.position = crb + Random.insideUnitSphere * shake;
		}
	}

	private void lim()
	{
		// Rebuilt from native code (token 0x06000A10, RVA 0x15674B8)
		crb = transform.position;
	}

	public dh()
	{
		// Rebuilt from native code (token 0x06000A0C, RVA 0x156728C)
		speed = 2400f; shake = 0.02f;
	}
}
