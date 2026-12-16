using System;

namespace Newtonsoft.Json.Linq
{
	public class JsonMergeSettings
	{
		private MergeArrayHandling _mergeArrayHandling;

		private MergeNullValueHandling _mergeNullValueHandling;

		private StringComparison _propertyNameComparison;

		public MergeArrayHandling MergeArrayHandling
		{
			get
			{
				return MergeArrayHandling.Concat;
			}
			set
			{
			}
		}

		public MergeNullValueHandling MergeNullValueHandling
		{
			get
			{
				return MergeNullValueHandling.Ignore;
			}
			set
			{
			}
		}

		public StringComparison PropertyNameComparison
		{
			get
			{
				return StringComparison.CurrentCulture;
			}
			set
			{
			}
		}
	}
}
