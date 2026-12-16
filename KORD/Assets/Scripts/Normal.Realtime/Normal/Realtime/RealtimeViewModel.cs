using System.Collections.Generic;
using Normal.Realtime.Serialization;

namespace Normal.Realtime
{
	public class RealtimeViewModel : RealtimeModel
	{
		private struct CachedModelUpdate
		{
			public readonly bool updateIsFromUs;

			public readonly uint updateID;

			public readonly double packetRoomTime;

			public readonly ReadBuffer buffer;

			public CachedModelUpdate(bool updateIsFromUs, uint updateID, double packetRoomTime, ReadBuffer buffer)
			{
				// Rebuilt from native code (token 0x0600077A, RVA 0x251CA94)
				this.updateID = updateID;
				this.packetRoomTime = packetRoomTime;
				this.updateIsFromUs = updateIsFromUs;
				this.buffer = buffer;
			}
		}

		public enum PropertyID : uint
		{
			UUID = 1u,
			PrefabName = 2u,
			Components = 3u,
			ChildViews = 4u
		}

		private string _UUID;

		private string _prefabName;

		private ImmutableModelCollection _componentsModel;

		private CachedModelUpdate _cachedComponentsModel;

		private List<CachedModelUpdate> _cachedComponentsModelDeltaUpdates;

		private ImmutableModelCollection _childViewsModel;

		private CachedModelUpdate _cachedChildViewsModel;

		private List<CachedModelUpdate> _cachedChildViewsModelDeltaUpdates;

		public RealtimeView realtimeView { get; private set; }

		public string UUID
		{
			get
			{
				// Rebuilt from native code (token 0x06000769, RVA 0x251B4A4)
				return _UUID;
			}
			internal set
			{
				// Rebuilt from native code (token 0x0600076A, RVA 0x251B4AC)
				_UUID = value;
			}
		}

		public string prefabName
		{
			get
			{
				// Rebuilt from native code (token 0x0600076B, RVA 0x251B4B4)
				return _prefabName;
			}
		}

		public ImmutableModelCollection componentsModel
		{
			get
			{
				// Rebuilt from native code (token 0x0600076C, RVA 0x251B4BC)
				return _componentsModel;
			}
		}

		public ImmutableModelCollection childViewsModel
		{
			get
			{
				// Rebuilt from native code (token 0x0600076D, RVA 0x251B4C4)
				return _childViewsModel;
			}
		}

		public RealtimeViewModel() : base(new global::Normal.Realtime.Serialization.MetaModel(), null)
		{
			// Rebuilt from native code (token 0x0600076E, RVA 0x251B4CC)

		}

		public RealtimeViewModel(string sceneViewUUID, string prefabName, int ownerID, MetaModel.LifetimeFlags lifetimeFlags, ImmutableModelCollection componentsModel, ImmutableModelCollection childViewsModel)
		{
		}

		public RealtimeViewModel(ImmutableModelCollection componentsModel, ImmutableModelCollection childViewsModel) : base(new global::Normal.Realtime.Serialization.MetaModel(), null)
		{
			// Rebuilt from native code (token 0x06000770, RVA 0x2519350)
			SetChildModels(componentsModel, childViewsModel);
		}

		private void SetChildModels(ImmutableModelCollection componentsModel, ImmutableModelCollection childViewsModel)
		{
		}

		internal void SetChildModelsAndDeserializeCacheIfNeeded(ImmutableModelCollection componentsModel, ImmutableModelCollection childViewsModel)
		{
		}

		internal void SetRealtimeView(RealtimeView realtimeView)
		{
			// Rebuilt from native code (token 0x06000773, RVA 0x2519CB8)
			this.realtimeView = realtimeView;
		}

		private void CreateComponentsModelAndChildViewsModelIfNeeded(string prefabName)
		{
		}

		private void DeserializeCachedComponentsModelIfNeeded(StreamContext context = default(StreamContext))
		{
		}

		private void DeserializeCachedChildViewsModelIfNeeded(StreamContext context = default(StreamContext))
		{
		}

		protected override int WriteLength(StreamContext context)
		{
			// Rebuilt from native code (token 0x06000777, RVA 0x251BFC8)
			int num;
			int num2;
			var num5 = MetaModelWriteLength(context);
			if (!context.fullModel) {
				num2 = num5;
			} else {
				if (System.String.IsNullOrEmpty(_UUID)) {
					num = num5;
				} else {
					num = global::Normal.Realtime.Serialization.WriteStream.WriteStringLength(1, _UUID) + num5;
				}
				if (System.String.IsNullOrEmpty(_prefabName)) {
					num2 = num;
				} else {
					num2 = global::Normal.Realtime.Serialization.WriteStream.WriteStringLength(2, _prefabName) + num;
				}
			}
			int num3;
			if (_componentsModel == null) {
				num3 = num2;
			} else {
				num3 = global::Normal.Realtime.Serialization.WriteStream.WriteModelLength(3, _componentsModel, context, false) + num2;
			}
			int num4;
			if (_childViewsModel == null) {
				num4 = num3;
			} else {
				num4 = global::Normal.Realtime.Serialization.WriteStream.WriteModelLength(4, _childViewsModel, context, false) + num3;
			}
			return num4;
		}

		protected override void Write(WriteStream stream, StreamContext context)
		{
		}

		protected override void Read(ReadStream stream, StreamContext context)
		{
		}
	}
}
