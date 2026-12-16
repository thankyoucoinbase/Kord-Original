using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

public class cz : MonoBehaviour
{
	private static readonly Color cog;

	private const float coh = 0.45f;

	private const float coi = 0.5f;

	private const string coj = "iVBORw0KGgoAAAANSUhEUgAAAFwAAAATCAYAAAAd4WrhAAAAAXNSR0IArs4c6QAAAARnQU1BAACxjwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAAAKISURBVFhH7ZcNceMwEIUDIARKoASOQBEUQRiUQSmEQjEcibIImFy/t37S6cd2rLk20+n5zWikfbtar54lOTns+Ga4Xq8vfwxT3wLU9Vs1qTf1M7ALfmfsgn8hqP+JBbxrIYLEXhIcs419oz3aHRBn37upANRRvIDv2XQA6mZeAW5WcKgj3Jl2kV+w/eCQgF3yaY2vNmXr2U8OyxBnX4DxbF12y/9KSzVeaNXzI6Gca3CoFvtsqgO+XEQZVz6wmX80vTmvgN0Jjplf5BzKHKbWkEUfqct0BWIudv+FSPuFX+aqB0UgsKlEZzrtqAdavH36N4cFxAnwJ1PKeyv2Zl7sTnDGmpcQa1A/mRGbT5qpAHzUxrCMzSKZErd5vUbSsT4JSuCA/PAE7LwI2XRlUXnXYuYTYiqQ5tPHYjUngibkXcR4NG8lOMPymnqJIAO7PGmxeJuyzxFktLF0Q3WZUuzytwV/TgrirSQwsbrDS3sFOYfGEzUVTDvZbAUcykt8K/jiGmRPdCB8Hmt+9XKgqtjRumx3eSvg/zLBBebEdUV/oqWj2O6s/0dwnP98paxBD3d8iC0wbj82Q3mJ+awrpf02bLpSluDQroYOBGQxQLwxuHz8BXF05cLiI6LGOAnQfZHhynt7NgZ6KG/B57sycUbayaVgOdZUAD42Gf0jLZ3GeB7DobrECfDrghNTHqVZOFSFVb9eGnS/YQXmlLt7tpiRvMTOCV692Bb486kytYZNPwtBVZe524ILxOnOqoRRs1l95DDbPwIaz4ot4C+P6uLRxL0pL3wnuACl3Tf6xyevkbGeV30DBLhNdU3eKa+pHYJ12YW5F6z3Lvi9YL13we8F670L/rNxOHwALY0PfH5xLUEAAAAASUVORK5CYII=";

	private static Sprite cok;

	private const string com = "Developer Public Key";

	private const string con = "developer.key";

	private static RSACryptoServiceProvider coo;

	private static RSACryptoServiceProvider cop;

	private static bool coq;

	private dk cor;

	private RealtimeAvatar cos;

	private dm cot;

	private SpriteRenderer cou;

	private string cov;

	private string cow;

	private long cox;

	private bool coy;

	private bool coz;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static bool SeeMine;

	public static string mwy(string a)
	{
		// Rebuilt from native code (token 0x060008E7, RVA 0x1546ECC)
		bbz();
		RSACryptoServiceProvider rsa = cop;
		if (rsa == null)
		{
			return null;
		}
		return Convert.ToBase64String(rsa.SignData(Encoding.UTF8.GetBytes(a), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
		// Rebuilt from native code (token 0x060008E9, RVA 0x1547400)
		Svyaz.Realtime realtime = cot ? cot.md() : null;
		if (!realtime || !realtime.hl() || realtime.hq() == null)
		{
			bcb(false);
			return;
		}
		bbz();
		bm room = realtime.hq();
		string bzs = room.bzs;
		long num = (long)(room.og() / 3600.0);
		bool flag = cot.mi();
		if (flag)
		{
			bbr(bzs, realtime.hs(), num);
			if (!SeeMine)
			{
				bcb(false);
				return;
			}
		}
		string text = cot.beu();
		if (text != cov || num != cox)
		{
			cov = text;
			cox = num;
			coy = bbs(text, bzs, cot.mg(), num);
			if (flag)
			{
				Debug.Log(coy ? "[DevTag] тест: подпись проверена - другие видят DEVELOPER. посмотри вверх (ПКМ) или в Scene view" : "[DevTag] тест: подпись НЕ прошла - другие НЕ видят. ключ есть? (Console: 'ключ есть')");
			}
		}
		bcb(coy);
	}

	private static string dmm(string a, int b, long c)
	{
		// Rebuilt from native code (token 0x060008EA, RVA 0x1547F38)
		return string.Format("muLMyjtXjzqhzOkdrAhydW3LFx61TGdjjno+P9fK3jo=", a, b, c);
	}

	private static bool bbs(string a, string b, int c, long d)
	{
		// Rebuilt from native code (token 0x060008EB, RVA 0x1547D74)
		if (coo == null || string.IsNullOrEmpty(a) || c < 0)
		{
			return false;
		}
		try
		{
			byte[] array = Convert.FromBase64String(a);
			return bbt(array, bbu(b, c, d)) || bbt(array, bbu(b, c, d - 1));
		}
		catch (Exception)
		{
			return false;
		}
	}

	[SpecialName]
	public static bool bbv()
	{
		// Rebuilt from native code (token 0x060008EC, RVA 0x1548218)
		bbz();
		return cop != null;
	}

	public static string vs(string a)
	{
		// Rebuilt from native code (token 0x060008ED, RVA 0x154827C)
		bbz();
		RSACryptoServiceProvider rsa = cop;
		if (rsa == null)
		{
			return null;
		}
		return Convert.ToBase64String(rsa.SignData(Encoding.UTF8.GetBytes(a), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
	}

	private static RSACryptoServiceProvider jzz(string a)
	{
		// Rebuilt from native code (token 0x060008EE, RVA 0x15483F8)
		try
		{
			RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
			rsa.PersistKeyInCsp = false;
			rsa.FromXmlString(a);
			return rsa;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("WcR0XYCIHfCui2w8ljZtm3A/59Q3MMkhuj8VgMf4t6U=" + ex.Message);
			return null;
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x060008EF, RVA 0x1548570)
		cor = GetComponent<dk>();
		cos = GetComponent<RealtimeAvatar>();
		cot = GetComponentInChildren<dm>(true);
	}

	private static string nzw(string a, int b, long c)
	{
		// Rebuilt from native code (token 0x060008F0, RVA 0x1548634)
		return string.Format("NMxBD7yOvboqt4ZfS9Zh7MvntC1k2E57aTvAGE9i1+4=", a, b, c);
	}

	private static string jtr(string a, int b, long c)
	{
		// Rebuilt from native code (token 0x060008F1, RVA 0x1548714)
		return string.Format("uq33/KidGB9ef+HDZiTbhskVSWRZUklogmleQFV/RII=", a, b, c);
	}

	public static bool nfn(string a, string b)
	{
		// Rebuilt from native code (token 0x060008F2, RVA 0x15487F4)
		bbz();
		if (coo == null || string.IsNullOrEmpty(b))
		{
			return false;
		}
		try
		{
			return bbt(Convert.FromBase64String(b), a);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static RSACryptoServiceProvider bca(string a)
	{
		// Rebuilt from native code (token 0x060008F3, RVA 0x154894C)
		try
		{
			RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
			rsa.PersistKeyInCsp = false;
			rsa.FromXmlString(a);
			return rsa;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[DevTag] плохой ключ: " + ex.Message);
			return null;
		}
	}

	private void bcb(bool a)
	{
		// Rebuilt from native code (token 0x060008F4, RVA 0x1547688)
		if (!a)
		{
			if (cou && cou.gameObject.activeSelf)
			{
				cou.gameObject.SetActive(false);
			}
			return;
		}
		if (!cou)
		{
			bcc();
		}
		if (!cou.gameObject.activeSelf)
		{
			cou.gameObject.SetActive(true);
		}
		Transform head = (cor && cor.head) ? cor.head : ((cos && cos.kg()) ? cos.kg() : transform);
		Transform viewer = (ev.bqf() && ev.bqf().headCollider) ? ev.bqf().headCollider.transform : (Camera.main ? Camera.main.transform : null);
		cou.transform.position = head.position + Vector3.up * coh;
		if (viewer)
		{
			cou.transform.rotation = Quaternion.LookRotation(cou.transform.position - viewer.position);
		}
	}

	private static void ds()
	{
		// Rebuilt from native code (token 0x060008F5, RVA 0x1548DD8)
		if (coq)
		{
			return;
		}
		coq = true;
		TextAsset textAsset = Resources.Load<TextAsset>("/nc717oGaW0jhTnA2um5566Sa3Zsm0RkS2id1AWC/Eo=");
		if (textAsset)
		{
			coo = bca(textAsset.text);
		}
		string path = bby();
		if (coo == null || !File.Exists(path))
		{
			return;
		}
		cop = bca(File.ReadAllText(path));
		RSACryptoServiceProvider rsa = cop;
		if (rsa != null && !bbt(rsa.SignData(Encoding.UTF8.GetBytes("s2s++nfTKjWcwQoNoT96tCNnEk7tJ99jM9aMUmiVaKE="), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1), "iO4Nb6u+b9toNtqqkDfCC+3psZ5vrl2Li9rGoUbXzAY="))
		{
			Debug.LogWarning("WWiEsjILCWT3N+a2TTTS/BOAZH/jyTLakYHj0PfOlJA=");
			cop = null;
		}
	}

	private static bool lg(byte[] a, string b)
	{
		// Rebuilt from native code (token 0x060008F6, RVA 0x1549200)
		return coo.VerifyData(Encoding.UTF8.GetBytes(b), a, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
	}

	public static string eig(string a)
	{
		// Rebuilt from native code (token 0x060008F7, RVA 0x1549320)
		bbz();
		RSACryptoServiceProvider rsa = cop;
		if (rsa == null)
		{
			return null;
		}
		return Convert.ToBase64String(rsa.SignData(Encoding.UTF8.GetBytes(a), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
	}

	private static string bbu(string a, int b, long c)
	{
		// Rebuilt from native code (token 0x060008F8, RVA 0x1548018)
		return string.Format("developer|{0}|{1}|{2}", a, b, c);
	}

	private static RSACryptoServiceProvider dns(string a)
	{
		// Rebuilt from native code (token 0x060008F9, RVA 0x154949C)
		try
		{
			RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
			rsa.PersistKeyInCsp = false;
			rsa.FromXmlString(a);
			return rsa;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("USeyD9ji30ymOMimPlcIyo3Gc00jjzapIbEnOWwpo1U=" + ex.Message);
			return null;
		}
	}

	private void cqe(string a, int b, long c)
	{
		// Rebuilt from native code (token 0x060008FA, RVA 0x1549614)
		if (cop == null)
		{
			return;
		}
		string text = bbu(a, b, c);
		if (text == cow && !string.IsNullOrEmpty(cot.beu()))
		{
			return;
		}
		cow = text;
		cot.bev(Convert.ToBase64String(cop.SignData(Encoding.UTF8.GetBytes(text), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)));
		if (!coz)
		{
			coz = true;
			Debug.Log("SAEWdrcafbNn8dj0kkkUcemoQJ16wTgALVLBKmn+b28=");
		}
	}

	[SpecialName]
	public bool ix()
	{
		// Rebuilt from native code (token 0x060008FB, RVA 0x1549890)
		return coy || (cot && cot.mi() && cow != null);
	}

	[SpecialName]
	public static bool fum()
	{
		// Rebuilt from native code (token 0x060008FC, RVA 0x1549930)
		bbz();
		return cop != null;
	}

	[SpecialName]
	private static string bby()
	{
		// Rebuilt from native code (token 0x060008FD, RVA 0x1549140)
		return Path.Combine(Application.persistentDataPath, con);
	}

	[SpecialName]
	public bool gky()
	{
		// Rebuilt from native code (token 0x060008FE, RVA 0x1549994)
		return coy || (cot && cot.mi() && cow != null);
	}

	[SpecialName]
	private static string me()
	{
		// Rebuilt from native code (token 0x060008FF, RVA 0x1549A34)
		return Path.Combine(Application.persistentDataPath, "PX+mvUuLUcl2ROsAUEcCpKga84K+3C5F2OQJwaK/pwA=");
	}

	public static bool bbx(string a, string b)
	{
		// Rebuilt from native code (token 0x06000900, RVA 0x1549AF4)
		bbz();
		if (coo == null || string.IsNullOrEmpty(b))
		{
			return false;
		}
		try
		{
			return bbt(Convert.FromBase64String(b), a);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static RSACryptoServiceProvider crp(string a)
	{
		// Rebuilt from native code (token 0x06000901, RVA 0x1549C4C)
		try
		{
			RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
			rsa.PersistKeyInCsp = false;
			rsa.FromXmlString(a);
			return rsa;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("oJB/GGusuLAsbiRUtHO3uR81oJXAOin6UqJAc5wptdM=" + ex.Message);
			return null;
		}
	}

	private static bool bbt(byte[] a, string b)
	{
		// Rebuilt from native code (token 0x06000902, RVA 0x15480F8)
		return coo.VerifyData(Encoding.UTF8.GetBytes(b), a, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
	}

	[SpecialName]
	private static string inx()
	{
		// Rebuilt from native code (token 0x06000903, RVA 0x1549DC4)
		return Path.Combine(Application.persistentDataPath, "QImwaW1x69IOykRnUKQHCR4GiwVQEkPYhGSvSRNnyQ0=");
	}

	private void gid(string a, int b, long c)
	{
		// Rebuilt from native code (token 0x06000904, RVA 0x1549E84)
		if (cop == null)
		{
			return;
		}
		string text = bbu(a, b, c);
		if (text == cow && !string.IsNullOrEmpty(cot.beu()))
		{
			return;
		}
		cow = text;
		cot.bev(Convert.ToBase64String(cop.SignData(Encoding.UTF8.GetBytes(text), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)));
		if (!coz)
		{
			coz = true;
			Debug.Log("JoK//SqdWsnaFlenPJVD3dHAOGBe7oGSq2hy8ctrp8E=");
		}
	}

	[SpecialName]
	private static string efn()
	{
		// Rebuilt from native code (token 0x06000905, RVA 0x154A100)
		return Path.Combine(Application.persistentDataPath, "+Bw7/Fb0xKHDG75qwC9utPnCtElTtUS3mKersTn5DcM=");
	}

	[SpecialName]
	public static bool jqq()
	{
		// Rebuilt from native code (token 0x06000906, RVA 0x154A1C0)
		bbz();
		return cop != null;
	}

	[SpecialName]
	public bool ccj()
	{
		// Rebuilt from native code (token 0x06000907, RVA 0x154A224)
		return coy || (cot && cot.mi() && cow != null);
	}

	private void bbr(string a, int b, long c)
	{
		// Rebuilt from native code (token 0x06000908, RVA 0x1547AF8)
		if (cop == null)
		{
			return;
		}
		string text = bbu(a, b, c);
		if (text == cow && !string.IsNullOrEmpty(cot.beu()))
		{
			return;
		}
		cow = text;
		cot.bev(Convert.ToBase64String(cop.SignData(Encoding.UTF8.GetBytes(text), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)));
		if (!coz)
		{
			coz = true;
			Debug.Log("[DevTag] ключ есть - все видят DEVELOPER над тобой");
		}
	}

	private static string cvk(string a, int b, long c)
	{
		// Rebuilt from native code (token 0x06000909, RVA 0x154A2C4)
		return string.Format("vnc8MGawPFljipThA0Kj3VMM4ikN+lt9xqaBzaRqx+A=", a, b, c);
	}

	private static bool e(string a, string b, int c, long d)
	{
		// Rebuilt from native code (token 0x0600090A, RVA 0x154A3A4)
		if (coo == null || string.IsNullOrEmpty(a) || c < 0)
		{
			return false;
		}
		try
		{
			byte[] array = Convert.FromBase64String(a);
			return bbt(array, bbu(b, c, d)) || bbt(array, bbu(b, c, d - 1));
		}
		catch (Exception)
		{
			return false;
		}
	}

	[SpecialName]
	public bool bbq()
	{
		// Rebuilt from native code (token 0x0600090B, RVA 0x154A568)
		return coy || (cot && cot.mi() && cow != null);
	}

	private static void doe()
	{
		// Rebuilt from native code (token 0x0600090C, RVA 0x154A608)
		if (coq)
		{
			return;
		}
		coq = true;
		TextAsset textAsset = Resources.Load<TextAsset>("EyVhS9N7OTzZzVjYNB2spGpM1oo8YVBg5WeCkCa2neo=");
		if (textAsset)
		{
			coo = bca(textAsset.text);
		}
		string path = bby();
		if (coo == null || !File.Exists(path))
		{
			return;
		}
		cop = bca(File.ReadAllText(path));
		RSACryptoServiceProvider rsa = cop;
		if (rsa != null && !bbt(rsa.SignData(Encoding.UTF8.GetBytes("yeM03UNdR3hJgQNg7QCw7BT9VVoqrC+x1ABlbPipFSI="), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1), "MG0OUOnPYQ0FXkG6Xu9y5LaWeylhQsAdtIIIQvfbf6A="))
		{
			Debug.LogWarning("bOAvgPFfAkWbR1TLanRT5I2BtWIt68DtrfGcZsYfFSo=");
			cop = null;
		}
	}

	private static void bbz()
	{
		// Rebuilt from native code (token 0x0600090D, RVA 0x1547048)
		if (coq)
		{
			return;
		}
		coq = true;
		TextAsset textAsset = Resources.Load<TextAsset>(com);
		if (textAsset)
		{
			coo = bca(textAsset.text);
		}
		string path = bby();
		if (coo == null || !File.Exists(path))
		{
			return;
		}
		cop = bca(File.ReadAllText(path));
		RSACryptoServiceProvider rsa = cop;
		if (rsa != null && !bbt(rsa.SignData(Encoding.UTF8.GetBytes("developer|test"), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1), "developer|test"))
		{
			Debug.LogWarning("[DevTag] developer.key не от этого открытого ключа (сделал новый?) - тега не будет");
			cop = null;
		}
	}

	public static string ojf(string a)
	{
		// Rebuilt from native code (token 0x0600090E, RVA 0x154A970)
		bbz();
		RSACryptoServiceProvider rsa = cop;
		if (rsa == null)
		{
			return null;
		}
		return Convert.ToBase64String(rsa.SignData(Encoding.UTF8.GetBytes(a), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
	}

	private static RSACryptoServiceProvider mlx(string a)
	{
		// Rebuilt from native code (token 0x0600090F, RVA 0x154AAEC)
		try
		{
			RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
			rsa.PersistKeyInCsp = false;
			rsa.FromXmlString(a);
			return rsa;
		}
		catch (Exception ex)
		{
			Debug.LogWarning("euOrSQSogp+XI/oS6kOMyC1Bzh0csMHwCe4nuqbffZQ=" + ex.Message);
			return null;
		}
	}

	public static string bbw(string a)
	{
		// Rebuilt from native code (token 0x06000910, RVA 0x154AC64)
		bbz();
		RSACryptoServiceProvider rsa = cop;
		if (rsa == null)
		{
			return null;
		}
		return Convert.ToBase64String(rsa.SignData(Encoding.UTF8.GetBytes(a), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
	}

	private void ha(string a, int b, long c)
	{
		// Rebuilt from native code (token 0x06000912, RVA 0x154ADF0)
		if (cop == null)
		{
			return;
		}
		string text = bbu(a, b, c);
		if (text == cow && !string.IsNullOrEmpty(cot.beu()))
		{
			return;
		}
		cow = text;
		cot.bev(Convert.ToBase64String(cop.SignData(Encoding.UTF8.GetBytes(text), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1)));
		if (!coz)
		{
			coz = true;
			Debug.Log("cd/l7hymkuSoljBoKJg2tEQbDTDM70w6haq1x3kA1do=");
		}
	}

	public static bool cju(string a, string b)
	{
		// Rebuilt from native code (token 0x06000913, RVA 0x154B06C)
		bbz();
		if (coo == null || string.IsNullOrEmpty(b))
		{
			return false;
		}
		try
		{
			return bbt(Convert.FromBase64String(b), a);
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool hzj(string a, string b)
	{
		// Rebuilt from native code (token 0x06000914, RVA 0x154B1C4)
		bbz();
		if (coo == null || string.IsNullOrEmpty(b))
		{
			return false;
		}
		try
		{
			return bbt(Convert.FromBase64String(b), a);
		}
		catch (Exception)
		{
			return false;
		}
	}

	[SpecialName]
	public static bool kwy()
	{
		// Rebuilt from native code (token 0x06000915, RVA 0x154B31C)
		bbz();
		return cop != null;
	}

	private static bool jyj(string a, string b, int c, long d)
	{
		// Rebuilt from native code (token 0x06000916, RVA 0x154B380)
		if (coo == null || string.IsNullOrEmpty(a) || c < 0)
		{
			return false;
		}
		try
		{
			byte[] array = Convert.FromBase64String(a);
			return bbt(array, bbu(b, c, d)) || bbt(array, bbu(b, c, d - 1));
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static void mxh()
	{
		// Rebuilt from native code (token 0x06000917, RVA 0x154B544)
		if (coq)
		{
			return;
		}
		coq = true;
		TextAsset textAsset = Resources.Load<TextAsset>("oU59v/LyV5M2jhru9LI/LiS0diUdcoAfQtIAwpx+fDE=");
		if (textAsset)
		{
			coo = bca(textAsset.text);
		}
		string path = bby();
		if (coo == null || !File.Exists(path))
		{
			return;
		}
		cop = bca(File.ReadAllText(path));
		RSACryptoServiceProvider rsa = cop;
		if (rsa != null && !bbt(rsa.SignData(Encoding.UTF8.GetBytes("KuzJJtUkm45dzvddpv+4Plw3omqfBMEuzV19H/KU97c="), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1), "EujDB+kZWf8Z6MdPeyN5QhrCZmTcEZIlK5pYd6Z7nMk="))
		{
			Debug.LogWarning("1z9LvjuwVELeolG3PHKzquQ7BS8uktsAVZ3cTsDhWJ0=");
			cop = null;
		}
	}

	private void bcc()
	{
		// Rebuilt from native code (token 0x06000918, RVA 0x1548AC4)
		GameObject gameObject = new GameObject("Developer Tag");
		gameObject.transform.SetParent(transform, false);
		if (!cok)
		{
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			texture2D.LoadImage(Convert.FromBase64String(coj));
			texture2D.filterMode = FilterMode.Point;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			cok = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0.5f, 0.5f), texture2D.width / coi);
		}
		cou = gameObject.AddComponent<SpriteRenderer>();
		cou.sprite = cok;
		cou.color = cog;
	}

	private static bool fwb(byte[] a, string b)
	{
		// Rebuilt from native code (token 0x06000919, RVA 0x154B8AC)
		return coo.VerifyData(Encoding.UTF8.GetBytes(b), a, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
	}

	private void gbo()
	{
		// Rebuilt from native code (token 0x0600091A, RVA 0x154B9CC)
		GameObject gameObject = new GameObject("pu6DBZIuJAvBpc0FzF7HqMIXD6RlZ4TFyGtFEwO5UI0=");
		gameObject.transform.SetParent(transform, false);
		if (!cok)
		{
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			texture2D.LoadImage(Convert.FromBase64String("3HwRypwwDWecL2dUhZ1zFNWA8ry3MpA+ab09J+kQCAg="));
			texture2D.filterMode = FilterMode.Point;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			cok = Sprite.Create(texture2D, new Rect(-1825f, 6959f, texture2D.width, texture2D.height), new Vector2(-9375f, -4554f), texture2D.width / -8997f);
		}
		cou = gameObject.AddComponent<SpriteRenderer>();
		cou.sprite = cok;
		cou.color = cog;
	}

	private void glm()
	{
		// Rebuilt from native code (token 0x0600091B, RVA 0x154BCF8)
		Svyaz.Realtime realtime = cot ? cot.md() : null;
		if (!realtime || !realtime.hl() || realtime.hq() == null)
		{
			bcb(false);
			return;
		}
		bbz();
		bm room = realtime.hq();
		string bzs = room.bzs;
		long num = (long)(room.og() / -4149.0);
		bool flag = cot.mi();
		if (flag)
		{
			bbr(bzs, realtime.hs(), num);
			if (!SeeMine)
			{
				bcb(false);
				return;
			}
		}
		string text = cot.beu();
		if (text != cov || num != cox)
		{
			cov = text;
			cox = num;
			coy = bbs(text, bzs, cot.mg(), num);
			if (flag)
			{
				Debug.Log(coy ? "rjsTKmiR2/8FKUiw4fOf4hi6AFy/vu7YpL7cFIUFU24=" : "Ur3IaekdYSl7HEYfGvgYhDdu466/eRgJjNWXXNUNjYs=");
			}
		}
		bcb(coy);
	}

	private void jlv()
	{
		// Rebuilt from native code (token 0x0600091C, RVA 0x154BF80)
		GameObject gameObject = new GameObject("DJIKqAg2/y9AK/cwPYPGlNWq69Jg3vPmfYsnXgBFdCM=");
		gameObject.transform.SetParent(transform, false);
		if (!cok)
		{
			Texture2D texture2D = new Texture2D(2, 2, TextureFormat.RGBA32, false);
			texture2D.LoadImage(Convert.FromBase64String("x9hzYLIPKVo/OnwRL7jShEK/aX5kepsuniMqfQ+gL/s="));
			texture2D.filterMode = FilterMode.Point;
			texture2D.wrapMode = TextureWrapMode.Clamp;
			cok = Sprite.Create(texture2D, new Rect(-4944f, -4332f, texture2D.width, texture2D.height), new Vector2(-3027f, 9069f), texture2D.width / -5428f);
		}
		cou = gameObject.AddComponent<SpriteRenderer>();
		cou.sprite = cok;
		cou.color = cog;
	}

	static cz()
	{
		// Rebuilt from native code (token 0x060008E8, RVA 0x15473B0)
		cog = new Color(1f, 0.1f, 0.1f, 1f);
	}

	public cz()
	{
		// Rebuilt from native code (token 0x06000911, RVA 0x154ADE0)
		cox = -1;
	}
}
