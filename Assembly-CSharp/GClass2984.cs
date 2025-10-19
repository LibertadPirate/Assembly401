using System;
using System.Collections.Generic;

// Token: 0x020017FC RID: 6140
public abstract class GClass2984
{
	// Token: 0x0600C1B7 RID: 49591 RVA: 0x0053FD58 File Offset: 0x0053DF58
	public static GStruct382<T> ToOneAndList<T>(this List<T> list) where T : struct
	{
		GStruct382<T> result = default(GStruct382<T>);
		for (int i = 0; i < list.Count; i++)
		{
			result.Add(list[i]);
		}
		return result;
	}

	// Token: 0x0600C1B8 RID: 49592 RVA: 0x0053FD90 File Offset: 0x0053DF90
	public static GStruct382<T> ToOneAndList<T>(this T[] list) where T : struct
	{
		GStruct382<T> result = default(GStruct382<T>);
		for (int i = 0; i < list.Length; i++)
		{
			result.Add(list[i]);
		}
		return result;
	}
}
