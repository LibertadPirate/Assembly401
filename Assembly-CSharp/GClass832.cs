using System;
using Unity.Collections;

// Token: 0x0200069D RID: 1693
public abstract class GClass832
{
	// Token: 0x06003810 RID: 14352 RVA: 0x0019C2A7 File Offset: 0x0019A4A7
	public static NativeArray<T> Create2D<T>(int l0, int l1, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.ClearMemory) where T : struct
	{
		return new NativeArray<T>(l0 * l1, allocator, options);
	}

	// Token: 0x06003811 RID: 14353 RVA: 0x0019C2B3 File Offset: 0x0019A4B3
	public static T[] Create2DArray<T>(int l0, int l1) where T : struct
	{
		return new T[l0 * l1];
	}

	// Token: 0x06003812 RID: 14354 RVA: 0x0019C2BD File Offset: 0x0019A4BD
	public static void Set2D<T>(this NativeArray<T> self, int l0, int index0, int index1, T value) where T : struct
	{
		self[index1 * l0 + index0] = value;
	}

	// Token: 0x06003813 RID: 14355 RVA: 0x0019C2CD File Offset: 0x0019A4CD
	public static T Get2D<T>(this NativeArray<T> self, int l0, int index0, int index1) where T : struct
	{
		return self[index1 * l0 + index0];
	}

	// Token: 0x06003814 RID: 14356 RVA: 0x0019C2DB File Offset: 0x0019A4DB
	public static void Set2D<T>(this T[] self, int l0, int index0, int index1, T value) where T : struct
	{
		self[index1 * l0 + index0] = value;
	}

	// Token: 0x06003815 RID: 14357 RVA: 0x0019C2EA File Offset: 0x0019A4EA
	public static T Get2D<T>(this T[] self, int l0, int index0, int index1) where T : struct
	{
		return self[index1 * l0 + index0];
	}

	// Token: 0x06003816 RID: 14358 RVA: 0x0019C2F7 File Offset: 0x0019A4F7
	public static bool DisposeIfCreated<T>(this NativeArray<T> self) where T : struct
	{
		if (!self.IsCreated)
		{
			return false;
		}
		self.Dispose();
		return true;
	}
}
