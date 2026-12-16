using System;
using System.Diagnostics;

namespace Newtonsoft.Json.Serialization
{
	public class DiagnosticsTraceWriter : ITraceWriter
	{
		public TraceLevel LevelFilter { get; set; }

		private TraceEventType GetTraceEventType(TraceLevel level)
		{
			return (TraceEventType)0;
		}

		public void Trace(TraceLevel level, string message, Exception? ex)
		{
		}
	}
}
