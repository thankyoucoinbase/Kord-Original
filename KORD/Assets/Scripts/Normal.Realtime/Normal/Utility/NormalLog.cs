using System;
using System.Diagnostics;
using UnityEngine;

namespace Normal.Utility
{
	public static class NormalLog
	{
		[Conditional("NORMAL_LOG_TRACE")]
		public static void Trace(object message)
		{
			// Rebuilt from native code (token 0x0600001A, RVA 0x24C8234)
			UnityEngine.Debug.Log(message);
		}

		[Conditional("NORMAL_LOG_TRACE")]
		public static void Trace(object message, UnityEngine.Object context)
		{
			// Rebuilt from native code (token 0x0600001B, RVA 0x24C828C)
			UnityEngine.Debug.Log(message, context);
		}

		[Conditional("NORMAL_LOG_DEBUG")]
		[Conditional("NORMAL_LOG_TRACE")]
		public static void Debug(object message)
		{
			// Rebuilt from native code (token 0x0600001C, RVA 0x24C82F4)
			UnityEngine.Debug.Log(message);
		}

		[Conditional("NORMAL_LOG_DEBUG")]
		[Conditional("NORMAL_LOG_TRACE")]
		public static void Debug(object message, UnityEngine.Object context)
		{
			// Rebuilt from native code (token 0x0600001D, RVA 0x24C834C)
			UnityEngine.Debug.Log(message, context);
		}

		public static void Info(object message)
		{
			// Rebuilt from native code (token 0x0600001E, RVA 0x24C83B4)
			UnityEngine.Debug.Log(message);
		}

		public static void Info(object message, UnityEngine.Object context)
		{
			// Rebuilt from native code (token 0x0600001F, RVA 0x24C840C)
			UnityEngine.Debug.Log(message, context);
		}

		public static void Warning(object message)
		{
			// Rebuilt from native code (token 0x06000020, RVA 0x24C8474)
			UnityEngine.Debug.LogWarning(message);
		}

		public static void Warning(object message, UnityEngine.Object context)
		{
			// Rebuilt from native code (token 0x06000021, RVA 0x24C84CC)
			UnityEngine.Debug.LogWarning(message, context);
		}

		public static void Error(object message)
		{
			// Rebuilt from native code (token 0x06000022, RVA 0x24C8534)
			UnityEngine.Debug.LogError(message);
		}

		public static void Error(object message, UnityEngine.Object context)
		{
			// Rebuilt from native code (token 0x06000023, RVA 0x24C858C)
			UnityEngine.Debug.LogError(message, context);
		}

		public static void Exception(Exception exception)
		{
			// Rebuilt from native code (token 0x06000024, RVA 0x24C85F4)
			UnityEngine.Debug.LogException(exception);
		}

		public static void Exception(Exception exception, UnityEngine.Object context)
		{
			// Rebuilt from native code (token 0x06000025, RVA 0x24C864C)
			UnityEngine.Debug.LogException(exception, context);
		}
	}
}
