namespace Normal.Realtime.Serialization
{
	public interface IStreamWriter
	{
		int WriteLength(StreamContext context);

		void Write(WriteStream stream, StreamContext context);
	}
}
