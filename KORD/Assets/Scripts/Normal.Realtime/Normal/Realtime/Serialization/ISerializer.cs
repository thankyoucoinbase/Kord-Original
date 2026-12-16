namespace Normal.Realtime.Serialization
{
	public interface ISerializer
	{
	}
	public interface ISerializer<T> : ISerializer
	{
		int Length(T value);

		void Write(ref WriteStream stream, T value);

		void Read(ref ReadStream stream, ref T value);
	}
}
