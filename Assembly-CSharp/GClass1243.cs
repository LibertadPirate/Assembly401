using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000C0E RID: 3086
public abstract class GClass1243
{
	// Token: 0x06005F6D RID: 24429 RVA: 0x003FD1C4 File Offset: 0x003FB3C4
	public static void Shuffle<T>(this List<T> list)
	{
		int i = list.Count;
		while (i > 1)
		{
			i--;
			int index = UnityEngine.Random.Range(0, i + 1);
			T value = list[index];
			list[index] = list[i];
			list[i] = value;
		}
	}
}
