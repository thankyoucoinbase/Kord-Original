using System.Collections.Generic;

namespace Normal.Realtime
{
	public class RoomServerOptionsInvalidException : MatcherValidationErrorException
	{
		internal RoomServerOptionsInvalidException(IEnumerable<ValidationError> validationErrors, string message) : base(validationErrors, message)
		{
			// Rebuilt from native code (token 0x060005A1, RVA 0x2500E48)

		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005A2, RVA 0x2500E4C)
			return new global::Normal.Realtime.RoomServerOptionsInvalid(this);
		}
	}
}
