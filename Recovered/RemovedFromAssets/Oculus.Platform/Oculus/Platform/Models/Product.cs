using System;

namespace Oculus.Platform.Models
{
	public class Product
	{
		public readonly BillingPlanList BillingPlansOptional;

		[Obsolete("Deprecated in favor of BillingPlansOptional")]
		public readonly BillingPlanList BillingPlans;

		public readonly ContentRating ContentRatingOptional;

		[Obsolete("Deprecated in favor of ContentRatingOptional")]
		public readonly ContentRating ContentRating;

		public readonly string CoverUrl;

		public readonly string Description;

		public readonly string FormattedPrice;

		public readonly string IconUrl;

		public readonly string Name;

		public readonly Price Price;

		public readonly string ShortDescription;

		public readonly string Sku;

		public readonly ProductType Type;

		public Product(IntPtr o)
		{
		}
	}
}
