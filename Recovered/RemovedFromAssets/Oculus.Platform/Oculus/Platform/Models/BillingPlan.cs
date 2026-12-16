using System;

namespace Oculus.Platform.Models
{
	public class BillingPlan
	{
		public readonly PaidOffer PaidOffer;

		public readonly TrialOfferList TrialOffersOptional;

		[Obsolete("Deprecated in favor of TrialOffersOptional")]
		public readonly TrialOfferList TrialOffers;

		public BillingPlan(IntPtr o)
		{
		}
	}
}
