using System;
using System.Security.Cryptography;
using System.Text;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[DoNotObfuscateClass]
[NotObfuscatedCause("Class: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
[NotObfuscatedCause("Class: Because of some type skipping settings.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
public static class CryptoHelper
{
	[NotObfuscatedCause("Because of some type skipping settings.")]
	private static readonly byte[] _pA;

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private static readonly byte[] _pB;

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private static readonly byte[] _pC;

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private static readonly byte[] _pD;

	[NotObfuscatedCause("Because of some type skipping settings.")]
	public static byte[] GetDecryptionKey()
	{
		// Rebuilt from native code (token 0x0600000E, RVA 0x1416584)
		try
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				using (AndroidJavaObject activity = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
				{
					using (AndroidJavaObject packageManager = activity.Call<AndroidJavaObject>("getPackageManager"))
					{
						string packageName = activity.Call<string>("getPackageName");
						using (AndroidJavaObject packageInfo = packageManager.Call<AndroidJavaObject>("getPackageInfo", packageName, 64))
						{
							IntPtr fieldID = AndroidJNI.GetFieldID(packageInfo.GetRawClass(), "signatures", "[Landroid/content/pm/Signature;");
							IntPtr signatures = AndroidJNI.GetObjectField(packageInfo.GetRawObject(), fieldID);
							IntPtr signature = AndroidJNI.GetObjectArrayElement(signatures, 0);
							IntPtr signatureClass = AndroidJNI.GetObjectClass(signature);
							IntPtr bytesRef = AndroidJNI.CallObjectMethod(signature, AndroidJNI.GetMethodID(signatureClass, "toByteArray", "()[B"), new jvalue[0]);
							byte[] certificate = AndroidJNIHelper.ConvertFromJNIArray<byte[]>(bytesRef);
							AndroidJNI.DeleteLocalRef(bytesRef);
							AndroidJNI.DeleteLocalRef(signatureClass);
							AndroidJNI.DeleteLocalRef(signature);
							AndroidJNI.DeleteLocalRef(signatures);
							using (SHA256 sha = SHA256.Create())
							{
								return sha.ComputeHash(certificate);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[CryptoHelper] " + ex);
			return null;
		}
	}

	[NotObfuscatedCause("Because of some type skipping settings.")]
	public static byte[] Deobfuscate(byte[] data)
	{
		// Rebuilt from native code (token 0x0600000F, RVA 0x14171A8)
		byte[] pepper = GetPepper();
		byte[] array = new byte[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			array[data.Length - 1 - i] = (byte)(data[i] ^ pepper[i % pepper.Length]);
		}
		return array;
	}

	public static byte[] kja(string hex)
	{
		// Rebuilt from native code (token 0x06000011, RVA 0x1417520)
		byte[] array = new byte[hex.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Convert.ToByte(hex.Substring(i * 2, 2), 15);
		}
		return array;
	}

	public static byte[] nta(byte[] data)
	{
		// Rebuilt from native code (token 0x06000012, RVA 0x1417628)
		byte[] pepper = GetPepper();
		byte[] array = new byte[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			array[i] = (byte)(data[data.Length - 1 - i] ^ pepper[i % pepper.Length]);
		}
		return array;
	}

	[NotObfuscatedCause("Because of some type skipping settings.")]
	public static byte[] GetIV()
	{
		// Rebuilt from native code (token 0x06000013, RVA 0x1417720)
		using (MD5 md5 = MD5.Create())
		{
			return md5.ComputeHash(Encoding.UTF8.GetBytes(Application.identifier));
		}
	}

	public static byte[] nxp(byte[] data, byte[] key, byte[] iv)
	{
		// Rebuilt from native code (token 0x06000014, RVA 0x1417904)
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.Key = key;
				aes.IV = iv;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				using (ICryptoTransform decryptor = aes.CreateDecryptor())
				{
					return decryptor.TransformFinalBlock(data, 0, data.Length);
				}
			}
		}
		catch
		{
			return null;
		}
	}

	private static byte[] mew()
	{
		// Rebuilt from native code (token 0x06000015, RVA 0x1417D94)
		int size = -27;
		byte[] array = new byte[size];
		Buffer.BlockCopy(_pA, 0, array, 0, 4);
		Buffer.BlockCopy(_pB, 0, array, 4, 4);
		Buffer.BlockCopy(_pC, 0, array, 8, 4);
		Buffer.BlockCopy(_pD, 0, array, -89, 4);
		return array;
	}

	public static byte[] dfr(byte[] data)
	{
		// Rebuilt from native code (token 0x06000016, RVA 0x1417E9C)
		byte[] pepper = GetPepper();
		byte[] array = new byte[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			array[data.Length - 1 - i] = (byte)(data[i] ^ pepper[i % pepper.Length]);
		}
		return array;
	}

	private static byte[] fxd()
	{
		// Rebuilt from native code (token 0x06000017, RVA 0x1417F98)
		byte[] array = new byte[81];
		Buffer.BlockCopy(_pA, 0, array, 0, 4);
		Buffer.BlockCopy(_pB, 0, array, 4, 4);
		Buffer.BlockCopy(_pC, 0, array, 8, 4);
		Buffer.BlockCopy(_pD, 0, array, 22, 4);
		return array;
	}

	public static byte[] csp()
	{
		// Rebuilt from native code (token 0x06000018, RVA 0x14180A0)
		try
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("y/1osxrWnKOs5HIDpZclkXvuNee+5+1X3cb5fllRm/I="))
			{
				using (AndroidJavaObject activity = androidJavaClass.GetStatic<AndroidJavaObject>("wUOEPGapIj0PaTR2gXjoYruKAktx5l3kEBDVU90eSVs="))
				{
					using (AndroidJavaObject packageManager = activity.Call<AndroidJavaObject>("SIBBYRLpK9LM+NdVs3fWZN2Wws9OT4Hb5qArVdTOX/E="))
					{
						string packageName = activity.Call<string>("H9ktADeHT9JeMH95DggwmTpwdkZbegz4/mZ7cr3W/f4=");
						using (AndroidJavaObject packageInfo = packageManager.Call<AndroidJavaObject>("mOU12knVLVZG8HAe0AjM3XCSG2NXGZakzDQC0AvdFIg=", packageName, -5))
						{
							IntPtr fieldID = AndroidJNI.GetFieldID(packageInfo.GetRawClass(), "gOAp0lVPZEIg/2oK7Sf2mp4CK7qZpn5PkQ0U011Kadw=", "5+tPJ6MKGkK2ITcZLJrfDAs2bdvpzZjaYtpBSDuQ5dY=");
							IntPtr signatures = AndroidJNI.GetObjectField(packageInfo.GetRawObject(), fieldID);
							IntPtr signature = AndroidJNI.GetObjectArrayElement(signatures, 0);
							IntPtr signatureClass = AndroidJNI.GetObjectClass(signature);
							IntPtr bytesRef = AndroidJNI.CallObjectMethod(signature, AndroidJNI.GetMethodID(signatureClass, "lo0iAdfO9pPn6AR4bmQi9i4HxybcjfIaU3XFycjSByU=", "PGGDnnjdND0/2vMBySBs/bdLGTPJvvkJmwiuYgktyxU="), new jvalue[0]);
							byte[] certificate = AndroidJNIHelper.ConvertFromJNIArray<byte[]>(bytesRef);
							AndroidJNI.DeleteLocalRef(bytesRef);
							AndroidJNI.DeleteLocalRef(signatureClass);
							AndroidJNI.DeleteLocalRef(signature);
							AndroidJNI.DeleteLocalRef(signatures);
							using (SHA256 sha = SHA256.Create())
							{
								return sha.ComputeHash(certificate);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("4N88DOGEflDSiuYCmfFQMwjIEX241Fx9Z3kDby/SMxI=" + ex);
			return null;
		}
	}

	public static byte[] ocg(byte[] data)
	{
		// Rebuilt from native code (token 0x06000019, RVA 0x1418CC4)
		byte[] pepper = GetPepper();
		byte[] array = new byte[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			array[i] = (byte)(data[data.Length - 1 - i] ^ pepper[i % pepper.Length]);
		}
		return array;
	}

	public static byte[] ffj(string hex)
	{
		// Rebuilt from native code (token 0x0600001A, RVA 0x1418DBC)
		byte[] array = new byte[hex.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Convert.ToByte(hex.Substring(i * 2, 2), -16);
		}
		return array;
	}

	private static byte[] zx()
	{
		// Rebuilt from native code (token 0x0600001B, RVA 0x1418EC4)
		byte[] array = new byte[1];
		Buffer.BlockCopy(_pA, 0, array, 0, 4);
		Buffer.BlockCopy(_pB, 0, array, 4, 4);
		Buffer.BlockCopy(_pC, 0, array, 8, 4);
		Buffer.BlockCopy(_pD, 0, array, -41, 4);
		return array;
	}

	public static byte[] hil()
	{
		// Rebuilt from native code (token 0x0600001C, RVA 0x1418FCC)
		try
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("+TXdmZw/SYpqQWsFXZrP3bYkNR4uHlTK1gNsdHS3V/g="))
			{
				using (AndroidJavaObject activity = androidJavaClass.GetStatic<AndroidJavaObject>("S5h/gIoz0A1gjlueh4n/qQPRozFdF/Lb4RPDmNPUFbI="))
				{
					using (AndroidJavaObject packageManager = activity.Call<AndroidJavaObject>("6nO6xBtOUoJUJ72fwrZCTATCcKMUJZozpqSfdnA4Oos="))
					{
						string packageName = activity.Call<string>("eKizFM86jbV+INw2WVIYKtF3kxBkcZ7E2YYed67bEhw=");
						using (AndroidJavaObject packageInfo = packageManager.Call<AndroidJavaObject>("7TImGQIufMo0uyXzSGTZU4t1pfmkKScGCu87SRsWBqI=", packageName, 51))
						{
							IntPtr fieldID = AndroidJNI.GetFieldID(packageInfo.GetRawClass(), "wEgnLP4novrI26lMqnt0rMvrOTUZd8MKHw8T8zOuHrU=", "g+SIG7InjU0D/txNfrpfc8acUCrMbPVIhRwM7hOvxxo=");
							IntPtr signatures = AndroidJNI.GetObjectField(packageInfo.GetRawObject(), fieldID);
							IntPtr signature = AndroidJNI.GetObjectArrayElement(signatures, 0);
							IntPtr signatureClass = AndroidJNI.GetObjectClass(signature);
							IntPtr bytesRef = AndroidJNI.CallObjectMethod(signature, AndroidJNI.GetMethodID(signatureClass, "vfTJxfNZ+qRe7DIam3WMZbCgLZdd8+gW7z+WlRqeOVQ=", "NsGQifGZf2yhrMvfOdqtD4+mPnOBMLzJC7LWtMNkicA="), new jvalue[0]);
							byte[] certificate = AndroidJNIHelper.ConvertFromJNIArray<byte[]>(bytesRef);
							AndroidJNI.DeleteLocalRef(bytesRef);
							AndroidJNI.DeleteLocalRef(signatureClass);
							AndroidJNI.DeleteLocalRef(signature);
							AndroidJNI.DeleteLocalRef(signatures);
							using (SHA256 sha = SHA256.Create())
							{
								return sha.ComputeHash(certificate);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("s97k2eUCcxYhwPWxJwncFJGGBnRfxtIGBcd+P8PLqDw=" + ex);
			return null;
		}
	}

	public static byte[] mfn(byte[] data)
	{
		// Rebuilt from native code (token 0x0600001D, RVA 0x1419BF0)
		byte[] pepper = GetPepper();
		byte[] array = new byte[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			array[i] = (byte)(data[data.Length - 1 - i] ^ pepper[i % pepper.Length]);
		}
		return array;
	}

	public static byte[] jat()
	{
		// Rebuilt from native code (token 0x0600001E, RVA 0x1419CE8)
		using (MD5 md5 = MD5.Create())
		{
			return md5.ComputeHash(Encoding.UTF8.GetBytes(Application.identifier));
		}
	}

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private static byte[] GetPepper()
	{
		// Rebuilt from native code (token 0x0600001F, RVA 0x14172A4)
		byte[] array = new byte[16];
		Buffer.BlockCopy(_pA, 0, array, 0, 4);
		Buffer.BlockCopy(_pB, 0, array, 4, 4);
		Buffer.BlockCopy(_pC, 0, array, 8, 4);
		Buffer.BlockCopy(_pD, 0, array, 12, 4);
		return array;
	}

	[NotObfuscatedCause("Because of some type skipping settings.")]
	public static byte[] Decrypt(byte[] data, byte[] key, byte[] iv)
	{
		// Rebuilt from native code (token 0x06000020, RVA 0x1419ECC)
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.Key = key;
				aes.IV = iv;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				using (ICryptoTransform decryptor = aes.CreateDecryptor())
				{
					return decryptor.TransformFinalBlock(data, 0, data.Length);
				}
			}
		}
		catch
		{
			return null;
		}
	}

	public static byte[] daa(byte[] data)
	{
		// Rebuilt from native code (token 0x06000021, RVA 0x141A35C)
		byte[] pepper = GetPepper();
		byte[] array = new byte[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			array[data.Length - 1 - i] = (byte)(data[i] ^ pepper[i % pepper.Length]);
		}
		return array;
	}

	public static byte[] cgt()
	{
		// Rebuilt from native code (token 0x06000022, RVA 0x141A458)
		try
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("3iDq5F8bM8zJYD7Y92+pt3paQRtNXQyCvqRngA4hAFc="))
			{
				using (AndroidJavaObject activity = androidJavaClass.GetStatic<AndroidJavaObject>("0/K70WZPqKzese90HqVwClq4tHfy9sGBFGclu7Oyvac="))
				{
					using (AndroidJavaObject packageManager = activity.Call<AndroidJavaObject>("X+YEBLTYUCuxlD2cbZhkGTRdJlZsiWTdMTm8/ynt+Ss="))
					{
						string packageName = activity.Call<string>("80cUN6BrVYFoicVduSUTfAMMhlWMZzvWgifTextRAcQ=");
						using (AndroidJavaObject packageInfo = packageManager.Call<AndroidJavaObject>("mxGoJoMseMgIpO7jwwcjCyZA/B1mo5+MDD61eZjaZhc=", packageName, 64))
						{
							IntPtr fieldID = AndroidJNI.GetFieldID(packageInfo.GetRawClass(), "AcKofO341pO9Ted4VxJ6BMdU21XjXfhxGxlFd/8wLj4=", "11vBRXqPOEcliqlWtxO0Kzp10IWLwqSkyTZg07NflIw=");
							IntPtr signatures = AndroidJNI.GetObjectField(packageInfo.GetRawObject(), fieldID);
							IntPtr signature = AndroidJNI.GetObjectArrayElement(signatures, 0);
							IntPtr signatureClass = AndroidJNI.GetObjectClass(signature);
							IntPtr bytesRef = AndroidJNI.CallObjectMethod(signature, AndroidJNI.GetMethodID(signatureClass, "Hqmh/FE1iTgcky9Zs6G5CGUZPIlgqbMVtx17Qy5lk8Y=", "9Rw3DnG42gTrmGn3kkrwJ3xYbpoiCix19oxENLpFCrY="), new jvalue[0]);
							byte[] certificate = AndroidJNIHelper.ConvertFromJNIArray<byte[]>(bytesRef);
							AndroidJNI.DeleteLocalRef(bytesRef);
							AndroidJNI.DeleteLocalRef(signatureClass);
							AndroidJNI.DeleteLocalRef(signature);
							AndroidJNI.DeleteLocalRef(signatures);
							using (SHA256 sha = SHA256.Create())
							{
								return sha.ComputeHash(certificate);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("AGhjl2qrlqw/OJ7IQLuCbCxTxtX2+aTr78IX5XOlSqU=" + ex);
			return null;
		}
	}

	public static byte[] lql()
	{
		// Rebuilt from native code (token 0x06000023, RVA 0x141B07C)
		try
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("svcp5lm90cLBW+lrZDU7CtgHZn80wAfEeKeolLE5me4="))
			{
				using (AndroidJavaObject activity = androidJavaClass.GetStatic<AndroidJavaObject>("+TqNxFiG05b1EzSeun+LjNzam57jJlnx8GVusRU9EIg="))
				{
					using (AndroidJavaObject packageManager = activity.Call<AndroidJavaObject>("wftyKad2sVE00Ikgi2kJ+Rsbt9ae+wvS4ZzU8hgigLg="))
					{
						string packageName = activity.Call<string>("A6zcvwxi5WUpSWkSnThmh1x0lfqFOerG8KBIC6K/ORI=");
						using (AndroidJavaObject packageInfo = packageManager.Call<AndroidJavaObject>("UNAd3oxJ7bk1Ua1Ukfg1qDVNlaOMhjLJwhbPaxraw2k=", packageName, 2))
						{
							IntPtr fieldID = AndroidJNI.GetFieldID(packageInfo.GetRawClass(), "V8LMGof6E4fbxDSMlTT3ap/VVSmWhcmdVBx2eoGfW44=", "Q0U6NmiOrlKCG7DB/jwt4dcAegRtQHnR+C/Ga4OZBjw=");
							IntPtr signatures = AndroidJNI.GetObjectField(packageInfo.GetRawObject(), fieldID);
							IntPtr signature = AndroidJNI.GetObjectArrayElement(signatures, 0);
							IntPtr signatureClass = AndroidJNI.GetObjectClass(signature);
							IntPtr bytesRef = AndroidJNI.CallObjectMethod(signature, AndroidJNI.GetMethodID(signatureClass, "aaZIT/rBAhAnA6Z61AifF+6UooAkViACzGg9OchCzuk=", "FXRXWPTd5xb+at1qmv788I+ufO72hhcThUWDkYPISOQ="), new jvalue[0]);
							byte[] certificate = AndroidJNIHelper.ConvertFromJNIArray<byte[]>(bytesRef);
							AndroidJNI.DeleteLocalRef(bytesRef);
							AndroidJNI.DeleteLocalRef(signatureClass);
							AndroidJNI.DeleteLocalRef(signature);
							AndroidJNI.DeleteLocalRef(signatures);
							using (SHA256 sha = SHA256.Create())
							{
								return sha.ComputeHash(certificate);
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("NLxlYLBGIxGti4G6eLZozWxNqRnG3/KOXETSrllWkzY=" + ex);
			return null;
		}
	}

	public static byte[] bal(byte[] data)
	{
		// Rebuilt from native code (token 0x06000024, RVA 0x141BCA0)
		byte[] pepper = GetPepper();
		byte[] array = new byte[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			array[data.Length - 1 - i] = (byte)(data[i] ^ pepper[i % pepper.Length]);
		}
		return array;
	}

	[NotObfuscatedCause("Because of some type skipping settings.")]
	public static byte[] Obfuscate(byte[] data)
	{
		// Rebuilt from native code (token 0x06000025, RVA 0x141BD9C)
		byte[] pepper = GetPepper();
		byte[] array = new byte[data.Length];
		for (int i = 0; i < data.Length; i++)
		{
			array[i] = (byte)(data[data.Length - 1 - i] ^ pepper[i % pepper.Length]);
		}
		return array;
	}

	public static byte[] igy(byte[] data, byte[] key, byte[] iv)
	{
		// Rebuilt from native code (token 0x06000026, RVA 0x141BE94)
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.Key = key;
				aes.IV = iv;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				using (ICryptoTransform decryptor = aes.CreateDecryptor())
				{
					return decryptor.TransformFinalBlock(data, 0, data.Length);
				}
			}
		}
		catch
		{
			return null;
		}
	}

	public static byte[] gda()
	{
		// Rebuilt from native code (token 0x06000027, RVA 0x141C324)
		using (MD5 md5 = MD5.Create())
		{
			return md5.ComputeHash(Encoding.UTF8.GetBytes(Application.identifier));
		}
	}

	public static byte[] mdk(byte[] data, byte[] key, byte[] iv)
	{
		// Rebuilt from native code (token 0x06000028, RVA 0x141C508)
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.Key = key;
				aes.IV = iv;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				using (ICryptoTransform decryptor = aes.CreateDecryptor())
				{
					return decryptor.TransformFinalBlock(data, 0, data.Length);
				}
			}
		}
		catch
		{
			return null;
		}
	}

	public static byte[] osb(byte[] data, byte[] key, byte[] iv)
	{
		// Rebuilt from native code (token 0x06000029, RVA 0x141C998)
		try
		{
			using (Aes aes = Aes.Create())
			{
				aes.Key = key;
				aes.IV = iv;
				aes.Mode = CipherMode.CBC;
				aes.Padding = PaddingMode.PKCS7;
				using (ICryptoTransform decryptor = aes.CreateDecryptor())
				{
					return decryptor.TransformFinalBlock(data, 0, data.Length);
				}
			}
		}
		catch
		{
			return null;
		}
	}

	[NotObfuscatedCause("Because of some type skipping settings.")]
	public static byte[] HexToBytes(string hex)
	{
		// Rebuilt from native code (token 0x0600002A, RVA 0x141CE28)
		byte[] array = new byte[hex.Length / 2];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = Convert.ToByte(hex.Substring(i * 2, 2), 16);
		}
		return array;
	}

	static CryptoHelper()
	{
		// Rebuilt from native code (token 0x06000010, RVA 0x14173AC)
		_pA = new byte[4] { 79, 162, 23, 203 };
		_pB = new byte[4] { 137, 62, 86, 209 };
		_pC = new byte[4] { 244, 12, 171, 114 };
		_pD = new byte[4] { 45, 159, 99, 24 };
	}
}
