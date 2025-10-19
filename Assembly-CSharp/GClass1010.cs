using System;
using System.Collections.Generic;

// Token: 0x0200097A RID: 2426
public class GClass1010 : IEqualityComparer<int[]>
{
	// Token: 0x06004FC2 RID: 20418 RVA: 0x003C50B4 File Offset: 0x003C32B4
	public bool Equals(int[] x, int[] y)
	{
		if (x.Length != y.Length)
		{
			return false;
		}
		for (int i = 0; i < x.Length; i++)
		{
			if (x[i] != y[i])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06004FC3 RID: 20419 RVA: 0x003C50E8 File Offset: 0x003C32E8
	public int GetHashCode(int[] obj)
	{
		int num = 17;
		for (int i = 0; i < obj.Length; i++)
		{
			num = num * 23 + obj[i];
		}
		return num;
	}
}
