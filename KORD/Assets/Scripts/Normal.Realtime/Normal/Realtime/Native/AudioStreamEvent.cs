using System;

namespace Normal.Realtime.Native
{
	public struct AudioStreamEvent
	{
		public enum EventType
		{
			AudioInputStreamClosed = 0,
			AudioOutputStreamOpened = 1,
			AudioOutputStreamClosed = 2
		}

		public EventType eventType;

		public IntPtr nativePointer;

		public IntPtr nativeIdentifier;
	}
}
