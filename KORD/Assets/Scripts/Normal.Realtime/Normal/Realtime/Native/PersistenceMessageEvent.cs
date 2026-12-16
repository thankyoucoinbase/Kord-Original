using System;

namespace Normal.Realtime.Native
{
	public struct PersistenceMessageEvent
	{
		public int clientID;

		public UIntPtr messageLength;

		public byte reliable;
	}
}
