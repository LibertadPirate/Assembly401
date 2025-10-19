using System;
using System.Collections.Generic;

// Token: 0x02000E6E RID: 3694
public abstract class GClass1514
{
	// Token: 0x06007250 RID: 29264 RVA: 0x0044F6CC File Offset: 0x0044D8CC
	public static bool AreEqual<T>(this IList<T> firstList, IList<T> secondList)
	{
		if (firstList == null && secondList == null)
		{
			return true;
		}
		if (firstList == null || secondList == null)
		{
			return false;
		}
		if (firstList.Count != secondList.Count)
		{
			return false;
		}
		for (int i = 0; i < firstList.Count; i++)
		{
			if (!object.Equals(firstList[i], secondList[i]))
			{
				return false;
			}
		}
		return true;
	}
}
