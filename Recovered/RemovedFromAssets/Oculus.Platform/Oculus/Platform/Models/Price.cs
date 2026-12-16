using System;

namespace Oculus.Platform.Models
{
	public class Price
	{
		public readonly uint AmountInHundredths;

		public readonly string Currency;

		public readonly string Formatted;

		public Price(IntPtr o)
		{
		}
	}
}
