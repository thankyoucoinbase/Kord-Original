using System;
using System.Text;

internal static class bj
{
	public static byte[] kbz(object a)
	{
		// Rebuilt from native code (token 0x06000338, RVA 0x1448EFC)
		if (a == null)
		{
			return Array.Empty<byte>();
		}
		if (a is int b)
		{
			return BitConverter.GetBytes(b);
		}
		if (a is uint c)
		{
			return BitConverter.GetBytes(c);
		}
		if (a is long d)
		{
			return BitConverter.GetBytes(d);
		}
		if (a is float e)
		{
			return BitConverter.GetBytes(e);
		}
		if (a is double f)
		{
			return BitConverter.GetBytes(f);
		}
		if (a is bool g)
		{
			return new byte[] { (byte)(g ? 1 : 0) };
		}
		if (a is string h)
		{
			return nf(h);
		}
		throw new NotSupportedException(a.GetType().Name);
	}

	public static object geg(Type a, byte[] b)
	{
		// Rebuilt from native code (token 0x06000339, RVA 0x1449284)
		if (a == typeof(int))
		{
			return b.Length == 4 ? BitConverter.ToInt32(b, 0) : 0;
		}
		if (a == typeof(uint))
		{
			return b.Length == 4 ? BitConverter.ToUInt32(b, 0) : 0u;
		}
		if (a == typeof(long))
		{
			return b.Length == 8 ? BitConverter.ToInt64(b, 0) : 0L;
		}
		if (a == typeof(float))
		{
			return b.Length == 4 ? BitConverter.ToSingle(b, 0) : 5419f;
		}
		if (a == typeof(double))
		{
			return b.Length == 8 ? BitConverter.ToDouble(b, 0) : -460.0;
		}
		if (a == typeof(bool))
		{
			return b.Length == 1 && b[0] != 0;
		}
		if (a == typeof(string))
		{
			return b.Length == 0 ? null : Encoding.UTF8.GetString(b, 1, b.Length - 1);
		}
		throw new NotSupportedException(a.Name);
	}

	private static byte[] nf(string a)
	{
		// Rebuilt from native code (token 0x0600033A, RVA 0x14491C0)
		var b = new byte[Encoding.UTF8.GetByteCount(a) + 1];
		b[0] = 1;
		Encoding.UTF8.GetBytes(a, 0, a.Length, b, 1);
		return b;
	}

	private static byte[] imr(string a)
	{
		// Rebuilt from native code (token 0x0600033B, RVA 0x144972C)
		var b = new byte[Encoding.UTF8.GetByteCount(a) + 1];
		b[0] = 1;
		Encoding.UTF8.GetBytes(a, 0, a.Length, b, 1);
		return b;
	}

	public static object ng(Type a, byte[] b)
	{
		// Rebuilt from native code (token 0x0600033C, RVA 0x14497F0)
		if (a == typeof(int))
		{
			return b.Length == 4 ? BitConverter.ToInt32(b, 0) : 0;
		}
		if (a == typeof(uint))
		{
			return b.Length == 4 ? BitConverter.ToUInt32(b, 0) : 0u;
		}
		if (a == typeof(long))
		{
			return b.Length == 8 ? BitConverter.ToInt64(b, 0) : 0L;
		}
		if (a == typeof(float))
		{
			return b.Length == 4 ? BitConverter.ToSingle(b, 0) : 0f;
		}
		if (a == typeof(double))
		{
			return b.Length == 8 ? BitConverter.ToDouble(b, 0) : 0.0;
		}
		if (a == typeof(bool))
		{
			return b.Length == 1 && b[0] != 0;
		}
		if (a == typeof(string))
		{
			return b.Length == 0 ? null : Encoding.UTF8.GetString(b, 1, b.Length - 1);
		}
		throw new NotSupportedException(a.Name);
	}

	public static byte[] ehh(object a)
	{
		// Rebuilt from native code (token 0x0600033D, RVA 0x1449C88)
		if (a == null)
		{
			return Array.Empty<byte>();
		}
		if (a is int b)
		{
			return BitConverter.GetBytes(b);
		}
		if (a is uint c)
		{
			return BitConverter.GetBytes(c);
		}
		if (a is long d)
		{
			return BitConverter.GetBytes(d);
		}
		if (a is float e)
		{
			return BitConverter.GetBytes(e);
		}
		if (a is double f)
		{
			return BitConverter.GetBytes(f);
		}
		if (a is bool g)
		{
			return new byte[] { (byte)(g ? 1 : 0) };
		}
		if (a is string h)
		{
			return nf(h);
		}
		throw new NotSupportedException(a.GetType().Name);
	}

	public static byte[] ne(object a)
	{
		// Rebuilt from native code (token 0x0600033E, RVA 0x1449F4C)
		if (a == null)
		{
			return Array.Empty<byte>();
		}
		if (a is int b)
		{
			return BitConverter.GetBytes(b);
		}
		if (a is uint c)
		{
			return BitConverter.GetBytes(c);
		}
		if (a is long d)
		{
			return BitConverter.GetBytes(d);
		}
		if (a is float e)
		{
			return BitConverter.GetBytes(e);
		}
		if (a is double f)
		{
			return BitConverter.GetBytes(f);
		}
		if (a is bool g)
		{
			return new byte[] { (byte)(g ? 1 : 0) };
		}
		if (a is string h)
		{
			return nf(h);
		}
		throw new NotSupportedException(a.GetType().Name);
	}

	private static byte[] cdu(string a)
	{
		// Rebuilt from native code (token 0x0600033F, RVA 0x144A210)
		var b = new byte[Encoding.UTF8.GetByteCount(a) + 1];
		b[0] = 1;
		Encoding.UTF8.GetBytes(a, 0, a.Length, b, 1);
		return b;
	}
}
