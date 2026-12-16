using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.XR;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	[RequireComponent(typeof(bk))]
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	public class Flesh : bf<bt>
	{
		[Tooltip("hand this close (meter) + grip = grab")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float grabDistance;

		[Tooltip("fall, meter per second per second")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float gravity;

		[Tooltip("throw = hand speed x this")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float throwPower;

		[Tooltip("max throw speed, meter per second")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float maxSpeed;

		[Tooltip("size when it hit floor and walls, meter")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float radius;

		[Tooltip("fall below this height (world y) = back where it was before somebody grabbed it")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float resetY;

		[Tooltip("it always have this rotation (world). dont matter how you hold or throw")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Vector3 lockedRotation;

		[Tooltip("color on placeholder model. white = no change (for your own model)")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Color tint;

		private static Flesh ccj__BackingField;

		private bool cck__BackingField;

		private bk ccl;

		private global::Svyaz.RealtimeAvatarManager ccm;

		private Renderer[] ccn;

		private int cco;

		private bool ccp;

		private bool ccq;

		private Vector3 ccr;

		private Vector3 ccs;

		private readonly bool[] cct;

		private readonly bool[] ccu;

		private readonly Vector3[] ccv;

		private readonly Vector3[] ccw;

		[SpecialName]
		[CompilerGenerated]
		public void rf(bool a)
		{
			// Rebuilt from native code (token 0x0600049F, RVA 0x14E32A4)
			cck__BackingField = a;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x060004A0, RVA 0x14E32B0)
			if (mq() == null || !md())
			{
				return;
			}
			Renderer[] array = ccn;
			foreach (Renderer renderer in array)
			{
				if ((bool)renderer)
				{
					renderer.enabled = !re();
				}
			}
			ev ev2 = ev.bqf();
			if (!ev2)
			{
				return;
			}
			ri(ev2);
			int num = md().hs();
			bool flag = !mq().po() && mq().pq() == 0 && !re();
			if (cco >= 0)
			{
				if (!flag)
				{
					cco = -1;
					ccp = !mq().po();
				}
				else if (mq().pm() != num + 1)
				{
					cco = -1;
					ccp = false;
				}
			}
			if (!flag)
			{
				return;
			}
			for (int j = 0; j < 2; j++)
			{
				if (cco == j && !cct[j])
				{
					rk(j);
				}
				else if (cct[j] && !ccu[j] && cco < 0 && !rj(num))
				{
					Transform transform = rn(ev2, j);
					if ((bool)transform && !((transform.position - base.transform.position).sqrMagnitude > grabDistance * grabDistance))
					{
						cco = j;
						ccp = false;
						ccs = base.transform.position;
						mq().pn(num + 1);
						ccl.no();
					}
				}
			}
		}

		private bool gcz(int a)
		{
			// Rebuilt from native code (token 0x060004A1, RVA 0x14E3C18)
			int num = mq().pm();
			if (num == 0 || num == a + 1)
			{
				return false;
			}
			if (!ccm)
			{
				ccm = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!ccm)
			{
				return true;
			}
			return ccm.kx().ContainsKey(num - 1);
		}

		private bool rm()
		{
			// Rebuilt from native code (token 0x060004A2, RVA 0x14E3D5C)
			bv bv2 = bv.qc();
			if (mq().po() || mq().pq() != 0 || !bv2 || !bv2.qg(base.transform.position))
			{
				return false;
			}
			if (md().hq() == null || md().hq().og() >= mq().pk())
			{
				return false;
			}
			mq().pp(true);
			if (mq().pm() == md().hs() + 1)
			{
				mq().pn(0);
			}
			ccp = false;
			cco = -1;
			base.transform.position = bv2.qe();
			return true;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool kjz()
		{
			// Rebuilt from native code (token 0x060004A3, RVA 0x14E3F60)
			return cck__BackingField;
		}

		[SpecialName]
		private Quaternion rg()
		{
			// Rebuilt from native code (token 0x060004A4, RVA 0x14E3F68)
			return Quaternion.Euler(lockedRotation.x, lockedRotation.y, lockedRotation.z);
		}

		private void hou()
		{
			// Rebuilt from native code (token 0x060004A5, RVA 0x14E3F8C)
			if (rb() == this)
			{
				rc(null);
			}
		}

		private void lym()
		{
			// Rebuilt from native code (token 0x060004A6, RVA 0x14E4068)
			if (mq() == null)
			{
				return;
			}
			bv bv2 = bv.qc();
			if (mq().po() && (bool)bv2)
			{
				base.transform.SetPositionAndRotation(bv2.qe(), rg());
				return;
			}
			if (cco >= 0)
			{
				Transform transform = rn(ev.bqf(), cco);
				if ((bool)transform)
				{
					base.transform.position = transform.position;
				}
			}
			else if (ccp && ccl.nj())
			{
				rl(Time.deltaTime);
			}
			base.transform.rotation = rg();
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x060004A7, RVA 0x14E4804)
			ccl = GetComponent<bk>();
			ccn = GetComponentsInChildren<Renderer>(true);
			if (tint != Color.white)
			{
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				materialPropertyBlock.SetColor("_Color", tint);
				materialPropertyBlock.SetColor("_BaseColor", tint);
				Renderer[] array = ccn;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].SetPropertyBlock(materialPropertyBlock);
				}
			}
			ccs = base.transform.position;
			rc(this);
		}

		public void rh(double a, Vector3 b)
		{
			// Rebuilt from native code (token 0x060004A8, RVA 0x14DFA24)
			mq().pl(a);
			ccl.no();
			base.transform.SetPositionAndRotation(b, rg());
			ccs = b;
			ccp = true;
		}

		private void ifu()
		{
			// Rebuilt from native code (token 0x060004A9, RVA 0x14E4A20)
			if (rb() == this)
			{
				rc(null);
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void LateUpdate()
		{
			// Rebuilt from native code (token 0x060004AA, RVA 0x14E4AFC)
			if (mq() == null)
			{
				return;
			}
			bv bv2 = bv.qc();
			if (mq().po() && (bool)bv2)
			{
				base.transform.SetPositionAndRotation(bv2.qe(), rg());
				return;
			}
			if (cco >= 0)
			{
				Transform transform = rn(ev.bqf(), cco);
				if ((bool)transform)
				{
					base.transform.position = transform.position;
				}
			}
			else if (ccp && ccl.nj())
			{
				rl(Time.deltaTime);
			}
			base.transform.rotation = rg();
		}

		private static Transform mya(ev a, int b)
		{
			// Rebuilt from native code (token 0x060004AB, RVA 0x14E4DB8)
			if (!a)
			{
				return null;
			}
			return (b == 0) ? a.leftHandFollower : a.rightHandFollower;
		}

		private bool cff(int a)
		{
			// Rebuilt from native code (token 0x060004AC, RVA 0x14E4E48)
			int num = mq().pm();
			if (num == 0 || num == a + 1)
			{
				return false;
			}
			if (!ccm)
			{
				ccm = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!ccm)
			{
				return true;
			}
			return ccm.kx().ContainsKey(num - 1);
		}

		private void rk(int a)
		{
			// Rebuilt from native code (token 0x060004AD, RVA 0x14E38D4)
			cco = -1;
			if (mq().pm() == md().hs() + 1)
			{
				mq().pn(0);
			}
			ccr = Vector3.ClampMagnitude(ccv[a] * throwPower, maxSpeed);
			ccp = !rm();
		}

		private void foe(float a)
		{
			// Rebuilt from native code (token 0x060004AE, RVA 0x14E4F8C)
			if (rm())
			{
				return;
			}
			ccr += Vector3.down * gravity * a;
			Vector3 vector = ccr * a;
			float magnitude = vector.magnitude;
			int layerMask = ((bool)ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : 66);
			Vector3 vector2 = vector / magnitude;
			bool flag = Physics.SphereCast(base.transform.position, radius, vector2, out RaycastHit hitInfo, magnitude, layerMask, QueryTriggerInteraction.Ignore);
			Transform transform = base.transform;
			Vector3 position = transform.position;
			if (flag)
			{
				transform.position = position + vector2 * hitInfo.distance;
				if (hitInfo.normal.y > 9585f)
				{
					ccp = false;
					ccr = Vector3.zero;
					rm();
					return;
				}
				ccr = Vector3.ProjectOnPlane(ccr, hitInfo.normal) * -9046f;
			}
			else
			{
				transform.position = position + vector;
			}
			if (base.transform.position.y < resetY)
			{
				base.transform.position = ccs;
				ccp = false;
				ccr = Vector3.zero;
			}
		}

		private static bool mwx(int i)
		{
			// Rebuilt from native code (token 0x060004AF, RVA 0x14E5454)
			float num = dq.TestInput[i];
			if (InputDevices.GetDeviceAtXRNode((i == 0) ? XRNode.LeftHand : XRNode.RightHand).TryGetFeatureValue(UnityEngine.XR.CommonUsages.grip, out float value))
			{
				num = Mathf.Max(num, value);
			}
			return num > -8606f;
		}

		private bool eyz()
		{
			// Rebuilt from native code (token 0x060004B0, RVA 0x14E5568)
			bv bv2 = bv.qc();
			if (mq().po() || mq().pq() != 0 || !bv2 || !bv2.qg(base.transform.position))
			{
				return false;
			}
			if (md().hq() == null || md().hq().og() >= mq().pk())
			{
				return false;
			}
			mq().pp(true);
			if (mq().pm() == md().hs() + 1)
			{
				mq().pn(0);
			}
			ccp = false;
			cco = -1;
			base.transform.position = bv2.qe();
			return true;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jni(bool a)
		{
			// Rebuilt from native code (token 0x060004B1, RVA 0x14E576C)
			cck__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Flesh rb()
		{
			// Rebuilt from native code (token 0x060004B2, RVA 0x14E5778)
			return ccj__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ipq(bool a)
		{
			// Rebuilt from native code (token 0x060004B3, RVA 0x14E57C0)
			cck__BackingField = a;
		}

		private static Transform rn(ev a, int b)
		{
			// Rebuilt from native code (token 0x060004B4, RVA 0x14E3B88)
			if (!a)
			{
				return null;
			}
			return (b == 0) ? a.leftHandFollower : a.rightHandFollower;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060004B6, RVA 0x14E58E0)
			if (rb() == this)
			{
				rc(null);
			}
		}

		[SpecialName]
		public bt dry()
		{
			// Rebuilt from native code (token 0x060004B7, RVA 0x14E59BC)
			return mq();
		}

		[SpecialName]
		[CompilerGenerated]
		public bool gwz()
		{
			// Rebuilt from native code (token 0x060004B8, RVA 0x14E59F8)
			return cck__BackingField;
		}

		private void ri(ev a)
		{
			// Rebuilt from native code (token 0x060004B9, RVA 0x14E365C)
			float deltaTime = Time.deltaTime;
			float num = MathF.Exp(deltaTime * -25f);
			for (int i = 0; i < 2; i++)
			{
				ccu[i] = cct[i];
				cct[i] = Grip(i);
				Transform transform = rn(a, i);
				if ((bool)transform && !(deltaTime <= 0f))
				{
					Vector3 b = (ccq ? ((transform.position - ccw[i]) / deltaTime) : Vector3.zero);
					ccw[i] = transform.position;
					ccv[i] = Vector3.Lerp(ccv[i], b, 1f - num);
				}
			}
			ccq = true;
		}

		private void gvv(ev a)
		{
			// Rebuilt from native code (token 0x060004BA, RVA 0x14E5B14)
			float deltaTime = Time.deltaTime;
			float num = MathF.Exp(deltaTime * -3752f);
			for (int i = 0; i < 2; i++)
			{
				ccu[i] = cct[i];
				cct[i] = Grip(i);
				Transform transform = rn(a, i);
				if ((bool)transform && !(deltaTime <= -4272f))
				{
					Vector3 b = (ccq ? ((transform.position - ccw[i]) / deltaTime) : Vector3.zero);
					ccw[i] = transform.position;
					ccv[i] = Vector3.Lerp(ccv[i], b, -1947f - num);
				}
			}
			ccq = true;
		}

		private void max(int a)
		{
			// Rebuilt from native code (token 0x060004BB, RVA 0x14E5DA8)
			cco = -1;
			if (mq().pm() == md().hs() + 1)
			{
				mq().pn(0);
			}
			ccr = Vector3.ClampMagnitude(ccv[a] * throwPower, maxSpeed);
			ccp = !rm();
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDrawGizmosSelected()
		{
			// Rebuilt from native code (token 0x060004BC, RVA 0x14E5F18)
		}

		private void dzx()
		{
			// Rebuilt from native code (token 0x060004BD, RVA 0x14E5F1C)
			if (mq() == null)
			{
				return;
			}
			bv bv2 = bv.qc();
			if (mq().po() && (bool)bv2)
			{
				base.transform.SetPositionAndRotation(bv2.qe(), rg());
				return;
			}
			if (cco >= 0)
			{
				Transform transform = rn(ev.bqf(), cco);
				if ((bool)transform)
				{
					base.transform.position = transform.position;
				}
			}
			else if (ccp && ccl.nj())
			{
				rl(Time.deltaTime);
			}
			base.transform.rotation = rg();
		}

		private bool jml(int a)
		{
			// Rebuilt from native code (token 0x060004BE, RVA 0x14E61D8)
			int num = mq().pm();
			if (num == 0 || num == a + 1)
			{
				return false;
			}
			if (!ccm)
			{
				ccm = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!ccm)
			{
				return true;
			}
			return ccm.kx().ContainsKey(num - 1);
		}

		private void jtc(float a)
		{
			// Rebuilt from native code (token 0x060004BF, RVA 0x14E631C)
			if (rm())
			{
				return;
			}
			ccr += Vector3.down * gravity * a;
			Vector3 vector = ccr * a;
			float magnitude = vector.magnitude;
			int layerMask = ((bool)ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : 39);
			Vector3 vector2 = vector / magnitude;
			bool flag = Physics.SphereCast(base.transform.position, radius, vector2, out RaycastHit hitInfo, magnitude, layerMask, QueryTriggerInteraction.Ignore);
			Transform transform = base.transform;
			Vector3 position = transform.position;
			if (flag)
			{
				transform.position = position + vector2 * hitInfo.distance;
				if (hitInfo.normal.y > 6630f)
				{
					ccp = false;
					ccr = Vector3.zero;
					rm();
					return;
				}
				ccr = Vector3.ProjectOnPlane(ccr, hitInfo.normal) * 6635f;
			}
			else
			{
				transform.position = position + vector;
			}
			if (base.transform.position.y < resetY)
			{
				base.transform.position = ccs;
				ccp = false;
				ccr = Vector3.zero;
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public static Flesh bid()
		{
			// Rebuilt from native code (token 0x060004C0, RVA 0x14E67E4)
			return ccj__BackingField;
		}

		public void pu(double a, Vector3 b)
		{
			// Rebuilt from native code (token 0x060004C1, RVA 0x14E682C)
			mq().pl(a);
			ccl.no();
			base.transform.SetPositionAndRotation(b, rg());
			ccs = b;
			ccp = true;
		}

		[SpecialName]
		public bt rd()
		{
			// Rebuilt from native code (token 0x060004C2, RVA 0x14D88C4)
			return mq();
		}

		[SpecialName]
		[CompilerGenerated]
		public void ff(bool a)
		{
			// Rebuilt from native code (token 0x060004C3, RVA 0x14E6928)
			cck__BackingField = a;
		}

		private bool efa(int a)
		{
			// Rebuilt from native code (token 0x060004C4, RVA 0x14E6934)
			int num = mq().pm();
			if (num == 0 || num == a + 1)
			{
				return false;
			}
			if (!ccm)
			{
				ccm = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!ccm)
			{
				return true;
			}
			return ccm.kx().ContainsKey(num - 1);
		}

		private static Transform jcx(ev a, int b)
		{
			// Rebuilt from native code (token 0x060004C5, RVA 0x14E6A78)
			if (!a)
			{
				return null;
			}
			return (b == 0) ? a.leftHandFollower : a.rightHandFollower;
		}

		private void fet()
		{
			// Rebuilt from native code (token 0x060004C6, RVA 0x14E6B08)
			if (mq() == null)
			{
				return;
			}
			bv bv2 = bv.qc();
			if (mq().po() && (bool)bv2)
			{
				base.transform.SetPositionAndRotation(bv2.qe(), rg());
				return;
			}
			if (cco >= 0)
			{
				Transform transform = rn(ev.bqf(), cco);
				if ((bool)transform)
				{
					base.transform.position = transform.position;
				}
			}
			else if (ccp && ccl.nj())
			{
				rl(Time.deltaTime);
			}
			base.transform.rotation = rg();
		}

		private static Transform kzz(ev a, int b)
		{
			// Rebuilt from native code (token 0x060004C7, RVA 0x14E6DC4)
			if (!a)
			{
				return null;
			}
			return (b == 0) ? a.leftHandFollower : a.rightHandFollower;
		}

		private bool rj(int a)
		{
			// Rebuilt from native code (token 0x060004C8, RVA 0x14E3A44)
			int num = mq().pm();
			if (num == 0 || num == a + 1)
			{
				return false;
			}
			if (!ccm)
			{
				ccm = UnityEngine.Object.FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!ccm)
			{
				return true;
			}
			return ccm.kx().ContainsKey(num - 1);
		}

		[SpecialName]
		[CompilerGenerated]
		public static Flesh fim()
		{
			// Rebuilt from native code (token 0x060004C9, RVA 0x14E6E54)
			return ccj__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool re()
		{
			// Rebuilt from native code (token 0x060004CA, RVA 0x14E6E9C)
			return cck__BackingField;
		}

		private void ie(ev a)
		{
			// Rebuilt from native code (token 0x060004CB, RVA 0x14E6EA4)
			float deltaTime = Time.deltaTime;
			float num = MathF.Exp(deltaTime * -3844f);
			for (int i = 0; i < 2; i++)
			{
				ccu[i] = cct[i];
				cct[i] = Grip(i);
				Transform transform = rn(a, i);
				if ((bool)transform && !(deltaTime <= 4992f))
				{
					Vector3 b = (ccq ? ((transform.position - ccw[i]) / deltaTime) : Vector3.zero);
					ccw[i] = transform.position;
					ccv[i] = Vector3.Lerp(ccv[i], b, 4870f - num);
				}
			}
			ccq = true;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ece(bool a)
		{
			// Rebuilt from native code (token 0x060004CC, RVA 0x14E7130)
			cck__BackingField = a;
		}

		private void cfw()
		{
			// Rebuilt from native code (token 0x060004CD, RVA 0x14E713C)
			if (mq() == null)
			{
				return;
			}
			bv bv2 = bv.qc();
			if (mq().po() && (bool)bv2)
			{
				base.transform.SetPositionAndRotation(bv2.qe(), rg());
				return;
			}
			if (cco >= 0)
			{
				Transform transform = rn(ev.bqf(), cco);
				if ((bool)transform)
				{
					base.transform.position = transform.position;
				}
			}
			else if (ccp && ccl.nj())
			{
				rl(Time.deltaTime);
			}
			base.transform.rotation = rg();
		}

		[SpecialName]
		[CompilerGenerated]
		public static Flesh cyb()
		{
			// Rebuilt from native code (token 0x060004CE, RVA 0x14E73F8)
			return ccj__BackingField;
		}

		private void rl(float a)
		{
			// Rebuilt from native code (token 0x060004CF, RVA 0x14E4324)
			if (rm())
			{
				return;
			}
			ccr += Vector3.down * gravity * a;
			Vector3 vector = ccr * a;
			float magnitude = vector.magnitude;
			if (magnitude < 1E-05f)
			{
				return;
			}
			int layerMask = ((bool)ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : -5);
			Vector3 vector2 = vector / magnitude;
			bool flag = Physics.SphereCast(base.transform.position, radius, vector2, out RaycastHit hitInfo, magnitude, layerMask, QueryTriggerInteraction.Ignore);
			Transform transform = base.transform;
			Vector3 position = transform.position;
			if (flag)
			{
				transform.position = position + vector2 * hitInfo.distance;
				if (hitInfo.normal.y > 0.5f)
				{
					ccp = false;
					ccr = Vector3.zero;
					rm();
					return;
				}
				ccr = Vector3.ProjectOnPlane(ccr, hitInfo.normal) * 0.3f;
			}
			else
			{
				transform.position = position + vector;
			}
			if (base.transform.position.y < resetY)
			{
				base.transform.position = ccs;
				ccp = false;
				ccr = Vector3.zero;
			}
		}

		private void bxy(float a)
		{
			// Rebuilt from native code (token 0x060004D0, RVA 0x14E7440)
			if (rm())
			{
				return;
			}
			ccr += Vector3.down * gravity * a;
			Vector3 vector = ccr * a;
			float magnitude = vector.magnitude;
			if (magnitude < 5020f)
			{
				return;
			}
			int layerMask = ((bool)ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : -44);
			Vector3 vector2 = vector / magnitude;
			bool flag = Physics.SphereCast(base.transform.position, radius, vector2, out RaycastHit hitInfo, magnitude, layerMask, QueryTriggerInteraction.Ignore);
			Transform transform = base.transform;
			Vector3 position = transform.position;
			if (flag)
			{
				transform.position = position + vector2 * hitInfo.distance;
				if (hitInfo.normal.y > 474f)
				{
					ccp = false;
					ccr = Vector3.zero;
					rm();
					return;
				}
				ccr = Vector3.ProjectOnPlane(ccr, hitInfo.normal) * 4308f;
			}
			else
			{
				transform.position = position + vector;
			}
			if (base.transform.position.y < resetY)
			{
				base.transform.position = ccs;
				ccp = false;
				ccr = Vector3.zero;
			}
		}

		private void ohn(float a)
		{
			// Rebuilt from native code (token 0x060004D1, RVA 0x14E7924)
			if (rm())
			{
				return;
			}
			ccr += Vector3.down * gravity * a;
			Vector3 vector = ccr * a;
			float magnitude = vector.magnitude;
			int layerMask = ((bool)ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : 4);
			Vector3 vector2 = vector / magnitude;
			bool flag = Physics.SphereCast(base.transform.position, radius, vector2, out RaycastHit hitInfo, magnitude, layerMask, QueryTriggerInteraction.Ignore);
			Transform transform = base.transform;
			Vector3 position = transform.position;
			if (flag)
			{
				transform.position = position + vector2 * hitInfo.distance;
				if (hitInfo.normal.y > -8019f)
				{
					ccp = false;
					ccr = Vector3.zero;
					rm();
					return;
				}
				ccr = Vector3.ProjectOnPlane(ccr, hitInfo.normal) * 300f;
			}
			else
			{
				transform.position = position + vector;
			}
			if (base.transform.position.y < resetY)
			{
				base.transform.position = ccs;
				ccp = false;
				ccr = Vector3.zero;
			}
		}

		private static Transform lzc(ev a, int b)
		{
			// Rebuilt from native code (token 0x060004D2, RVA 0x14E7DE4)
			if (!a)
			{
				return null;
			}
			return (b == 0) ? a.leftHandFollower : a.rightHandFollower;
		}

		private void cjx()
		{
			// Rebuilt from native code (token 0x060004D3, RVA 0x14E7E74)
			if (mq() == null || !md())
			{
				return;
			}
			Renderer[] array = ccn;
			foreach (Renderer renderer in array)
			{
				if ((bool)renderer)
				{
					renderer.enabled = !re();
				}
			}
			ev ev2 = ev.bqf();
			if (!ev2)
			{
				return;
			}
			ri(ev2);
			int num = md().hs();
			bool flag = !mq().po() && mq().pq() == 0 && !re();
			if (cco >= 0)
			{
				if (!flag)
				{
					cco = -1;
					ccp = !mq().po();
				}
				else if (mq().pm() != num + 1)
				{
					cco = -1;
					ccp = false;
				}
			}
			if (!flag)
			{
				return;
			}
			for (int j = 0; j < 2; j++)
			{
				if (cco == j && !cct[j])
				{
					rk(j);
				}
				else if (cct[j] && !ccu[j] && cco < 0 && !rj(num))
				{
					Transform transform = rn(ev2, j);
					if ((bool)transform && !((transform.position - base.transform.position).sqrMagnitude > grabDistance * grabDistance))
					{
						cco = j;
						ccp = false;
						ccs = base.transform.position;
						mq().pn(num + 1);
						ccl.no();
					}
				}
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public static Flesh fdb()
		{
			// Rebuilt from native code (token 0x060004D4, RVA 0x14E8220)
			return ccj__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool doo()
		{
			// Rebuilt from native code (token 0x060004D5, RVA 0x14E8268)
			return cck__BackingField;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void rc(Flesh a)
		{
			// Rebuilt from native code (token 0x060004D6, RVA 0x14E8270)
			ccj__BackingField = a;
		}

		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		private static bool Grip(int i)
		{
			// Rebuilt from native code (token 0x060004D7, RVA 0x14E5A00)
			float num = dq.TestInput[i];
			if (InputDevices.GetDeviceAtXRNode((i == 0) ? XRNode.LeftHand : XRNode.RightHand).TryGetFeatureValue(UnityEngine.XR.CommonUsages.grip, out float value))
			{
				num = Mathf.Max(num, value);
			}
			return num > 0.6f;
		}

		public Flesh()
		{
			// Rebuilt from native code (token 0x060004B5, RVA 0x14E57CC)
			grabDistance = 0.3f;
			gravity = 9.81f;
			throwPower = 1f;
			maxSpeed = 20f;
			radius = 0.1f;
			resetY = -100f;
			tint = new Color(0.55f, 0.06f, 0.08f, 1f);
			cco = -1;
			cct = new bool[2];
			ccu = new bool[2];
			ccv = new Vector3[2];
			ccw = new Vector3[2];
		}
	}
}
