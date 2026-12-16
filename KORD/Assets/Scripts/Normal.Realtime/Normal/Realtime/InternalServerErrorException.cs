namespace Normal.Realtime
{
	public class InternalServerErrorException : MatcherErrorException
	{
		public override string Message
		{
			get
			{
				// Rebuilt from native code (token 0x060005C0, RVA 0x25014A8)
				if (!System.String.IsNullOrEmpty(details)) {
					return global::Normal.Realtime.NormcoreException.AppendNextDetail(this.Message, "Details", details);
				}
				return this.Message;
			}
		}

		public string details { get; }

		internal InternalServerErrorException(string details, string message)
			: base(null)
		{
		}

		internal override DisconnectEvent CreateDisconnectEvent()
		{
			// Rebuilt from native code (token 0x060005C3, RVA 0x2501560)
			return new global::Normal.Realtime.InternalServerError(this);
		}
	}
}
