using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace Newtonsoft.Json.Utilities
{
	internal static class MiscellaneousUtils
	{
		[Conditional("DEBUG")]
		public static void Assert([DoesNotReturnIf(false)] bool condition, string? message = null)
		{
		}

		public static bool ValueEquals(object? objA, object? objB)
		{
			return false;
		}

		public static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string paramName, object actualValue, string message)
		{
			return null;
		}

		public static string ToString(object? value)
		{
			return null;
		}

		public static int ByteArrayCompare(byte[] a1, byte[] a2)
		{
			return 0;
		}

		public static string GetPrefix(string qualifiedName)
		{
			return null;
		}

		public static string GetLocalName(string qualifiedName)
		{
			return null;
		}

		public static void GetQualifiedNameParts(string qualifiedName, out string? prefix, out string localName)
		{
			prefix = null;
			localName = null;
		}

		internal static RegexOptions GetRegexOptions(string optionsText)
		{
			return RegexOptions.None;
		}
	}
}
