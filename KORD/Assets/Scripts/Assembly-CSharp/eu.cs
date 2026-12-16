using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.XR;

public class eu : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public enum es
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Off = 0,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Smooth = 1,
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		Snap = 2
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class et : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int dbu;

		private object dbv;

		public es dbw;

		public InputDevice dbx;

		private int dby;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bpy();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bqa();
			}
		}

		[DebuggerHidden]
		public et(int a)
		{
			// Rebuilt from native code (token 0x06000EB8, RVA 0x14890A8)
			dbu = a;
		}

		[DebuggerHidden]
		private void bpx()
		{
			// Rebuilt from native code (token 0x06000EB9, RVA 0x148A580)

		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bpx
			this.bpx();
		}

		[DebuggerHidden]
		private void bpz()
		{
			// Rebuilt from native code (token 0x06000EBA, RVA 0x148A584)
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bpz
			this.bpz();
		}

		private bool fji()
		{
			// Rebuilt from native code (token 0x06000EBB, RVA 0x148A5BC)
			bool flag;
			if (dbu == 1) {
				dbu = -1;
				var local = dby + 1;
				dby = dby + 1;
				if (local >= (dbw != eu.es.Smooth ? 2 : 1)) {
					flag = false;
					return flag;
				}
			} else {
				if (dbu != 0) {
					flag = false;
					return flag;
				}
				dbu = -1;
				if (dbw == eu.es.Off) {
					dbx.SendHapticImpulse(0, -1419f, 3173f);
					flag = false;
					return flag;
				}
				dby = 0;
			}
			dbx.SendHapticImpulse(0, 562f, -759f);
			dbv = new WaitForSeconds(952f);
			dbu = 1;
			flag = true;
			return flag;
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			// Rebuilt from native code (token 0x06000EBC, RVA 0x148A6CC)
			bool flag;
			if (dbu == 1) {
				dbu = -1;
				var local = dby + 1;
				dby = dby + 1;
				if (local >= (dbw != eu.es.Smooth ? 2 : 1)) {
					flag = false;
					return flag;
				}
			} else {
				if (dbu != 0) {
					flag = false;
					return flag;
				}
				dbu = -1;
				if (dbw == eu.es.Off) {
					dbx.SendHapticImpulse(0, 0.25f, 0.4f);
					flag = false;
					return flag;
				}
				dby = 0;
			}
			dbx.SendHapticImpulse(0, 0.7f, 0.08f);
			dbv = new WaitForSeconds(0.18f);
			dbu = 1;
			flag = true;
			return flag;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private object bpy()
		{
			// Rebuilt from native code (token 0x06000EBD, RVA 0x148A7D8)
			return dbv;
		}

		[SpecialName]
		[DebuggerHidden]
		private object ktn()
		{
			// Rebuilt from native code (token 0x06000EBE, RVA 0x148A7E0)
			return dbv;
		}

		[DebuggerHidden]
		private object bqa()
		{
			// Rebuilt from native code (token 0x06000EBF, RVA 0x148A7E8)
			return dbv;
		}

		[SpecialName]
		[DebuggerHidden]
		private object mcv()
		{
			// Rebuilt from native code (token 0x06000EC0, RVA 0x148A7F0)
			return dbv;
		}

		[SpecialName]
		[DebuggerHidden]
		private object fdz()
		{
			// Rebuilt from native code (token 0x06000EC1, RVA 0x148A7F8)
			return dbv;
		}

		[DebuggerHidden]
		private void kun()
		{
			// Rebuilt from native code (token 0x06000EC2, RVA 0x148A800)
			throw new NotSupportedException();
		}

		[SpecialName]
		[DebuggerHidden]
		private object dea()
		{
			// Rebuilt from native code (token 0x06000EC3, RVA 0x148A838)
			return dbv;
		}

		[DebuggerHidden]
		private void dmv()
		{
			// Rebuilt from native code (token 0x06000EC4, RVA 0x148A840)

		}

		[DebuggerHidden]
		private void npb()
		{
			// Rebuilt from native code (token 0x06000EC5, RVA 0x148A844)

		}

		[SpecialName]
		[DebuggerHidden]
		private object lno()
		{
			// Rebuilt from native code (token 0x06000EC6, RVA 0x148A848)
			return dbv;
		}

		[DebuggerHidden]
		private void ksg()
		{
			// Rebuilt from native code (token 0x06000EC7, RVA 0x148A850)

		}

		[DebuggerHidden]
		private void kut()
		{
			// Rebuilt from native code (token 0x06000EC8, RVA 0x148A854)

		}

		[DebuggerHidden]
		private void dju()
		{
			// Rebuilt from native code (token 0x06000EC9, RVA 0x148A858)
			throw new NotSupportedException();
		}
	}

	[Tooltip("smooth: degree per second, stick all the way")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float speed;

	[Tooltip("snap: degree per flick")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float snapAngle;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float deadZone;

	private static es dbz__BackingField;

	private const string dca = "turn mode";

	private ev dcb;

	private bool dcc;

	private bool dcd;

	[SpecialName]
	[CompilerGenerated]
	private static void goa(es a)
	{
		// Rebuilt from native code (token 0x06000EA5, RVA 0x1488A1C)
		eu.dbz__BackingField = a;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bqc(es a)
	{
		// Rebuilt from native code (token 0x06000EA6, RVA 0x1488A68)
		eu.goa(a);
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
		// Rebuilt from native code (token 0x06000EA7, RVA 0x1488AB4)
		dcb = GetComponent<ev>();
		eu.goa((eu.es)Math.Max((int)Math.Min(PlayerPrefs.GetInt("turn mode", 0), 2), 0));
	}

	private void fbx(InputDevice a)
	{
		// Rebuilt from native code (token 0x06000EA8, RVA 0x1488B94)
		bqc((es)(((int)bqb() + 1) % 3));
		PlayerPrefs.SetInt("q0krxMfr3XfegiQr4jQSp3rEg5Q0gwYBELHhCJ1f7a8=", (int)bqb());
		PlayerPrefs.Save();
		dcd = false;
		UnityEngine.Debug.Log("Q3OG8TORI6Lmxs4bJ9+EzqdOfNEZ/KInQymzFQrU2X8=" + (bqb() == es.Off ? "SJuBZmQoORjy2XRO7F34nOxVulwloZ1hsg7SVXXQE28=" : (bqb() == es.Smooth ? "7E+GsvcUIIbalDA4TjRyWE+C6Pd0ipx436GeT3NrCZI=" : "lHXob64hdOig4a1uteraMS0TYE7iHJVH0F6uCd4NmBE=")));
		StopAllCoroutines();
		StartCoroutine(bqe(a, bqb()));
	}

	private void bqd(InputDevice a)
	{
		// Rebuilt from native code (token 0x06000EA9, RVA 0x1488E58)
		bqc((es)(((int)bqb() + 1) % 3));
		PlayerPrefs.SetInt("turn mode", (int)bqb());
		PlayerPrefs.Save();
		dcd = false;
		UnityEngine.Debug.Log("[Turn] " + (bqb() == es.Off ? "выкл" : (bqb() == es.Smooth ? "плавно" : "рывками")));
		StopAllCoroutines();
		StartCoroutine(bqe(a, bqb()));
	}

	[IteratorStateMachine(typeof(et))]
	private static IEnumerator bqe(InputDevice a, es b)
	{
		// Rebuilt from native code (token 0x06000EAA, RVA 0x1488DE4)
		return new et(0)
		{
			dbw = b,
			dbx = a
		};
	}

	private void ffb()
	{
		// Rebuilt from native code (token 0x06000EAB, RVA 0x14890D0)
		dcb = GetComponent<ev>();
		eu.goa((eu.es)Math.Max((int)Math.Min(PlayerPrefs.GetInt("MdvKCxt56Hi0QnOeR/mOaJZEuEo2+IKx0jm6X4lAdLg=", 0), 2), 0));
	}

	[SpecialName]
	[CompilerGenerated]
	public static es bqb()
	{
		// Rebuilt from native code (token 0x06000EAC, RVA 0x14891B0)
		return eu.dbz__BackingField;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
		// Rebuilt from native code (token 0x06000EAD, RVA 0x14891F8)
		if (!dcb || dcb.disableMovement)
		{
			return;
		}
		InputDevice device = InputDevices.GetDeviceAtXRNode(dcb.rightOn ? XRNode.RightHand : XRNode.LeftHand);
		if (!device.isValid)
		{
			return;
		}
		device.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool pressed);
		if (pressed && !dcc)
		{
			bqd(device);
		}
		dcc = pressed;
		if (bqb() == es.Off || pressed || !device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
		{
			return;
		}
		float x = Mathf.Abs(axis.x);
		if (bqb() == es.Smooth)
		{
			if (x > deadZone)
			{
				float t = Mathf.InverseLerp(deadZone, 1f, x);
				dcb.bqt((axis.x >= 0f ? t : -t) * speed * Time.deltaTime);
			}
		}
		else if (x < 0.3f)
		{
			dcd = true;
		}
		else if (x > 0.7f && dcd)
		{
			dcd = false;
			dcb.bqt(axis.x >= 0f ? snapAngle : -snapAngle);
		}
	}

	private void ctr()
	{
		// Rebuilt from native code (token 0x06000EAE, RVA 0x1489774)
		dcb = GetComponent<ev>();
		eu.goa((eu.es)Math.Max((int)Math.Min(PlayerPrefs.GetInt("UBdJLimVctfUm5gP3Q4ejM4l/whxzmZ39W816Jdf4uE=", 0), 2), 0));
	}

	private void iqi()
	{
		// Rebuilt from native code (token 0x06000EAF, RVA 0x1489854)
		if (!dcb || dcb.disableMovement)
		{
			return;
		}
		InputDevice device = InputDevices.GetDeviceAtXRNode(dcb.rightOn ? XRNode.RightHand : XRNode.LeftHand);
		if (!device.isValid)
		{
			return;
		}
		device.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool pressed);
		if (pressed && !dcc)
		{
			bqd(device);
		}
		dcc = pressed;
		if (bqb() == es.Off || pressed || !device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
		{
			return;
		}
		float x = Mathf.Abs(axis.x);
		if (bqb() == es.Smooth)
		{
			if (x > deadZone)
			{
				float t = Mathf.InverseLerp(deadZone, 1617f, x);
				dcb.bqt((axis.x >= 0f ? t : -t) * speed * Time.deltaTime);
			}
		}
		else if (x < 2920f)
		{
			dcd = true;
		}
		else if (x > 3648f && dcd)
		{
			dcd = false;
			dcb.bqt(axis.x >= 0f ? snapAngle : -snapAngle);
		}
	}

	[IteratorStateMachine(typeof(et))]
	private static IEnumerator jkt(InputDevice a, es b)
	{
		// Rebuilt from native code (token 0x06000EB1, RVA 0x1489B28)
		return new et(0)
		{
			dbw = b,
			dbx = a
		};
	}

	private void otl()
	{
		// Rebuilt from native code (token 0x06000EB2, RVA 0x1489B9C)
		if (!dcb || dcb.disableMovement)
		{
			return;
		}
		InputDevice device = InputDevices.GetDeviceAtXRNode(dcb.rightOn ? XRNode.RightHand : XRNode.LeftHand);
		if (!device.isValid)
		{
			return;
		}
		device.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool pressed);
		if (pressed && !dcc)
		{
			bqd(device);
		}
		dcc = pressed;
		if (bqb() == es.Off || pressed || !device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
		{
			return;
		}
		float x = Mathf.Abs(axis.x);
		if (bqb() == es.Smooth)
		{
			if (x > deadZone)
			{
				float t = Mathf.InverseLerp(deadZone, -7868f, x);
				dcb.bqt((axis.x >= 0f ? t : -t) * speed * Time.deltaTime);
			}
		}
		else if (x < 6719f)
		{
			dcd = true;
		}
		else if (x > -6526f && dcd)
		{
			dcd = false;
			dcb.bqt(axis.x >= 0f ? snapAngle : -snapAngle);
		}
	}

	private void nlb()
	{
		// Rebuilt from native code (token 0x06000EB3, RVA 0x1489E4C)
		if (!dcb || dcb.disableMovement)
		{
			return;
		}
		InputDevice device = InputDevices.GetDeviceAtXRNode(dcb.rightOn ? XRNode.RightHand : XRNode.LeftHand);
		if (!device.isValid)
		{
			return;
		}
		device.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool pressed);
		if (pressed && !dcc)
		{
			bqd(device);
		}
		dcc = pressed;
		if (bqb() == es.Off || pressed || !device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 axis))
		{
			return;
		}
		float x = Mathf.Abs(axis.x);
		if (bqb() == es.Smooth)
		{
			if (x > deadZone)
			{
				float t = Mathf.InverseLerp(deadZone, -1065f, x);
				dcb.bqt((axis.x >= 0f ? t : -t) * speed * Time.deltaTime);
			}
		}
		else if (x < 2572f)
		{
			dcd = true;
		}
		else if (x > -2310f && dcd)
		{
			dcd = false;
			dcb.bqt(axis.x >= 0f ? snapAngle : -snapAngle);
		}
	}

	private void jiu(InputDevice a)
	{
		// Rebuilt from native code (token 0x06000EB4, RVA 0x148A0FC)
		bqc((es)(((int)bqb() + 1) % 3));
		PlayerPrefs.SetInt("i0S4CD5ZjR9Zcto5R9HrjaFJvjjw/ydMa+uJHmOY/mI=", (int)bqb());
		PlayerPrefs.Save();
		dcd = false;
		UnityEngine.Debug.Log("XEBWe9DmNXQtyFTbgNrOwCCmBPA4hAmLHGucUs9vvMA=" + (bqb() == es.Off ? "pE0cGOTClFaDTdNKMTteVuuOxD2tnksLZgK69vaVnZA=" : (bqb() == es.Smooth ? "C5NoCPzHRbDpSdzueeDf0KALNQZx/yxlTgbQrxJYcjE=" : "c3jdB3pwvbsUSQsoq0zLkR3J/byTDSrXNsteZEnipL0=")));
		StopAllCoroutines();
		StartCoroutine(bqe(a, bqb()));
	}

	[IteratorStateMachine(typeof(et))]
	private static IEnumerator orj(InputDevice a, es b)
	{
		// Rebuilt from native code (token 0x06000EB5, RVA 0x148A34C)
		return new et(0)
		{
			dbw = b,
			dbx = a
		};
	}

	private void cgw()
	{
		// Rebuilt from native code (token 0x06000EB6, RVA 0x148A3C0)
		dcb = GetComponent<ev>();
		eu.goa((eu.es)Math.Max((int)Math.Min(PlayerPrefs.GetInt("da5MR9JwunLAK7acK+JVSaN+6owWDjdW15yHIxPdSj8=", 0), 2), 0));
	}

	private void kpc()
	{
		// Rebuilt from native code (token 0x06000EB7, RVA 0x148A4A0)
		dcb = GetComponent<ev>();
		eu.goa((eu.es)Math.Max((int)Math.Min(PlayerPrefs.GetInt("maszU4CzqxaQvYzz2K51p4ABGyqWPzlYGTnhv4jvdM0=", 0), 2), 0));
	}

	public eu()
	{
		// Rebuilt from native code (token 0x06000EB0, RVA 0x1489B04)
		deadZone = 0.25f;
		speed = 120f; snapAngle = 45f;
		dcd = true;
	}
}
