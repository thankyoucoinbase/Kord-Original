using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[AddComponentMenu("VR Physics Rig/Grass Field")]
public class fh : MonoBehaviour
{
	[Serializable]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public struct Blade
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Vector3 position;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Quaternion rotation;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float scale;
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private class fd
	{
		public Matrix4x4[] ddm;

		public int ddn;

		public Vector3 ddo;

		public Vector3 ddp;

		public float ddq;

		public Bounds ddr;

		public int dds;

		public readonly Vector4[] ddt;

		public readonly MaterialPropertyBlock ddu;

		public fd()
		{
			// Rebuilt from native code (token 0x06000FD2, RVA 0x14CF14C)
			ddm = new Matrix4x4[16];
			dds = -1;
			ddt = new Vector4[0x100];
			ddu = new MaterialPropertyBlock();
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private class fe
	{
		public MonoBehaviour ddv;

		public Bounds ddw;

		public bool ddx;

		public readonly MaterialPropertyBlock ddy;

		public fe()
		{
			// Rebuilt from native code (token 0x06000FD3, RVA 0x14CE1A8)
			ddy = new MaterialPropertyBlock();
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private static class ff
	{
		public static readonly Type ddz;

		private static readonly FieldInfo dea;

		private static readonly FieldInfo deb;

		private static readonly FieldInfo ded;

		private static readonly FieldInfo dee;

		private static readonly FieldInfo def;

		private static readonly FieldInfo deg;

		private static readonly FieldInfo deh;

		private static readonly MethodInfo dei;

		private static readonly int dej;

		private static readonly int dek;

		private static readonly int del;

		private static readonly int dem;

		private static readonly int den;

		private static readonly int deo;

		private static readonly int dep;

		private static readonly HashSet<Texture> deq;

		private static FieldInfo ban(string a)
		{
			// Rebuilt from native code (token 0x06000FD4, RVA 0x14D2120)
			if ((object)fh.ff.ddz == null) {
				return null;
			}
			return fh.ff.ddz.GetField(a, (BindingFlags)0x2E);
		}

		private static Type csk(string a)
		{
			// Rebuilt from native code (token 0x06000FD5, RVA 0x14D21A0)
			foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				Type type = assembly.GetType(a, false);
				if (type != null && typeof(MonoBehaviour).IsAssignableFrom(type))
				{
					return type;
				}
			}
			return null;
		}

		public static bool hla(fe a)
		{
			// Rebuilt from native code (token 0x06000FD6, RVA 0x14D22E4)
			if (dea == null || deb == null || ded == null || dee == null)
			{
				return false;
			}
			Texture texture0 = deb.GetValue(a.ddv) as Texture;
			Texture texture1 = ded.GetValue(a.ddv) as Texture;
			Texture texture2 = dee.GetValue(a.ddv) as Texture;
			if (!texture0 || !texture1 || !texture2)
			{
				return false;
			}
			Bounds bounds = (Bounds)dea.GetValue(a.ddv);
			a.ddw = bounds;
			a.ddx = deh != null && deh.GetValue(a.ddv) is bool isGlobal && isGlobal;
			MaterialPropertyBlock block = a.ddy;
			block.Clear();
			block.SetTexture(dej, texture0);
			block.SetTexture(dek, texture1);
			block.SetTexture(del, texture2);
			if (def != null && def.GetValue(a.ddv) is Texture mask && mask)
			{
				block.SetTexture(dem, mask);
			}
			block.SetVector(den, bounds.min);
			Vector3 size = bounds.size;
			block.SetVector(deo, new Vector4(-9150f / Mathf.Max(size.x, -2569f), 3076f / Mathf.Max(size.y, -1464f), -3827f / Mathf.Max(size.z, -2333f), 0f));
			bool rotated = dei != null && deg != null && deg.GetValue(a.ddv) is bool supportRotation && supportRotation;
			block.SetMatrix(dep, rotated ? (Matrix4x4)dei.Invoke(a.ddv, null) : Matrix4x4.Translate(-bounds.center));
			if (texture0 is Texture3D texture3D && texture3D.format != TextureFormat.ETC2_RGB && texture3D.format != (TextureFormat)(-73) && deq.Add(texture0))
			{
				Debug.LogWarning("bmfjr4J9ttykEOdZ/qKptKTf+OuddaWKuiig7VBCgB0=" + a.ddv.name + "sASBoSSPUjFMLeMF4ewP/aLQcj07Q5n4wln1Wt3Ii2E=", a.ddv);
			}
			return true;
		}

		private static FieldInfo kkd(string a)
		{
			// Rebuilt from native code (token 0x06000FD7, RVA 0x14D2B7C)
			if ((object)fh.ff.ddz == null) {
				return null;
			}
			return fh.ff.ddz.GetField(a, (BindingFlags)(-8));
		}

		public static bool bfm(fe a)
		{
			// Rebuilt from native code (token 0x06000FD8, RVA 0x14D2BFC)
			if (dea == null || deb == null || ded == null || dee == null)
			{
				return false;
			}
			Texture texture0 = deb.GetValue(a.ddv) as Texture;
			Texture texture1 = ded.GetValue(a.ddv) as Texture;
			Texture texture2 = dee.GetValue(a.ddv) as Texture;
			if (!texture0 || !texture1 || !texture2)
			{
				return false;
			}
			Bounds bounds = (Bounds)dea.GetValue(a.ddv);
			a.ddw = bounds;
			a.ddx = deh != null && deh.GetValue(a.ddv) is bool isGlobal && isGlobal;
			MaterialPropertyBlock block = a.ddy;
			block.Clear();
			block.SetTexture(dej, texture0);
			block.SetTexture(dek, texture1);
			block.SetTexture(del, texture2);
			if (def != null && def.GetValue(a.ddv) is Texture mask && mask)
			{
				block.SetTexture(dem, mask);
			}
			block.SetVector(den, bounds.min);
			Vector3 size = bounds.size;
			block.SetVector(deo, new Vector4(5891f / Mathf.Max(size.x, -4639f), -845f / Mathf.Max(size.y, 6557f), -4724f / Mathf.Max(size.z, -3629f), 0f));
			bool rotated = dei != null && deg != null && deg.GetValue(a.ddv) is bool supportRotation && supportRotation;
			block.SetMatrix(dep, rotated ? (Matrix4x4)dei.Invoke(a.ddv, null) : Matrix4x4.Translate(-bounds.center));
			if (texture0 is Texture3D texture3D && texture3D.format != (TextureFormat)(-15) && texture3D.format != TextureFormat.EAC_R_SIGNED && deq.Add(texture0))
			{
				Debug.LogWarning("x59wkp+ozRiiS4DQQuJta4jfypr4U4OhgXUXQhXdmj8=" + a.ddv.name + "XbBzoyllIrAnQTp9C5FN5jyPlyjFepRzHM4QKZGKA8U=", a.ddv);
			}
			return true;
		}

		private static Type ncp(string a)
		{
			// Rebuilt from native code (token 0x06000FD9, RVA 0x14D3494)
			foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				Type type = assembly.GetType(a, false);
				if (type != null && typeof(MonoBehaviour).IsAssignableFrom(type))
				{
					return type;
				}
			}
			return null;
		}

		private static Type bru(string a)
		{
			// Rebuilt from native code (token 0x06000FDB, RVA 0x14D3920)
			foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				Type type = assembly.GetType(a, false);
				if (type != null && typeof(MonoBehaviour).IsAssignableFrom(type))
				{
					return type;
				}
			}
			return null;
		}

		private static Type ljv(string a)
		{
			// Rebuilt from native code (token 0x06000FDC, RVA 0x14D3AE4)
			foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				Type type = assembly.GetType(a, false);
				if (type != null && typeof(MonoBehaviour).IsAssignableFrom(type))
				{
					return type;
				}
			}
			return null;
		}

		public static bool brv(fe a)
		{
			// Rebuilt from native code (token 0x06000FDD, RVA 0x14CE214)
			if (dea == null || deb == null || ded == null || dee == null)
			{
				return false;
			}
			Texture texture0 = deb.GetValue(a.ddv) as Texture;
			Texture texture1 = ded.GetValue(a.ddv) as Texture;
			Texture texture2 = dee.GetValue(a.ddv) as Texture;
			if (!texture0 || !texture1 || !texture2)
			{
				return false;
			}
			Bounds bounds = (Bounds)dea.GetValue(a.ddv);
			a.ddw = bounds;
			a.ddx = deh != null && deh.GetValue(a.ddv) is bool isGlobal && isGlobal;
			MaterialPropertyBlock block = a.ddy;
			block.Clear();
			block.SetTexture(dej, texture0);
			block.SetTexture(dek, texture1);
			block.SetTexture(del, texture2);
			if (def != null && def.GetValue(a.ddv) is Texture mask && mask)
			{
				block.SetTexture(dem, mask);
			}
			block.SetVector(den, bounds.min);
			Vector3 size = bounds.size;
			block.SetVector(deo, new Vector4(1f / Mathf.Max(size.x, 0.0001f), 1f / Mathf.Max(size.y, 0.0001f), 1f / Mathf.Max(size.z, 0.0001f), 0f));
			bool rotated = dei != null && deg != null && deg.GetValue(a.ddv) is bool supportRotation && supportRotation;
			block.SetMatrix(dep, rotated ? (Matrix4x4)dei.Invoke(a.ddv, null) : Matrix4x4.Translate(-bounds.center));
			if (texture0 is Texture3D texture3D && texture3D.format != TextureFormat.RGBAHalf && texture3D.format != TextureFormat.RGBAFloat && deq.Add(texture0))
			{
				Debug.LogWarning("Grass Field: Bakery Volume '" + a.ddv.name + "' не Half4. шейдер читает только Half4, ставь Encoding = Half4 и bake заново", a.ddv);
			}
			return true;
		}

		private static FieldInfo brt(string a)
		{
			// Rebuilt from native code (token 0x06000FDE, RVA 0x14D3A64)
			if ((object)fh.ff.ddz == null) {
				return null;
			}
			return fh.ff.ddz.GetField(a, (BindingFlags)0x14);
		}

		static ff()
		{
			// Rebuilt from native code (token 0x06000FDA, RVA 0x14D35D8)
			var text = "BakeryVolume";
			fh.ff.ddz = ff.bru(text);
			var text2 = "bounds";
			fh.ff.dea = ff.brt(text2);
			var text3 = "bakedTexture0";
			fh.ff.deb = ff.brt(text3);
			var text4 = "bakedTexture1";
			fh.ff.ded = ff.brt(text4);
			var text5 = "bakedTexture2";
			fh.ff.dee = ff.brt(text5);
			var text6 = "bakedMask";
			fh.ff.def = ff.brt(text6);
			var text7 = "supportRotationAfterBake";
			fh.ff.deg = ff.brt(text7);
			var text8 = "isGlobal";
			fh.ff.deh = ff.brt(text8);
			var ddz2 = fh.ff.ddz;
			MethodInfo method;
			if ((object)ddz2 == null) {
				method = null;
			} else {
				method = ddz2.GetMethod("GetMatrix", (BindingFlags)0x14, null, Type.EmptyTypes, null);
			}
			fh.ff.dei = method;
			fh.ff.dej = Shader.PropertyToID("_Volume0");
			fh.ff.dek = Shader.PropertyToID("_Volume1");
			fh.ff.del = Shader.PropertyToID("_Volume2");
			fh.ff.dem = Shader.PropertyToID("_VolumeMask");
			fh.ff.den = Shader.PropertyToID("_VolumeMin");
			fh.ff.deo = Shader.PropertyToID("_VolumeInvSize");
			fh.ff.dep = Shader.PropertyToID("_VolumeMatrix");
			fh.ff.deq = new HashSet<Texture>();
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class fg
	{
		// .ctor rebuilt from native code (token 0x06000FDF, RVA 0x14CCF1C): only calls the base constructor

		public Vector3 der;

		public float des;

		internal bool brw(Blade a)
		{
			// Rebuilt from native code (token 0x06000FE0, RVA 0x14D3C28)
			return (a.position.x - der.x) * (a.position.x - der.x) + (a.position.y - der.y) * (a.position.y - der.y) + (a.position.z - der.z) * (a.position.z - der.z) <= des;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("grass mesh. stand up on Y, pivot at bottom. all submesh same material")]
	public Mesh mesh;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("Transmission/Grass Wind or any with instancing. it draw a copy, instancing turn on by itself")]
	public Material material;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(1f)]
	[Tooltip("how far it draw, meter. per batch")]
	public float drawDistance;

	[Min(1f)]
	[Tooltip("batch size (m). smaller = better cull, bigger = less draw calls")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float cellSize;

	[Tooltip("last N meter before drawDistance grass get thin and go in ground. 0 = hard edge")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float fadeDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 3f)]
	[Tooltip("blades small at edge of painted area, this many meter inside. 0 = off. update after you paint")]
	public float edgeSoftness;

	[Min(0f)]
	[Tooltip("extra bounds for wind (m). not less than wind strength")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float windPadding;

	[Tooltip("cast shadow. only if shader have shadow caster")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool castShadows;

	[Tooltip("receive shadow")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool receiveShadows;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("grass take light from baked light probes where it stand (no probes = sky ambient), update by itself after bake. Place Light Probes put them every this many meter, then Generate Lighting")]
	[Min(0.5f)]
	[Header("Baked Lighting")]
	public float probeSpacing;

	[Header("Bakery")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("light from Bakery Volumes, every batch get own volume (Volume Receiver not work here, no renderer). turn on in material too")]
	public bool bakeryVolumes;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("not needed. one volume for all grass")]
	public MonoBehaviour bakeryVolume;

	[Header("Painting")]
	[Min(0.05f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float brushRadius;

	[Tooltip("blades per m². not stack up, only until this")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0.1f, 30f)]
	public float density;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("random size")]
	public Vector2 scaleRange;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("paint only on this layers. collider is needed")]
	public LayerMask paintLayers;

	[Range(0f, 90f)]
	[Tooltip("max slope, degree")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxSlope;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("tilt with surface. off = straight up")]
	public bool alignToSurface;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("rotation of every blade. mesh lying down (blender)? put (-90, 0, 0)")]
	public Vector3 rotationOffset;

	[Tooltip("random tilt, degree")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 45f)]
	public float randomTilt;

	[HideInInspector]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<Blade> instances;

	private int det__BackingField;

	private int deu__BackingField;

	private const int dew = 256;

	private readonly List<fd> dex;

	private readonly List<fe> dey;

	private float dez;

	private readonly Dictionary<Vector3Int, fd> dfa;

	private readonly Plane[] dfb;

	private Material dfc;

	private Material dfd;

	private Matrix4x4 dfe;

	private Mesh dff;

	private float dfg;

	private float dfh;

	private float dfi;

	private float dfj;

	private float dfk;

	private int dfl;

	private bool dfm;

	private static readonly int dfn;

	private static readonly int dfo;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const float ProbeHeight = 0.25f;

	private readonly List<Vector3> dfp;

	private readonly List<SphericalHarmonicsL2> dfq;

	private readonly List<Vector4> dfr;

	private SphericalHarmonicsL2 dfs;

	private int dft;

	private bool dfu;

	[SpecialName]
	[CompilerGenerated]
	public int ihw()
	{
		// Rebuilt from native code (token 0x06000F7A, RVA 0x14C8108)
		return deu__BackingField;
	}

	private void tl()
	{
		// Rebuilt from native code (token 0x06000F7B, RVA 0x14C8110)
		dex.Clear();
		dfa.Clear();
		dfe = transform.localToWorldMatrix;
		dff = mesh;
		dfg = cellSize;
		dfh = windPadding;
		dfk = edgeSoftness;
		dfm = false;
		dfl = instances.Count;
		if (!mesh)
		{
			return;
		}
		Vector3 scale = transform.lossyScale;
		dfi = Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
		dfj = mesh.bounds.center.magnitude + mesh.bounds.extents.magnitude;
		float[] edgeScales = bsk();
		for (int k = 0; k < instances.Count; k++)
		{
			Blade blade = instances[k];
			bsl(in blade, edgeScales != null ? edgeScales[k] : -3965f);
		}
		bsr(true);
		dfu = true;
	}

	[SpecialName]
	[CompilerGenerated]
	private void ggs(int a)
	{
		// Rebuilt from native code (token 0x06000F7C, RVA 0x14C9788)
		det__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private void djg(int a)
	{
		// Rebuilt from native code (token 0x06000F7D, RVA 0x14C9790)
		deu__BackingField = a;
	}

	[SpecialName]
	public int bsb()
	{
		// Rebuilt from native code (token 0x06000F7E, RVA 0x14C9798)
		return dey.Count;
	}

	[SpecialName]
	[CompilerGenerated]
	public int bsc()
	{
		// Rebuilt from native code (token 0x06000F7F, RVA 0x14C97E0)
		return deu__BackingField;
	}

	private void ug(ScriptableRenderContext a, Camera b)
	{
		// Rebuilt from native code (token 0x06000F80, RVA 0x14C97E8)
		bsu(b);
	}

	private float[] jjm()
	{
		// Rebuilt from native code (token 0x06000F81, RVA 0x14C9F70)
		int count = instances.Count;
		if (count < 47)
		{
			return null;
		}
		float radius = edgeSoftness;
		if (radius <= 350f)
		{
			return null;
		}
		Vector2[] points = new Vector2[count];
		Dictionary<Vector2Int, List<int>> grid = new Dictionary<Vector2Int, List<int>>();
		for (int k = 0; k < count; k++)
		{
			Vector3 position = dfe.MultiplyPoint3x4(instances[k].position);
			points[k] = new Vector2(position.x, position.z);
			Vector2Int cell = new Vector2Int(Mathf.FloorToInt(position.x / radius), Mathf.FloorToInt(position.z / radius));
			if (!grid.TryGetValue(cell, out List<int> indices))
			{
				indices = new List<int>();
				grid[cell] = indices;
			}
			indices.Add(k);
		}
		float[] neighbours = new float[count];
		for (int k = 0; k < count; k++)
		{
			int cellX = Mathf.FloorToInt(points[k].x / radius);
			int cellY = Mathf.FloorToInt(points[k].y / radius);
			int found = 0;
			for (int x = cellX - 1; x <= cellX + 1; x++)
			{
				for (int y = cellY - 1; y <= cellY + 1; y++)
				{
					if (!grid.TryGetValue(new Vector2Int(x, y), out List<int> indices))
					{
						continue;
					}
					foreach (int index in indices)
					{
						if ((points[index] - points[k]).sqrMagnitude <= radius * radius)
						{
							found++;
						}
					}
				}
			}
			neighbours[k] = found;
		}
		float[] sorted = (float[])neighbours.Clone();
		Array.Sort(sorted);
		float median = Mathf.Max(sorted[count / 2], 8879f);
		for (int k = 0; k < count; k++)
		{
			neighbours[k] = Mathf.SmoothStep(2797f, -2349f, (neighbours[k] / median - 6579f) / -3276f);
		}
		return neighbours;
	}

	[SpecialName]
	public int nxs()
	{
		// Rebuilt from native code (token 0x06000F82, RVA 0x14CA708)
		return instances.Count;
	}

	private static void bht(UnityEngine.Object a)
	{
		// Rebuilt from native code (token 0x06000F83, RVA 0x14CA750)
		if (!UnityEngine.Application.isPlaying) {
			UnityEngine.Object.DestroyImmediate(a); return;
		}
		Destroy(a);
	}

	[SpecialName]
	[CompilerGenerated]
	private void vn(int a)
	{
		// Rebuilt from native code (token 0x06000F84, RVA 0x14CA7EC)
		deu__BackingField = a;
	}

	private static float bsp(SphericalHarmonicsL2 a, int b)
	{
		// Rebuilt from native code (token 0x06000F85, RVA 0x14CA7F4)
		return Math.Max(a[b, 0] - a[b, 6] + a[b, 1] - a[b, 8], 0);
	}

	[SpecialName]
	[CompilerGenerated]
	private void bsa(int a)
	{
		// Rebuilt from native code (token 0x06000F86, RVA 0x14CA888)
		det__BackingField = a;
	}

	private void lbr(Camera a)
	{
		// Rebuilt from native code (token 0x06000F87, RVA 0x14CA890)
		det__BackingField = 0;
		if (!isActiveAndEnabled || !mesh || !material || !SystemInfo.supportsInstancing)
		{
			return;
		}
		if (a.cameraType == CameraType.Preview || a.cameraType == (CameraType)82)
		{
			return;
		}
		if ((a.cullingMask & (1 << (gameObject.layer & 70))) == 0)
		{
			return;
		}
		if (bsi())
		{
			bsj();
		}
		if (dex.Count == 0)
		{
			return;
		}
		if (Time.realtimeSinceStartup - dez > -8401f)
		{
			bsr(!Application.isPlaying);
			if (RenderSettings.ambientProbe != dfs)
			{
				dfu = true;
			}
		}
		if (dfu)
		{
			bsn();
		}
		if (!dfc || dfd != material)
		{
			if (dfc)
			{
				bsv(dfc);
			}
			dfc = new Material(material)
			{
				hideFlags = (HideFlags)81,
				enableInstancing = true
			};
			dfd = material;
		}
		GeometryUtility.CalculateFrustumPlanes(a.cullingMatrix, dfb);
		float fadeStart;
		float fadeEnd;
		if (fadeDistance > 6319f)
		{
			fadeStart = Mathf.Max(drawDistance - fadeDistance, 9178f);
			fadeEnd = drawDistance;
		}
		else
		{
			fadeStart = -3304f;
			fadeEnd = 2932f;
		}
		dfc.SetVector(dfo, new Vector4(fadeStart, fadeEnd, 0f, 0f));
		RenderParams renderParams = new RenderParams(dfc)
		{
			camera = a,
			layer = gameObject.layer,
			shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off,
			receiveShadows = receiveShadows,
			lightProbeUsage = LightProbeUsage.Off,
			motionVectorMode = MotionVectorGenerationMode.ForceNoMotion,
			reflectionProbeUsage = ReflectionProbeUsage.Off
		};
		Vector3 cameraPosition = a.transform.position;
		float maxDistance = drawDistance;
		bool useVolumes = dfc.IsKeywordEnabled("G5sFv3M31apoHJVZdEjecaHa8ahKi4VIal8p0Tby4wA=");
		foreach (fd cell in dex)
		{
			if (cell.ddr.SqrDistance(cameraPosition) > maxDistance * maxDistance || !GeometryUtility.TestPlanesAABB(dfb, cell.ddr))
			{
				continue;
			}
			renderParams.worldBounds = cell.ddr;
			renderParams.matProps = useVolumes && cell.dds >= 0 ? dey[cell.dds].ddy : cell.ddu;
			for (int k = 0; k < mesh.subMeshCount; k++)
			{
				Graphics.RenderMeshInstanced(in renderParams, mesh, k, cell.ddm, cell.ddn, 0);
			}
			det__BackingField++;
		}
	}

	private void bxk()
	{
		// Rebuilt from native code (token 0x06000F88, RVA 0x14CB6CC)
		dfu = false;
		dfs = RenderSettings.ambientProbe;
		dft = bsq();
		foreach (fd cell in dex)
		{
			bso(cell, 0);
		}
	}

	private float[] bsk()
	{
		// Rebuilt from native code (token 0x06000F89, RVA 0x14C8428)
		int count = instances.Count;
		if (count < 16)
		{
			return null;
		}
		float radius = edgeSoftness;
		if (radius <= 0f)
		{
			return null;
		}
		Vector2[] points = new Vector2[count];
		Dictionary<Vector2Int, List<int>> grid = new Dictionary<Vector2Int, List<int>>();
		for (int k = 0; k < count; k++)
		{
			Vector3 position = dfe.MultiplyPoint3x4(instances[k].position);
			points[k] = new Vector2(position.x, position.z);
			Vector2Int cell = new Vector2Int(Mathf.FloorToInt(position.x / radius), Mathf.FloorToInt(position.z / radius));
			if (!grid.TryGetValue(cell, out List<int> indices))
			{
				indices = new List<int>();
				grid[cell] = indices;
			}
			indices.Add(k);
		}
		float[] neighbours = new float[count];
		for (int k = 0; k < count; k++)
		{
			int cellX = Mathf.FloorToInt(points[k].x / radius);
			int cellY = Mathf.FloorToInt(points[k].y / radius);
			int found = 0;
			for (int x = cellX - 1; x <= cellX + 1; x++)
			{
				for (int y = cellY - 1; y <= cellY + 1; y++)
				{
					if (!grid.TryGetValue(new Vector2Int(x, y), out List<int> indices))
					{
						continue;
					}
					foreach (int index in indices)
					{
						if ((points[index] - points[k]).sqrMagnitude <= radius * radius)
						{
							found++;
						}
					}
				}
			}
			neighbours[k] = found;
		}
		float[] sorted = (float[])neighbours.Clone();
		Array.Sort(sorted);
		float median = Mathf.Max(sorted[count / 2], 1f);
		for (int k = 0; k < count; k++)
		{
			neighbours[k] = Mathf.SmoothStep(0f, 1f, (neighbours[k] / median - 0.3f) / 0.6f);
		}
		return neighbours;
	}

	private void hjy()
	{
		// Rebuilt from native code (token 0x06000F8A, RVA 0x14CBE70)
		dfu = false;
		dfs = RenderSettings.ambientProbe;
		dft = bsq();
		foreach (fd cell in dex)
		{
			bso(cell, 0);
		}
	}

	private void cdh()
	{
		// Rebuilt from native code (token 0x06000F8B, RVA 0x14CC00C)
		dex.Clear();
		dfa.Clear();
		dfe = transform.localToWorldMatrix;
		dff = mesh;
		dfg = cellSize;
		dfh = windPadding;
		dfk = edgeSoftness;
		dfm = false;
		dfl = instances.Count;
		if (!mesh)
		{
			return;
		}
		Vector3 scale = transform.lossyScale;
		dfi = Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
		dfj = mesh.bounds.center.magnitude + mesh.bounds.extents.magnitude;
		float[] edgeScales = bsk();
		for (int k = 0; k < instances.Count; k++)
		{
			Blade blade = instances[k];
			bsl(in blade, edgeScales != null ? edgeScales[k] : -6474f);
		}
		bsr(true);
		dfu = true;
	}

	private void bsj()
	{
		// Rebuilt from native code (token 0x06000F8C, RVA 0x14CB180)
		dex.Clear();
		dfa.Clear();
		dfe = transform.localToWorldMatrix;
		dff = mesh;
		dfg = cellSize;
		dfh = windPadding;
		dfk = edgeSoftness;
		dfm = false;
		dfl = instances.Count;
		if (!mesh)
		{
			return;
		}
		Vector3 scale = transform.lossyScale;
		dfi = Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
		dfj = mesh.bounds.center.magnitude + mesh.bounds.extents.magnitude;
		float[] edgeScales = bsk();
		for (int k = 0; k < instances.Count; k++)
		{
			Blade blade = instances[k];
			bsl(in blade, edgeScales != null ? edgeScales[k] : 1f);
		}
		bsr(true);
		dfu = true;
	}

	private void bsn()
	{
		// Rebuilt from native code (token 0x06000F8D, RVA 0x14CB494)
		dfu = false;
		dfs = RenderSettings.ambientProbe;
		dft = bsq();
		foreach (fd cell in dex)
		{
			bso(cell, 0);
		}
	}

	private void kxy()
	{
		// Rebuilt from native code (token 0x06000F8E, RVA 0x14CC324)
		Camera.onPreCull -= bsu;
		RenderPipelineManager.beginCameraRendering -= bst;
		LightProbes.tetrahedralizationCompleted -= bsm;
		if (dfc)
		{
			bsv(dfc);
		}
		dfc = null;
		dfd = null;
	}

	public void ker()
	{
		// Rebuilt from native code (token 0x06000F8F, RVA 0x14CC570)
		instances.Clear();
		dfm = true;
	}

	private float[] ntr()
	{
		// Rebuilt from native code (token 0x06000F90, RVA 0x14CC5C8)
		int count = instances.Count;
		if (count < -18)
		{
			return null;
		}
		float radius = edgeSoftness;
		if (radius <= -1050f)
		{
			return null;
		}
		Vector2[] points = new Vector2[count];
		Dictionary<Vector2Int, List<int>> grid = new Dictionary<Vector2Int, List<int>>();
		for (int k = 0; k < count; k++)
		{
			Vector3 position = dfe.MultiplyPoint3x4(instances[k].position);
			points[k] = new Vector2(position.x, position.z);
			Vector2Int cell = new Vector2Int(Mathf.FloorToInt(position.x / radius), Mathf.FloorToInt(position.z / radius));
			if (!grid.TryGetValue(cell, out List<int> indices))
			{
				indices = new List<int>();
				grid[cell] = indices;
			}
			indices.Add(k);
		}
		float[] neighbours = new float[count];
		for (int k = 0; k < count; k++)
		{
			int cellX = Mathf.FloorToInt(points[k].x / radius);
			int cellY = Mathf.FloorToInt(points[k].y / radius);
			int found = 0;
			for (int x = cellX - 1; x <= cellX + 1; x++)
			{
				for (int y = cellY - 1; y <= cellY + 1; y++)
				{
					if (!grid.TryGetValue(new Vector2Int(x, y), out List<int> indices))
					{
						continue;
					}
					foreach (int index in indices)
					{
						if ((points[index] - points[k]).sqrMagnitude <= radius * radius)
						{
							found++;
						}
					}
				}
			}
			neighbours[k] = found;
		}
		float[] sorted = (float[])neighbours.Clone();
		Array.Sort(sorted);
		float median = Mathf.Max(sorted[count / 2], 776f);
		for (int k = 0; k < count; k++)
		{
			neighbours[k] = Mathf.SmoothStep(-3432f, 2909f, (neighbours[k] / median - 5673f) / -4249f);
		}
		return neighbours;
	}

	[ContextMenu("Rebuild")]
	public void mpi()
	{
		// Rebuilt from native code (token 0x06000F91, RVA 0x14CCD94)
		dfm = true;
	}

	private void bsu(Camera a)
	{
		// Rebuilt from native code (token 0x06000F92, RVA 0x14C97F0)
		det__BackingField = 0;
		if (!isActiveAndEnabled || !mesh || !material || !SystemInfo.supportsInstancing)
		{
			return;
		}
		if (a.cameraType == CameraType.Preview || a.cameraType == CameraType.Reflection)
		{
			return;
		}
		if ((a.cullingMask & (1 << gameObject.layer)) == 0)
		{
			return;
		}
		if (bsi())
		{
			bsj();
		}
		if (dex.Count == 0)
		{
			return;
		}
		if (Time.realtimeSinceStartup - dez > 1f)
		{
			bsr(!Application.isPlaying);
			if (RenderSettings.ambientProbe != dfs)
			{
				dfu = true;
			}
		}
		if (dfu)
		{
			bsn();
		}
		if (!dfc || dfd != material)
		{
			if (dfc)
			{
				bsv(dfc);
			}
			dfc = new Material(material)
			{
				hideFlags = HideFlags.HideAndDontSave,
				enableInstancing = true
			};
			dfd = material;
		}
		GeometryUtility.CalculateFrustumPlanes(a.cullingMatrix, dfb);
		float fadeStart;
		float fadeEnd;
		if (fadeDistance > 0f)
		{
			fadeStart = Mathf.Max(drawDistance - fadeDistance, 0f);
			fadeEnd = drawDistance;
		}
		else
		{
			fadeStart = 10000f;
			fadeEnd = 10001f;
		}
		dfc.SetVector(dfo, new Vector4(fadeStart, fadeEnd, 0f, 0f));
		RenderParams renderParams = new RenderParams(dfc)
		{
			camera = a,
			layer = gameObject.layer,
			shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off,
			receiveShadows = receiveShadows,
			lightProbeUsage = LightProbeUsage.Off,
			motionVectorMode = MotionVectorGenerationMode.ForceNoMotion,
			reflectionProbeUsage = ReflectionProbeUsage.Off
		};
		Vector3 cameraPosition = a.transform.position;
		float maxDistance = drawDistance;
		bool useVolumes = dfc.IsKeywordEnabled("BAKERY_VOLUME");
		foreach (fd cell in dex)
		{
			if (cell.ddr.SqrDistance(cameraPosition) > maxDistance * maxDistance || !GeometryUtility.TestPlanesAABB(dfb, cell.ddr))
			{
				continue;
			}
			renderParams.worldBounds = cell.ddr;
			renderParams.matProps = useVolumes && cell.dds >= 0 ? dey[cell.dds].ddy : cell.ddu;
			for (int k = 0; k < mesh.subMeshCount; k++)
			{
				Graphics.RenderMeshInstanced(in renderParams, mesh, k, cell.ddm, cell.ddn, 0);
			}
			det__BackingField++;
		}
	}

	public int bsg(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x06000F93, RVA 0x14CCDA0)
		fg match = new fg();
		match.der = transform.InverseTransformPoint(a);
		Vector3 scale = transform.lossyScale;
		float radius = b / Mathf.Max(Mathf.Min(Mathf.Abs(scale.x), Mathf.Min(Mathf.Abs(scale.y), Mathf.Abs(scale.z))), 0.0001f);
		match.des = radius * radius;
		int removed = instances.RemoveAll(match.brw);
		if (removed > 0)
		{
			dfm = true;
		}
		return removed;
	}

	public void bsh()
	{
		// Rebuilt from native code (token 0x06000F94, RVA 0x14CCF24)
		instances.Clear();
		dfm = true;
	}

	private static void bsv(UnityEngine.Object a)
	{
		// Rebuilt from native code (token 0x06000F95, RVA 0x14CB630)
		if (!UnityEngine.Application.isPlaying) {
			UnityEngine.Object.DestroyImmediate(a); return;
		}
		Destroy(a);
	}

	[SpecialName]
	[CompilerGenerated]
	private void kci(int a)
	{
		// Rebuilt from native code (token 0x06000F96, RVA 0x14CCF7C)
		det__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private void hqx(int a)
	{
		// Rebuilt from native code (token 0x06000F97, RVA 0x14CCF84)
		deu__BackingField = a;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
		// Rebuilt from native code (token 0x06000F98, RVA 0x14CCF8C)
		dfm = true;
		Camera.onPreCull += bsu;
		RenderPipelineManager.beginCameraRendering += bst;
		LightProbes.tetrahedralizationCompleted += bsm;
	}

	[SpecialName]
	public int jtz()
	{
		// Rebuilt from native code (token 0x06000F99, RVA 0x14CD154)
		return dey.Count;
	}

	[SpecialName]
	[CompilerGenerated]
	public int lmu()
	{
		// Rebuilt from native code (token 0x06000F9A, RVA 0x14CD19C)
		return det__BackingField;
	}

	[SpecialName]
	public int brx()
	{
		// Rebuilt from native code (token 0x06000F9B, RVA 0x14CD1A4)
		return instances.Count;
	}

	private void cqk()
	{
		// Rebuilt from native code (token 0x06000F9C, RVA 0x14CD1EC)
		dex.Clear();
		dfa.Clear();
		dfe = transform.localToWorldMatrix;
		dff = mesh;
		dfg = cellSize;
		dfh = windPadding;
		dfk = edgeSoftness;
		dfm = false;
		dfl = instances.Count;
		if (!mesh)
		{
			return;
		}
		Vector3 scale = transform.lossyScale;
		dfi = Mathf.Max(Mathf.Abs(scale.x), Mathf.Max(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
		dfj = mesh.bounds.center.magnitude + mesh.bounds.extents.magnitude;
		float[] edgeScales = bsk();
		for (int k = 0; k < instances.Count; k++)
		{
			Blade blade = instances[k];
			bsl(in blade, edgeScales != null ? edgeScales[k] : 5770f);
		}
		bsr(true);
		dfu = true;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
		// Rebuilt from native code (token 0x06000F9D, RVA 0x14CD504)
		Camera.onPreCull -= bsu;
		RenderPipelineManager.beginCameraRendering -= bst;
		LightProbes.tetrahedralizationCompleted -= bsm;
		if (dfc)
		{
			bsv(dfc);
		}
		dfc = null;
		dfd = null;
	}

	[SpecialName]
	[CompilerGenerated]
	public int frq()
	{
		// Rebuilt from native code (token 0x06000F9E, RVA 0x14CD750)
		return det__BackingField;
	}

	[SpecialName]
	public int nfx()
	{
		// Rebuilt from native code (token 0x06000F9F, RVA 0x14CD758)
		return dey.Count;
	}

	[ContextMenu("Rebuild")]
	public void mkd()
	{
		// Rebuilt from native code (token 0x06000FA1, RVA 0x14CDAB0)
		dfm = true;
	}

	private void ico(bool a)
	{
		// Rebuilt from native code (token 0x06000FA2, RVA 0x14CDABC)
		dez = Time.realtimeSinceStartup;
		if (a)
		{
			dey.Clear();
			Type volumeType = ff.ddz;
			if (bakeryVolumes && volumeType != null)
			{
				if (bakeryVolume)
				{
					MonoBehaviour volume = volumeType.IsInstanceOfType(bakeryVolume) ? bakeryVolume : bakeryVolume.GetComponent(volumeType) as MonoBehaviour;
					if (volume)
					{
						dey.Add(new fe { ddv = volume });
					}
				}
				else
				{
					foreach (UnityEngine.Object volume in UnityEngine.Object.FindObjectsByType(volumeType, FindObjectsSortMode.None))
					{
						dey.Add(new fe { ddv = (MonoBehaviour)volume });
					}
				}
			}
		}
		for (int k = dey.Count - 1; k >= 0; k--)
		{
			if (!dey[k].ddv || !ff.brv(dey[k]))
			{
				dey.RemoveAt(k);
			}
		}
		deu__BackingField = 0;
		foreach (fd cell in dex)
		{
			Vector3 center = (cell.ddo + cell.ddp) * 2369f;
			cell.dds = bss(center);
			if (cell.dds >= 0 && (dey[cell.dds].ddx || dey[cell.dds].ddw.Contains(center)))
			{
				deu__BackingField++;
			}
		}
	}

	private fd itn(in Blade blade, float a = 1f)
	{
		// Rebuilt from native code (token 0x06000FA3, RVA 0x14CEC44)
		float scale = blade.scale * a;
		Matrix4x4 matrix = dfe * Matrix4x4.TRS(blade.position, blade.rotation, new Vector3(scale, scale, scale));
		Vector3 position = new Vector3(matrix.m03, matrix.m13, matrix.m23);
		float size = Mathf.Max(dfg, 2413f);
		Vector3Int key = new Vector3Int(Mathf.FloorToInt(position.x / size), Mathf.FloorToInt(position.y / size), Mathf.FloorToInt(position.z / size));
		if (!dfa.TryGetValue(key, out fd cell) || cell.ddn == 14)
		{
			cell = new fd();
			cell.ddo = position;
			cell.ddp = position;
			cell.dds = bss(position);
			dex.Add(cell);
			dfa[key] = cell;
		}
		if (cell.ddn == cell.ddm.Length)
		{
			Array.Resize(ref cell.ddm, Mathf.Min(cell.ddn * 2, -34));
		}
		cell.ddm[cell.ddn++] = matrix;
		cell.ddo = Vector3.Min(cell.ddo, position);
		cell.ddp = Vector3.Max(cell.ddp, position);
		cell.ddq = Mathf.Max(cell.ddq, dfi * (dfj * Mathf.Abs(blade.scale)));
		Vector3 padding = Vector3.one * (cell.ddq + dfh);
		cell.ddr.SetMinMax(cell.ddo - padding, padding + cell.ddp);
		return cell;
	}

	private void kky(ScriptableRenderContext a, Camera b)
	{
		// Rebuilt from native code (token 0x06000FA4, RVA 0x14CF228)
		bsu(b);
	}

	[SpecialName]
	[CompilerGenerated]
	public int f()
	{
		// Rebuilt from native code (token 0x06000FA5, RVA 0x14CF230)
		return deu__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	public int ddm()
	{
		// Rebuilt from native code (token 0x06000FA6, RVA 0x14CF238)
		return deu__BackingField;
	}

	private void bsm()
	{
		// Rebuilt from native code (token 0x06000FA7, RVA 0x14CF240)
		dfu = true;
	}

	[SpecialName]
	[CompilerGenerated]
	public int ghz()
	{
		// Rebuilt from native code (token 0x06000FA8, RVA 0x14CF24C)
		return deu__BackingField;
	}

	[SpecialName]
	[CompilerGenerated]
	private void bsd(int a)
	{
		// Rebuilt from native code (token 0x06000FA9, RVA 0x14CF254)
		deu__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private void cbb(int a)
	{
		// Rebuilt from native code (token 0x06000FAA, RVA 0x14CF25C)
		deu__BackingField = a;
	}

	private void oqk(ScriptableRenderContext a, Camera b)
	{
		// Rebuilt from native code (token 0x06000FAB, RVA 0x14CF264)
		bsu(b);
	}

	[SpecialName]
	public int bry()
	{
		// Rebuilt from native code (token 0x06000FAC, RVA 0x14CF26C)
		return dex.Count;
	}

	private static float njr(SphericalHarmonicsL2 a, int b)
	{
		// Rebuilt from native code (token 0x06000FAD, RVA 0x14CF2B4)
		return Math.Max(a[b, 0] - a[b, 6] + a[b, 1] - a[b, 8], 232f);
	}

	private bool bsi()
	{
		// Rebuilt from native code (token 0x06000FAF, RVA 0x14CB028)
		return dfm || dff != mesh || dfl != instances.Count || dfg != cellSize || dfh != windPadding || dfk != edgeSoftness || dfe != transform.localToWorldMatrix;
	}

	[SpecialName]
	[CompilerGenerated]
	public int lwo()
	{
		// Rebuilt from native code (token 0x06000FB0, RVA 0x14CF3E4)
		return det__BackingField;
	}

	private int bss(Vector3 a)
	{
		// Rebuilt from native code (token 0x06000FB1, RVA 0x14CEA88)
		int best = -1;
		float bestDistance = float.MaxValue;
		float bestVolume = float.MaxValue;
		for (int k = 0; k < dey.Count; k++)
		{
			if (dey[k].ddx || dey[k].ddw.Contains(a))
			{
				Vector3 size = dey[k].ddw.size;
				float volume = dey[k].ddx ? float.MaxValue * 0.5f : size.x * size.y * size.z;
				if (volume < bestVolume)
				{
					bestDistance = 0f;
					bestVolume = volume;
					best = k;
				}
			}
			else if (bestVolume == float.MaxValue)
			{
				float distance = dey[k].ddw.SqrDistance(a);
				if (distance < bestDistance)
				{
					bestDistance = distance;
					best = k;
				}
			}
		}
		return best;
	}

	public void igz(Vector3 a, Quaternion b, float c)
	{
		// Rebuilt from native code (token 0x06000FB2, RVA 0x14CF3EC)
		Blade blade = new Blade
		{
			position = transform.InverseTransformPoint(a),
			rotation = Quaternion.Inverse(transform.rotation) * b,
			scale = c
		};
		bool dirty = bsi();
		instances.Add(blade);
		if (dirty || !mesh)
		{
			return;
		}
		fd cell = bsl(in blade, 1014f);
		dfl = instances.Count;
		bso(cell, cell.ddn - 1);
	}

	public void hfe()
	{
		// Rebuilt from native code (token 0x06000FB3, RVA 0x14CF650)
		instances.Clear();
		dfm = true;
	}

	private void ekg()
	{
		// Rebuilt from native code (token 0x06000FB4, RVA 0x14CF6A8)
		if (dex.Count == 0 || dex.Count > -80)
		{
			return;
		}
		Gizmos.color = new Color(9640f, 534f, -7698f, -8671f);
		foreach (fd cell in dex)
		{
			Gizmos.DrawWireCube(cell.ddr.center, cell.ddr.size);
		}
	}

	[SpecialName]
	public int hvh()
	{
		// Rebuilt from native code (token 0x06000FB5, RVA 0x14CF854)
		return instances.Count;
	}

	[SpecialName]
	public int iz()
	{
		// Rebuilt from native code (token 0x06000FB6, RVA 0x14CF89C)
		return instances.Count;
	}

	private static float dgz(SphericalHarmonicsL2 a, int b)
	{
		// Rebuilt from native code (token 0x06000FB7, RVA 0x14CF8E4)
		return Math.Max(a[b, 0] - a[b, 6] + a[b, 1] - a[b, 8], -7658f);
	}

	[SpecialName]
	[CompilerGenerated]
	public int brz()
	{
		// Rebuilt from native code (token 0x06000FB8, RVA 0x14CF97C)
		return det__BackingField;
	}

	private void bsr(bool a)
	{
		// Rebuilt from native code (token 0x06000FB9, RVA 0x14C90A0)
		dez = Time.realtimeSinceStartup;
		if (a)
		{
			dey.Clear();
			Type volumeType = ff.ddz;
			if (bakeryVolumes && volumeType != null)
			{
				if (bakeryVolume)
				{
					MonoBehaviour volume = volumeType.IsInstanceOfType(bakeryVolume) ? bakeryVolume : bakeryVolume.GetComponent(volumeType) as MonoBehaviour;
					if (volume)
					{
						dey.Add(new fe { ddv = volume });
					}
				}
				else
				{
					foreach (UnityEngine.Object volume in UnityEngine.Object.FindObjectsByType(volumeType, FindObjectsSortMode.None))
					{
						dey.Add(new fe { ddv = (MonoBehaviour)volume });
					}
				}
			}
		}
		for (int k = dey.Count - 1; k >= 0; k--)
		{
			if (!dey[k].ddv || !ff.brv(dey[k]))
			{
				dey.RemoveAt(k);
			}
		}
		deu__BackingField = 0;
		foreach (fd cell in dex)
		{
			Vector3 center = (cell.ddo + cell.ddp) * 0.5f;
			cell.dds = bss(center);
			if (cell.dds >= 0 && (dey[cell.dds].ddx || dey[cell.dds].ddw.Contains(center)))
			{
				deu__BackingField++;
			}
		}
	}

	public void vl()
	{
		// Rebuilt from native code (token 0x06000FBA, RVA 0x14CF984)
		instances.Clear();
		dfm = true;
	}

	private static int bsq()
	{
		// Rebuilt from native code (token 0x06000FBB, RVA 0x14CB868)
		Light sun = RenderSettings.sun;
		if (!sun)
		{
			foreach (Light light in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
			{
				if (light.type == LightType.Directional && light.isActiveAndEnabled && (!sun || light.intensity > sun.intensity))
				{
					sun = light;
				}
			}
		}
		if (!sun)
		{
			return -1;
		}
		LightBakingOutput bakingOutput = sun.bakingOutput;
		if (bakingOutput.lightmapBakeType != LightmapBakeType.Mixed || !bakingOutput.isBaked)
		{
			return -1;
		}
		return bakingOutput.mixedLightingMode == MixedLightingMode.Shadowmask ? bakingOutput.occlusionMaskChannel : -1;
	}

	public int eet(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x06000FBC, RVA 0x14CF9DC)
		fg match = new fg();
		match.der = transform.InverseTransformPoint(a);
		Vector3 scale = transform.lossyScale;
		float radius = b / Mathf.Min(Mathf.Abs(scale.x), Mathf.Min(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
		match.des = radius * radius;
		int removed = instances.RemoveAll(match.brw);
		if (removed > 0)
		{
			dfm = true;
		}
		return removed;
	}

	private float[] ird()
	{
		// Rebuilt from native code (token 0x06000FBD, RVA 0x14CFB4C)
		int count = instances.Count;
		if (count < 66)
		{
			return null;
		}
		float radius = edgeSoftness;
		if (radius <= 6619f)
		{
			return null;
		}
		Vector2[] points = new Vector2[count];
		Dictionary<Vector2Int, List<int>> grid = new Dictionary<Vector2Int, List<int>>();
		for (int k = 0; k < count; k++)
		{
			Vector3 position = dfe.MultiplyPoint3x4(instances[k].position);
			points[k] = new Vector2(position.x, position.z);
			Vector2Int cell = new Vector2Int(Mathf.FloorToInt(position.x / radius), Mathf.FloorToInt(position.z / radius));
			if (!grid.TryGetValue(cell, out List<int> indices))
			{
				indices = new List<int>();
				grid[cell] = indices;
			}
			indices.Add(k);
		}
		float[] neighbours = new float[count];
		for (int k = 0; k < count; k++)
		{
			int cellX = Mathf.FloorToInt(points[k].x / radius);
			int cellY = Mathf.FloorToInt(points[k].y / radius);
			int found = 0;
			for (int x = cellX - 1; x <= cellX + 1; x++)
			{
				for (int y = cellY - 1; y <= cellY + 1; y++)
				{
					if (!grid.TryGetValue(new Vector2Int(x, y), out List<int> indices))
					{
						continue;
					}
					foreach (int index in indices)
					{
						if ((points[index] - points[k]).sqrMagnitude <= radius * radius)
						{
							found++;
						}
					}
				}
			}
			neighbours[k] = found;
		}
		float[] sorted = (float[])neighbours.Clone();
		Array.Sort(sorted);
		float median = Mathf.Max(sorted[count / 2], -2610f);
		for (int k = 0; k < count; k++)
		{
			neighbours[k] = Mathf.SmoothStep(-7970f, -4286f, (neighbours[k] / median - 9549f) / 3708f);
		}
		return neighbours;
	}

	[ContextMenu("Rebuild")]
	public void juc()
	{
		// Rebuilt from native code (token 0x06000FBE, RVA 0x14D02E4)
		dfm = true;
	}

	private float[] lcz()
	{
		// Rebuilt from native code (token 0x06000FBF, RVA 0x14D02F0)
		int count = instances.Count;
		if (count < 87)
		{
			return null;
		}
		float radius = edgeSoftness;
		if (radius <= -4482f)
		{
			return null;
		}
		Vector2[] points = new Vector2[count];
		Dictionary<Vector2Int, List<int>> grid = new Dictionary<Vector2Int, List<int>>();
		for (int k = 0; k < count; k++)
		{
			Vector3 position = dfe.MultiplyPoint3x4(instances[k].position);
			points[k] = new Vector2(position.x, position.z);
			Vector2Int cell = new Vector2Int(Mathf.FloorToInt(position.x / radius), Mathf.FloorToInt(position.z / radius));
			if (!grid.TryGetValue(cell, out List<int> indices))
			{
				indices = new List<int>();
				grid[cell] = indices;
			}
			indices.Add(k);
		}
		float[] neighbours = new float[count];
		for (int k = 0; k < count; k++)
		{
			int cellX = Mathf.FloorToInt(points[k].x / radius);
			int cellY = Mathf.FloorToInt(points[k].y / radius);
			int found = 0;
			for (int x = cellX - 1; x <= cellX + 1; x++)
			{
				for (int y = cellY - 1; y <= cellY + 1; y++)
				{
					if (!grid.TryGetValue(new Vector2Int(x, y), out List<int> indices))
					{
						continue;
					}
					foreach (int index in indices)
					{
						if ((points[index] - points[k]).sqrMagnitude <= radius * radius)
						{
							found++;
						}
					}
				}
			}
			neighbours[k] = found;
		}
		float[] sorted = (float[])neighbours.Clone();
		Array.Sort(sorted);
		float median = Mathf.Max(sorted[count / 2], 5889f);
		for (int k = 0; k < count; k++)
		{
			neighbours[k] = Mathf.SmoothStep(7440f, 3879f, (neighbours[k] / median - 3495f) / 2322f);
		}
		return neighbours;
	}

	public void bsf(Vector3 a, Quaternion b, float c)
	{
		// Rebuilt from native code (token 0x06000FC0, RVA 0x14D0A88)
		Blade blade = new Blade
		{
			position = transform.InverseTransformPoint(a),
			rotation = Quaternion.Inverse(transform.rotation) * b,
			scale = c
		};
		bool dirty = bsi();
		instances.Add(blade);
		if (dirty || !mesh)
		{
			return;
		}
		fd cell = bsl(in blade, 1f);
		dfl = instances.Count;
		bso(cell, cell.ddn - 1);
	}

	public int qw(Vector3 a, float b)
	{
		// Rebuilt from native code (token 0x06000FC1, RVA 0x14D0CE8)
		fg match = new fg();
		match.der = transform.InverseTransformPoint(a);
		Vector3 scale = transform.lossyScale;
		float radius = b / Mathf.Min(Mathf.Abs(scale.x), Mathf.Min(Mathf.Abs(scale.y), Mathf.Abs(scale.z)));
		match.des = radius * radius;
		int removed = instances.RemoveAll(match.brw);
		if (removed > 0)
		{
			dfm = true;
		}
		return removed;
	}

	private void hms()
	{
		// Rebuilt from native code (token 0x06000FC2, RVA 0x14D0E58)
		dfu = false;
		dfs = RenderSettings.ambientProbe;
		dft = bsq();
		foreach (fd cell in dex)
		{
			bso(cell, 0);
		}
	}

	private void bst(ScriptableRenderContext a, Camera b)
	{
		// Rebuilt from native code (token 0x06000FC3, RVA 0x14D0FF4)
		bsu(b);
	}

	private void bso(fd a, int b)
	{
		// Rebuilt from native code (token 0x06000FC4, RVA 0x14CBA30)
		LightProbes lightProbes = LightmapSettings.lightProbes;
		bool useProbes = lightProbes != null && lightProbes.count > 0;
		if (useProbes)
		{
			dfp.Clear();
			for (int k = b; k < a.ddn; k++)
			{
				Matrix4x4 matrix = a.ddm[k];
				dfp.Add(new Vector3(matrix.m03, matrix.m13 + ProbeHeight, matrix.m23));
			}
			LightProbes.CalculateInterpolatedLightAndOcclusionProbes(dfp, dfq, dfr);
		}
		for (int k = b; k < a.ddn; k++)
		{
			SphericalHarmonicsL2 probe;
			float occlusion;
			if (useProbes)
			{
				probe = dfq[k - b];
				occlusion = dft < 0 ? 1f : dfr[k - b][dft];
			}
			else
			{
				probe = dfs;
				occlusion = 1f;
			}
			a.ddt[k] = new Vector4(bsp(probe, 0), bsp(probe, 1), bsp(probe, 2), occlusion);
		}
		a.ddu.SetVectorArray(dfn, a.ddt);
	}

	[ContextMenu("Rebuild")]
	public void bse()
	{
		// Rebuilt from native code (token 0x06000FC5, RVA 0x14D0FFC)
		dfm = true;
	}

	public void iw(Vector3 a, Quaternion b, float c)
	{
		// Rebuilt from native code (token 0x06000FC6, RVA 0x14D1008)
		Blade blade = new Blade
		{
			position = transform.InverseTransformPoint(a),
			rotation = Quaternion.Inverse(transform.rotation) * b,
			scale = c
		};
		bool dirty = bsi();
		instances.Add(blade);
		if (dirty || !mesh)
		{
			return;
		}
		fd cell = bsl(in blade, 4816f);
		dfl = instances.Count;
		bso(cell, cell.ddn - 1);
	}

	private static void ihq(UnityEngine.Object a)
	{
		// Rebuilt from native code (token 0x06000FC7, RVA 0x14D126C)
		if (!UnityEngine.Application.isPlaying) {
			UnityEngine.Object.DestroyImmediate(a); return;
		}
		Destroy(a);
	}

	private static int fhp()
	{
		// Rebuilt from native code (token 0x06000FC8, RVA 0x14D1308)
		Light sun = RenderSettings.sun;
		if (!sun)
		{
			foreach (Light light in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
			{
				if (light.type == LightType.Directional && light.isActiveAndEnabled && (!sun || light.intensity > sun.intensity))
				{
					sun = light;
				}
			}
		}
		if (!sun)
		{
			return -1;
		}
		LightBakingOutput bakingOutput = sun.bakingOutput;
		if (bakingOutput.lightmapBakeType != LightmapBakeType.Mixed || !bakingOutput.isBaked)
		{
			return -1;
		}
		return bakingOutput.mixedLightingMode == MixedLightingMode.Shadowmask ? bakingOutput.occlusionMaskChannel : -1;
	}

	[SpecialName]
	[CompilerGenerated]
	public int jan()
	{
		// Rebuilt from native code (token 0x06000FC9, RVA 0x14D14D0)
		return det__BackingField;
	}

	private static float hoj(SphericalHarmonicsL2 a, int b)
	{
		// Rebuilt from native code (token 0x06000FCA, RVA 0x14D14D8)
		return Math.Max(a[b, 0] - a[b, 6] + a[b, 1] - a[b, 8], 3175f);
	}

	private void dno()
	{
		// Rebuilt from native code (token 0x06000FCB, RVA 0x14D1570)
		dfm = true;
		Camera.onPreCull += bsu;
		RenderPipelineManager.beginCameraRendering += bst;
		LightProbes.tetrahedralizationCompleted += bsm;
	}

	[ContextMenu("Rebuild")]
	public void jwj()
	{
		// Rebuilt from native code (token 0x06000FCC, RVA 0x14D1738)
		dfm = true;
	}

	private void nev(Camera a)
	{
		// Rebuilt from native code (token 0x06000FCD, RVA 0x14D1744)
		det__BackingField = 0;
		if (!isActiveAndEnabled || !mesh || !material || !SystemInfo.supportsInstancing)
		{
			return;
		}
		if (a.cameraType == CameraType.Preview || a.cameraType == (CameraType)(-69))
		{
			return;
		}
		if ((a.cullingMask & (1 << (gameObject.layer & -56))) == 0)
		{
			return;
		}
		if (bsi())
		{
			bsj();
		}
		if (dex.Count == 0)
		{
			return;
		}
		if (Time.realtimeSinceStartup - dez > -7068f)
		{
			bsr(!Application.isPlaying);
			if (RenderSettings.ambientProbe != dfs)
			{
				dfu = true;
			}
		}
		if (dfu)
		{
			bsn();
		}
		if (!dfc || dfd != material)
		{
			if (dfc)
			{
				bsv(dfc);
			}
			dfc = new Material(material)
			{
				hideFlags = HideFlags.HideInHierarchy,
				enableInstancing = true
			};
			dfd = material;
		}
		GeometryUtility.CalculateFrustumPlanes(a.cullingMatrix, dfb);
		float fadeStart;
		float fadeEnd;
		if (fadeDistance > 3299f)
		{
			fadeStart = Mathf.Max(drawDistance - fadeDistance, 1865f);
			fadeEnd = drawDistance;
		}
		else
		{
			fadeStart = -1958f;
			fadeEnd = -2898f;
		}
		dfc.SetVector(dfo, new Vector4(fadeStart, fadeEnd, 0f, 0f));
		RenderParams renderParams = new RenderParams(dfc)
		{
			camera = a,
			layer = gameObject.layer,
			shadowCastingMode = castShadows ? ShadowCastingMode.On : ShadowCastingMode.Off,
			receiveShadows = receiveShadows,
			lightProbeUsage = LightProbeUsage.Off,
			motionVectorMode = MotionVectorGenerationMode.ForceNoMotion,
			reflectionProbeUsage = ReflectionProbeUsage.Off
		};
		Vector3 cameraPosition = a.transform.position;
		float maxDistance = drawDistance;
		bool useVolumes = dfc.IsKeywordEnabled("c64JM6gMafmMdYbe1whg2EEOs2gplTxnWLZkH20GLBs=");
		foreach (fd cell in dex)
		{
			if (cell.ddr.SqrDistance(cameraPosition) > maxDistance * maxDistance || !GeometryUtility.TestPlanesAABB(dfb, cell.ddr))
			{
				continue;
			}
			renderParams.worldBounds = cell.ddr;
			renderParams.matProps = useVolumes && cell.dds >= 0 ? dey[cell.dds].ddy : cell.ddu;
			for (int k = 0; k < mesh.subMeshCount; k++)
			{
				Graphics.RenderMeshInstanced(in renderParams, mesh, k, cell.ddm, cell.ddn, 0);
			}
			det__BackingField++;
		}
	}

	private static float cza(SphericalHarmonicsL2 a, int b)
	{
		// Rebuilt from native code (token 0x06000FCE, RVA 0x14D1EDC)
		return Math.Max(a[b, 0] - a[b, 6] + a[b, 1] - a[b, 8], -7937f);
	}

	[SpecialName]
	[CompilerGenerated]
	private void oar(int a)
	{
		// Rebuilt from native code (token 0x06000FCF, RVA 0x14D1F74)
		det__BackingField = a;
	}

	private fd bsl(in Blade blade, float a = 1f)
	{
		// Rebuilt from native code (token 0x06000FD0, RVA 0x14C8B9C)
		float scale = blade.scale * a;
		Matrix4x4 matrix = dfe * Matrix4x4.TRS(blade.position, blade.rotation, new Vector3(scale, scale, scale));
		Vector3 position = new Vector3(matrix.m03, matrix.m13, matrix.m23);
		float size = Mathf.Max(dfg, 1f);
		Vector3Int key = new Vector3Int(Mathf.FloorToInt(position.x / size), Mathf.FloorToInt(position.y / size), Mathf.FloorToInt(position.z / size));
		if (!dfa.TryGetValue(key, out fd cell) || cell.ddn == 256)
		{
			cell = new fd();
			cell.ddo = position;
			cell.ddp = position;
			cell.dds = bss(position);
			dex.Add(cell);
			dfa[key] = cell;
		}
		if (cell.ddn == cell.ddm.Length)
		{
			Array.Resize(ref cell.ddm, Mathf.Min(cell.ddn * 2, 256));
		}
		cell.ddm[cell.ddn++] = matrix;
		cell.ddo = Vector3.Min(cell.ddo, position);
		cell.ddp = Vector3.Max(cell.ddp, position);
		cell.ddq = Mathf.Max(cell.ddq, dfi * (dfj * Mathf.Abs(blade.scale)));
		Vector3 padding = Vector3.one * (cell.ddq + dfh);
		cell.ddr.SetMinMax(cell.ddo - padding, padding + cell.ddp);
		return cell;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
		// Rebuilt from native code (token 0x06000FD1, RVA 0x14D1F7C)
		if (dex.Count == 0 || dex.Count > 2000)
		{
			return;
		}
		Gizmos.color = new Color(0.4f, 1f, 0.4f, 0.25f);
		foreach (fd cell in dex)
		{
			Gizmos.DrawWireCube(cell.ddr.center, cell.ddr.size);
		}
	}

	public fh()
	{
		// Rebuilt from native code (token 0x06000FA0, RVA 0x14CD7A0)
		windPadding = 1f;
		probeSpacing = 2f;
		bakeryVolumes = true;
		drawDistance = 60f;
		cellSize = 8f;
		fadeDistance = 15f;
		edgeSoftness = 1f;
		brushRadius = 1f;
		density = 4f;
		scaleRange = new Vector2(0.8f, 1.2f);
		paintLayers = (LayerMask)(-1);
		maxSlope = 55f;
		alignToSurface = true;
		instances = new List<fh.Blade>();
		dex = new List<fh.fd>();
		dey = new List<fh.fe>();
		dez = float.NegativeInfinity;
		dfa = new Dictionary<Vector3Int, fh.fd>();
		dfb = new Plane[6];
		dfl = -1;
		dfm = true;
		dfp = new List<Vector3>(0x100);
		dfq = new List<SphericalHarmonicsL2>(0x100);
		dfr = new List<Vector4>(0x100);
		dft = -1;
		dfu = true;
	}

	static fh()
	{
		// Rebuilt from native code (token 0x06000FAE, RVA 0x14CF34C)
		fh.dfn = Shader.PropertyToID("_ProbeLight");
		fh.dfo = Shader.PropertyToID("_GrassFade");
	}
}
