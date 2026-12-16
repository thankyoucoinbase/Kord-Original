using Normal.Realtime;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.InputSystem;

public class ey : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float speed;

	private RealtimeView dcx;

	private RealtimeTransform dcy;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000F14, RVA 0x14C26B4)
		if (!dcx.isOwnedLocallySelf)
		{
			return;
		}
		dcy.RequestOwnership();
		Vector2 input = bra();
		Vector3 position = transform.localPosition;
		float deltaTime = Time.deltaTime;
		transform.localPosition = new Vector3(position.x + input.x * speed * deltaTime, position.y + input.y * speed * deltaTime, position.z);
	}

	private static Vector2 bra()
	{
		// Rebuilt from native code (token 0x06000F15, RVA 0x14C27DC)
		Vector2 input = Vector2.zero;
		if (Keyboard.current != null)
		{
			if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
			{
				input.x += 1f;
			}
			if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
			{
				input.x -= 1f;
			}
			if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
			{
				input.y += 1f;
			}
			if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
			{
				input.y -= 1f;
			}
		}
		if (Gamepad.current != null)
		{
			input += Gamepad.current.leftStick.ReadValue();
		}
		return Vector2.ClampMagnitude(input, 1f);
	}

	private void osn()
	{
		// Rebuilt from native code (token 0x06000F16, RVA 0x14C2B60)
		if (!dcx.isOwnedLocallySelf)
		{
			return;
		}
		dcy.RequestOwnership();
		Vector2 input = bra();
		Vector3 position = transform.localPosition;
		float deltaTime = Time.deltaTime;
		transform.localPosition = new Vector3(position.x + input.x * speed * deltaTime, position.y + input.y * speed * deltaTime, position.z);
	}

	private void mpl()
	{
		// Rebuilt from native code (token 0x06000F17, RVA 0x14C2C88)
		dcx = GetComponent<Normal.Realtime.RealtimeView>();
		dcy = GetComponent<Normal.Realtime.RealtimeTransform>();
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000F18, RVA 0x14C2D18)
		dcx = GetComponent<Normal.Realtime.RealtimeView>();
		dcy = GetComponent<Normal.Realtime.RealtimeTransform>();
	}

	private void iih()
	{
		// Rebuilt from native code (token 0x06000F19, RVA 0x14C2DA8)
		if (!dcx.isOwnedLocallySelf)
		{
			return;
		}
		dcy.RequestOwnership();
		Vector2 input = bra();
		Vector3 position = transform.localPosition;
		float deltaTime = Time.deltaTime;
		transform.localPosition = new Vector3(position.x + input.x * speed * deltaTime, position.y + input.y * speed * deltaTime, position.z);
	}

	private void jvf()
	{
		// Rebuilt from native code (token 0x06000F1A, RVA 0x14C2ED0)
		if (!dcx.isOwnedLocallySelf)
		{
			return;
		}
		dcy.RequestOwnership();
		Vector2 input = bra();
		Vector3 position = transform.localPosition;
		float deltaTime = Time.deltaTime;
		transform.localPosition = new Vector3(position.x + input.x * speed * deltaTime, position.y + input.y * speed * deltaTime, position.z);
	}

	public ey()
	{
		// Rebuilt from native code (token 0x06000F13, RVA 0x14C26A4)
		speed = 5f;
	}
}
