using System;

namespace Normal.Realtime.Native
{
	public struct RPCMessageEvent
	{
		public int clientID;

		public UIntPtr messageLength;

		public byte reliable;
	}
}
