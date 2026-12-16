using System.Collections.Generic;

namespace Normal.Realtime
{
	internal class IndexedSet<T>
	{
		private readonly Dictionary<T, int> _indices;

		private readonly List<T> _elements;

		internal void Add(T value)
		{
		}

		internal void Remove(T value)
		{
		}

		internal IReadOnlyList<T> GetElements()
		{
			return null;
		}
	}
}
