using System;
using System.Collections.Generic;

// Token: 0x02000E76 RID: 3702
public abstract class GClass1517
{
	// Token: 0x0600728B RID: 29323 RVA: 0x004504B4 File Offset: 0x0044E6B4
	public static int IndexOf<T>(this IEnumerable<T> enumerable, T value)
	{
		int num = 0;
		EqualityComparer<T> @default = EqualityComparer<T>.Default;
		foreach (T x in enumerable)
		{
			if (@default.Equals(x, value))
			{
				return num;
			}
			num++;
		}
		return -1;
	}
}
