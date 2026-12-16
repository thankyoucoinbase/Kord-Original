using System;
using Oculus.Platform.Models;

namespace Oculus.Platform
{
	public class MessageWithPushNotificationResult : Message<PushNotificationResult>
	{
		public MessageWithPushNotificationResult(IntPtr c_message)
			: base((IntPtr)0)
		{
		}

		public override PushNotificationResult GetPushNotificationResult()
		{
			return null;
		}

		protected override PushNotificationResult GetDataFromMessage(IntPtr c_message)
		{
			return null;
		}
	}
}
