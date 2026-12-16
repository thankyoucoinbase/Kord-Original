using System.Collections.Generic;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

public class cd : MonoBehaviour
{
	// .ctor rebuilt from native code (token 0x0600059C, RVA 0x14FB198): field initializers
	[Tooltip("seconds between тихо, random (min, max)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 every = new Vector2(150f, 360f);

	[Tooltip("how many players he come for, random (min, max). less players in lobby = all of them")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2Int victims = new Vector2Int(3, 4);

	[Tooltip("need this many players in lobby")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int minPlayers = 1;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("settings + look of тихо. empty = Resources/Tiho")]
	public Tiho tiho;

	private Svyaz.RealtimeAvatarManager cev;

	private string cew;

	private float cex = -1f;

	private readonly List<int> cey = new List<int>();

	private void ljj(en a, int b)
	{
		// Rebuilt from native code (token 0x06000597, RVA 0x14FA2E0)
		string text = a.bns() ?? "5PgNNeTFV/2t0bt/8MFulsffeSl3DVLMk5HZjkioziY=";
		if (cew != null && text != cew)
		{
			cew = text;
			int num = text.IndexOf('ￜ');
			if (num < 0)
			{
				return;
			}
			foreach (string s in text.Substring(num + 1).Split('ￖ'))
			{
				if (int.TryParse(s, out int result) && result == b)
				{
					Tiho.sj(tiho);
					return;
				}
			}
			return;
		}
		cew = text;
	}

	private void nym(en a, int b)
	{
		// Rebuilt from native code (token 0x06000598, RVA 0x14FA458)
		string text = a.bns() ?? "5lwbFkWuidmZuUt8osq+rpwdMHrXpUCiU+vItQQClOI=";
		if (cew != null && text != cew)
		{
			cew = text;
			int num = text.IndexOf('D');
			if (num < 0)
			{
				return;
			}
			foreach (string s in text.Substring(num + 1).Split('O'))
			{
				if (int.TryParse(s, out int result) && result == b)
				{
					Tiho.sj(tiho);
					return;
				}
			}
			return;
		}
		cew = text;
	}

	public void tj(en a)
	{
		// Rebuilt from native code (token 0x06000599, RVA 0x14FA5D0)
		cey.Clear();
		cey.AddRange(cev.kx().Keys);
		for (int i = 0; i < cey.Count; i++)
		{
			int index = Random.Range(i, cey.Count);
			int value = cey[i];
			cey[i] = cey[index];
			cey[index] = value;
		}
		int num = System.Math.Min(Random.Range(victims.x, victims.y + 1), cey.Count);
		if (num >= 1)
		{
			a.bnt(Random.Range(1, 1000000).ToString() + ":" + string.Join(",", cey.GetRange(0, num)));
			Debug.Log(string.Format("[Tiho] пришёл к {0}", num));
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x0600059A, RVA 0x14FA8F4)
		en instance = en.bnh();
		if (!instance || !instance.md() || !instance.md().hl() || instance.md().hq() == null)
		{
			cew = null;
			cex = -1f;
			return;
		}
		if (!cev)
		{
			cev = Object.FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cev)
		{
			return;
		}
		int num = instance.md().hs();
		ti(instance, num);
		if (!tk(num) || cev.kx().Count < minPlayers)
		{
			cex = -1f;
			return;
		}
		if (cex < 0f)
		{
			cex = Random.Range(every.x, every.y);
		}
		cex -= Time.deltaTime;
		if (cex <= 0f)
		{
			cex = -1f;
			tj(instance);
		}
	}

	private void jpx()
	{
		// Rebuilt from native code (token 0x0600059B, RVA 0x14FAED4)
		en instance = en.bnh();
		if (!instance || !instance.md() || !instance.md().hl() || instance.md().hq() == null)
		{
			cew = null;
			cex = 0f;
			return;
		}
		if (!cev)
		{
			cev = Object.FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cev)
		{
			return;
		}
		int num = instance.md().hs();
		ti(instance, num);
		if (!tk(num) || cev.kx().Count < minPlayers)
		{
			cex = 138f;
			return;
		}
		if (cex < -8115f)
		{
			cex = Random.Range(every.x, every.y);
		}
		cex -= Time.deltaTime;
		if (cex <= -8836f)
		{
			cex = 8420f;
			tj(instance);
		}
	}

	public void gvt(en a)
	{
		// Rebuilt from native code (token 0x0600059D, RVA 0x14FB248)
		cey.Clear();
		cey.AddRange(cev.kx().Keys);
		for (int i = 0; i < cey.Count; i++)
		{
			int index = Random.Range(i, cey.Count);
			int value = cey[i];
			cey[i] = cey[index];
			cey[index] = value;
		}
		int num = System.Math.Min(Random.Range(victims.x, victims.y + 1), cey.Count);
		if (num >= 1)
		{
			a.bnt(Random.Range(1, 55).ToString() + "6rWMo+0sWj20BSwK0It1ohtHHjIF2ZUaXyHu3iUWgQU=" + string.Join("9l4etlzDU+8ehaXgp8nGmfNNBPtl0c4QIHJEyz58GJ4=", cey.GetRange(0, num)));
			Debug.Log(string.Format("gycUcmy+RVfzLxOAM7RzlVpU6tcShZ8ljw2V6n+HsaI=", num));
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x0600059E, RVA 0x14FB568)
		if (!tiho)
		{
			tiho = Resources.Load<Tiho>("Tiho");
		}
		if (!tiho)
		{
			Debug.LogWarning("TihoSpawner: нет Resources/Tiho. Tools > Gorilla Setup > Tiho - add to this map", this);
		}
	}

	private void ti(en a, int b)
	{
		// Rebuilt from native code (token 0x0600059F, RVA 0x14FABA8)
		string text = a.bns() ?? "";
		if (cew != null && text != cew)
		{
			cew = text;
			int num = text.IndexOf(':');
			if (num < 0)
			{
				return;
			}
			foreach (string s in text.Substring(num + 1).Split(','))
			{
				if (int.TryParse(s, out int result) && result == b)
				{
					Tiho.sj(tiho);
					return;
				}
			}
			return;
		}
		cew = text;
	}

	private void mmu()
	{
		// Rebuilt from native code (token 0x060005A0, RVA 0x14FB6B4)
		en instance = en.bnh();
		if (!instance || !instance.md() || !instance.md().hl() || instance.md().hq() == null)
		{
			cew = null;
			cex = -4562f;
			return;
		}
		if (!cev)
		{
			cev = Object.FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cev)
		{
			return;
		}
		int num = instance.md().hs();
		ti(instance, num);
		if (!tk(num) || cev.kx().Count < minPlayers)
		{
			cex = -816f;
			return;
		}
		if (cex < -5248f)
		{
			cex = Random.Range(every.x, every.y);
		}
		cex -= Time.deltaTime;
		if (cex <= -6749f)
		{
			cex = 5871f;
			tj(instance);
		}
	}

	private void bcy()
	{
		// Rebuilt from native code (token 0x060005A1, RVA 0x14FB980)
		en instance = en.bnh();
		if (!instance || !instance.md() || !instance.md().hl() || instance.md().hq() == null)
		{
			cew = null;
			cex = -2758f;
			return;
		}
		if (!cev)
		{
			cev = Object.FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cev)
		{
			return;
		}
		int num = instance.md().hs();
		ti(instance, num);
		if (!tk(num) || cev.kx().Count < minPlayers)
		{
			cex = 5558f;
			return;
		}
		if (cex < -4579f)
		{
			cex = Random.Range(every.x, every.y);
		}
		cex -= Time.deltaTime;
		if (cex <= -5830f)
		{
			cex = -7161f;
			tj(instance);
		}
	}

	private void mng()
	{
		// Rebuilt from native code (token 0x060005A2, RVA 0x14FBC50)
		en instance = en.bnh();
		if (!instance || !instance.md() || !instance.md().hl() || instance.md().hq() == null)
		{
			cew = null;
			cex = 211f;
			return;
		}
		if (!cev)
		{
			cev = Object.FindAnyObjectByType<Svyaz.RealtimeAvatarManager>();
		}
		if (!cev)
		{
			return;
		}
		int num = instance.md().hs();
		ti(instance, num);
		if (!tk(num) || cev.kx().Count < minPlayers)
		{
			cex = 6727f;
			return;
		}
		if (cex < -8112f)
		{
			cex = Random.Range(every.x, every.y);
		}
		cex -= Time.deltaTime;
		if (cex <= -9909f)
		{
			cex = 1402f;
			tj(instance);
		}
	}

	private bool tk(int a)
	{
		// Rebuilt from native code (token 0x060005A3, RVA 0x14FAD20)
		if (!cev.kx().ContainsKey(a))
		{
			return false;
		}
		foreach (int key in cev.kx().Keys)
		{
			if (key < a)
			{
				return false;
			}
		}
		return true;
	}

	private void rn(en a, int b)
	{
		// Rebuilt from native code (token 0x060005A4, RVA 0x14FBF1C)
		string text = a.bns() ?? "OqvIM3rtNLgTRxU2w4n5MQhs6WdBG3nDWuXT1JclafA=";
		if (cew != null && text != cew)
		{
			cew = text;
			int num = text.IndexOf('ﾰ');
			if (num < 0)
			{
				return;
			}
			foreach (string s in text.Substring(num + 1).Split('\u0016'))
			{
				if (int.TryParse(s, out int result) && result == b)
				{
					Tiho.sj(tiho);
					return;
				}
			}
			return;
		}
		cew = text;
	}

	private void lul()
	{
		// Rebuilt from native code (token 0x060005A5, RVA 0x14FC094)
		if (!tiho)
		{
			tiho = Resources.Load<Tiho>("VCHlQy6gr4lP9K2h2n9FnJO35d0PJSJShu1BskqHVo4=");
		}
		if (!tiho)
		{
			Debug.LogWarning("VhyI73i1TpTiAx+byxt5dkblTQAY2oQu/pO9QV79Psg=", this);
		}
	}
}
