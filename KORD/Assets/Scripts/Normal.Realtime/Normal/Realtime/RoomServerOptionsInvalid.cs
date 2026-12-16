using System.Collections.Generic;
using Normal.Realtime.Internal;

namespace Normal.Realtime
{
	public class RoomServerOptionsInvalid : MatcherErrorBase
	{
		public struct ValidationError
		{
			public string field { get; internal set; }

			public string error { get; internal set; }
		}

		private readonly List<ValidationError> _validationErrors;

		public IReadOnlyList<ValidationError> validationErrors
		{
			get
			{
				// Rebuilt from native code (token 0x06000556, RVA 0x24FFA70)
				return _validationErrors;
			}
		}

		internal RoomServerOptionsInvalid(RoomServerOptionsInvalidException e)
			: base(null)
		{
		}
	}
}
