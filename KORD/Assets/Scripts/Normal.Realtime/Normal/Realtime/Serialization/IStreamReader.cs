namespace Normal.Realtime.Serialization
{
	public interface IStreamReader
	{
		void Read(ReadStream stream, StreamContext context);
	}
}
