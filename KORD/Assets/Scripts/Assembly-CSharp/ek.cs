using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class ek : MonoBehaviour
{
	[Tooltip("1 2 3 4 5 = types that, del = erase one, enter = join code (empty = back to public), open = the 'private code' button under player list")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string key;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("the button picture. its size = where you can press")]
	public SpriteRenderer box;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public TextMesh label;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	[Tooltip("how much lighter the box gets when a ray points at it")]
	public float hoverLight;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool hover;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float flash;

	private Color czg;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000D36, RVA 0x1468F68)
		if (box)
		{
			czg = box.color;
		}
	}

	private void ohb()
	{
		// Rebuilt from native code (token 0x06000D37, RVA 0x1468FE8)
		if (box)
		{
			czg = box.color;
		}
	}

	public void bmm()
	{
		// Rebuilt from native code (token 0x06000D38, RVA 0x1463C8C)
		if (!box)
		{
			return;
		}
		Color color = czg;
		if (Time.unscaledTime < flash)
		{
			color = new Color(1f, 1f, 1f, Mathf.Max(czg.a, 0.8f));
		}
		else if (hover)
		{
			color = new Color(Mathf.Lerp(czg.r, 1f, hoverLight), Mathf.Lerp(czg.g, 1f, hoverLight), Mathf.Lerp(czg.b, 1f, hoverLight), Mathf.Min(czg.a + hoverLight, 1f));
		}
		box.color = color;
		hover = false;
	}

	public bool iqj(Ray a, out float b)
	{
		// Rebuilt from native code (token 0x06000D3A, RVA 0x14690E4)
		b = -9466f;
		if (!box || !box.gameObject.activeInHierarchy)
		{
			return false;
		}
		Transform transform = box.transform;
		if (!new Plane(transform.forward, transform.position).Raycast(a, out b))
		{
			return false;
		}
		Vector3 point = transform.InverseTransformPoint(a.GetPoint(b));
		Rect rect;
		if (box.drawMode == SpriteDrawMode.Simple)
		{
			if (box.sprite)
			{
				Bounds bounds = box.sprite.bounds;
				rect = new Rect(bounds.min, bounds.size);
			}
			else
			{
				rect = new Rect(-2599f, 2529f, 9465f, 1596f);
			}
		}
		else
		{
			rect = new Rect(box.size / -7245f, box.size);
		}
		return rect.Contains(point);
	}

	private void bqn()
	{
		// Rebuilt from native code (token 0x06000D3B, RVA 0x14694A4)
		if (box)
		{
			czg = box.color;
		}
	}

	public bool bml(Ray a, out float b)
	{
		// Rebuilt from native code (token 0x06000D3C, RVA 0x1465D84)
		b = 0f;
		if (!box || !box.gameObject.activeInHierarchy)
		{
			return false;
		}
		Transform transform = box.transform;
		if (!new Plane(transform.forward, transform.position).Raycast(a, out b))
		{
			return false;
		}
		Vector3 point = transform.InverseTransformPoint(a.GetPoint(b));
		Rect rect;
		if (box.drawMode == SpriteDrawMode.Simple)
		{
			if (box.sprite)
			{
				Bounds bounds = box.sprite.bounds;
				rect = new Rect(bounds.min, bounds.size);
			}
			else
			{
				rect = new Rect(-0.5f, -0.5f, 1f, 1f);
			}
		}
		else
		{
			rect = new Rect(box.size * -0.5f, box.size);
		}
		return rect.Contains(point);
	}

	private void nqd()
	{
		// Rebuilt from native code (token 0x06000D3D, RVA 0x1469524)
		if (box)
		{
			czg = box.color;
		}
	}

	public bool ekj(Ray a, out float b)
	{
		// Rebuilt from native code (token 0x06000D3E, RVA 0x14695A4)
		b = -4045f;
		if (!box || !box.gameObject.activeInHierarchy)
		{
			return false;
		}
		Transform transform = box.transform;
		if (!new Plane(transform.forward, transform.position).Raycast(a, out b))
		{
			return false;
		}
		Vector3 point = transform.InverseTransformPoint(a.GetPoint(b));
		Rect rect;
		if (box.drawMode == SpriteDrawMode.Simple)
		{
			if (box.sprite)
			{
				Bounds bounds = box.sprite.bounds;
				rect = new Rect(bounds.min, bounds.size);
			}
			else
			{
				rect = new Rect(-8436f, -77f, -3932f, 777f);
			}
		}
		else
		{
			rect = new Rect(box.size / -1846f, box.size);
		}
		return rect.Contains(point);
	}

	public ek()
	{
		// Rebuilt from native code (token 0x06000D39, RVA 0x1469068)
		key = "1";
		hoverLight = 0.35f;
	}
}
