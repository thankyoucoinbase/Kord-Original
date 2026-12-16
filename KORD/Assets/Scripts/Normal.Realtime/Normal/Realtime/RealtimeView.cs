using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Normal.Realtime.Serialization;
using UnityEngine;
using UnityEngine.Serialization;

namespace Normal.Realtime
{
	[DefaultExecutionOrder(-100)]
	[AddComponentMenu("Normcore/Realtime View")]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	public class RealtimeView : MonoBehaviour, IRealtimeComponent, IRealtimeReferenceable, IConfigurableComponent
	{
		public delegate Realtime SceneViewWillRegisterDelegate(RealtimeView realtimeView);

		public const int ExecutionOrder = -100;

		[SerializeField]
		private Realtime _realtime;

		[SerializeField]
		[Obsolete]
		private byte[] _sceneViewUUID;

		[SerializeField]
		private string _viewUUID;

		[SerializeField]
		private bool _sceneViewPreventOwnershipTakeover;

		[FormerlySerializedAs("_sceneViewDestroyWhenOwnerOrLastClientLeaves")]
		[SerializeField]
		private bool _sceneViewDestroyWhenLastClientLeaves;

		[SerializeField]
		private List<SerializableComponentIDPair> _components;

		[SerializeField]
		private List<SerializableComponentIDPair> _childViews;

		private RealtimeViewHierarchy _hierarchy;

		private RealtimeComponentMap _componentMap;

		private RealtimeComponentMap _childViewMap;

		private bool _realtimeIsValid;

		internal RealtimeViewModel model;

		public SceneViewWillRegisterDelegate sceneViewWillRegisterWithRealtime;

		private static readonly List<IRealtimeComponent> _tempRealtimeComponents;

		private bool _isViewSetOnComponents;

		internal RealtimeViewHierarchy hierarchy
		{
			get
			{
				// Rebuilt from native code (token 0x06000715, RVA 0x2516C90)
				global::Normal.Realtime.RealtimeViewHierarchy realtimeViewHierarchy = default;
				if (_hierarchy != null) {
					realtimeViewHierarchy = _hierarchy;
				} else {
					var realtimeViewHierarchy2 = new global::Normal.Realtime.RealtimeViewHierarchy(this);
					_hierarchy = realtimeViewHierarchy2;
					realtimeViewHierarchy = realtimeViewHierarchy2;
				}
				return realtimeViewHierarchy;
			}
		}

		public string viewUUID
		{
			get
			{
				// Rebuilt from native code (token 0x06000716, RVA 0x2516DC4)
				return _viewUUID;
			}
		}

		public string prefabName
		{
			get
			{
				// Rebuilt from native code (token 0x06000717, RVA 0x2516DCC)
				if (model == null || model.prefabName == null) {
					throw global::Normal.Realtime.RealtimeView.ModelMissingException();
				}
				return model.prefabName;
			}
		}

		public bool isChildView
		{
			get
			{
				// Rebuilt from native code (token 0x0600071A, RVA 0x2516EBC)
				return !this.isRootView;
			}
		}

		public bool isRootView => false;

		public bool isPrefabView => false;

		public bool isSceneView => false;

		public bool isRootSceneView
		{
			get
			{
				// Rebuilt from native code (token 0x0600071E, RVA 0x2516FB4)
				bool flag;
				if (!this.isRootView) {
					flag = false;
				} else {
					flag = !String.IsNullOrEmpty(_viewUUID);
				}
				return flag;
			}
		}

		public bool isRootPrefabView
		{
			get
			{
				// Rebuilt from native code (token 0x0600071F, RVA 0x2516F68)
				if (!this.isRootView) {
					return false;
				}
				return String.IsNullOrEmpty(_viewUUID);
			}
		}

		public RealtimeView realtimeView
		{
			get
			{
				// Rebuilt from native code (token 0x06000738, RVA 0x251A190)
				return this;
			}
		}

		public Realtime realtime
		{
			get
			{
				// Rebuilt from native code (token 0x06000739, RVA 0x251A194)
				if (!_realtimeIsValid) {
					return null;
				}
				return _realtime;
			}
		}

		public Room room
		{
			get
			{
				// Rebuilt from native code (token 0x0600073A, RVA 0x251A1AC)
				if ((object)_realtime == null) {
					return null;
				}
				return _realtime.room;
			}
		}

		[Obsolete("This property is deprecated. Use ownerIDSelf or ownerIDInHierarchy instead.")]
		public int ownerID
		{
			get
			{
				// Rebuilt from native code (token 0x0600073B, RVA 0x251A1C4)
				return this.ownerIDSelf;
			}
		}

		[Obsolete("This property is deprecated. Use isUnownedSelf or isUnownedInHierarchy instead.")]
		public bool isOwnedByWorld => false;

		[Obsolete("This property is deprecated. Use isOwnedLocallySelf or isOwnedLocallyInHierarchy instead.")]
		public bool isOwnedLocally
		{
			get
			{
				// Rebuilt from native code (token 0x0600073D, RVA 0x251A22C)
				return this.isOwnedLocallySelf;
			}
		}

		[Obsolete("This property is deprecated. Use isOwnedRemotelySelf or isOwnedRemotelyInHierarchy instead.")]
		public bool isOwnedRemotely
		{
			get
			{
				// Rebuilt from native code (token 0x0600073E, RVA 0x251A278)
				return this.isOwnedRemotelySelf;
			}
		}

		public int ownerIDSelf
		{
			get
			{
				// Rebuilt from native code (token 0x0600073F, RVA 0x251A1C8)
				if (model == null) {
					throw global::Normal.Realtime.RealtimeView.ModelMissingException();
				}
				return model.ownerIDSelf;
			}
		}

		public int ownerIDInHierarchy
		{
			get
			{
				// Rebuilt from native code (token 0x06000740, RVA 0x251A2C4)
				if (model == null) {
					throw global::Normal.Realtime.RealtimeView.ModelMissingException();
				}
				return model.ownerIDInHierarchy;
			}
		}

		public bool isUnownedSelf
		{
			get
			{
				// Rebuilt from native code (token 0x06000741, RVA 0x251A30C)
				if (model == null) {
					throw global::Normal.Realtime.RealtimeView.ModelMissingException();
				}
				return model.isUnownedSelf;
			}
		}

		public bool isUnownedInHierarchy
		{
			get
			{
				// Rebuilt from native code (token 0x06000742, RVA 0x251A354)
				if (model == null) {
					throw global::Normal.Realtime.RealtimeView.ModelMissingException();
				}
				return model.isUnownedInHierarchy;
			}
		}

		public bool isOwnedLocallySelf
		{
			get
			{
				// Rebuilt from native code (token 0x06000743, RVA 0x251A230)
				if (model == null) {
					throw global::Normal.Realtime.RealtimeView.ModelMissingException();
				}
				return model.isOwnedLocallySelf;
			}
		}

		public bool isOwnedLocallyInHierarchy
		{
			get
			{
				// Rebuilt from native code (token 0x06000744, RVA 0x251A39C)
				if (model == null) {
					throw global::Normal.Realtime.RealtimeView.ModelMissingException();
				}
				return model.isOwnedLocallyInHierarchy;
			}
		}

		public bool isOwnedRemotelySelf
		{
			get
			{
				// Rebuilt from native code (token 0x06000745, RVA 0x251A27C)
				if (model == null) {
					throw global::Normal.Realtime.RealtimeView.ModelMissingException();
				}
				return model.isOwnedRemotelySelf;
			}
		}

		public bool isOwnedRemotelyInHierarchy
		{
			get
			{
				// Rebuilt from native code (token 0x06000746, RVA 0x251A3E4)
				if (model == null) {
					throw global::Normal.Realtime.RealtimeView.ModelMissingException();
				}
				return model.isOwnedRemotelyInHierarchy;
			}
		}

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

		[Obsolete("destroyWhenOwnerOrLastClientLeaves has been split into destroyWhenOwnerLeaves and destroyWhenLastClientLeaves.")]
		public bool destroyWhenOwnerOrLastClientLeaves
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool destroyWhenLastClientLeaves
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool destroyWhenOwnerLeaves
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

		public event Action<RealtimeView, int> ownerIDSelfDidChange;

		public event Action<RealtimeView> didReplaceAllComponentModels;

		internal bool IsParentViewOf(RealtimeView childView)
		{
			return false;
		}

		public RealtimeView GetRootView()
		{
			return null;
		}

		public RealtimeView GetParentView()
		{
			return null;
		}

		private void OnModelOwnerIDDidChange(RealtimeModel _, int value)
		{
			// Rebuilt from native code (token 0x06000724, RVA 0x25172A8)
			if ((object)ownerIDSelfDidChange == null) return;
			try {
				ownerIDSelfDidChange.Invoke(this, value);
			} catch (Exception exception) {
				Debug.LogException(exception);
			}
		}

		private void Awake()
		{
			// Rebuilt from native code (token 0x06000725, RVA 0x2517368)
			AwakeInternal();
		}

		internal void AwakeInternal()
		{
		}

		private RealtimeComponentMap GetOrCreateChildViewMap()
		{
			// Rebuilt from native code (token 0x06000727, RVA 0x251748C)
			global::Normal.Realtime.RealtimeComponentMap realtimeComponentMap = default;
			if (_childViewMap != null) {
				realtimeComponentMap = _childViewMap;
			} else {
				var realtimeComponentMap2 = global::Normal.Realtime.RealtimeView.DeserializeChildViews(_childViews);
				_childViewMap = realtimeComponentMap2;
				realtimeComponentMap = realtimeComponentMap2;
			}
			return realtimeComponentMap;
		}

		private RealtimeComponentMap GetOrCreateComponentMap()
		{
			// Rebuilt from native code (token 0x06000728, RVA 0x251750C)
			global::Normal.Realtime.RealtimeComponentMap realtimeComponentMap = default;
			if (_componentMap != null) {
				realtimeComponentMap = _componentMap;
			} else {
				var realtimeComponentMap2 = global::Normal.Realtime.RealtimeView.DeserializeComponents(_components);
				_componentMap = realtimeComponentMap2;
				realtimeComponentMap = realtimeComponentMap2;
			}
			return realtimeComponentMap;
		}

		private static RealtimeComponentMap DeserializeChildViews(List<SerializableComponentIDPair> data)
		{
			return null;
		}

		private static RealtimeComponentMap DeserializeComponents(List<SerializableComponentIDPair> data)
		{
			return null;
		}

		private void Start()
		{
			// Rebuilt from native code (token 0x0600072B, RVA 0x2518660)
			if (!this.isRootSceneView) {
				if (!this.isRootPrefabView) return;
				if (model == null) {
					Debug.LogError("RealtimeView model is null. Was this view instantiated with GameObject.Instantiate instead of Realtime.Instantiate? Make sure you're passing a prefab name and not a prefab reference to avoid accidentally calling GameObject.Instantiate().", this); return;
				}
				return;
			}
			ResolveSceneViewRealtime();
			SetRealtimeOnChildViews(_realtime);
			if ((object)_realtime == null) return;
			_realtime.RegisterSceneRealtimeView(this);
		}

		private void OnDestroy()
		{
			// Rebuilt from native code (token 0x0600072C, RVA 0x2518E18)
			if (!this.isRootSceneView) return;
			if ((object)_realtime == null) return;
			_realtime.UnregisterSceneRealtimeView(this, true);
		}

		private void ResolveSceneViewRealtime()
		{
		}

		internal RealtimeViewModel CreateRootSceneViewModel()
		{
			// Rebuilt from native code (token 0x0600072E, RVA 0x2518E4C)
			if (!this.isRootSceneView) {
				Debug.LogError("RealtimeView: Asked to create root scene view model for view that's not a root scene view. This is a bug!");
			}
			return new global::Normal.Realtime.RealtimeViewModel(_viewUUID, null, -1, ((MetaModel.LifetimeFlags)(!_sceneViewDestroyWhenLastClientLeaves ? ((_sceneViewPreventOwnershipTakeover ? 1 : 0) << 1) : (((_sceneViewPreventOwnershipTakeover ? 1 : 0) << 1) | 4))), CreateComponentsModel(), CreateChildViewsModel());
		}

		internal RealtimeViewModel CreateRootPrefabViewModel(string prefabName, int ownerID, MetaModel.LifetimeFlags lifetimeFlags)
		{
			// Rebuilt from native code (token 0x0600072F, RVA 0x2519194)
			if (!this.isRootPrefabView) {
				Debug.LogError("RealtimeView: Asked to create root prefab view model for view that's not on the root of a prefab. This is a bug!");
			}
			return new global::Normal.Realtime.RealtimeViewModel(null, prefabName, ownerID, lifetimeFlags, CreateComponentsModel(), CreateChildViewsModel());
		}

		internal RealtimeViewModel CreateChildViewModel()
		{
			// Rebuilt from native code (token 0x06000730, RVA 0x2519288)
			if (this.isRootView) {
				Debug.LogError("RealtimeView: Asked to create child view model for view that's not a child view. This is a bug!");
			}
			return new global::Normal.Realtime.RealtimeViewModel(CreateComponentsModel(), CreateChildViewsModel());
		}

		internal ImmutableModelCollection CreateComponentsModel()
		{
			// Rebuilt from native code (token 0x06000731, RVA 0x2518F48)
			return global::Normal.Realtime.RealtimeView.CreateRealtimeModelCollection(GetOrCreateComponentMap());
		}

		internal ImmutableModelCollection CreateChildViewsModel()
		{
			// Rebuilt from native code (token 0x06000732, RVA 0x2518FAC)
			return global::Normal.Realtime.RealtimeView.CreateRealtimeModelCollection(GetOrCreateChildViewMap());
		}

		private static ImmutableModelCollection CreateRealtimeModelCollection(RealtimeComponentMap components)
		{
			return null;
		}

		RealtimeModel IConfigurableComponent.CreateModel()
		{
			return null;
		}

		RealtimeModel IConfigurableComponent.GetModel()
		{
			// Rebuilt from native code (token 0x06000735, RVA 0x2519948)
			return model;
		}

		void IConfigurableComponent.SetModel(RealtimeModel model)
		{
		}

		void IConfigurableComponent.SetView(RealtimeView view)
		{
			// Rebuilt from native code (token 0x06000737, RVA 0x251A18C)

		}

		public void RequestOwnership()
		{
			// Rebuilt from native code (token 0x06000747, RVA 0x251A42C)
			ThrowIfModelMissing();
			if (model == null) return;
			model.RequestOwnership(false);
		}

		public void SetOwnership(int clientID)
		{
			// Rebuilt from native code (token 0x06000748, RVA 0x251A49C)
			ThrowIfModelMissing();
			if (model == null) return;
			model.SetOwnership(clientID, false);
		}

		public void ClearOwnership()
		{
			// Rebuilt from native code (token 0x06000749, RVA 0x251A4DC)
			ThrowIfModelMissing();
			if (model == null) return;
			model.ClearOwnership(false);
		}

		public void RequestOwnershipOfSelfAndChildren()
		{
		}

		public void ClearOwnershipOfSelfAndChildren()
		{
		}

		private static Exception ModelMissingException()
		{
			// Rebuilt from native code (token 0x06000754, RVA 0x2516E18)
			return new Exception("This view doesn't have a model yet. Wait until the model is present before interacting with the ownership.");
		}

		private void ThrowIfModelMissing()
		{
			// Rebuilt from native code (token 0x06000755, RVA 0x251A458)
			if (model == null) {
				throw global::Normal.Realtime.RealtimeView.ModelMissingException();
			}
		}

		internal static RealtimeView InstantiateViewPrefab(RealtimeViewModel model, Realtime realtime)
		{
			return null;
		}

		private void SetViewOnComponents(bool recursive)
		{
		}

		private void AssignRealtimeRef(RealtimeRefID viewRef)
		{
		}

		private void SetRealtimeRecursively(Realtime realtime)
		{
			// Rebuilt from native code (token 0x06000759, RVA 0x251AFC4)
			_realtime = realtime;
			_realtimeIsValid = true;
			SetRealtimeOnChildViews(realtime);
		}

		private void SetRealtimeOnChildViews(Realtime realtime)
		{
		}

		private static void BindModelsToComponentMap(ImmutableModelCollection models, RealtimeComponentMap components)
		{
		}

		internal IRealtimeComponent GetComponentByID(uint componentID)
		{
			return null;
		}

		public RealtimeView()
		{
			// Rebuilt from native code (token 0x0600075F, RVA 0x251B0AC)
			_sceneViewDestroyWhenLastClientLeaves = true;
			_components = new List<global::Normal.Realtime.SerializableComponentIDPair>();
			_childViews = new List<global::Normal.Realtime.SerializableComponentIDPair>();
		}

		static RealtimeView()
		{
			// Rebuilt from native code (token 0x06000760, RVA 0x251B160)
			global::Normal.Realtime.RealtimeView._tempRealtimeComponents = new List<global::Normal.Realtime.IRealtimeComponent>();
		}
	}
}
