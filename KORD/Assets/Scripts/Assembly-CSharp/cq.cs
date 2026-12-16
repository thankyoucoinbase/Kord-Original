using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

public class cq : MonoBehaviour
{
	[Tooltip("legacy Text (not TextMeshPro) that show the count")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Text text;

	[Tooltip("how many tags to open door")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int goal;

	[Tooltip("{0} = your tags, {1} = goal")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string format;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Door")]
	[Tooltip("animator of door. default state = idle")]
	public Animator door;

	[Tooltip("name of open state in animator (state name, not clip name)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string openState;

	[Tooltip("this get turned on when door open. put teleporter here and make it off in scene")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject[] enableOnOpen;

	[Tooltip("sound when door open, everybody hear it same loud on whole map. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip openSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float volume;

	private int clh;

	private bool cli;

	private bool clj;

	[ContextMenu("Test: +1 tag")]
	private void hn()
	{
		// Rebuilt from native code (token 0x060007C5, RVA 0x152F92C)
		if (!en.bnh())
		{
			Debug.LogWarning("PUadqtyi1RRjghkkV+iCDfYL3C39bA8t/jsQMg5WblA=", this);
			return;
		}
		en.bnh().bnp(en.bnh().bno() + 1);
	}

	[ContextMenu("Test: +1 tag")]
	private void gpp()
	{
		// Rebuilt from native code (token 0x060007C6, RVA 0x152FAC8)
		if (!en.bnh())
		{
			Debug.LogWarning("SKi9fdNIIrt1m101hspQouMSlvMt7lZZzcoDRo4VXAI=", this);
			return;
		}
		en.bnh().bnp(en.bnh().bno() + 1);
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Open(bool instant)
	{
		// Rebuilt from native code (token 0x060007C7, RVA 0x152FC64)
		cli = true;
		if (door)
		{
			door.Play(openState, 0, instant ? 1f : 0f);
		}
		foreach (GameObject gameObject in enableOnOpen)
		{
			if (gameObject)
			{
				gameObject.SetActive(true);
			}
		}
		if (openSound && !instant)
		{
			AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
			audioSource.spatialBlend = 0f;
			audioSource.PlayOneShot(openSound, volume);
			Destroy(audioSource, openSound.length + 0.1f);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x060007C8, RVA 0x152FE58)
		en instance = en.bnh();
		int num = instance ? System.Math.Min(instance.bno(), goal) : 0;
		if (num != clh)
		{
			clh = num;
			if (text)
			{
				text.text = string.Format(format, num, goal);
			}
		}
		if (cli || !instance || !instance.md() || !instance.md().hl())
		{
			return;
		}
		if (num >= goal && !instance.bnq())
		{
			instance.bnr();
		}
		if (instance.bnq())
		{
			Open(!clj);
		}
		clj = true;
	}

	private void bem()
	{
		// Rebuilt from native code (token 0x060007C9, RVA 0x15300C8)
		en instance = en.bnh();
		int num = instance ? System.Math.Min(instance.bno(), goal) : 0;
		if (num != clh)
		{
			clh = num;
			if (text)
			{
				text.text = string.Format(format, num, goal);
			}
		}
		if (cli || !instance || !instance.md() || !instance.md().hl())
		{
			return;
		}
		if (num >= goal && !instance.bnq())
		{
			instance.bnr();
		}
		if (instance.bnq())
		{
			Open(!clj);
		}
		clj = true;
	}

	[ContextMenu("Test: +1 tag")]
	private void bbj()
	{
		// Rebuilt from native code (token 0x060007CB, RVA 0x15303D4)
		if (!en.bnh())
		{
			Debug.LogWarning("rioEOq7oILhiDtqmNOpuT/vAeiPtWNE2cKuhkaIGDBQ=", this);
			return;
		}
		en.bnh().bnp(en.bnh().bno() + 1);
	}

	[ContextMenu("Test: +1 tag")]
	private void yy()
	{
		// Rebuilt from native code (token 0x060007CC, RVA 0x1530570)
		if (!en.bnh())
		{
			Debug.LogWarning("TagGoal: нет Tag Game (только в Play mode)", this);
			return;
		}
		en.bnh().bnp(en.bnh().bno() + 1);
	}

	public cq()
	{
		// Rebuilt from native code (token 0x060007CA, RVA 0x1530338)
		goal = 11;
		format = "{0}/{1} tags";
		openState = "Open";
		volume = 1f;
		clh = -1;
	}
}
