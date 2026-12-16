using System.Collections.Generic;

namespace Normal.Realtime
{
	public class MatcherValidationErrorException : MatcherErrorException
	{
		public struct ValidationError
		{
			public string field { get; internal set; }

			public string error { get; internal set; }
		}

		private readonly List<ValidationError> _validationErrors;

		public override string Message => null;

		public IReadOnlyList<ValidationError> validationErrors
		{
			get
			{
				// Rebuilt from native code (token 0x0600059A, RVA 0x2500D48)
				return _validationErrors;
			}
		}

		internal MatcherValidationErrorException(IEnumerable<ValidationError> validationErrors, string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x0600059C, RVA 0x2500DCC)
			return new global::Normal.Realtime.Internal.MatcherErrorBase(this);
		}
	}
}
