using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Normal.Realtime
{
	internal static class Debugger
	{
		[StructLayout((LayoutKind)0, Size = 1)]
		private struct DebuggerDetector
		{
		}

		private static bool __attached;

		public static bool Attached
		{
			get
			{
				// Rebuilt from native code (token 0x060006FC, RVA 0x2515E34)
				return global::Normal.Realtime.Debugger.__attached;
			}
		}

		public static event Action onAttached;

		public static event Action onDetached;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Init()
		{
			// Rebuilt from native code (token 0x06000701, RVA 0x251616C)
			if (!UnityEngine.Application.isEditor) {
				if (!Debug.isDebugBuild) return;
			}
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<UnityEngine.PlayerLoop.Initialization, global::Normal.Realtime.Debugger.DebuggerDetector>(new UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction(global::Normal.Realtime.Debugger.Update), -1);
		}

		private static void Update()
		{
			// Rebuilt from native code (token 0x06000702, RVA 0x2516264)
			Action onDetached2;
			var isAttached = System.Diagnostics.Debugger.IsAttached;
			if (global::Normal.Realtime.Debugger.__attached != isAttached) {
				global::Normal.Realtime.Debugger.__attached = isAttached;
				if (!isAttached) {
					if ((object)global::Normal.Realtime.Debugger.onDetached == null) {
						return;
					}
					onDetached2 = global::Normal.Realtime.Debugger.onDetached;
					onDetached2.Invoke();
					return;
				}
				if ((object)global::Normal.Realtime.Debugger.onAttached != null) {
					onDetached2 = global::Normal.Realtime.Debugger.onAttached;
					onDetached2.Invoke();
				}
			}
		}
	}
}
