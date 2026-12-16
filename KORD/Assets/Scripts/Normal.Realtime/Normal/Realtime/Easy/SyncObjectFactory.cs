using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Normal.Realtime.Easy
{
	internal class SyncObjectFactory
	{
		[CompilerGenerated]
		private sealed class _003CEnumerateProperties_003Ed__24 : IEnumerable<(Type, Type, string)>, IEnumerable, IEnumerator<(Type, Type, string)>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private (Type declaringType, Type propertyType, string name) _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private UnityEngine.Object obj;

			public UnityEngine.Object _003C_003E3__obj;

			private HashSet<string> _003CvisitedNames_003E5__2;

			private IEnumerator<Type> _003C_003E7__wrap2;

			private IEnumerator<(Type declaringType, Type propertyType, string name)> _003C_003E7__wrap3;

			(Type, Type, string) IEnumerator<(Type, Type, string)>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003C_0028System_002ETypedeclaringType_002CSystem_002ETypepropertyType_002CSystem_002EStringname_0029_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CEnumerateProperties_003Ed__24(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
			}

			private void _003C_003Em__Finally2()
			{
			}

			[DebuggerHidden]
			private (Type, Type, string) System_002ECollections_002EGeneric_002EIEnumerator_003C_0028System_002ETypedeclaringType_002CSystem_002ETypepropertyType_002CSystem_002EStringname_0029_003E_002Eget_Current()
			{
				return default;
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<(Type, Type, string)> IEnumerable<(Type, Type, string)>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CEnumerateProperties_003Ed__26 : IEnumerable<(Type, Type, string)>, IEnumerable, IEnumerator<(Type, Type, string)>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private (Type declaringType, Type propertyType, string name) _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private Type type;

			public Type _003C_003E3__type;

			private PropertyInfo[] _003Cproperties_003E5__2;

			private FieldInfo[] _003C_003E7__wrap2;

			private int _003C_003E7__wrap3;

			private PropertyInfo[] _003C_003E7__wrap4;

			(Type, Type, string) IEnumerator<(Type, Type, string)>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003C_0028System_002ETypedeclaringType_002CSystem_002ETypepropertyType_002CSystem_002EStringname_0029_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CEnumerateProperties_003Ed__26(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			private (Type, Type, string) System_002ECollections_002EGeneric_002EIEnumerator_003C_0028System_002ETypedeclaringType_002CSystem_002ETypepropertyType_002CSystem_002EStringname_0029_003E_002Eget_Current()
			{
				return default;
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<(Type, Type, string)> IEnumerable<(Type, Type, string)>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CEnumerateShaderProperties_003Ed__27 : IEnumerable<(ShaderPropertyType, string)>, IEnumerable, IEnumerator<(ShaderPropertyType, string)>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private (ShaderPropertyType, string) _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private Shader shader;

			public Shader _003C_003E3__shader;

			private int _003Ci_003E5__2;

			(ShaderPropertyType, string) IEnumerator<(ShaderPropertyType, string)>.Current
			{
				[DebuggerHidden]
				get
				{
					return System_002ECollections_002EGeneric_002EIEnumerator_003C_0028UnityEngine_002ERendering_002EShaderPropertyType_002CSystem_002EString_0029_003E_002Eget_Current();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CEnumerateShaderProperties_003Ed__27(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			private (ShaderPropertyType, string) System_002ECollections_002EGeneric_002EIEnumerator_003C_0028UnityEngine_002ERendering_002EShaderPropertyType_002CSystem_002EString_0029_003E_002Eget_Current()
			{
				return default;
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<(ShaderPropertyType, string)> IEnumerable<(ShaderPropertyType, string)>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		[CompilerGenerated]
		private sealed class _003CEnumerateTypeHierarchy_003Ed__25 : IEnumerable<Type>, IEnumerable, IEnumerator<Type>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private Type _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private Type type;

			public Type _003C_003E3__type;

			Type IEnumerator<Type>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CEnumerateTypeHierarchy_003Ed__25(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<Type> IEnumerable<Type>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private ReflectionPropertyUpdaterProvider _updaterProvider;

		private MaterialPropertyUpdaterProvider _materialUpdaterProvider;

		public static SyncObjectFactory instance { get; }

		public void Validate(GameObject gameObject, List<SyncObject> syncObjects)
		{
			// Rebuilt from native code (token 0x0600092B, RVA 0x252A700)
			global::Normal.Realtime.Easy.SyncObjectFactory.ValidateSyncObjects(gameObject, syncObjects);
			global::Normal.Realtime.Easy.SyncObjectFactory.ValidateTargetObjects(gameObject, syncObjects);
			global::Normal.Realtime.Easy.SyncObjectFactory.ValidateObjectIDs(syncObjects);
			global::Normal.Realtime.Easy.SyncObjectFactory.ValidateProperties(syncObjects);
		}

		public void Validate(List<SyncMaterial> syncMaterials)
		{
		}

		public bool TryCreateModel(SyncObject syncObject, out SyncObjectModel model)
		{
			model = null;
			return false;
		}

		private bool TryCreateProperty(UnityEngine.Object target, SyncProperty syncProperty, out IProperty property, out IPropertyUpdater updater, out IPropertyInterpolator interpolator)
		{
			property = null;
			updater = null;
			interpolator = null;
			return false;
		}

		public bool TryCreateModel(object target, IEnumerable<SyncShaderProperty> syncShaderProperties, out SyncObjectModel model)
		{
			model = null;
			return false;
		}

		private bool TryCreateProperty(object target, SyncShaderProperty syncShaderProperty, out IProperty property, out IPropertyUpdater updater, out IPropertyInterpolator interpolator)
		{
			property = null;
			updater = null;
			interpolator = null;
			return false;
		}

		internal static bool TryGetTypeFromShaderPropertyType(ShaderPropertyType shaderPropertyType, out Type type)
		{
			type = null;
			return false;
		}

		private static IProperty CreateProperty(Type type, RealtimePropertyType propertyType, uint id, object value)
		{
			return null;
		}

		private static IPropertyInterpolator CreatePropertyInterpolator(Type type)
		{
			return null;
		}

		private static void ValidateSyncObjects(GameObject gameObject, List<SyncObject> syncObjects)
		{
		}

		private static void ValidateTargetObjects(GameObject gameObject, List<SyncObject> syncObjects)
		{
		}

		private static void ValidateObjectIDs(List<SyncObject> syncObjects)
		{
		}

		private static void ValidateProperties(List<SyncObject> syncObjects)
		{
		}

		private static void ValidateProperties(List<SyncProperty> properties, HashSet<(Type, Type, string)> reflectedProperties)
		{
		}

		private static bool IsObsolete(Type type, string propertyName, out string reason)
		{
			reason = null;
			return false;
		}

		private static void ValidateSyncIDs(List<SyncProperty> syncProperties)
		{
		}

		private static void ValidateSyncIDs(List<SyncShaderProperty> syncProperties)
		{
		}

		private static SyncObject CreateSyncObject(UnityEngine.Object target)
		{
			return null;
		}

		internal static bool IsObjectExcluded(UnityEngine.Object obj)
		{
			return false;
		}

		[IteratorStateMachine(typeof(_003CEnumerateProperties_003Ed__24))]
		internal static IEnumerable<(Type, Type, string)> EnumerateProperties(UnityEngine.Object obj)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CEnumerateTypeHierarchy_003Ed__25))]
		private static IEnumerable<Type> EnumerateTypeHierarchy(Type type)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CEnumerateProperties_003Ed__26))]
		private static IEnumerable<(Type, Type, string)> EnumerateProperties(Type type)
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CEnumerateShaderProperties_003Ed__27))]
		internal static IEnumerable<(ShaderPropertyType, string)> EnumerateShaderProperties(Shader shader)
		{
			return null;
		}

		private static bool IsHiddenProperty(Shader shader, int index)
		{
			return false;
		}

		private static bool CanSyncType(ShaderPropertyType type)
		{
			// Rebuilt from native code (token 0x06000943, RVA 0x252E114)
			if ((ulong)type > (ulong)(5)) {
				return false;
			}
			return ((47 >> (int)type) & 1) != 0;
		}

		private static bool TryGetNextID(HashSet<uint> ids, out uint nextID)
		{
			nextID = default;
			return false;
		}

		public SyncObjectFactory()
		{
			// Rebuilt from native code (token 0x06000945, RVA 0x252E134)
			_updaterProvider = new global::Normal.Realtime.Easy.ReflectionPropertyUpdaterProvider();
			_materialUpdaterProvider = new global::Normal.Realtime.Easy.MaterialPropertyUpdaterProvider();
		}

		static SyncObjectFactory()
		{
			// Rebuilt from native code (token 0x06000946, RVA 0x252E1D8)
			global::Normal.Realtime.Easy.SyncObjectFactory.instance = new global::Normal.Realtime.Easy.SyncObjectFactory();
		}
	}
}
