using System;
using UnityEngine;

namespace Unity.XR.CoreUtils
{
	[Serializable]
	public struct SerializableGuid : IEquatable<SerializableGuid>
	{
		private static readonly SerializableGuid k_Empty;

		[HideInInspector]
		[SerializeField]
		private ulong m_GuidLow;

		[HideInInspector]
		[SerializeField]
		private ulong m_GuidHigh;

		public static SerializableGuid Empty => default;

		public Guid Guid => default;

		public SerializableGuid(ulong guidLow, ulong guidHigh)
		{
			m_GuidLow = 0uL;
			m_GuidHigh = 0uL;
		}

		public override int GetHashCode()
		{
			return 0;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		public string ToString(string format)
		{
			return null;
		}

		public string ToString(string format, IFormatProvider provider)
		{
			return null;
		}

		public bool Equals(SerializableGuid other)
		{
			return false;
		}

		public static bool operator ==(SerializableGuid lhs, SerializableGuid rhs)
		{
			return false;
		}

		public static bool operator !=(SerializableGuid lhs, SerializableGuid rhs)
		{
			return false;
		}
	}
}
