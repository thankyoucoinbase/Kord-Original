using System;

namespace Oculus.Platform.Models
{
	public class ContentRating
	{
		public readonly string AgeRatingImageUri;

		public readonly string AgeRatingText;

		public readonly string[] Descriptors;

		public readonly string[] InteractiveElements;

		public readonly string RatingDefinitionUri;

		public ContentRating(IntPtr o)
		{
		}
	}
}
