using System;
using System.IO;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Rendering;

[NotObfuscatedCause("Class: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
[DoNotObfuscateClass]
[NotObfuscatedCause("Class: Because of some type skipping settings.")]
[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
public class EncryptionReference : MonoBehaviour
{
	// .ctor rebuilt from native code (token 0x06000043, RVA 0x141EB44): only calls the base constructor
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[NotObfuscatedCause("Because of some type skipping settings.")]
	public byte[] encryptedData;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[NotObfuscatedCause("Because of some type skipping settings.")]
	public bool isSkinned;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[NotObfuscatedCause("Because of some type skipping settings.")]
	public bool hasMeshCollider;

	[NotObfuscatedCause("Because of some type skipping settings.")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000042, RVA 0x141D90C)
		if (encryptedData == null || encryptedData.Length == 0)
		{
			return;
		}
		byte[] decryptionKey = CryptoHelper.GetDecryptionKey();
		byte[] iv = CryptoHelper.GetIV();
		if (decryptionKey == null)
		{
			Kill();
			return;
		}
		byte[] array = CryptoHelper.Decrypt(CryptoHelper.Deobfuscate(encryptedData), decryptionKey, iv);
		if (array == null)
		{
			Kill();
			return;
		}
		encryptedData = null;
		Mesh mesh = DeserializeMesh(array);
		if (mesh == null)
		{
			Kill();
			return;
		}
		if (isSkinned)
		{
			SkinnedMeshRenderer component = GetComponent<SkinnedMeshRenderer>();
			if (component != null)
			{
				component.sharedMesh = mesh;
			}
		}
		else
		{
			MeshFilter component2 = GetComponent<MeshFilter>();
			if (component2 != null)
			{
				component2.mesh = mesh;
			}
		}
		if (hasMeshCollider)
		{
			MeshCollider component3 = GetComponent<MeshCollider>();
			if (component3 != null)
			{
				component3.sharedMesh = null;
				component3.sharedMesh = mesh;
			}
		}
	}

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private static Mesh DeserializeMesh(byte[] data)
	{
		// Rebuilt from native code (token 0x06000044, RVA 0x141DBC8)
		try
		{
			using (MemoryStream input = new MemoryStream(data))
			{
				using (BinaryReader binaryReader = new BinaryReader(input))
				{
					Mesh mesh = new Mesh();
					int num = binaryReader.ReadInt32();
					if (num > 65535)
					{
						mesh.indexFormat = IndexFormat.UInt32;
					}
					Vector3[] array = new Vector3[num];
					for (int i = 0; i < num; i++)
					{
						array[i] = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
					}
					mesh.vertices = array;
					if (binaryReader.ReadBoolean())
					{
						Vector3[] array2 = new Vector3[num];
						for (int j = 0; j < num; j++)
						{
							array2[j] = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
						}
						mesh.normals = array2;
					}
					if (binaryReader.ReadBoolean())
					{
						Vector2[] array3 = new Vector2[num];
						for (int k = 0; k < num; k++)
						{
							array3[k] = new Vector2(binaryReader.ReadSingle(), binaryReader.ReadSingle());
						}
						mesh.uv = array3;
					}
					if (binaryReader.ReadBoolean())
					{
						Vector2[] array4 = new Vector2[num];
						for (int l = 0; l < num; l++)
						{
							array4[l] = new Vector2(binaryReader.ReadSingle(), binaryReader.ReadSingle());
						}
						mesh.uv2 = array4;
					}
					if (binaryReader.ReadBoolean())
					{
						Vector2[] array5 = new Vector2[num];
						for (int m = 0; m < num; m++)
						{
							array5[m] = new Vector2(binaryReader.ReadSingle(), binaryReader.ReadSingle());
						}
						mesh.uv3 = array5;
					}
					if (binaryReader.ReadBoolean())
					{
						Vector2[] array6 = new Vector2[num];
						for (int n = 0; n < num; n++)
						{
							array6[n] = new Vector2(binaryReader.ReadSingle(), binaryReader.ReadSingle());
						}
						mesh.uv4 = array6;
					}
					if (binaryReader.ReadBoolean())
					{
						Vector4[] array7 = new Vector4[num];
						for (int num2 = 0; num2 < num; num2++)
						{
							array7[num2] = new Vector4(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
						}
						mesh.tangents = array7;
					}
					if (binaryReader.ReadBoolean())
					{
						Color32[] array8 = new Color32[num];
						for (int num3 = 0; num3 < num; num3++)
						{
							array8[num3] = new Color32(binaryReader.ReadByte(), binaryReader.ReadByte(), binaryReader.ReadByte(), binaryReader.ReadByte());
						}
						mesh.colors32 = array8;
					}
					int num4 = binaryReader.ReadInt32();
					mesh.subMeshCount = num4;
					for (int num5 = 0; num5 < num4; num5++)
					{
						int num6 = binaryReader.ReadInt32();
						int[] array9 = new int[num6];
						for (int num7 = 0; num7 < num6; num7++)
						{
							array9[num7] = binaryReader.ReadInt32();
						}
						mesh.SetTriangles(array9, num5);
					}
					if (binaryReader.ReadBoolean())
					{
						int num8 = binaryReader.ReadInt32();
						Matrix4x4[] array10 = new Matrix4x4[num8];
						for (int num9 = 0; num9 < num8; num9++)
						{
							Matrix4x4 matrix4x = default(Matrix4x4);
							for (int num10 = 0; num10 < 16; num10++)
							{
								matrix4x[num10] = binaryReader.ReadSingle();
							}
							array10[num9] = matrix4x;
						}
						mesh.bindposes = array10;
						BoneWeight[] array11 = new BoneWeight[num];
						for (int num11 = 0; num11 < num; num11++)
						{
							array11[num11] = new BoneWeight
							{
								boneIndex0 = binaryReader.ReadInt32(),
								boneIndex1 = binaryReader.ReadInt32(),
								boneIndex2 = binaryReader.ReadInt32(),
								boneIndex3 = binaryReader.ReadInt32(),
								weight0 = binaryReader.ReadSingle(),
								weight1 = binaryReader.ReadSingle(),
								weight2 = binaryReader.ReadSingle(),
								weight3 = binaryReader.ReadSingle()
							};
						}
						mesh.boneWeights = array11;
					}
					mesh.RecalculateBounds();
					return mesh;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Decrypt failed: " + ex);
			return null;
		}
	}

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private static void Kill()
	{
		// Rebuilt from native code (token 0x06000045, RVA 0x141DB78)
		Application.Quit();
	}

	private static void giq()
	{
		// Rebuilt from native code (token 0x06000046, RVA 0x141EB4C)
		Application.Quit();
	}

	private static void ijq()
	{
		// Rebuilt from native code (token 0x06000047, RVA 0x141EB9C)
		Application.Quit();
	}

	private static void eek()
	{
		// Rebuilt from native code (token 0x06000048, RVA 0x141EBEC)
		Application.Quit();
	}

	private void nty()
	{
		// Rebuilt from native code (token 0x06000049, RVA 0x141EC3C)
		if (encryptedData == null || encryptedData.Length == 0)
		{
			return;
		}
		byte[] decryptionKey = CryptoHelper.GetDecryptionKey();
		byte[] iv = CryptoHelper.GetIV();
		if (decryptionKey == null)
		{
			Kill();
			return;
		}
		byte[] array = CryptoHelper.Decrypt(CryptoHelper.Deobfuscate(encryptedData), decryptionKey, iv);
		if (array == null)
		{
			Kill();
			return;
		}
		encryptedData = null;
		Mesh mesh = DeserializeMesh(array);
		if (mesh == null)
		{
			Kill();
			return;
		}
		if (isSkinned)
		{
			SkinnedMeshRenderer component = GetComponent<SkinnedMeshRenderer>();
			if (component != null)
			{
				component.sharedMesh = mesh;
			}
		}
		else
		{
			MeshFilter component2 = GetComponent<MeshFilter>();
			if (component2 != null)
			{
				component2.mesh = mesh;
			}
		}
		if (hasMeshCollider)
		{
			MeshCollider component3 = GetComponent<MeshCollider>();
			if (component3 != null)
			{
				component3.sharedMesh = null;
				component3.sharedMesh = mesh;
			}
		}
	}

	private static void egx()
	{
		// Rebuilt from native code (token 0x0600004A, RVA 0x141EEA8)
		Application.Quit();
	}
}
