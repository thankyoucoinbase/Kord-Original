using System;
using System.Runtime.InteropServices;

namespace UnityEngine.XR.OpenXR
{
	internal class DiagnosticReport
	{
		private const string LibraryName = "UnityOpenXR";

		public static readonly ulong k_NullSection;

		[PreserveSig]
		public static extern void StartReport();

		[PreserveSig]
		public static extern ulong GetSection(string sectionName);

		[PreserveSig]
		public static extern void AddSectionEntry(ulong sectionHandle, string sectionEntry, string sectionBody);

		[PreserveSig]
		public static extern void AddSectionBreak(ulong sectionHandle);

		[PreserveSig]
		public static extern void AddEventEntry(string eventName, string eventData);

		[PreserveSig]
		private static extern void Internal_DumpReport();

		[PreserveSig]
		private static extern void Internal_DumpReport(string reason);

		[PreserveSig]
		private static extern IntPtr Internal_GenerateReport();

		[PreserveSig]
		private static extern void Internal_ReleaseReport(IntPtr report);

		internal static string GenerateReport()
		{
			return null;
		}

		public static void DumpReport(string reason)
		{
		}
	}
}
