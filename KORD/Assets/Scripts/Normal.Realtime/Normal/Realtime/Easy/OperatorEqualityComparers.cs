using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Normal.Realtime.Easy
{
	internal static class OperatorEqualityComparers
	{
		private abstract class OperatorEqualityComparer<T> : EqualityComparer<T>
		{
			public override int GetHashCode(T obj)
			{
				return 0;
			}
		}

		private sealed class Vector2OperatorEqualityComparer : OperatorEqualityComparer<Vector2>
		{
			public override bool Equals(Vector2 x, Vector2 y)
			{
				// Rebuilt from native code (token 0x060008F2, RVA 0x2529CDC)
				return (x.x - y.x) * (x.x - y.x) + (x.y - y.y) * (x.y - y.y) < 9.9999994e-11f;
			}
		}

		private sealed class Vector3OperatorEqualityComparer : OperatorEqualityComparer<Vector3>
		{
			public override bool Equals(Vector3 x, Vector3 y)
			{
				// Rebuilt from native code (token 0x060008F4, RVA 0x2529D04)
				return (x.z - y.z) * (x.z - y.z) + ((x.x - y.x) * (x.x - y.x) + (x.y - y.y) * (x.y - y.y)) < 9.9999994e-11f;
			}
		}

		private sealed class Vector4OperatorEqualityComparer : OperatorEqualityComparer<Vector4>
		{
			public override bool Equals(Vector4 x, Vector4 y)
			{
				// Rebuilt from native code (token 0x060008F6, RVA 0x2529D38)
				return (x.w - y.w) * (x.w - y.w) + ((x.z - y.z) * (x.z - y.z) + ((x.x - y.x) * (x.x - y.x) + (x.y - y.y) * (x.y - y.y))) < 9.9999994e-11f;
			}
		}

		private sealed class ColorOperatorEqualityComparer : OperatorEqualityComparer<Color>
		{
			public override bool Equals(Color x, Color y)
			{
				// Rebuilt from native code (token 0x060008F8, RVA 0x2529D78)
				return (x.a - y.a) * (x.a - y.a) + ((x.b - y.b) * (x.b - y.b) + ((x.r - y.r) * (x.r - y.r) + (x.g - y.g) * (x.g - y.g))) < 9.9999994e-11f;
			}
		}

		private sealed class QuaternionOperatorEqualityComparer : OperatorEqualityComparer<Quaternion>
		{
			public override bool Equals(Quaternion x, Quaternion y)
			{
				// Rebuilt from native code (token 0x060008FA, RVA 0x2529DB8)
				return x.w * y.w + (x.z * y.z + (x.x * y.x + x.y * y.y)) > 0.999999f;
			}
		}

		private static readonly Dictionary<Type, IEqualityComparer> __comparers;

		public static IEqualityComparer<T> Get<T>()
		{
			return null;
		}
	}
}
