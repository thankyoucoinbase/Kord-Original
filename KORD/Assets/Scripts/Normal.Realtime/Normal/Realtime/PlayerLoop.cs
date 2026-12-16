using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Normal.Realtime
{
	public static class PlayerLoop
	{
		[StructLayout((LayoutKind)0, Size = 1)]
		internal struct NormcoreInitialization
		{
			[StructLayout((LayoutKind)0, Size = 1)]
			public struct RoomInitializationUpdate
			{
			}
		}

		[StructLayout((LayoutKind)0, Size = 1)]
		internal struct NormcoreEarlyUpdate
		{
			[StructLayout((LayoutKind)0, Size = 1)]
			public struct RealtimeEarlyUpdate
			{
			}
		}

		[StructLayout((LayoutKind)0, Size = 1)]
		internal struct NormcorePreUpdate
		{
			[StructLayout((LayoutKind)0, Size = 1)]
			public struct AnimatorPreUpdate
			{
			}

			[StructLayout((LayoutKind)0, Size = 1)]
			public struct TransformPreUpdate
			{
			}

			[StructLayout((LayoutKind)0, Size = 1)]
			public struct UserPreUpdate
			{
			}
		}

		[StructLayout((LayoutKind)0, Size = 1)]
		internal struct NormcorePostLateUpdate
		{
			[StructLayout((LayoutKind)0, Size = 1)]
			public struct UserPostLateUpdate
			{
			}

			[StructLayout((LayoutKind)0, Size = 1)]
			public struct RoomPostLateUpdate
			{
			}
		}

		internal const string __missingSystemsErrorMessage = "Normcore's systems are missing from the PlayerLoop and have been re-registered. Check for a package or script that rebuilds the player loop from PlayerLoop.GetDefaultPlayerLoop() instead of modifying PlayerLoop.GetCurrentPlayerLoop().";

		private static readonly List<WeakReference<IPreUpdate>> __preUpdateInstances;

		private static readonly List<WeakReference<IPostLateUpdate>> __postLateUpdateInstances;

		private static readonly List<WeakReference<Realtime>> __recentlyAddedRealtimeInstances;

		private static readonly List<WeakReference<Room>> __recentlyAddedRooms;

		private static readonly List<WeakReference<Realtime>> __realtimeInstances;

		private static readonly List<WeakReference<Room>> __rooms;

		private static readonly List<WeakReference<RealtimeTransform>> __realtimeTransforms;

		private static readonly List<WeakReference<RealtimeAnimator>> __realtimeAnimators;

		public static void RegisterPreUpdate(IPreUpdate preUpdate)
		{
			// Rebuilt from native code (token 0x0600042A, RVA 0x24F2B40)
			global::Normal.Realtime.PlayerLoop.RegisterInstance<global::Normal.Realtime.IPreUpdate>(global::Normal.Realtime.PlayerLoop.__preUpdateInstances, preUpdate);
		}

		public static void UnregisterPreUpdate(IPreUpdate preUpdate)
		{
			// Rebuilt from native code (token 0x0600042B, RVA 0x24F2BB8)
			global::Normal.Realtime.PlayerLoop.UnregisterInstance<global::Normal.Realtime.IPreUpdate>(global::Normal.Realtime.PlayerLoop.__preUpdateInstances, preUpdate);
		}

		public static void RegisterPostLateUpdate(IPostLateUpdate postLateUpdate)
		{
			// Rebuilt from native code (token 0x0600042C, RVA 0x24F2C30)
			global::Normal.Realtime.PlayerLoop.RegisterInstance<global::Normal.Realtime.IPostLateUpdate>(global::Normal.Realtime.PlayerLoop.__postLateUpdateInstances, postLateUpdate);
		}

		public static void UnregisterPostLateUpdate(IPostLateUpdate postLateUpdate)
		{
			// Rebuilt from native code (token 0x0600042D, RVA 0x24F2CA8)
			global::Normal.Realtime.PlayerLoop.UnregisterInstance<global::Normal.Realtime.IPostLateUpdate>(global::Normal.Realtime.PlayerLoop.__postLateUpdateInstances, postLateUpdate);
		}

		internal static void RegisterRoom(Room room)
		{
			// Rebuilt from native code (token 0x0600042E, RVA 0x24F2D20)
			global::Normal.Realtime.PlayerLoop.CheckIntegrity();
			global::Normal.Realtime.PlayerLoop.RegisterInstance<global::Normal.Realtime.Room>(global::Normal.Realtime.PlayerLoop.__rooms, room);
			global::Normal.Realtime.PlayerLoop.RegisterInstance<global::Normal.Realtime.Room>(global::Normal.Realtime.PlayerLoop.__recentlyAddedRooms, room);
		}

		internal static void UnregisterRoom(Room room)
		{
			// Rebuilt from native code (token 0x0600042F, RVA 0x24F2E68)
			global::Normal.Realtime.PlayerLoop.UnregisterInstance<global::Normal.Realtime.Room>(global::Normal.Realtime.PlayerLoop.__rooms, room);
			global::Normal.Realtime.PlayerLoop.UnregisterInstance<global::Normal.Realtime.Room>(global::Normal.Realtime.PlayerLoop.__recentlyAddedRooms, room);
		}

		internal static void RegisterRealtime(Realtime realtime)
		{
			// Rebuilt from native code (token 0x06000430, RVA 0x24F2EF8)
			global::Normal.Realtime.PlayerLoop.RegisterInstance<global::Normal.Realtime.Realtime>(global::Normal.Realtime.PlayerLoop.__realtimeInstances, realtime);
			global::Normal.Realtime.PlayerLoop.RegisterInstance<global::Normal.Realtime.Realtime>(global::Normal.Realtime.PlayerLoop.__recentlyAddedRealtimeInstances, realtime);
		}

		internal static void UnregisterRealtime(Realtime realtime)
		{
			// Rebuilt from native code (token 0x06000431, RVA 0x24F2F88)
			global::Normal.Realtime.PlayerLoop.UnregisterInstance<global::Normal.Realtime.Realtime>(global::Normal.Realtime.PlayerLoop.__realtimeInstances, realtime);
			global::Normal.Realtime.PlayerLoop.UnregisterInstance<global::Normal.Realtime.Realtime>(global::Normal.Realtime.PlayerLoop.__recentlyAddedRealtimeInstances, realtime);
		}

		internal static void RegisterRealtimeTransform(RealtimeTransform realtimeTransform)
		{
			// Rebuilt from native code (token 0x06000432, RVA 0x24F3018)
			global::Normal.Realtime.PlayerLoop.RegisterInstance<global::Normal.Realtime.RealtimeTransform>(global::Normal.Realtime.PlayerLoop.__realtimeTransforms, realtimeTransform);
		}

		internal static void UnregisterRealtimeTransform(RealtimeTransform realtimeTransform)
		{
			// Rebuilt from native code (token 0x06000433, RVA 0x24F3090)
			global::Normal.Realtime.PlayerLoop.UnregisterInstance<global::Normal.Realtime.RealtimeTransform>(global::Normal.Realtime.PlayerLoop.__realtimeTransforms, realtimeTransform);
		}

		internal static void RegisterRealtimeAnimator(RealtimeAnimator realtimeAnimator)
		{
			// Rebuilt from native code (token 0x06000434, RVA 0x24F3108)
			global::Normal.Realtime.PlayerLoop.RegisterInstance<global::Normal.Realtime.RealtimeAnimator>(global::Normal.Realtime.PlayerLoop.__realtimeAnimators, realtimeAnimator);
		}

		internal static void UnregisterRealtimeAnimator(RealtimeAnimator realtimeAnimator)
		{
			// Rebuilt from native code (token 0x06000435, RVA 0x24F3180)
			global::Normal.Realtime.PlayerLoop.UnregisterInstance<global::Normal.Realtime.RealtimeAnimator>(global::Normal.Realtime.PlayerLoop.__realtimeAnimators, realtimeAnimator);
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Initialize()
		{
		}

		private static void RegisterSystems()
		{
			// Rebuilt from native code (token 0x06000437, RVA 0x24F3430)
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<UnityEngine.PlayerLoop.Initialization, global::Normal.Realtime.PlayerLoop.NormcoreInitialization>(null, 0);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<global::Normal.Realtime.PlayerLoop.NormcoreInitialization, global::Normal.Realtime.PlayerLoop.NormcoreInitialization.RoomInitializationUpdate>(new UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction(global::Normal.Realtime.PlayerLoop.InvokeRoomInitializationUpdate), -1);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<UnityEngine.PlayerLoop.EarlyUpdate, global::Normal.Realtime.PlayerLoop.NormcoreEarlyUpdate>(null, -1);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<global::Normal.Realtime.PlayerLoop.NormcoreEarlyUpdate, global::Normal.Realtime.PlayerLoop.NormcoreEarlyUpdate.RealtimeEarlyUpdate>(new UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction(global::Normal.Realtime.PlayerLoop.InvokeEarlyUpdate), -1);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<UnityEngine.PlayerLoop.PreUpdate, global::Normal.Realtime.PlayerLoop.NormcorePreUpdate>(null, -1);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<global::Normal.Realtime.PlayerLoop.NormcorePreUpdate, global::Normal.Realtime.PlayerLoop.NormcorePreUpdate.AnimatorPreUpdate>(new UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction(global::Normal.Realtime.PlayerLoop.InvokeAnimatorPreUpdate), -1);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<global::Normal.Realtime.PlayerLoop.NormcorePreUpdate, global::Normal.Realtime.PlayerLoop.NormcorePreUpdate.TransformPreUpdate>(new UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction(global::Normal.Realtime.PlayerLoop.InvokeTransformPreUpdate), -1);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<global::Normal.Realtime.PlayerLoop.NormcorePreUpdate, global::Normal.Realtime.PlayerLoop.NormcorePreUpdate.UserPreUpdate>(new UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction(global::Normal.Realtime.PlayerLoop.InvokeUserPreUpdate), -1);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystemAfter<UnityEngine.PlayerLoop.PostLateUpdate.DirectorLateUpdate, global::Normal.Realtime.PlayerLoop.NormcorePostLateUpdate>(null);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<global::Normal.Realtime.PlayerLoop.NormcorePostLateUpdate, global::Normal.Realtime.PlayerLoop.NormcorePostLateUpdate.UserPostLateUpdate>(new UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction(global::Normal.Realtime.PlayerLoop.InvokeUserPostLateUpdate), -1);
			global::Normal.Realtime.PlayerLoopExtensions.RegisterSystem<global::Normal.Realtime.PlayerLoop.NormcorePostLateUpdate, global::Normal.Realtime.PlayerLoop.NormcorePostLateUpdate.RoomPostLateUpdate>(new UnityEngine.LowLevel.PlayerLoopSystem.UpdateFunction(global::Normal.Realtime.PlayerLoop.InvokeRoomPostLateUpdate), -1);
		}

		internal static bool IsRegistered()
		{
			return false;
		}

		internal static void CheckIntegrity()
		{
			// Rebuilt from native code (token 0x06000439, RVA 0x24F2DB4)
			if (!global::Normal.Realtime.PlayerLoop.IsRegistered()) {
				global::Normal.Realtime.PlayerLoop.RegisterSystems();
				Debug.LogError("Normcore's systems are missing from the PlayerLoop and have been re-registered. Check for a package or script that rebuilds the player loop from PlayerLoop.GetDefaultPlayerLoop() instead of modifying PlayerLoop.GetCurrentPlayerLoop().");
			}
		}

		private static void InvokeRoomInitializationUpdate()
		{
		}

		private static void InvokeRoomPostLateUpdate()
		{
		}

		private static void InvokeEarlyUpdate()
		{
		}

		private static void InvokeAnimatorPreUpdate()
		{
		}

		private static void InvokeTransformPreUpdate()
		{
		}

		private static void InvokeUserPreUpdate()
		{
		}

		private static void InvokeUserPostLateUpdate()
		{
		}

		private static void RegisterInstance<T>(List<WeakReference<T>> list, T instance) where T : class
		{
		}

		private static void UnregisterInstance<T>(List<WeakReference<T>> list, T instance) where T : class
		{
		}

		private static void InvokeSafe<T>(List<WeakReference<T>> list, Action<T> action) where T : class
		{
		}

		static PlayerLoop()
		{
			// Rebuilt from native code (token 0x06000444, RVA 0x24F4284)
			global::Normal.Realtime.PlayerLoop.__preUpdateInstances = new List<WeakReference<global::Normal.Realtime.IPreUpdate>>();
			global::Normal.Realtime.PlayerLoop.__postLateUpdateInstances = new List<WeakReference<global::Normal.Realtime.IPostLateUpdate>>();
			global::Normal.Realtime.PlayerLoop.__recentlyAddedRealtimeInstances = new List<WeakReference<global::Normal.Realtime.Realtime>>();
			global::Normal.Realtime.PlayerLoop.__recentlyAddedRooms = new List<WeakReference<global::Normal.Realtime.Room>>();
			global::Normal.Realtime.PlayerLoop.__realtimeInstances = new List<WeakReference<global::Normal.Realtime.Realtime>>();
			global::Normal.Realtime.PlayerLoop.__rooms = new List<WeakReference<global::Normal.Realtime.Room>>();
			global::Normal.Realtime.PlayerLoop.__realtimeTransforms = new List<WeakReference<global::Normal.Realtime.RealtimeTransform>>();
			global::Normal.Realtime.PlayerLoop.__realtimeAnimators = new List<WeakReference<global::Normal.Realtime.RealtimeAnimator>>();
		}
	}
}
