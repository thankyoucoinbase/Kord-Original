namespace Newtonsoft.Json.Bson
{
	internal class BsonString : BsonValue
	{
		public int ByteCount { get; set; }

		public bool IncludeLength { get; }

		public BsonString(object value, bool includeLength)
			: base(null, (BsonType)0)
		{
		}
	}
}
