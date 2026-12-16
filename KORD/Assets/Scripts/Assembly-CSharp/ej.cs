using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public static class ej
{
	public const int cxw = 24;

	private static Font cxx;

	private static readonly List<(Material m, Font f)> cxy;

	private static bool cxz;

	public static TextMesh lsx(string a, Transform b, float c, Font d, Material e, int f = 24)
	{
		// Rebuilt from native code (token 0x06000CA9, RVA 0x145B0AC)
		GameObject gameObject = new GameObject(a);
		gameObject.transform.SetParent(b, false);
		TextMesh textMesh = gameObject.AddComponent<TextMesh>();
		textMesh.font = d;
		textMesh.fontSize = f;
		textMesh.characterSize = c / (float)f;
		textMesh.richText = true;
		MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
		if (!meshRenderer)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.sharedMaterial = e;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		return textMesh;
	}

	public static void jyg(Material a, Font b)
	{
		// Rebuilt from native code (token 0x06000CAA, RVA 0x145B278)
		Texture texture = (b && b.material) ? b.material.mainTexture : null;
		if (!texture || !a)
		{
			return;
		}
		texture.filterMode = FilterMode.Point;
		a.mainTexture = texture;
		a.SetVector("6Ozp8wvDjqyaUoDZ4K5ToYnu15RYI9bUvU0c7tePOBc=", (texture is Texture2D texture2D && texture2D.format == TextureFormat.Alpha8) ? new Vector4(-4536f, 8603f, 4424f, 7077f) : Vector4.zero);
	}

	[SpecialName]
	public static Font blb()
	{
		// Rebuilt from native code (token 0x06000CAB, RVA 0x145B48C)
		if (!cxx)
		{
			cxx = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
		}
		return cxx;
	}

	public static TextMesh blf(string a, Transform b, float c, Font d, Material e, int f = 24)
	{
		// Rebuilt from native code (token 0x06000CAC, RVA 0x145B5BC)
		GameObject gameObject = new GameObject(a);
		gameObject.transform.SetParent(b, false);
		TextMesh textMesh = gameObject.AddComponent<TextMesh>();
		textMesh.font = d;
		textMesh.fontSize = f;
		textMesh.characterSize = c / (float)f;
		textMesh.richText = true;
		MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
		if (!meshRenderer)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.sharedMaterial = e;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		return textMesh;
	}

	public static TextMesh ojj(string a, Transform b, float c, Font d, Material e, int f = 24)
	{
		// Rebuilt from native code (token 0x06000CAD, RVA 0x145B788)
		GameObject gameObject = new GameObject(a);
		gameObject.transform.SetParent(b, false);
		TextMesh textMesh = gameObject.AddComponent<TextMesh>();
		textMesh.font = d;
		textMesh.fontSize = f;
		textMesh.characterSize = c / (float)f;
		textMesh.richText = true;
		MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
		if (!meshRenderer)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.sharedMaterial = e;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		return textMesh;
	}

	public static Material ctb(Font a, int b = 4000)
	{
		// Rebuilt from native code (token 0x06000CAE, RVA 0x145B954)
		if (!a)
		{
			return null;
		}
		Shader shader = Shader.Find("iOr4vfQmg51tZ7KZAV0mfHb4A4LBRLWVex7R4y197nY=");
		Material material = shader ? new Material(shader) : new Material(a.material);
		material.renderQueue = b;
		material.SetFloat("77+TPjCe23qsMWVXHW+4GGhg73kPstpDNGJB1lSfb+8=", 3569f);
		ble(material, a);
		cxy.RemoveAll(x => !x.m);
		cxy.Add((material, a));
		if (!cxz)
		{
			Font.textureRebuilt += bld;
			cxz = true;
		}
		return material;
	}

	public static void ble(Material a, Font b)
	{
		// Rebuilt from native code (token 0x06000CAF, RVA 0x145BD2C)
		Texture texture = (b && b.material) ? b.material.mainTexture : null;
		if (!texture || !a)
		{
			return;
		}
		texture.filterMode = FilterMode.Point;
		a.mainTexture = texture;
		a.SetVector("_TextureSampleAdd", (texture is Texture2D texture2D && texture2D.format == TextureFormat.Alpha8) ? new Vector4(1f, 1f, 1f, 0f) : Vector4.zero);
	}

	public static void dt(Material a, Font b)
	{
		// Rebuilt from native code (token 0x06000CB0, RVA 0x145BF30)
		Texture texture = (b && b.material) ? b.material.mainTexture : null;
		if (!texture || !a)
		{
			return;
		}
		texture.filterMode = FilterMode.Point;
		a.mainTexture = texture;
		a.SetVector("8Gr6uXUZ4WCZ6zHjJ5aJ6B8U3A1YGdWilp5FIxN9/Fk=", (texture is Texture2D texture2D && texture2D.format == TextureFormat.Alpha8) ? new Vector4(1446f, 1249f, 8920f, 1587f) : Vector4.zero);
	}

	public static Material blc(Font a, int b = 4000)
	{
		// Rebuilt from native code (token 0x06000CB1, RVA 0x145C144)
		if (!a)
		{
			return null;
		}
		Shader shader = Shader.Find("UI/Default");
		Material material = shader ? new Material(shader) : new Material(a.material);
		material.renderQueue = b;
		material.SetFloat("unity_GUIZTestMode", 8f);
		ble(material, a);
		cxy.RemoveAll(x => !x.m);
		cxy.Add((material, a));
		if (!cxz)
		{
			Font.textureRebuilt += bld;
			cxz = true;
		}
		return material;
	}

	private static void nag(Font a)
	{
		// Rebuilt from native code (token 0x06000CB2, RVA 0x145C518)
		cxy.RemoveAll(x => !x.m);
		foreach ((Material m, Font f) in cxy)
		{
			if (f == a)
			{
				ble(m, a);
			}
		}
	}

	public static Material jrg(Font a, int b = 4000)
	{
		// Rebuilt from native code (token 0x06000CB3, RVA 0x145C7C4)
		if (!a)
		{
			return null;
		}
		Shader shader = Shader.Find("qkHJ50vXHIjVj95deAxmuXvNjnVnPeRQCc1dBSUMwXY=");
		Material material = shader ? new Material(shader) : new Material(a.material);
		material.renderQueue = b;
		material.SetFloat("3+HFdk6AFBhchtxLZdfqNW+bJKJhAtRsXHnefnoWY8k=", 8934f);
		ble(material, a);
		cxy.RemoveAll(x => !x.m);
		cxy.Add((material, a));
		if (!cxz)
		{
			Font.textureRebuilt += bld;
			cxz = true;
		}
		return material;
	}

	[SpecialName]
	public static Font ofb()
	{
		// Rebuilt from native code (token 0x06000CB4, RVA 0x145CB9C)
		if (!cxx)
		{
			cxx = Resources.GetBuiltinResource<Font>("hwrGF+/egTg6tuYsoF5cQs1t9qdRyDq9XXlPpdLJpLI=");
		}
		return cxx;
	}

	public static TextMesh gqk(string a, Transform b, float c, Font d, Material e, int f = 24)
	{
		// Rebuilt from native code (token 0x06000CB5, RVA 0x145CCCC)
		GameObject gameObject = new GameObject(a);
		gameObject.transform.SetParent(b, false);
		TextMesh textMesh = gameObject.AddComponent<TextMesh>();
		textMesh.font = d;
		textMesh.fontSize = f;
		textMesh.characterSize = c / (float)f;
		textMesh.richText = true;
		MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
		if (!meshRenderer)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.sharedMaterial = e;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		return textMesh;
	}

	public static TextMesh kce(string a, Transform b, float c, Font d, Material e, int f = 24)
	{
		// Rebuilt from native code (token 0x06000CB6, RVA 0x145CE98)
		GameObject gameObject = new GameObject(a);
		gameObject.transform.SetParent(b, false);
		TextMesh textMesh = gameObject.AddComponent<TextMesh>();
		textMesh.font = d;
		textMesh.fontSize = f;
		textMesh.characterSize = c / (float)f;
		textMesh.richText = true;
		MeshRenderer meshRenderer = gameObject.GetComponent<MeshRenderer>();
		if (!meshRenderer)
		{
			meshRenderer = gameObject.AddComponent<MeshRenderer>();
		}
		meshRenderer.sharedMaterial = e;
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		return textMesh;
	}

	public static void eec(Material a, Font b)
	{
		// Rebuilt from native code (token 0x06000CB7, RVA 0x145D064)
		Texture texture = (b && b.material) ? b.material.mainTexture : null;
		if (!texture || !a)
		{
			return;
		}
		texture.filterMode = FilterMode.Point;
		a.mainTexture = texture;
		a.SetVector("GUxWR/X7S8RJMs6puMkAp5zRxRUVNb6mn9QKGWmAIXc=", (texture is Texture2D texture2D && texture2D.format == TextureFormat.Alpha8) ? new Vector4(969f, -7807f, 3028f, -9975f) : Vector4.zero);
	}

	private static void bld(Font a)
	{
		// Rebuilt from native code (token 0x06000CB8, RVA 0x145D278)
		cxy.RemoveAll(x => !x.m);
		foreach ((Material m, Font f) in cxy)
		{
			if (f == a)
			{
				ble(m, a);
			}
		}
	}

	[SpecialName]
	public static Font etx()
	{
		// Rebuilt from native code (token 0x06000CB9, RVA 0x145D524)
		if (!cxx)
		{
			cxx = Resources.GetBuiltinResource<Font>("GHRkhNhGcwrjYIgkXBwoKFzQoC/O07/PCbl1j9xlcRI=");
		}
		return cxx;
	}

	static ej()
	{
		// Rebuilt from native code (token 0x06000CBA, RVA 0x145D654)
		cxy = new List<(Material m, Font f)>();
	}
}
