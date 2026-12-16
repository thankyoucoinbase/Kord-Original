using System;
using UnityEngine;

namespace Normal.Realtime.Easy
{
	[Serializable]
	internal struct SerializableType : IEquatable<SerializableType>
	{
		[SerializeField]
		private string _fullName;

		[SerializeField]
		private string _assemblyName;

		public string fullName
		{
			get
			{
				// Rebuilt from native code (token 0x06000913, RVA 0x252A2CC)
				return _fullName;
			}
		}

		public string assemblyName
		{
			get
			{
				// Rebuilt from native code (token 0x06000914, RVA 0x252A2D4)
				return _assemblyName;
			}
		}

		public SerializableType(string fullName, string assembly)
		{
			// Rebuilt from native code (token 0x06000915, RVA 0x252A2DC)
			_fullName = fullName;
			_assemblyName = assembly;
		}

		public SerializableType(Type type)
		{
			_fullName = null;
			_assemblyName = null;
		}

		public bool TryResolve(out Type type)
		{
			type = null;
			return false;
		}

		public bool Equals(SerializableType other)
		{
			// Rebuilt from native code (token 0x06000918, RVA 0x252A470)
			if (_fullName != other._fullName) {
				return false;
			}
			return _assemblyName == other._assemblyName;
		}

		public static implicit operator SerializableType(Type type)
		{
			// Rebuilt from native code (token 0x06000919, RVA 0x252A4B8)
			return new global::Normal.Realtime.Easy.SerializableType(type);
		}
	}
}
