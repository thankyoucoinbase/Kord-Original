namespace Normal.Realtime.Serialization
{
	public interface IMetaModelExtension : IStreamReader, IStreamWriter
	{
		uint modelType { get; }
	}
}
