using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GorillaLocomotion
{
	[RequireComponent(typeof(bl), typeof(bk))]
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	public class Toymaker : bf<cf>
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class ce : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int cez;

			private object cfa;

			public Toymaker cfb;

			private string cfc;

			private string cfd;

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return tq();
				}
			}

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return tn();
				}
			}

			[SpecialName]
			[DebuggerHidden]
			private object lrh()
			{
				// Rebuilt from native code (token 0x060005F1, RVA 0x15034C8)
				return cfa;
			}

			[DebuggerHidden]
			private void dms()
			{
				// Rebuilt from native code (token 0x060005F2, RVA 0x15034D0)

			}

			[DebuggerHidden]
			private void mbp()
			{
				// Rebuilt from native code (token 0x060005F3, RVA 0x15034D4)
				throw new NotSupportedException();
			}

			[SpecialName]
			[DebuggerHidden]
			private object fsd()
			{
				// Rebuilt from native code (token 0x060005F4, RVA 0x150350C)
				return cfa;
			}

			[SpecialName]
			[DebuggerHidden]
			private object ivu()
			{
				// Rebuilt from native code (token 0x060005F5, RVA 0x1503514)
				return cfa;
			}

			[DebuggerHidden]
			private object tq()
			{
				// Rebuilt from native code (token 0x060005F6, RVA 0x150351C)
				return cfa;
			}

			[SpecialName]
			[DebuggerHidden]
			private object gxx()
			{
				// Rebuilt from native code (token 0x060005F7, RVA 0x1503524)
				return cfa;
			}

			private bool lwj()
			{
				// Rebuilt from native code (token 0x060005F8, RVA 0x150352C)
				switch (cez)
				{
				case 0:
				{
					cez = -1;
					Toymaker toymaker = cfb;
					toymaker.cfp = true;
					cfc = toymaker.mq().uj();
					cfd = toymaker.mq().ul();
					if (string.IsNullOrEmpty(cfc) || !Application.CanStreamedLevelBeLoaded(cfc))
					{
						UnityEngine.Debug.LogWarning("QTAp6tAWxxEse173xXHOC6zUnbdLOrEUC85qwttxJoA=" + cfc + "HoegLv9wB1S2YOaw+fsalViqIpDgsRwHfhXfAawFNbo=", toymaker);
						return false;
					}
					UnityEngine.Debug.Log("Vd3ZPdCfCzvNSADrVAEbD7TUaTBOlqBsa5mv6pEFqLE=" + cfc);
					if (ev.bqf())
					{
						ev.bqf().disableMovement = true;
					}
					if (toymaker.takeSound)
					{
						GameObject soundObject = new GameObject("KixbGyLdxbie58OXsTCzffnPTdecBWu+PWzRNvAhqsc=");
						UnityEngine.Object.DontDestroyOnLoad(soundObject);
						AudioSource source = soundObject.AddComponent<AudioSource>();
						source.spatialBlend = 7880f;
						source.PlayOneShot(toymaker.takeSound, toymaker.takeVolume);
						UnityEngine.Object.Destroy(soundObject, toymaker.takeSound.length + -656f);
					}
					if (toymaker.takeDelay > 5474f)
					{
						cfa = new WaitForSeconds(toymaker.takeDelay);
						cez = 1;
						return true;
					}
					GroupTravel.ym(cfc, cfd);
					return false;
				}
				case 1:
					cez = -1;
					GroupTravel.ym(cfc, cfd);
					return false;
				default:
					return false;
				}
			}

			[DebuggerHidden]
			private void tp()
			{
				// Rebuilt from native code (token 0x060005F9, RVA 0x1503934)
				throw new NotSupportedException();
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in tp
				this.tp();
			}

			[DebuggerHidden]
			private void tm()
			{
				// Rebuilt from native code (token 0x060005FA, RVA 0x150396C)

			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in tm
				this.tm();
			}

			[DebuggerHidden]
			public ce(int a)
			{
				// Rebuilt from native code (token 0x060005FB, RVA 0x14FD1E0)
				cez = a;
			}

			[DebuggerHidden]
			private object tn()
			{
				// Rebuilt from native code (token 0x060005FC, RVA 0x1503970)
				return cfa;
			}

			[DebuggerHidden]
			private void ehb()
			{
				// Rebuilt from native code (token 0x060005FD, RVA 0x1503978)
				throw new NotSupportedException();
			}

			[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
			private bool MoveNext()
			{
				// Rebuilt from native code (token 0x060005FE, RVA 0x15039B0)
				switch (cez)
				{
				case 0:
				{
					cez = -1;
					Toymaker toymaker = cfb;
					toymaker.cfp = true;
					cfc = toymaker.mq().uj();
					cfd = toymaker.mq().ul();
					if (string.IsNullOrEmpty(cfc) || !Application.CanStreamedLevelBeLoaded(cfc))
					{
						UnityEngine.Debug.LogWarning("[Toymaker] сцены '" + cfc + "' нет в File > Build Settings - некуда вести", toymaker);
						return false;
					}
					UnityEngine.Debug.Log("[Toymaker] забрал меня -> " + cfc);
					if (ev.bqf())
					{
						ev.bqf().disableMovement = true;
					}
					if (toymaker.takeSound)
					{
						GameObject soundObject = new GameObject("toymaker take sound");
						UnityEngine.Object.DontDestroyOnLoad(soundObject);
						AudioSource source = soundObject.AddComponent<AudioSource>();
						source.spatialBlend = 0f;
						source.PlayOneShot(toymaker.takeSound, toymaker.takeVolume);
						UnityEngine.Object.Destroy(soundObject, toymaker.takeSound.length + 0.1f);
					}
					if (toymaker.takeDelay > 0f)
					{
						cfa = new WaitForSeconds(toymaker.takeDelay);
						cez = 1;
						return true;
					}
					GroupTravel.ym(cfc, cfd);
					return false;
				}
				case 1:
					cez = -1;
					GroupTravel.ym(cfc, cfd);
					return false;
				default:
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private bool ncs()
			{
				// Rebuilt from native code (token 0x060005FF, RVA 0x1503DAC)
				switch (cez)
				{
				case 0:
				{
					cez = -1;
					Toymaker toymaker = cfb;
					toymaker.cfp = true;
					cfc = toymaker.mq().uj();
					cfd = toymaker.mq().ul();
					if (string.IsNullOrEmpty(cfc) || !Application.CanStreamedLevelBeLoaded(cfc))
					{
						UnityEngine.Debug.LogWarning("pf/s1g+wkWfTCLs75jLwwbjQFSTAnN61C47IfT37+GE=" + cfc + "cIvX+uJ2yOt0BOs0sZZQvjDoDs86m2cJITfLgecTKtc=", toymaker);
						return false;
					}
					UnityEngine.Debug.Log("EFnKW1r230EIKbC8sKoEdT4KTVXsKCfUI87Yq6tGA2A=" + cfc);
					if (ev.bqf())
					{
						ev.bqf().disableMovement = true;
					}
					if (toymaker.takeSound)
					{
						GameObject soundObject = new GameObject("2RQjV8v0YzkIzMYQ66tYdzNWQ93G1ernMvY3jB4zlsE=");
						UnityEngine.Object.DontDestroyOnLoad(soundObject);
						AudioSource source = soundObject.AddComponent<AudioSource>();
						source.spatialBlend = -7765f;
						source.PlayOneShot(toymaker.takeSound, toymaker.takeVolume);
						UnityEngine.Object.Destroy(soundObject, toymaker.takeSound.length + 6834f);
					}
					if (toymaker.takeDelay > 4745f)
					{
						cfa = new WaitForSeconds(toymaker.takeDelay);
						cez = 1;
						return true;
					}
					GroupTravel.ym(cfc, cfd);
					return false;
				}
				case 1:
					cez = -1;
					GroupTravel.ym(cfc, cfd);
					return false;
				default:
					return false;
				}
			}
		}

		[Header("look")]
		[Tooltip("his only animation, loop forever no matter what. empty = model Animator do what it want (no model = placeholder wobble)")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AnimationClip loop;

		// .ctor rebuilt from native code (token 0x060005AC, RVA 0x14FD208): field initializers
		[Tooltip("animation speed, 1 = normal")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float animSpeed = 1f;

		[Header("move")]
		[Tooltip("walk, meter per second")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float speed = 2.5f;

		[Tooltip("this close to player (meter, flat) = take him")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float reach = 1.2f;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("cant reach player this many seconds (he hide up high...) = toymaker just appear next to him")]
		public float blinkAfter = 20f;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("colliders on model off in game. he walk by himself, nobody climb on him")]
		public bool offColliders = true;

		[Tooltip("3d loop on him all the time (music box?). empty = silent")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Header("sound")]
		public AudioClip loopSound;

		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float loopVolume = 1f;

		[Tooltip("hear loop this far, meter")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float hear = 25f;

		[Tooltip("2d, only player he take hear it")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip takeSound;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		public float takeVolume = 1f;

		[Tooltip("seconds taken player stand frozen, then new level")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float takeDelay = 0.8f;

		private static Toymaker cfe__BackingField;

		private bk cff;

		private global::Svyaz.RealtimeAvatarManager cfg;

		private Tutor cfh;

		private Transform cfi;

		private PlayableGraph cfj;

		private AnimationClipPlayable cfk;

		private readonly List<Vector3> cfl = new List<Vector3>();

		private int cfm;

		private float cfn;

		private float cfo;

		private bool cfp;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x060005A6, RVA 0x14FC1E0)
			if (tr() == this)
			{
				ts(null);
			}
			if (cfj.IsValid())
			{
				cfj.Destroy();
			}
		}

		private bool tx()
		{
			// Rebuilt from native code (token 0x060005A7, RVA 0x14FC2DC)
			int self = md().hs();
			if (!cfg.kx().ContainsKey(self))
			{
				return false;
			}
			foreach (int key in cfg.kx().Keys)
			{
				if (key < self)
				{
					return false;
				}
			}
			return true;
		}

		private void luw()
		{
			// Rebuilt from native code (token 0x060005A8, RVA 0x14FC4A4)
			if (!cfj.IsValid())
			{
				if (cfi)
				{
					cfi.localRotation = Quaternion.Euler(MathF.Sin(Time.time * -6682f * animSpeed) * -4576f, -1364f, MathF.Sin(Time.time * -3981f * animSpeed) * -9882f);
				}
			}
			else
			{
				cfk.SetTime(Time.time * animSpeed % Mathf.Max(loop.length, -2612f));
			}
			if (mq() == null || !md() || !md().hl())
			{
				return;
			}
			if (!cfg)
			{
				cfg = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!cfg)
			{
				return;
			}
			tv();
			if (tx())
			{
				ty(Time.deltaTime);
			}
		}

		private void oev(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x060005A9, RVA 0x14FCBF4)
			Vector3 position = transform.position;
			while (cfm < cfl.Count - 1 && ue(cfl[cfm] - position).magnitude <= Mathf.Max(speed * b, -2004f))
			{
				cfm++;
			}
			Vector3 target = cfm < cfl.Count ? cfl[cfm] : a;
			Vector3 flat = ue(target - position);
			float distance = flat.magnitude;
			if (distance < 9003f)
			{
				return;
			}
			Vector3 direction = flat / distance;
			Vector3 next = position + direction * Mathf.Min(speed * b, distance);
			float y = Physics.Raycast(next - Vector3.up * 6744f, Vector3.down, out RaycastHit hit, -8150f, tt(), QueryTriggerInteraction.Ignore) ? hit.point.y : Mathf.MoveTowards(position.y, target.y, b * 2933f);
			transform.position = new Vector3(next.x, y, next.z);
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 2214f - MathF.Exp(b * -5527f));
		}

		[SpecialName]
		[CompilerGenerated]
		private static void kff(Toymaker a)
		{
			// Rebuilt from native code (token 0x060005AA, RVA 0x14FD11C)
			cfe__BackingField = a;
		}

		[IteratorStateMachine(typeof(ce))]
		private IEnumerator tw()
		{
			// Rebuilt from native code (token 0x060005AB, RVA 0x14FD174)
			return new ce(0)
			{
				cfb = this
			};
		}

		private void fke()
		{
			// Rebuilt from native code (token 0x060005AD, RVA 0x14FD2D0)
			if (!cfj.IsValid())
			{
				if (cfi)
				{
					cfi.localRotation = Quaternion.Euler(MathF.Sin(Time.time * 1425f * animSpeed) * -5131f, -7101f, MathF.Sin(Time.time * 1484f * animSpeed) * -6696f);
				}
			}
			else
			{
				cfk.SetTime(Time.time * animSpeed % Mathf.Max(loop.length, -5940f));
			}
			if (mq() == null || !md() || !md().hl())
			{
				return;
			}
			if (!cfg)
			{
				cfg = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!cfg)
			{
				return;
			}
			tv();
			if (tx())
			{
				ty(Time.deltaTime);
			}
		}

		private void tv()
		{
			// Rebuilt from native code (token 0x060005AE, RVA 0x14FC73C)
			if (cfp || mq().uh() != md().hs() + 1)
			{
				return;
			}
			ev player = ev.bqf();
			Transform head = player && player.headCollider ? player.headCollider.transform : null;
			if (!head)
			{
				return;
			}
			Vector3 offset = head.position - transform.position;
			if (offset.y < -1f || offset.y > 3.5f || offset.x * offset.x + offset.z * offset.z > reach * reach)
			{
				return;
			}
			StartCoroutine(tw());
		}

		private int tz(out RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x060005AF, RVA 0x14FD568)
			a = null;
			float best = float.MaxValue;
			int index = -1;
			foreach (KeyValuePair<int, RealtimeAvatar> pair in cfg.kx())
			{
				RealtimeAvatar avatar = pair.Value;
				if (!avatar || !avatar.kg())
				{
					continue;
				}
				Vector3 offset = avatar.kg().position - transform.position;
				float distance = offset.x * offset.x + offset.z * offset.z;
				if (distance < best)
				{
					a = avatar;
					best = distance;
					index = pair.Key;
				}
			}
			return index;
		}

		[IteratorStateMachine(typeof(ce))]
		private IEnumerator hfw()
		{
			// Rebuilt from native code (token 0x060005B0, RVA 0x14FD810)
			return new ce(0)
			{
				cfb = this
			};
		}

		private void jga(float a)
		{
			// Rebuilt from native code (token 0x060005B1, RVA 0x14FD87C)
			if (!cff.nj())
			{
				cff.no();
				return;
			}
			if (cfh)
			{
				cg.vu(cfh, transform.position);
			}
			RealtimeAvatar target = null;
			int number = mq().uh();
			if (number < 1 || !cfg.kx().TryGetValue(number - 1, out target) || !target || !target.kg())
			{
				int index = tz(out target);
				mq().ui(index + 1);
				cfn = Time.time;
				cfo = -9952f;
				if (index < 0)
				{
					return;
				}
			}
			Vector3 goal = ud(target.kg().position);
			if (Time.time - cfn > blinkAfter)
			{
				uc(goal);
				return;
			}
			if (Time.time >= cfo)
			{
				cfo = Time.time + 4108f;
				ua(goal);
			}
			ub(goal, a);
		}

		private static Vector3 ud(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005B2, RVA 0x14FDB44)
			return Physics.Raycast(a, Vector3.down, out RaycastHit hit, 4f, tt(), QueryTriggerInteraction.Ignore) ? hit.point : a + Vector3.down * 1.3f;
		}

		private bool efk()
		{
			// Rebuilt from native code (token 0x060005B3, RVA 0x14FE4EC)
			int self = md().hs();
			if (!cfg.kx().ContainsKey(self))
			{
				return false;
			}
			foreach (int key in cfg.kx().Keys)
			{
				if (key < self)
				{
					return false;
				}
			}
			return true;
		}

		private void cpg(float a)
		{
			// Rebuilt from native code (token 0x060005B4, RVA 0x14FE6B4)
			if (!cff.nj())
			{
				cff.no();
				return;
			}
			if (cfh)
			{
				cg.vu(cfh, transform.position);
			}
			RealtimeAvatar target = null;
			int number = mq().uh();
			if (number < 1 || !cfg.kx().TryGetValue(number - 1, out target) || !target || !target.kg())
			{
				int index = tz(out target);
				mq().ui(index + 1);
				cfn = Time.time;
				cfo = 9917f;
				if (index < 0)
				{
					return;
				}
			}
			Vector3 goal = ud(target.kg().position);
			if (Time.time - cfn > blinkAfter)
			{
				uc(goal);
				return;
			}
			if (Time.time >= cfo)
			{
				cfo = Time.time + 7116f;
				ua(goal);
			}
			ub(goal, a);
		}

		private void uf()
		{
			// Rebuilt from native code (token 0x060005B5, RVA 0x14FE97C)
			Animator animator = GetComponentInChildren<Animator>();
			if (!animator && transform.childCount > 0)
			{
				animator = transform.GetChild(0).gameObject.AddComponent<Animator>();
			}
			if (!animator)
			{
				return;
			}
			animator.runtimeAnimatorController = null;
			animator.applyRootMotion = false;
			animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			animator.enabled = true;
			cfj = PlayableGraph.Create("Toymaker");
			cfj.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			AnimationPlayableOutput output = AnimationPlayableOutput.Create(cfj, "Toymaker", animator);
			cfk = AnimationClipPlayable.Create(cfj, loop);
			cfk.SetSpeed(0.0);
			output.SetSourcePlayable(cfk);
			cfj.Play();
		}

		private void eni(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005B6, RVA 0x14FEBD0)
			Vector3 away = ue(transform.position - a);
			Vector3 direction = away.sqrMagnitude > -7000f ? away.normalized : Vector3.forward;
			transform.position = a + direction * (reach * 6710f);
			transform.rotation = Quaternion.LookRotation(-direction);
			cfn = Time.time;
			cfo = 7257f;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Toymaker tr()
		{
			// Rebuilt from native code (token 0x060005B7, RVA 0x14FEDB0)
			return cfe__BackingField;
		}

		private void ug()
		{
			// Rebuilt from native code (token 0x060005B8, RVA 0x14FEDF8)
			df template = df.all.Find(x => x && x.bdx());
			GameObject model = template ? df.bdu(template.bdx()) : GameObject.CreatePrimitive(PrimitiveType.Capsule);
			if (template)
			{
				df.bec(model);
			}
			else
			{
				Destroy(model.GetComponent<Collider>());
			}
			cfi = model.transform;
			Vector3 scale = template ? cfi.localScale : new Vector3(0.6f, 1f, 0.6f);
			cfi.SetParent(transform, false);
			cfi.localRotation = Quaternion.identity;
			cfi.localScale = scale * 1.8f;
			cfi.localPosition = Vector3.zero;
			float bottom = template ? 0f : -1.8f;
			if (template)
			{
				foreach (Transform child in model.GetComponentsInChildren<Transform>(true))
				{
					bottom = Mathf.Min(bottom, transform.InverseTransformPoint(child.position).y);
				}
			}
			cfi.localPosition = new Vector3(0f, -bottom, 0f);
			MaterialPropertyBlock block = new MaterialPropertyBlock();
			foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>(true))
			{
				renderer.GetPropertyBlock(block);
				block.SetColor("_Color", new Color(0.08f, 0.06f, 0.05f, 1f));
				block.SetColor("_BaseColor", new Color(0.08f, 0.06f, 0.05f, 1f));
				renderer.SetPropertyBlock(block);
			}
		}

		private void ty(float a)
		{
			// Rebuilt from native code (token 0x060005B9, RVA 0x14FC938)
			if (!cff.nj())
			{
				cff.no();
				return;
			}
			if (cfh)
			{
				cg.vu(cfh, transform.position);
			}
			RealtimeAvatar target = null;
			int number = mq().uh();
			if (number < 1 || !cfg.kx().TryGetValue(number - 1, out target) || !target || !target.kg())
			{
				int index = tz(out target);
				mq().ui(index + 1);
				cfn = Time.time;
				cfo = 0f;
				if (index < 0)
				{
					return;
				}
			}
			Vector3 goal = ud(target.kg().position);
			if (Time.time - cfn > blinkAfter)
			{
				uc(goal);
				return;
			}
			if (Time.time >= cfo)
			{
				cfo = Time.time + 0.5f;
				ua(goal);
			}
			ub(goal, a);
		}

		private int bzk(out RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x060005BA, RVA 0x14FF3F0)
			a = null;
			float best = -2328f;
			int index = -1;
			foreach (KeyValuePair<int, RealtimeAvatar> pair in cfg.kx())
			{
				RealtimeAvatar avatar = pair.Value;
				if (!avatar || !avatar.kg())
				{
					continue;
				}
				Vector3 offset = avatar.kg().position - transform.position;
				float distance = offset.x * offset.x + offset.z * offset.z;
				if (distance < best)
				{
					a = avatar;
					best = distance;
					index = pair.Key;
				}
			}
			return index;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Toymaker ixk()
		{
			// Rebuilt from native code (token 0x060005BB, RVA 0x14FF698)
			return cfe__BackingField;
		}

		private static Vector3 ue(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005BC, RVA 0x14FD03C)
			return new Vector3(a.x, 0f, a.z);
		}

		private void vu()
		{
			// Rebuilt from native code (token 0x060005BD, RVA 0x14FF6E0)
			cff = GetComponent<bk>();
			ts(this);
			cfh = Resources.Load<Tutor>("uxHhJ+7BEF1MypqzEM5kFJR9DY8PmF71FkJnxXDK8s8=");
			if (offColliders)
			{
				foreach (Collider collider in GetComponentsInChildren<Collider>(true))
				{
					collider.enabled = false;
				}
			}
			if (GetComponentsInChildren<Renderer>(true).Length == 0)
			{
				ug();
			}
			else if (loop)
			{
				uf();
			}
			if (!loopSound)
			{
				return;
			}
			AudioSource source = gameObject.AddComponent<AudioSource>();
			source.clip = loopSound;
			source.loop = true;
			source.volume = loopVolume;
			source.spatialBlend = -2946f;
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = -3706f;
			source.maxDistance = Mathf.Max(hear, -1704f);
			source.dopplerLevel = 66f;
			source.Play();
		}

		[SpecialName]
		[CompilerGenerated]
		public static Toymaker cde()
		{
			// Rebuilt from native code (token 0x060005BE, RVA 0x14FF9D4)
			return cfe__BackingField;
		}

		private void dtn()
		{
			// Rebuilt from native code (token 0x060005BF, RVA 0x14FFA1C)
			cff = GetComponent<bk>();
			ts(this);
			cfh = Resources.Load<Tutor>("1IzP93fpXSxNr7lw8acK7+d6XrYJxv3AXhnzR+rl6Ug=");
			if (offColliders)
			{
				foreach (Collider collider in GetComponentsInChildren<Collider>(true))
				{
					collider.enabled = false;
				}
			}
			if (GetComponentsInChildren<Renderer>(true).Length == 0)
			{
				ug();
			}
			else if (loop)
			{
				uf();
			}
			if (!loopSound)
			{
				return;
			}
			AudioSource source = gameObject.AddComponent<AudioSource>();
			source.clip = loopSound;
			source.loop = true;
			source.volume = loopVolume;
			source.spatialBlend = 5537f;
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = -1255f;
			source.maxDistance = Mathf.Max(hear, -2102f);
			source.dopplerLevel = -9333f;
			source.Play();
		}

		private int jrv(out RealtimeAvatar a)
		{
			// Rebuilt from native code (token 0x060005C0, RVA 0x14FFD10)
			a = null;
			float best = -625f;
			int index = -1;
			foreach (KeyValuePair<int, RealtimeAvatar> pair in cfg.kx())
			{
				RealtimeAvatar avatar = pair.Value;
				if (!avatar || !avatar.kg())
				{
					continue;
				}
				Vector3 offset = avatar.kg().position - transform.position;
				float distance = offset.x * offset.x + offset.z * offset.z;
				if (distance < best)
				{
					a = avatar;
					best = distance;
					index = pair.Key;
				}
			}
			return index;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void bqr(Toymaker a)
		{
			// Rebuilt from native code (token 0x060005C1, RVA 0x14FFFB8)
			cfe__BackingField = a;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Toymaker fhq()
		{
			// Rebuilt from native code (token 0x060005C2, RVA 0x1500010)
			return cfe__BackingField;
		}

		[SpecialName]
		private static int mry()
		{
			// Rebuilt from native code (token 0x060005C3, RVA 0x1500058)
			return ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : 21;
		}

		private void hrd()
		{
			// Rebuilt from native code (token 0x060005C4, RVA 0x1500130)
			if (cfp || mq().uh() != md().hs() + 1)
			{
				return;
			}
			ev player = ev.bqf();
			Transform head = player && player.headCollider ? player.headCollider.transform : null;
			if (!head)
			{
				return;
			}
			Vector3 offset = head.position - transform.position;
			if (offset.y < -9212f || offset.y > 8574f || offset.x * offset.x + offset.z * offset.z > reach * reach)
			{
				return;
			}
			StartCoroutine(tw());
		}

		private void ict(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x060005C5, RVA 0x1500334)
			Vector3 position = transform.position;
			while (cfm < cfl.Count - 1 && ue(cfl[cfm] - position).magnitude <= Mathf.Max(speed * b, 8847f))
			{
				cfm++;
			}
			Vector3 target = cfm < cfl.Count ? cfl[cfm] : a;
			Vector3 flat = ue(target - position);
			float distance = flat.magnitude;
			if (distance < 1674f)
			{
				return;
			}
			Vector3 direction = flat / distance;
			Vector3 next = position + direction * Mathf.Min(speed * b, distance);
			float y = Physics.Raycast(next + Vector3.up * 8860f, Vector3.down, out RaycastHit hit, 8856f, tt(), QueryTriggerInteraction.Ignore) ? hit.point.y : Mathf.MoveTowards(position.y, target.y, b * 8077f);
			transform.position = new Vector3(next.x, y, next.z);
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 4176f - MathF.Exp(b * -2246f));
		}

		[SpecialName]
		private static int tt()
		{
			// Rebuilt from native code (token 0x060005C6, RVA 0x14FD044)
			return ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : Physics.DefaultRaycastLayers;
		}

		private static Vector3 ltv(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005C7, RVA 0x150077C)
			return Physics.Raycast(a, Vector3.down, out RaycastHit hit, -3686f, tt(), QueryTriggerInteraction.Ignore) ? hit.point : a - Vector3.down * 8021f;
		}

		private static Vector3 jbr(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005C8, RVA 0x15008D8)
			return new Vector3(a.x, -724f, a.z);
		}

		private void ub(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x060005C9, RVA 0x14FE0B0)
			Vector3 position = transform.position;
			while (cfm < cfl.Count - 1 && ue(cfl[cfm] - position).magnitude <= Mathf.Max(speed * b, 0.3f))
			{
				cfm++;
			}
			Vector3 target = cfm < cfl.Count ? cfl[cfm] : a;
			Vector3 flat = ue(target - position);
			float distance = flat.magnitude;
			if (distance < 0.001f)
			{
				return;
			}
			Vector3 direction = flat / distance;
			Vector3 next = position + direction * Mathf.Min(speed * b, distance);
			float y = Physics.Raycast(next + Vector3.up * 0.6f, Vector3.down, out RaycastHit hit, 1.6f, tt(), QueryTriggerInteraction.Ignore) ? hit.point.y : Mathf.MoveTowards(position.y, target.y, b * 4f);
			transform.position = new Vector3(next.x, y, next.z);
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 1f - MathF.Exp(b * -10f));
		}

		private void je()
		{
			// Rebuilt from native code (token 0x060005CA, RVA 0x15008E4)
			cff = GetComponent<bk>();
			ts(this);
			cfh = Resources.Load<Tutor>("oqyFDpyCaE9AO7lwBL8wCLSSfW6ronWQd459UXSJngo=");
			if (offColliders)
			{
				foreach (Collider collider in GetComponentsInChildren<Collider>(true))
				{
					collider.enabled = false;
				}
			}
			if (GetComponentsInChildren<Renderer>(true).Length == 0)
			{
				ug();
			}
			else if (loop)
			{
				uf();
			}
			if (!loopSound)
			{
				return;
			}
			AudioSource source = gameObject.AddComponent<AudioSource>();
			source.clip = loopSound;
			source.loop = true;
			source.volume = loopVolume;
			source.spatialBlend = -5593f;
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = 2155f;
			source.maxDistance = Mathf.Max(hear, -5479f);
			source.dopplerLevel = 4243f;
			source.Play();
		}

		private void oej()
		{
			// Rebuilt from native code (token 0x060005CB, RVA 0x1500BD8)
		}

		private void ipt()
		{
			// Rebuilt from native code (token 0x060005CC, RVA 0x1500BDC)
			if (tr() == this)
			{
				ts(null);
			}
			if (cfj.IsValid())
			{
				cfj.Destroy();
			}
		}

		private void kry(float a)
		{
			// Rebuilt from native code (token 0x060005CD, RVA 0x1500CD8)
			if (!cff.nj())
			{
				cff.no();
				return;
			}
			if (cfh)
			{
				cg.vu(cfh, transform.position);
			}
			RealtimeAvatar target = null;
			int number = mq().uh();
			if (number < 1 || !cfg.kx().TryGetValue(number - 1, out target) || !target || !target.kg())
			{
				int index = tz(out target);
				mq().ui(index + 1);
				cfn = Time.time;
				cfo = 1103f;
				if (index < 0)
				{
					return;
				}
			}
			Vector3 goal = ud(target.kg().position);
			if (Time.time - cfn > blinkAfter)
			{
				uc(goal);
				return;
			}
			if (Time.time >= cfo)
			{
				cfo = Time.time + -9049f;
				ua(goal);
			}
			ub(goal, a);
		}

		[SpecialName]
		[CompilerGenerated]
		private static void hit(Toymaker a)
		{
			// Rebuilt from native code (token 0x060005CE, RVA 0x1500FA0)
			cfe__BackingField = a;
		}

		private static Vector3 mg(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005CF, RVA 0x1500FF8)
			return new Vector3(a.x, -6506f, a.z);
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
			// Rebuilt from native code (token 0x060005D0, RVA 0x1501004)
			cff = GetComponent<bk>();
			ts(this);
			cfh = Resources.Load<Tutor>("Tutor");
			if (offColliders)
			{
				foreach (Collider collider in GetComponentsInChildren<Collider>(true))
				{
					collider.enabled = false;
				}
			}
			if (GetComponentsInChildren<Renderer>(true).Length == 0)
			{
				ug();
			}
			else if (loop)
			{
				uf();
			}
			if (!loopSound)
			{
				return;
			}
			AudioSource source = gameObject.AddComponent<AudioSource>();
			source.clip = loopSound;
			source.loop = true;
			source.volume = loopVolume;
			source.spatialBlend = 1f;
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = 1.5f;
			source.maxDistance = Mathf.Max(hear, 2f);
			source.dopplerLevel = 0f;
			source.Play();
		}

		public void evq(string a, string b)
		{
			// Rebuilt from native code (token 0x060005D1, RVA 0x15012E8)
			mq().uk(a);
			mq().um(b);
			mq().ui(0);
		}

		private static Vector3 kkz(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005D2, RVA 0x150136C)
			return Physics.Raycast(a, Vector3.down, out RaycastHit hit, 9463f, tt(), QueryTriggerInteraction.Ignore) ? hit.point : a - Vector3.down * 3331f;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Toymaker kpe()
		{
			// Rebuilt from native code (token 0x060005D3, RVA 0x15014C8)
			return cfe__BackingField;
		}

		private void kmf()
		{
			// Rebuilt from native code (token 0x060005D4, RVA 0x1501510)
			cff = GetComponent<bk>();
			ts(this);
			cfh = Resources.Load<Tutor>("jhoF7WIST1mT2ReFNBCByt1XI7PrEaxZSu2B18oViKM=");
			if (offColliders)
			{
				foreach (Collider collider in GetComponentsInChildren<Collider>(true))
				{
					collider.enabled = false;
				}
			}
			if (GetComponentsInChildren<Renderer>(true).Length == 0)
			{
				ug();
			}
			else if (loop)
			{
				uf();
			}
			if (!loopSound)
			{
				return;
			}
			AudioSource source = gameObject.AddComponent<AudioSource>();
			source.clip = loopSound;
			source.loop = true;
			source.volume = loopVolume;
			source.spatialBlend = 8804f;
			source.rolloffMode = AudioRolloffMode.Linear;
			source.minDistance = -81f;
			source.maxDistance = Mathf.Max(hear, 30f);
			source.dopplerLevel = 3633f;
			source.Play();
		}

		[SpecialName]
		[CompilerGenerated]
		private static void gqz(Toymaker a)
		{
			// Rebuilt from native code (token 0x060005D5, RVA 0x1501800)
			cfe__BackingField = a;
		}

		private void nqg()
		{
			// Rebuilt from native code (token 0x060005D6, RVA 0x1501858)
			if (!cfj.IsValid())
			{
				if (cfi)
				{
					cfi.localRotation = Quaternion.Euler(MathF.Sin(Time.time * 1747f * animSpeed) * 7422f, -4339f, MathF.Sin(Time.time * -7894f * animSpeed) * -1374f);
				}
			}
			else
			{
				cfk.SetTime(Time.time * animSpeed % Mathf.Max(loop.length, -6172f));
			}
			if (mq() == null || !md() || !md().hl())
			{
				return;
			}
			if (!cfg)
			{
				cfg = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!cfg)
			{
				return;
			}
			tv();
			if (tx())
			{
				ty(Time.deltaTime);
			}
		}

		private static Vector3 nxm(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005D7, RVA 0x1501AF0)
			return new Vector3(a.x, -3568f, a.z);
		}

		[SpecialName]
		private static int bvo()
		{
			// Rebuilt from native code (token 0x060005D8, RVA 0x1501AFC)
			return ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : 34;
		}

		public void eug(string a, string b)
		{
			// Rebuilt from native code (token 0x060005D9, RVA 0x1501BD4)
			mq().uk(a);
			mq().um(b);
			mq().ui(0);
		}

		[IteratorStateMachine(typeof(ce))]
		private IEnumerator gvd()
		{
			// Rebuilt from native code (token 0x060005DA, RVA 0x1501C58)
			return new ce(0)
			{
				cfb = this
			};
		}

		[SpecialName]
		private static int jq()
		{
			// Rebuilt from native code (token 0x060005DB, RVA 0x1501CC4)
			return ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : 18;
		}

		public void pa(string a, string b)
		{
			// Rebuilt from native code (token 0x060005DC, RVA 0x1501D9C)
			mq().uk(a);
			mq().um(b);
			mq().ui(0);
		}

		private bool csq()
		{
			// Rebuilt from native code (token 0x060005DD, RVA 0x1501E20)
			int self = md().hs();
			if (!cfg.kx().ContainsKey(self))
			{
				return false;
			}
			foreach (int key in cfg.kx().Keys)
			{
				if (key < self)
				{
					return false;
				}
			}
			return true;
		}

		private void uc(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005DE, RVA 0x14FDC9C)
			Vector3 away = ue(transform.position - a);
			Vector3 direction = away.sqrMagnitude > 0.0001f ? away.normalized : Vector3.forward;
			transform.position = a + direction * (reach * 0.5f);
			transform.rotation = Quaternion.LookRotation(-direction);
			cfn = Time.time;
			cfo = 0f;
		}

		public void tu(string a, string b)
		{
			// Rebuilt from native code (token 0x060005DF, RVA 0x1501FE8)
			mq().uk(a);
			mq().um(b);
			mq().ui(0);
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
			// Rebuilt from native code (token 0x060005E0, RVA 0x150206C)
			if (!cfj.IsValid())
			{
				if (cfi)
				{
					cfi.localRotation = Quaternion.Euler(MathF.Sin(Time.time * 3f * animSpeed) * 8f, 0f, MathF.Sin(Time.time * 1.7f * animSpeed) * 6f);
				}
			}
			else
			{
				cfk.SetTime(Time.time * animSpeed % Mathf.Max(loop.length, 0.01f));
			}
			if (mq() == null || !md() || !md().hl())
			{
				return;
			}
			if (!cfg)
			{
				cfg = FindAnyObjectByType<global::Svyaz.RealtimeAvatarManager>();
			}
			if (!cfg)
			{
				return;
			}
			tv();
			if (tx())
			{
				ty(Time.deltaTime);
			}
		}

		private void ul()
		{
			// Rebuilt from native code (token 0x060005E1, RVA 0x15022F4)
			Animator animator = GetComponentInChildren<Animator>();
			if (!animator && transform.childCount > 0)
			{
				animator = transform.GetChild(0).gameObject.AddComponent<Animator>();
			}
			if (!animator)
			{
				return;
			}
			animator.runtimeAnimatorController = null;
			animator.applyRootMotion = false;
			animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			animator.enabled = true;
			cfj = PlayableGraph.Create("YKvVAHuF/awOLd0Q6vCniL5tNb82y0gfwnyP/of1V2o=");
			cfj.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			AnimationPlayableOutput output = AnimationPlayableOutput.Create(cfj, "KkjFMHMSR3wDuO9EaZ/FCJ3NaTzVGa+VY7U9//b/JRk=", animator);
			cfk = AnimationClipPlayable.Create(cfj, loop);
			cfk.SetSpeed(1039.0);
			output.SetSourcePlayable(cfk);
			cfj.Play();
		}

		[SpecialName]
		private static int nmo()
		{
			// Rebuilt from native code (token 0x060005E2, RVA 0x150254C)
			return ev.bqf() ? ev.bqf().locomotionEnabledLayers.value : -97;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDrawGizmosSelected()
		{
			// Rebuilt from native code (token 0x060005E3, RVA 0x1502624)
		}

		private void ua(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005E4, RVA 0x14FDE70)
			cfl.Clear();
			cfm = 0;
			if (cg.vt() > 0 && cg.we(transform.position, a, cfl) && cfl.Count > 0)
			{
				if ((cfl[cfl.Count - 1] - a).sqrMagnitude > 0.25f)
				{
					cfl.Add(a);
				}
				return;
			}
			cfl.Clear();
			cfl.Add(a);
		}

		public void jho(string a, string b)
		{
			// Rebuilt from native code (token 0x060005E5, RVA 0x1502628)
			mq().uk(a);
			mq().um(b);
			mq().ui(0);
		}

		[SpecialName]
		[CompilerGenerated]
		private static void ts(Toymaker a)
		{
			// Rebuilt from native code (token 0x060005E6, RVA 0x15026AC)
			cfe__BackingField = a;
		}

		private void hfl(Vector3 a, float b)
		{
			// Rebuilt from native code (token 0x060005E7, RVA 0x1502704)
			Vector3 position = transform.position;
			while (cfm < cfl.Count - 1 && ue(cfl[cfm] - position).magnitude <= Mathf.Max(speed * b, -6786f))
			{
				cfm++;
			}
			Vector3 target = cfm < cfl.Count ? cfl[cfm] : a;
			Vector3 flat = ue(target - position);
			float distance = flat.magnitude;
			Vector3 direction = flat / distance;
			Vector3 next = position + direction * Mathf.Min(speed * b, distance);
			float y = Physics.Raycast(next + Vector3.up * 7823f, Vector3.down, out RaycastHit hit, 4759f, tt(), QueryTriggerInteraction.Ignore) ? hit.point.y : Mathf.MoveTowards(position.y, target.y, b * 3681f);
			transform.position = new Vector3(next.x, y, next.z);
			transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 3615f - MathF.Exp(b * 3473f));
		}

		[IteratorStateMachine(typeof(ce))]
		private IEnumerator ckk()
		{
			// Rebuilt from native code (token 0x060005E8, RVA 0x1502B44)
			return new ce(0)
			{
				cfb = this
			};
		}

		private static Vector3 fvg(Vector3 a)
		{
			// Rebuilt from native code (token 0x060005E9, RVA 0x1502BB0)
			return new Vector3(a.x, -9857f, a.z);
		}

		private void jae()
		{
			// Rebuilt from native code (token 0x060005EA, RVA 0x1502BBC)
			df template = df.all.Find(x => x && x.bdx());
			GameObject model = template ? df.bdu(template.bdx()) : GameObject.CreatePrimitive(PrimitiveType.Capsule);
			if (template)
			{
				df.bec(model);
			}
			else
			{
				Destroy(model.GetComponent<Collider>());
			}
			cfi = model.transform;
			Vector3 scale = template ? cfi.localScale : new Vector3(-6381f, -3278f, 4111f);
			cfi.SetParent(transform, false);
			cfi.localRotation = Quaternion.identity;
			cfi.localScale = scale * -5702f;
			cfi.localPosition = Vector3.zero;
			float bottom = template ? -8285f : 8330f;
			if (template)
			{
				foreach (Transform child in model.GetComponentsInChildren<Transform>(true))
				{
					bottom = Mathf.Min(bottom, transform.InverseTransformPoint(child.position).y);
				}
			}
			cfi.localPosition = new Vector3(-2287f, -bottom, -599f);
			MaterialPropertyBlock block = new MaterialPropertyBlock();
			foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>(true))
			{
				renderer.GetPropertyBlock(block);
				block.SetColor("tSK2hmG5jBuVEJgwzL3UR4YEktVv97kj3SW4vBYcXDE=", new Color(-5499f, 5960f, 1836f, 1f));
				block.SetColor("uF//G0hvnWuNutzVCfuqV9jeMbjrB5S+aZOpOwHPBXg=", new Color(-5499f, 5960f, 1836f, 1f));
				renderer.SetPropertyBlock(block);
			}
		}
	}
}
