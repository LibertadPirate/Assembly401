using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x02000CB0 RID: 3248
public abstract class GClass1298
{
	// Token: 0x060064C7 RID: 25799 RVA: 0x001BB35E File Offset: 0x001B955E
	public static string ToHexString(this ArraySegment<byte> segment)
	{
		return BitConverter.ToString(segment.Array, segment.Offset, segment.Count);
	}

	// Token: 0x060064C8 RID: 25800 RVA: 0x0041FE00 File Offset: 0x0041E000
	public static int GetStableHashCode(this string text)
	{
		int num = 23;
		foreach (char c in text)
		{
			num = num * 31 + (int)c;
		}
		return num;
	}

	// Token: 0x060064C9 RID: 25801 RVA: 0x001BB37A File Offset: 0x001B957A
	public static string smethod_0(this Delegate func)
	{
		return func.Method.Name;
	}

	// Token: 0x060064CA RID: 25802 RVA: 0x001BB387 File Offset: 0x001B9587
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void CopyTo<T>(this IEnumerable<T> source, List<T> destination)
	{
		destination.AddRange(source);
	}

	// Token: 0x060064CB RID: 25803 RVA: 0x001BB390 File Offset: 0x001B9590
	public static bool TryDequeue<T>(this Queue<T> source, out T element)
	{
		if (source.Count > 0)
		{
			element = source.Dequeue();
			return true;
		}
		element = default(T);
		return false;
	}
}
