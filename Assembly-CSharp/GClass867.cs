using System;

// Token: 0x020006C8 RID: 1736
public abstract class GClass867
{
	// Token: 0x060039B7 RID: 14775 RVA: 0x0019D9C6 File Offset: 0x0019BBC6
	public static string ToStringNoBox<T>(this T value) where T : struct, Enum
	{
		return GClass866<T>.GetName(value);
	}

	// Token: 0x060039B8 RID: 14776 RVA: 0x0019D9CE File Offset: 0x0019BBCE
	public static bool HasFlagNoBox<T>(this T value, T flag) where T : struct, Enum
	{
		return GClass866<T>.HasFlag(value, flag);
	}

	// Token: 0x060039B9 RID: 14777 RVA: 0x0019D9D7 File Offset: 0x0019BBD7
	public static void AddFlag<T>(this T value, T flag) where T : struct, Enum
	{
		GClass866<T>.AddFlag(ref value, flag);
	}

	// Token: 0x060039BA RID: 14778 RVA: 0x0019D9E0 File Offset: 0x0019BBE0
	public static void RemoveFlag<T>(this T value, T flag) where T : struct, Enum
	{
		GClass866<T>.RemoveFlag(ref value, flag);
	}

	// Token: 0x060039BB RID: 14779 RVA: 0x0019D9E9 File Offset: 0x0019BBE9
	public static bool EqualsNoBox<T>(this T x, T y) where T : struct, Enum
	{
		return GClass866<T>.EqualityComparer.Equals(x, y);
	}

	// Token: 0x060039BC RID: 14780 RVA: 0x0019D9F7 File Offset: 0x0019BBF7
	public static int GetIndex<T>(this T value) where T : struct, Enum
	{
		return GClass866<T>.IndexOf(value);
	}

	// Token: 0x060039BD RID: 14781 RVA: 0x0019D9FF File Offset: 0x0019BBFF
	public static bool IsCorrectValue<T>(this T value) where T : struct, Enum
	{
		return GClass866<T>.IndexOf(value) >= 0;
	}

	// Token: 0x060039BE RID: 14782 RVA: 0x0019DA0D File Offset: 0x0019BC0D
	public static string LocalizationKey<T>(this T value) where T : struct, Enum
	{
		return GClass866<T>.GetLocalizationKey(value);
	}

	// Token: 0x060039BF RID: 14783 RVA: 0x0019DA15 File Offset: 0x0019BC15
	public static byte GetByte<T>(this T value) where T : struct, Enum
	{
		return GClass866<T>.GetByteFromValue(value);
	}

	// Token: 0x060039C0 RID: 14784 RVA: 0x0019DA1D File Offset: 0x0019BC1D
	public static int GetInt<T>(this T value) where T : struct, Enum
	{
		return GClass866<T>.GetIntFromValue(value);
	}

	// Token: 0x060039C1 RID: 14785 RVA: 0x0019DA25 File Offset: 0x0019BC25
	public static short GetShort<T>(this T value) where T : struct, Enum
	{
		return GClass866<T>.GetShortFromValue(value);
	}

	// Token: 0x060039C2 RID: 14786 RVA: 0x0019DA2D File Offset: 0x0019BC2D
	public static long GetLong<T>(this T value) where T : struct, Enum
	{
		return GClass866<T>.GetLongFromValue(value);
	}

	// Token: 0x060039C3 RID: 14787 RVA: 0x0019DA35 File Offset: 0x0019BC35
	public static bool Is<T>(this T enumWithFlags, T value) where T : Enum
	{
		return enumWithFlags.HasFlag(value);
	}
}
