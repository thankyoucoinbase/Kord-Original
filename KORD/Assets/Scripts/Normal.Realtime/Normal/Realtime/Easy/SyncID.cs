using System;
using UnityEngine;

namespace Normal.Realtime.Easy
{
	[Serializable]
	internal struct SyncID : IEquatable<SyncID>
	{
		[SerializeField]
		private uint _id;

		[SerializeField]
		private uint _prevID;

		public bool changed
		{
			get
			{
				// Rebuilt from native code (token 0x0600091A, RVA 0x252A4E0)
				return _id != _prevID;
			}
		}

		public bool isValid
		{
			get
			{
				// Rebuilt from native code (token 0x0600091B, RVA 0x252A4F0)
				return _id != 0;
			}
		}

		public void ApplyChange()
		{
			// Rebuilt from native code (token 0x0600091C, RVA 0x252A500)
			_prevID = _id;
		}

		public void Revert()
		{
			// Rebuilt from native code (token 0x0600091D, RVA 0x252A50C)
			_id = _prevID;
		}

		public uint ToUInt()
		{
			// Rebuilt from native code (token 0x0600091E, RVA 0x252A518)
			return _id;
		}

		public static implicit operator SyncID(uint id)
		{
			// Rebuilt from native code (token 0x0600091F, RVA 0x252A520)
			return (SyncID)((id & 0xFFFFFFFF) | ((long)id << 32));
		}

		public static implicit operator uint(SyncID id)
		{
			// Rebuilt from native code (token 0x06000920, RVA 0x2527980)
			return id._id;
		}

		public bool Equals(SyncID other)
		{
			// Rebuilt from native code (token 0x06000921, RVA 0x252A52C)
			if (_id != other._id) {
				return false;
			}
			return _prevID == other._prevID;
		}
	}
}
