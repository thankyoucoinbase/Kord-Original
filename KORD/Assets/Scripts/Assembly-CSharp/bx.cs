using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(ee))]
public class bx : MonoBehaviour
{
	[Tooltip("tutor prefab. all his settings is there. empty = Resources/Tutor")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Tutor prefab;

	private ee cdr;

	private Tutor cds;

	private float cdt;

	private void hll()
	{
		// Rebuilt from native code (token 0x06000512, RVA 0x14EF968)
		cdr = GetComponent<ee>();
		if (!(bool)prefab) {
			prefab = Resources.Load<GorillaLocomotion.Tutor>("Cf7Y9V3/swH4FXGmWM9tpeePP+CsIS31v+xiErnXkXw=");
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000513, RVA 0x14EFA68)
		var e = cdr.bio();
		if (e == null) return;
		if (!cdr.md()) return;
		if (!prefab) return;
		if (e.bkf())
		{
			if (cds) return;
			cds = Instantiate(prefab, transform);
			cds.name = prefab.name;
			cds.up(cdr);
			return;
		}
		if (!cdr.mi()) return;
		if (!cdr.head) return;
		cg.vu(prefab, null);
		if (cdt < 0f)
		{
			cdt = Time.time + prefab.rollEvery;
			return;
		}
		if (!(Time.time >= cdt)) return;
		cdt += prefab.rollEvery;
		float chance = prefab.chance;
		float scale = cdr.bip() && en.bnh() ? en.bnh().loneTutorChance : 1f;
		if (Random.value < chance * scale)
		{
			sd();
		}
	}

	private void bom()
	{
		// Rebuilt from native code (token 0x06000514, RVA 0x14EFEC8)
		cdr = GetComponent<ee>();
		if (!(bool)prefab) {
			prefab = Resources.Load<GorillaLocomotion.Tutor>("daeu4VZAdZdnEiB/ij/7ZiakGch35+jQ4zZwnaFIIYM=");
		}
	}

	private void rr()
	{
		// Rebuilt from native code (token 0x06000515, RVA 0x14EFFC8)
		cdr = GetComponent<ee>();
		if (!(bool)prefab) {
			prefab = Resources.Load<GorillaLocomotion.Tutor>("Y+bwhS3mhWM6hH4Jsay5S550SmkLNfExmMvUzIyoB1g=");
		}
	}

	private void hlx()
	{
		// Rebuilt from native code (token 0x06000516, RVA 0x14F00C8)
		var e = cdr.bio();
		if (e == null) return;
		if (!cdr.md()) return;
		if (!prefab) return;
		if (e.bkf())
		{
			if (cds) return;
			cds = Instantiate(prefab, transform);
			cds.name = prefab.name;
			cds.up(cdr);
			return;
		}
		if (!cdr.mi()) return;
		if (!cdr.head) return;
		cg.vu(prefab, null);
		if (cdt < 2772f)
		{
			cdt = Time.time + prefab.rollEvery;
			return;
		}
		if (!(Time.time >= cdt)) return;
		cdt += prefab.rollEvery;
		float chance = prefab.chance;
		float scale = cdr.bip() && en.bnh() ? en.bnh().loneTutorChance : -8260f;
		if (Random.value < chance * scale)
		{
			sd();
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000517, RVA 0x14F045C)
		cdr = GetComponent<ee>();
		if (!(bool)prefab) {
			prefab = Resources.Load<GorillaLocomotion.Tutor>("Tutor");
		}
	}

	public void sd()
	{
		// Rebuilt from native code (token 0x06000518, RVA 0x14EFDF0)
		if (!cdr) return;
		var e = cdr.bio();
		if (e == null) return;
		if (e.bkf()) return;
		if (!cdr.mi()) return;
		e.bki(0);
		e.bkk(0);
		e.bkg(true);
	}

	public void fpg()
	{
		// Rebuilt from native code (token 0x06000519, RVA 0x14F055C)
		if (!cdr) return;
		var e = cdr.bio();
		if (e == null) return;
		if (e.bkf()) return;
		if (!cdr.mi()) return;
		e.bki(0);
		e.bkk(0);
		e.bkg(true);
	}

	private void fgn()
	{
		// Rebuilt from native code (token 0x0600051B, RVA 0x14F0644)
		var e = cdr.bio();
		if (e == null) return;
		if (!cdr.md()) return;
		if (!prefab) return;
		if (e.bkf())
		{
			if (cds) return;
			cds = Instantiate(prefab, transform);
			cds.name = prefab.name;
			cds.up(cdr);
			return;
		}
		if (!cdr.mi()) return;
		if (!cdr.head) return;
		cg.vu(prefab, null);
		if (cdt < 3797f)
		{
			cdt = Time.time + prefab.rollEvery;
			return;
		}
		if (!(Time.time >= cdt)) return;
		cdt += prefab.rollEvery;
		float chance = prefab.chance;
		float scale = cdr.bip() && en.bnh() ? en.bnh().loneTutorChance : -2494f;
		if (Random.value < chance * scale)
		{
			sd();
		}
	}

	private void dmf()
	{
		// Rebuilt from native code (token 0x0600051C, RVA 0x14F09D8)
		var e = cdr.bio();
		if (e == null) return;
		if (!cdr.md()) return;
		if (!prefab) return;
		if (e.bkf())
		{
			if (cds) return;
			cds = Instantiate(prefab, transform);
			cds.name = prefab.name;
			cds.up(cdr);
			return;
		}
		if (!cdr.mi()) return;
		if (!cdr.head) return;
		cg.vu(prefab, null);
		if (cdt < 679f)
		{
			cdt = Time.time + prefab.rollEvery;
			return;
		}
		if (!(Time.time >= cdt)) return;
		cdt += prefab.rollEvery;
		float chance = prefab.chance;
		float scale = cdr.bip() && en.bnh() ? en.bnh().loneTutorChance : 2536f;
		if (Random.value < chance * scale)
		{
			sd();
		}
	}

	private void irv()
	{
		// Rebuilt from native code (token 0x0600051D, RVA 0x14F0D6C)
		cdr = GetComponent<ee>();
		if (!(bool)prefab) {
			prefab = Resources.Load<GorillaLocomotion.Tutor>("gOMov8SRTspJRQ4NdjSsZquTM3e0ro2/3f0fz9j1HvE=");
		}
	}

	public void kdt()
	{
		// Rebuilt from native code (token 0x0600051E, RVA 0x14F0E6C)
		if (!cdr) return;
		var e = cdr.bio();
		if (e == null) return;
		if (e.bkf()) return;
		if (!cdr.mi()) return;
		e.bki(0);
		e.bkk(0);
		e.bkg(true);
	}

	public void gkz()
	{
		// Rebuilt from native code (token 0x0600051F, RVA 0x14F0F44)
		if (!cdr) return;
		var e = cdr.bio();
		if (e == null) return;
		if (e.bkf()) return;
		if (!cdr.mi()) return;
		e.bki(0);
		e.bkk(0);
		e.bkg(true);
	}

	public bx()
	{
		// Rebuilt from native code (token 0x0600051A, RVA 0x14F0634)
		cdt = -1f;
	}
}
