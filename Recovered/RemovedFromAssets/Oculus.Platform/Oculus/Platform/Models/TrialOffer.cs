using System;

namespace Oculus.Platform.Models
{
	public class TrialOffer
	{
		public readonly int MaxTermCount;

		public readonly Price Price;

		public readonly OfferTerm TrialTerm;

		public readonly OfferType TrialType;

		public TrialOffer(IntPtr o)
		{
		}
	}
}
