using System;
using UnityEngine;

namespace Normal.Utility
{
	public static class Extensions
	{
		public static T AddComponentIfNeeded<T>(this GameObject gameObject, out bool found) where T : Component
		{
			found = default;
			return null;
		}

		public static T AddComponentToHierarchyIfNeeded<T>(this GameObject gameObject, out bool found) where T : Component
		{
			found = default;
			return null;
		}

		public static T GetComponentInParent<T>(this Component obj, bool includeInactive) where T : Component
		{
			return null;
		}

		internal static void InvokeSafe(this Action action)
		{
			// Rebuilt from native code (token 0x06000058, RVA 0x24CA800)
			if ((object)action == null) return;
			try {
				action.Invoke();
			} catch (Exception exception) {
				Debug.LogException(exception);
			}
		}

		internal static void InvokeSafe<T>(this Action<T> action, T arg)
		{
		}
	}
}
