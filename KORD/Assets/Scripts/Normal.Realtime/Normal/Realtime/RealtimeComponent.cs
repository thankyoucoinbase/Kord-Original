using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Normal.Realtime
{
	[Obsolete("RealtimeComponent has been replaced with RealtimeComponent<TModel>. Please upgrade to the generic class in order to use the new features in Normcore 2.")]
	public class RealtimeComponent : MonoBehaviour, IConfigurableComponent
	{
		public RealtimeView realtimeView { get; private set; }

		public Realtime realtime => null;

		public Room room => null;

		private MethodInfo reflectedCreateModelMethod => null;

		private PropertyInfo reflectedModelProperty => null;

		RealtimeModel IConfigurableComponent.CreateModel()
		{
			return null;
		}

		private object CreateModelFromCustomMethod()
		{
			return null;
		}

		private object CreateModelFromDefaultConstructor()
		{
			return null;
		}

		RealtimeModel IConfigurableComponent.GetModel()
		{
			return null;
		}

		void IConfigurableComponent.SetModel(RealtimeModel model)
		{
		}

		void IConfigurableComponent.SetView(RealtimeView view)
		{
		}
	}
	[RequireComponent(typeof(RealtimeView))]
	public abstract class RealtimeComponent<TModel> : MonoBehaviour, IRealtimeComponent, IRealtimeReferenceable, IConfigurableComponent where TModel : RealtimeModel, new()
	{
		protected TModel model { get; private set; }

		public virtual RealtimeView realtimeView { get; private set; }

		public virtual Realtime realtime => null;

		public virtual Room room => null;

		[Obsolete("This property is deprecated. Use ownerIDSelf or ownerIDInHierarchy instead.")]
		public int ownerID => 0;

		[Obsolete("This property is deprecated. Use isUnownedSelf or isUnownedInHierarchy instead.")]
		public bool isOwnedByWorld => false;

		[Obsolete("This property is deprecated. Use isOwnedLocallySelf or isOwnedLocallyInHierarchy instead.")]
		public bool isOwnedLocally => false;

		[Obsolete("This property is deprecated. Use isOwnedRemotelySelf or isOwnedRemotelyInHierarchy instead.")]
		public bool isOwnedRemotely => false;

		public int ownerIDSelf => 0;

		public int ownerIDInHierarchy => 0;

		public bool isUnownedSelf => false;

		public bool isUnownedInHierarchy => false;

		public bool isOwnedLocallySelf => false;

		public bool isOwnedLocallyInHierarchy => false;

		public bool isOwnedRemotelySelf => false;

		public bool isOwnedRemotelyInHierarchy => false;

		public bool preventOwnershipTakeover
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		RealtimeRefID IRealtimeReferenceable.realtimeRef
		{
			[CompilerGenerated]
			get
			{
				return default;
			}
			[CompilerGenerated]
			set
			{
			}
		}

		public event Action<RealtimeComponent<TModel>, int> ownerIDSelfDidChange;

		protected virtual TModel CreateModel()
		{
			return null;
		}

		protected virtual void OnRealtimeModelReplaced(TModel previousModel, TModel currentModel)
		{
		}

		private void OnModelOwnerIDDidChange(RealtimeModel _, int value)
		{
		}

		RealtimeModel IConfigurableComponent.CreateModel()
		{
			return null;
		}

		RealtimeModel IConfigurableComponent.GetModel()
		{
			return null;
		}

		void IConfigurableComponent.SetModel(RealtimeModel model)
		{
		}

		void IConfigurableComponent.SetView(RealtimeView view)
		{
		}

		private static Exception ModelMissingException()
		{
			return null;
		}

		private void ThrowIfModelMissing()
		{
		}

		public void RequestOwnership()
		{
		}

		public void SetOwnership(int clientID)
		{
		}

		public void ClearOwnership()
		{
		}
	}
}
