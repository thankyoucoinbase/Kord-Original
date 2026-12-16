namespace Normal.Realtime.Serialization
{
	public interface ICollection : IStreamWriter, IStreamReader
	{
		uint GetCollectionTypeID();
	}
}
