using System;
using System.Collections.Generic;

// Token: 0x02000CA4 RID: 3236
public abstract class GClass1292
{
	// Token: 0x06006472 RID: 25714 RVA: 0x0041EFA4 File Offset: 0x0041D1A4
	public static void RemoveRange<T, U>(this SortedList<T, U> list, int amount)
	{
		int num = 0;
		while (num < amount && num < list.Count)
		{
			list.RemoveAt(0);
			num++;
		}
	}
}
