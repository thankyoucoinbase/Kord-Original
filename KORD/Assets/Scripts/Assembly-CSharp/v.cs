using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(Svyaz.Realtime))]
[AddComponentMenu("Svyaz/Auto Reconnect")]
public class v : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class u : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int buc;

		private object bud;

		public v bue;

		private int bug;

		private float buh;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return gq();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return gs();
			}
		}

		[SpecialName]
		[DebuggerHidden]
		private object djx()
		{
			// Rebuilt from native code (token 0x060000F0, RVA 0x142CB8C)
			return bud;
		}

		[SpecialName]
		[DebuggerHidden]
		private object kub()
		{
			// Rebuilt from native code (token 0x060000F1, RVA 0x142CB94)
			return bud;
		}

		[DebuggerHidden]
		public u(int a)
		{
			// Rebuilt from native code (token 0x060000F2, RVA 0x142C16C)
			buc = a;
		}

		[DebuggerHidden]
		private void gp()
		{
			// Rebuilt from native code (token 0x060000F3, RVA 0x142CB9C)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in gp
			this.gp();
		}

		[DebuggerHidden]
		private object gq()
		{
			// Rebuilt from native code (token 0x060000F4, RVA 0x142CBA0)
			return bud;
		}

		private bool kfm()
		{
			// Rebuilt from native code (token 0x060000F5, RVA 0x142CBA8)
			v owner = bue;
			switch (buc)
			{
			default:
				return false;
			case 0:
				buc = -1;
				bug = 0;
				bud = new WaitForSecondsRealtime(owner.retry);
				buc = 1;
				return true;
			case 1:
				buc = -1;
				if (owner.bui.hl() || owner.bui.hn() || !owner.bui.ia())
				{
					return false;
				}
				if (!owner.bum)
				{
					owner.bui.iq(owner.buj);
				}
				else if (bug == 0)
				{
					owner.bui.ip(owner.buk, owner.bul);
				}
				else
				{
					owner.bui.io(owner.buk, owner.bun);
				}
				buh = Time.unscaledTime;
				break;
			case 2:
				buc = -1;
				break;
			}
			if (owner.bui.hn() && Time.unscaledTime - buh < 5393f)
			{
				bud = null;
				buc = 2;
				return true;
			}
			if (owner.bui.hl())
			{
				return false;
			}
			bug++;
			bud = new WaitForSecondsRealtime(owner.retry);
			buc = 1;
			return true;
		}

		[SpecialName]
		[DebuggerHidden]
		private object jnt()
		{
			// Rebuilt from native code (token 0x060000F6, RVA 0x142D17C)
			return bud;
		}

		[DebuggerHidden]
		private void khb()
		{
			// Rebuilt from native code (token 0x060000F7, RVA 0x142D184)

		}

		[SpecialName]
		[DebuggerHidden]
		private object dzb()
		{
			// Rebuilt from native code (token 0x060000F8, RVA 0x142D188)
			return bud;
		}

		[DebuggerHidden]
		private void jz()
		{
			// Rebuilt from native code (token 0x060000F9, RVA 0x142D190)

		}

		[DebuggerHidden]
		private void inh()
		{
			// Rebuilt from native code (token 0x060000FA, RVA 0x142D194)
			throw new NotSupportedException();
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x060000FB, RVA 0x142D1CC)
			v owner = bue;
			switch (buc)
			{
			default:
				return false;
			case 0:
				buc = -1;
				bug = 0;
				bud = new WaitForSecondsRealtime(owner.retry);
				buc = 1;
				return true;
			case 1:
				buc = -1;
				if (owner.bui.hl() || owner.bui.hn() || !owner.bui.ia())
				{
					return false;
				}
				if (!owner.bum)
				{
					owner.bui.iq(owner.buj);
				}
				else if (bug == 0)
				{
					owner.bui.ip(owner.buk, owner.bul);
				}
				else
				{
					owner.bui.io(owner.buk, owner.bun);
				}
				buh = Time.unscaledTime;
				break;
			case 2:
				buc = -1;
				break;
			}
			if (owner.bui.hn() && Time.unscaledTime - buh < 15f)
			{
				bud = null;
				buc = 2;
				return true;
			}
			if (owner.bui.hl())
			{
				return false;
			}
			bug++;
			bud = new WaitForSecondsRealtime(owner.retry);
			buc = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[SpecialName]
		[DebuggerHidden]
		private object eba()
		{
			// Rebuilt from native code (token 0x060000FC, RVA 0x142D36C)
			return bud;
		}

		[DebuggerHidden]
		private void gr()
		{
			// Rebuilt from native code (token 0x060000FD, RVA 0x142D374)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in gr
			this.gr();
		}

		[DebuggerHidden]
		private void iuw()
		{
			// Rebuilt from native code (token 0x060000FE, RVA 0x142D3AC)
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		private object gs()
		{
			// Rebuilt from native code (token 0x060000FF, RVA 0x142D3E4)
			return bud;
		}
	}

	[Tooltip("wait before trying again (seconds)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float retry;

	private Svyaz.Realtime bui;

	private string buj;

	private string buk;

	private string bul;

	private bool bum;

	private int bun;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
		// Rebuilt from native code (token 0x060000DE, RVA 0x142BB04)
		if (bui)
		{
			bui.bvh -= gt;
			bui.bvi -= gu;
		}
	}

	private void idg(Svyaz.Realtime a)
	{
		// Rebuilt from native code (token 0x060000DF, RVA 0x142BD7C)
		buj = a.hq() != null && !a.hq().bzt ? a.hq().bzs : null;
		if (buj != null)
		{
			bum = a.hq().bzu;
			buk = a.hq().bzv;
			bul = a.hq().bzw;
			bun = a.hq().bzy;
		}
	}

	private void kdr(Svyaz.Realtime a)
	{
		// Rebuilt from native code (token 0x060000E0, RVA 0x142BE0C)
		buj = a.hq() != null && !a.hq().bzt ? a.hq().bzs : null;
		if (buj != null)
		{
			bum = a.hq().bzu;
			buk = a.hq().bzv;
			bul = a.hq().bzw;
			bun = a.hq().bzy;
		}
	}

	private void gof()
	{
		// Rebuilt from native code (token 0x060000E1, RVA 0x142BE9C)
		bui = GetComponent<Svyaz.Realtime>();
		bui.bvh += gt;
		bui.bvi += gu;
	}

	[IteratorStateMachine(typeof(u))]
	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private IEnumerator Back()
	{
		// Rebuilt from native code (token 0x060000E2, RVA 0x142C100)
		return new u(0)
		{
			bue = this
		};
	}

	private void lbo()
	{
		// Rebuilt from native code (token 0x060000E3, RVA 0x142C194)
		if (bui)
		{
			bui.bvh -= gt;
			bui.bvi -= gu;
		}
	}

	private void gt(Svyaz.Realtime a)
	{
		// Rebuilt from native code (token 0x060000E4, RVA 0x142C2AC)
		buj = a.hq() != null && !a.hq().bzt ? a.hq().bzs : null;
		if (buj != null)
		{
			bum = a.hq().bzu;
			buk = a.hq().bzv;
			bul = a.hq().bzw;
			bun = a.hq().bzy;
		}
	}

	private void oko(Svyaz.Realtime a)
	{
		// Rebuilt from native code (token 0x060000E5, RVA 0x142C33C)
		buj = a.hq() != null && !a.hq().bzt ? a.hq().bzs : null;
		if (buj != null)
		{
			bum = a.hq().bzu;
			buk = a.hq().bzv;
			bul = a.hq().bzw;
			bun = a.hq().bzy;
		}
	}

	[IteratorStateMachine(typeof(u))]
	private IEnumerator mar()
	{
		// Rebuilt from native code (token 0x060000E6, RVA 0x142C3CC)
		return new u(0)
		{
			bue = this
		};
	}

	private void hhu()
	{
		// Rebuilt from native code (token 0x060000E8, RVA 0x142C448)
		if (bui)
		{
			bui.bvh -= gt;
			bui.bvi -= gu;
		}
	}

	private void nmq()
	{
		// Rebuilt from native code (token 0x060000E9, RVA 0x142C560)
		if (bui)
		{
			bui.bvh -= gt;
			bui.bvi -= gu;
		}
	}

	private void jxa()
	{
		// Rebuilt from native code (token 0x060000EA, RVA 0x142C678)
		bui = GetComponent<Svyaz.Realtime>();
		bui.bvh += gt;
		bui.bvi += gu;
	}

	private void fnb(Svyaz.Realtime a)
	{
		// Rebuilt from native code (token 0x060000EB, RVA 0x142C77C)
		buj = a.hq() != null && !a.hq().bzt ? a.hq().bzs : null;
		if (buj != null)
		{
			bum = a.hq().bzu;
			buk = a.hq().bzv;
			bul = a.hq().bzw;
			bun = a.hq().bzy;
		}
	}

	private void gu(Svyaz.Realtime a)
	{
		// Rebuilt from native code (token 0x060000EC, RVA 0x142C80C)
		if (a.ia() && buj != null && isActiveAndEnabled)
		{
			UnityEngine.Debug.Log("[Svyaz] вылетел из " + buj + " - захожу обратно");
			StopAllCoroutines();
			StartCoroutine(Back());
		}
	}

	private void tg()
	{
		// Rebuilt from native code (token 0x060000ED, RVA 0x142C918)
		bui = GetComponent<Svyaz.Realtime>();
		bui.bvh += gt;
		bui.bvi += gu;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x060000EE, RVA 0x142CA1C)
		bui = GetComponent<Svyaz.Realtime>();
		bui.bvh += gt;
		bui.bvi += gu;
	}

	[IteratorStateMachine(typeof(u))]
	private IEnumerator gct()
	{
		// Rebuilt from native code (token 0x060000EF, RVA 0x142CB20)
		return new u(0)
		{
			bue = this
		};
	}

	public v()
	{
		// Rebuilt from native code (token 0x060000E7, RVA 0x142C438)
		retry = 3f;
	}
}
