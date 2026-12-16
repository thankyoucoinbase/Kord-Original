#if UNITY_EDITOR
// Not in the shipped game. Restores the original project's developer auth workflow: Tools > Gorilla Setup > Developer
// Key.
//
// The game authenticates two developer features with one RSA-2048 key pair (cz / DevTag):
//   private half   Application.persistentDataPath/developer.key       the developer's machine only, never shipped
//   public half    Assets/Resources/Developer Public Key.txt         shipped; every client verifies with it
// A developer badge is the PKCS#1 v1.5 SHA-256 signature of "developer|<room>|<actor>|<hour>" (cz.bbr); GunShock is
// the signature of "gunshock|<room>|<actor>|<target>|<time>" (ea.bhb). cz.bbz (setup) keeps the private key only when
// it can sign a probe and verify that signature against the embedded public key, so a mismatched pair silently
// disables the badge and GunShock for everyone.
//
// The shipped APK holds the public half only (a private key cannot be recovered from a build). This tool reports the
// state, verifies a pair, creates a new pair when the private half is missing, and installs a pair found elsewhere so
// a key recovered from an older machine can be brought back.
//
// Menu: Tools/Gorilla Setup/Developer Key/{Status and Verify, Create New Key Pair, Install Existing Key..., Open Key
// Folder}
// Batchmode (exit code 0 = installed and verified):
//   Unity.exe -batchmode -nographics -projectPath KORD -executeMethod DeveloperKeyTool.BatchStatus -quit
//   Unity.exe -batchmode -nographics -projectPath KORD -executeMethod DeveloperKeyTool.BatchCreate -quit
//   Unity.exe -batchmode -nographics -projectPath KORD -executeMethod DeveloperKeyTool.BatchVerify -quit
//
// The private key is copied to %KORD_DEVKEY_BACKUP% when that variable is set, else to <profile>/KordDevKeys. On a
// headset the game reads /sdcard/Android/data/com.pangames.kord/files/developer.key.
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class DeveloperKeyTool
{
	private const string PrivateKeyFileName = "developer.key";
	private const string PublicKeyFileName = "developer.public.txt";
	private const string PublicKeyAsset = "Assets/Resources/Developer Public Key.txt";
	private const string BackupVariable = "KORD_DEVKEY_BACKUP";
	private const string ProbeMessage = "developer|test";
	private const int KeySizeBits = 2048;
	private const int FingerprintBytes = 8;

	/// <summary>Where the game reads the private key: Application.persistentDataPath on the machine running the game.</summary>
	private static string PrivateKeyPath
	{
		get { return Path.Combine(Application.persistentDataPath, PrivateKeyFileName); }
	}

	/// <summary>The shipped public key asset (Assets/Resources/Developer Public Key.txt).</summary>
	private static string PublicKeyPath
	{
		get { return Path.Combine(Application.dataPath, "Resources/Developer Public Key.txt"); }
	}

	/// <summary>Copy of the pair kept outside the repository, so a wiped Library/ or machine does not lose it.</summary>
	private static string BackupFolder
	{
		get
		{
			string folder = Environment.GetEnvironmentVariable(BackupVariable);
			if (string.IsNullOrEmpty(folder))
			{
				folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "KordDevKeys");
			}
			return folder;
		}
	}

	private static string BackupPrivateKeyPath
	{
		get { return Path.Combine(BackupFolder, PrivateKeyFileName); }
	}

	private static string BackupPublicKeyPath
	{
		get { return Path.Combine(BackupFolder, PublicKeyFileName); }
	}

	[MenuItem("Tools/Gorilla Setup/Developer Key/Status and Verify")]
	private static void MenuStatus()
	{
		string report;
		bool ok = Inspect(out report);
		Debug.Log(report);
		EditorUtility.DisplayDialog("Developer key", report, "OK");
		if (ok)
		{
			return;
		}
		if (!File.Exists(PrivateKeyPath))
		{
			if (EditorUtility.DisplayDialog("Developer key", "No private key is installed.\n\nCreate a new pair now?",
				"Create", "Cancel"))
			{
				MenuCreate();
			}
			return;
		}
		if (EditorUtility.DisplayDialog("Developer key",
			"The installed key does not match " + PublicKeyAsset +
			".\n\nCreate a new pair and replace the embedded public key?", "Create", "Cancel"))
		{
			MenuCreate();
		}
	}

	[MenuItem("Tools/Gorilla Setup/Developer Key/Create New Key Pair")]
	private static void MenuCreate()
	{
		try
		{
			string report = Create(out bool verified);
			Debug.Log(report);
			EditorUtility.DisplayDialog("Developer key", report, "OK");
			if (!verified)
			{
				Debug.LogError("Developer key verification failed after creation.");
			}
		}
		catch (Exception e)
		{
			Debug.LogError("Developer key: " + e);
			EditorUtility.DisplayDialog("Developer key", "Failed: " + e.Message, "OK");
		}
	}

	[MenuItem("Tools/Gorilla Setup/Developer Key/Install Existing Key...")]
	private static void MenuInstall()
	{
		string source = EditorUtility.OpenFilePanel("developer.key (RSAKeyValue XML)", "", "key,txt,xml");
		if (string.IsNullOrEmpty(source))
		{
			return;
		}
		try
		{
			string report = Install(File.ReadAllText(source), out bool verified);
			Debug.Log(report);
			EditorUtility.DisplayDialog("Developer key", report, "OK");
			if (!verified)
			{
				Debug.LogError("Developer key verification failed after install.");
			}
		}
		catch (Exception e)
		{
			Debug.LogError("Developer key: " + e);
			EditorUtility.DisplayDialog("Developer key", "Failed: " + e.Message, "OK");
		}
	}

	[MenuItem("Tools/Gorilla Setup/Developer Key/Open Key Folder")]
	private static void MenuOpenFolder()
	{
		Directory.CreateDirectory(Application.persistentDataPath);
		EditorUtility.RevealInFinder(Application.persistentDataPath);
	}

	/// <summary>Reads the pair that is on disk now and verifies it the way cz.bbz does.</summary>
	/// <returns>True when a matching private key is installed and signs correctly.</returns>
	public static bool Inspect(out string report)
	{
		var lines = new List<string> { "Developer key", "  private key: " + PrivateKeyPath, "  public key:  " + PublicKeyPath,
			"  backup copy: " + BackupPrivateKeyPath };
		bool ok = false;
		try
		{
			RSAParameters publicKey = ParsePublic(File.ReadAllText(PublicKeyPath));
			lines.Add("  embedded public key fingerprint: " + Fingerprint(publicKey.Modulus));
			if (!File.Exists(PrivateKeyPath))
			{
				lines.Add("No private key installed: the developer badge and GunShock are off.");
				lines.Add("Create a pair, or install developer.key from the machine that made the embedded public key.");
			}
			else
			{
				RSAParameters privateKey = ParsePrivate(File.ReadAllText(PrivateKeyPath));
				lines.Add("  installed private key fingerprint: " + Fingerprint(privateKey.Modulus));
				byte[] probe = Encoding.UTF8.GetBytes(ProbeMessage);
				using (RSA signer = Import(privateKey))
				{
					byte[] signature = signer.SignData(probe, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
					using (RSA verifier = Import(publicKey))
					{
						ok = verifier.VerifyData(probe, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
					}
				}
				lines.Add(ok
					? "Pair verified: the badge and GunShock will authenticate."
					: "The private key does NOT match the embedded public key: cz.bbz drops it and both features stay off.");
				bool gamePath = VerifyLikeGame();
				lines.Add(gamePath
					? "The game's own reader (RSA.FromXmlString) accepts both files."
					: "The game's own reader (RSA.FromXmlString) rejects a file: check the XML.");
				ok &= gamePath;
			}
		}
		catch (Exception e)
		{
			lines.Add("Error: " + e.Message);
		}
		report = string.Join("\n", lines);
		return ok;
	}

	/// <summary>Creates a new pair, installs the private half and embeds the public half.</summary>
	public static string Create(out bool verified)
	{
		RSAParameters privateKey;
		using (RSA rsa = RSA.Create())
		{
			rsa.KeySize = KeySizeBits;
			privateKey = rsa.ExportParameters(true);
		}
		return "Created a " + KeySizeBits + "-bit key pair.\n" + Write(privateKey, out verified);
	}

	/// <summary>Installs a private key (XML text) and embeds its public half.</summary>
	public static string Install(string privateXml, out bool verified)
	{
		RSAParameters privateKey = ParsePrivate(privateXml);
		return "Installed the key from the existing pair.\n" + Write(privateKey, out verified);
	}

	/// <summary>Writes both halves, then verifies with the public half read back from the asset.</summary>
	private static string Write(RSAParameters privateKey, out bool verified)
	{
		var lines = new List<string>();
		File.WriteAllText(PrivateKeyPath, ToXml(privateKey), new UTF8Encoding(false));
		lines.Add("  written: " + PrivateKeyPath);
		var publicKey = new RSAParameters { Modulus = privateKey.Modulus, Exponent = privateKey.Exponent };
		try
		{
			Directory.CreateDirectory(BackupFolder);
			File.WriteAllText(BackupPrivateKeyPath, ToXml(privateKey), new UTF8Encoding(false));
			File.WriteAllText(BackupPublicKeyPath, ToXml(publicKey), new UTF8Encoding(false));
			lines.Add("  written: " + BackupPrivateKeyPath);
		}
		catch (Exception e)
		{
			lines.Add("  backup copy failed: " + e.Message);
		}
		File.WriteAllText(PublicKeyPath, ToXml(publicKey), new UTF8Encoding(false));
		AssetDatabase.ImportAsset(PublicKeyAsset, ImportAssetOptions.ForceUpdate);
		lines.Add("  written: " + PublicKeyAsset);
		lines.Add("  embedded public key fingerprint: " + Fingerprint(publicKey.Modulus));
		verified = VerifyInstalled();
		lines.Add(verified
			? "  signed " + ProbeMessage + " with the installed key and verified it against the embedded public key."
			: "  verification FAILED: the installed key does not match the embedded public key.");
		return string.Join("\n", lines);
	}

	private static bool VerifyInstalled()
	{
		try
		{
			RSAParameters privateKey = ParsePrivate(File.ReadAllText(PrivateKeyPath));
			RSAParameters publicKey = ParsePublic(File.ReadAllText(PublicKeyPath));
			byte[] probe = Encoding.UTF8.GetBytes(ProbeMessage);
			using (RSA signer = Import(privateKey))
			{
				byte[] signature = signer.SignData(probe, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
				using (RSA verifier = Import(publicKey))
				{
					return verifier.VerifyData(probe, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)
						&& VerifyLikeGame();
				}
			}
		}
		catch (Exception e)
		{
			Debug.LogError("Developer key verify: " + e.Message);
			return false;
		}
	}

	/// <summary>Signs and verifies exactly as cz.bbz does: RSA.FromXmlString on both files, PKCS#1 SHA-256.</summary>
	private static bool VerifyLikeGame()
	{
		try
		{
			byte[] probe = Encoding.UTF8.GetBytes(ProbeMessage);
			using (var signer = new RSACryptoServiceProvider())
			{
				signer.PersistKeyInCsp = false;
				signer.FromXmlString(File.ReadAllText(PrivateKeyPath));
				byte[] signature = signer.SignData(probe, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
				using (var verifier = new RSACryptoServiceProvider())
				{
					verifier.PersistKeyInCsp = false;
					verifier.FromXmlString(File.ReadAllText(PublicKeyPath));
					return verifier.VerifyData(probe, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
				}
			}
		}
		catch (Exception e)
		{
			Debug.LogError("Developer key (game path): " + e.Message);
			return false;
		}
	}

	/// <summary>Value of an RSAKeyValue element.</summary>
	private static byte[] ReadElement(string xml, string name)
	{
		Match m = Regex.Match(xml, "<" + name + ">([^<]+)</" + name + ">");
		if (!m.Success)
		{
			throw new FormatException("no <" + name + "> element");
		}
		return Convert.FromBase64String(m.Groups[1].Value.Trim());
	}

	private static RSAParameters ParsePublic(string xml)
	{
		return new RSAParameters { Modulus = ReadElement(xml, "Modulus"), Exponent = ReadElement(xml, "Exponent") };
	}

	private static RSAParameters ParsePrivate(string xml)
	{
		return new RSAParameters
		{
			Modulus = ReadElement(xml, "Modulus"),
			Exponent = ReadElement(xml, "Exponent"),
			P = ReadElement(xml, "P"),
			Q = ReadElement(xml, "Q"),
			DP = ReadElement(xml, "DP"),
			DQ = ReadElement(xml, "DQ"),
			InverseQ = ReadElement(xml, "InverseQ"),
			D = ReadElement(xml, "D"),
		};
	}

	/// <summary>Same layout as .NET's ToXmlString, which is what RSA.FromXmlString in the game parses.</summary>
	private static string ToXml(RSAParameters p)
	{
		var sb = new StringBuilder("<RSAKeyValue>");
		Append(sb, "Modulus", p.Modulus);
		Append(sb, "Exponent", p.Exponent);
		Append(sb, "P", p.P);
		Append(sb, "Q", p.Q);
		Append(sb, "DP", p.DP);
		Append(sb, "DQ", p.DQ);
		Append(sb, "InverseQ", p.InverseQ);
		Append(sb, "D", p.D);
		sb.Append("</RSAKeyValue>");
		return sb.ToString();
	}

	private static void Append(StringBuilder sb, string name, byte[] value)
	{
		if (value == null)
		{
			return;
		}
		sb.Append('<').Append(name).Append('>').Append(Convert.ToBase64String(value)).Append("</").Append(name).Append('>');
	}

	private static RSA Import(RSAParameters p)
	{
		RSA rsa = RSA.Create();
		rsa.ImportParameters(p);
		return rsa;
	}

	/// <summary>Short SHA-256 of the modulus, so two machines can be compared by eye.</summary>
	private static string Fingerprint(byte[] modulus)
	{
		using (SHA256 sha = SHA256.Create())
		{
			byte[] hash = sha.ComputeHash(modulus);
			var sb = new StringBuilder();
			for (int i = 0; i < FingerprintBytes && i < hash.Length; i++)
			{
				sb.Append(hash[i].ToString("x2"));
			}
			return sb.ToString();
		}
	}

	public static void BatchStatus()
	{
		string report;
		bool ok = Inspect(out report);
		Debug.Log(report);
		EditorApplication.Exit(ok ? 0 : 1);
	}

	public static void BatchCreate()
	{
		try
		{
			string report = Create(out bool verified);
			Debug.Log(report);
			EditorApplication.Exit(verified ? 0 : 1);
		}
		catch (Exception e)
		{
			Debug.LogError("Developer key: " + e);
			EditorApplication.Exit(1);
		}
	}

	public static void BatchVerify()
	{
		string report;
		bool ok = Inspect(out report);
		Debug.Log(report);
		EditorApplication.Exit(ok ? 0 : 1);
	}
}
#endif