using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public interface IProperty
	{
		int WriteLength(StreamContext context);

		bool Write(WriteStream stream, StreamContext context);

		bool Read(ReadStream stream, StreamContext context);
	}
	public interface IProperty<T> : IProperty
	{
		T value { get; set; }
	}
}
