using System;

namespace Normal.Realtime
{
	public class NormcoreException : Exception
	{
		public virtual string displayMessage { get; }

		internal NormcoreException(string message, Exception innerException = null) : base(message, innerException)
		{
			// Rebuilt from native code (token 0x06000708, RVA 0x2513768)
			displayMessage = message;
		}

		protected static string AppendSingleDetail(string message, string details)
		{
			// Rebuilt from native code (token 0x06000709, RVA 0x2513FCC)
			string num;
			if (details == null) {
				num = ": null.";
				return message + num;
			}
			if (details.Length == 0) {
				num = ": Empty string.";
				return message + num;
			}
			return message + ": " + global::Normal.Realtime.NormcoreException.WrapWithDoubleQuotes(details) + ".";
		}

		protected static string AppendNextDetail(string message, string label, string details)
		{
			return null;
		}

		private static string WrapWithDoubleQuotes(string text)
		{
			return null;
		}
	}
}
