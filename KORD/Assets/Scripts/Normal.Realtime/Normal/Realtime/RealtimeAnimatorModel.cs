using System;
using System.Collections.Generic;
using Normal.Realtime.Serialization;
using UnityEngine;

namespace Normal.Realtime
{
	public class RealtimeAnimatorModel : RealtimeModel
	{
		private enum PropertyID
		{
			Parameters = 1,
			Layers = 2,
			AvatarIKGoals = 3,
			AvatarIKHints = 4
		}

		internal const int __avatarIKGoalCount = 4;

		internal Action onWillWrite;

		internal Action onDidRead;

		private RealtimeSet<AnimatorParameterModel> _parameters;

		private RealtimeSet<AnimatorLayerModel> _layers;

		private RealtimeArray<AvatarIKGoalModel> _avatarIKGoals;

		private RealtimeArray<AvatarIKHintModel> _avatarIKHints;

		private ModelProperty<RealtimeSet<AnimatorParameterModel>> _parametersProperty;

		private ModelProperty<RealtimeSet<AnimatorLayerModel>> _layersProperty;

		private ModelProperty<RealtimeArray<AvatarIKGoalModel>> _avatarIKGoalsProperty;

		private ModelProperty<RealtimeArray<AvatarIKHintModel>> _avatarIKHintsProperty;

		private Dictionary<int, AnimatorParameterModel> _nameHashToParameterModel;

		private Dictionary<int, AnimatorLayerModel> _nameHashToLayerModel;

		internal RealtimeSet<AnimatorParameterModel> parameters
		{
			get
			{
				// Rebuilt from native code (token 0x060000DC, RVA 0x24D23C8)
				return _parameters;
			}
		}

		internal RealtimeSet<AnimatorLayerModel> layers
		{
			get
			{
				// Rebuilt from native code (token 0x060000DD, RVA 0x24D23D0)
				return _layers;
			}
		}

		internal void RebuildCache()
		{
		}

		internal AnimatorParameterModel GetOrCreateParameterModel(int nameHash)
		{
			return null;
		}

		internal AnimatorLayerModel GetOrCreateLayerModel(int nameHash)
		{
			return null;
		}

		internal AvatarIKGoalModel GetAvatarIKGoalModel(AvatarIKGoal avatarIKGoal)
		{
			return null;
		}

		internal AvatarIKHintModel GetAvatarIKHintModel(AvatarIKHint avatarIKHint)
		{
			return null;
		}

		protected override void OnWillWriteWrapper()
		{
			// Rebuilt from native code (token 0x060000E4, RVA 0x24D28DC)
			onWillWrite?.Invoke();
		}

		protected override void OnDidReadWrapper()
		{
			// Rebuilt from native code (token 0x060000E5, RVA 0x24D28F8)
			onDidRead?.Invoke();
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

		private static void Resize<TModel>(RealtimeArray<TModel> array, int size) where TModel : RealtimeModel, new()
		{
		}
	}
}
