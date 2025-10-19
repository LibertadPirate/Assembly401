using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000690 RID: 1680
public abstract class GClass820<T>
{
	// Token: 0x060037D1 RID: 14289 RVA: 0x0034B4DC File Offset: 0x003496DC
	public static T GenerateDrop(List<GClass820<T>.GStruct49<float, T>> items)
	{
		if (items.Count == 0)
		{
			return default(T);
		}
		float num = 0f;
		foreach (GClass820<T>.GStruct49<float, T> gstruct in items)
		{
			num += gstruct.Item1;
		}
		float num2 = UnityEngine.Random.Range(0f, num);
		float num3 = 0f;
		foreach (GClass820<T>.GStruct49<float, T> gstruct2 in items)
		{
			num3 += gstruct2.Item1;
			if (num2 < num3)
			{
				return gstruct2.Item2;
			}
		}
		return items[items.Count - 1].Item2;
	}

	// Token: 0x060037D2 RID: 14290 RVA: 0x0034B5C0 File Offset: 0x003497C0
	public static T GenerateDrop(List<GClass820<T>.GStruct49<float, T>> items, float random)
	{
		if (items.Count == 0)
		{
			return default(T);
		}
		float num = 0f;
		foreach (GClass820<T>.GStruct49<float, T> gstruct in items)
		{
			num += gstruct.Item1;
		}
		float num2 = 0f;
		foreach (GClass820<T>.GStruct49<float, T> gstruct2 in items)
		{
			num2 += gstruct2.Item1;
			if (random < num2)
			{
				return gstruct2.Item2;
			}
		}
		return items[items.Count - 1].Item2;
	}

	// Token: 0x0200240B RID: 9227
	public struct GStruct49<U, V>
	{
		// Token: 0x0601130B RID: 70411 RVA: 0x00232C4F File Offset: 0x00230E4F
		public GStruct49(U first, V second)
		{
			this.Item1 = first;
			this.Item2 = second;
		}

		// Token: 0x0400D642 RID: 54850
		public U Item1;

		// Token: 0x0400D643 RID: 54851
		public V Item2;
	}
}
