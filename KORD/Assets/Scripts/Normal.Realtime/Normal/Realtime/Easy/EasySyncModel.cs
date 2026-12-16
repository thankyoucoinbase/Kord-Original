using System.Collections.Generic;
using Normal.Realtime.Serialization;

namespace Normal.Realtime.Easy
{
	public class EasySyncModel : RealtimeModel
	{
		private enum PropertyID
		{
			GameObject = 1,
			Materials = 2
		}

		private ImmutableModelCollection _gameObjectModel;

		private ImmutableModelCollection _materialsModel;

		private ModelProperty<ImmutableModelCollection> _gameObjectProperty;

		private ModelProperty<ImmutableModelCollection> _materialsProperty;

		private static Dictionary<uint, RealtimeModel> __empty { get; }

		internal ImmutableModelCollection gameObjectModel
		{
			get
			{
				// Rebuilt from native code (token 0x060008A8, RVA 0x2526B78)
				return _gameObjectModel;
			}
		}

		internal ImmutableModelCollection materialsModel
		{
			get
			{
				// Rebuilt from native code (token 0x060008A9, RVA 0x2526B80)
				return _materialsModel;
			}
		}

		public EasySyncModel() : this(global::Normal.Realtime.Easy.EasySyncModel.__empty, global::Normal.Realtime.Easy.EasySyncModel.__empty)
		{
			// Rebuilt from native code (token 0x060008AA, RVA 0x2526B88)

		}

		public EasySyncModel(IReadOnlyDictionary<uint, RealtimeModel> gameObjectAndComponents, IReadOnlyDictionary<uint, RealtimeModel> materials)
		{
		}

		protected override int WriteLength(StreamContext context)
		{
			return 0;
		}

		protected override void Read(ReadStream stream, StreamContext context)
		{
		}

		protected override void Write(WriteStream stream, StreamContext context)
		{
		}

		static EasySyncModel()
		{
			// Rebuilt from native code (token 0x060008AF, RVA 0x2527440)
			global::Normal.Realtime.Easy.EasySyncModel.__empty = new Dictionary<uint, global::Normal.Realtime.RealtimeModel>();
		}
	}
}
