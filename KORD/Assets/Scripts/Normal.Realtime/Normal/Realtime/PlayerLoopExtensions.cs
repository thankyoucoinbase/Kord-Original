using System;
using UnityEngine.LowLevel;

namespace Normal.Realtime
{
	internal static class PlayerLoopExtensions
	{
		public static bool RegisterSystem<TSystem, TSubSystem>(PlayerLoopSystem.UpdateFunction update = null, int index = -1)
		{
			return false;
		}

		public static bool RegisterSystemAfter<TAnchor, TSystem>(PlayerLoopSystem.UpdateFunction update = null)
		{
			return false;
		}

		private static bool RegisterSubSystem<TSubSystem>(PlayerLoopSystem loop, PlayerLoopSystem parent, PlayerLoopSystem.UpdateFunction update, int index)
		{
			return false;
		}

		public static void DeregisterUpdate<TSubSystem>(PlayerLoopSystem.UpdateFunction update)
		{
		}

		public static bool TryFindSubSystem<T>(this PlayerLoopSystem system, out PlayerLoopSystem result)
		{
			result = default;
			return false;
		}

		public static bool TryFindSubSystem(this PlayerLoopSystem system, Type subsystemType, out PlayerLoopSystem result)
		{
			result = default;
			return false;
		}

		public static bool TryFindParentOf<T>(this PlayerLoopSystem system, out PlayerLoopSystem parent)
		{
			parent = default;
			return false;
		}

		public static bool TryFindParentOf(this PlayerLoopSystem system, Type childType, out PlayerLoopSystem parent)
		{
			parent = default;
			return false;
		}

		public static bool TryUpdate(this ref PlayerLoopSystem system, PlayerLoopSystem subSystemToUpdate)
		{
			return false;
		}

		public static void AddSubSystem<T>(this ref PlayerLoopSystem system, int index, PlayerLoopSystem.UpdateFunction update = null)
		{
		}

		public static int IndexOf<T>(this ref PlayerLoopSystem system)
		{
			// Rebuilt from native code (token 0x0600045C, RVA 0x17A1BB0)
			return global::Normal.Realtime.PlayerLoopExtensions.IndexOf(ref system, typeof(T));
		}

		public static int IndexOf(this ref PlayerLoopSystem system, Type subsystemType)
		{
			return 0;
		}
	}
}
