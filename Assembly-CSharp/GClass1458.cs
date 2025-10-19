using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D92 RID: 3474
public abstract class GClass1458
{
	// Token: 0x06006AB2 RID: 27314 RVA: 0x001BF208 File Offset: 0x001BD408
	public static bool Contains(LayerMask mask, int layer)
	{
		return mask == (mask | 1 << layer);
	}

	// Token: 0x06006AB3 RID: 27315 RVA: 0x001BF21F File Offset: 0x001BD41F
	public static LayerMask Create(params string[] layerNames)
	{
		return GClass1458.NamesToMask(layerNames);
	}

	// Token: 0x06006AB4 RID: 27316 RVA: 0x001BF227 File Offset: 0x001BD427
	public static LayerMask Create(params int[] layerNumbers)
	{
		return GClass1458.LayerNumbersToMask(layerNumbers);
	}

	// Token: 0x06006AB5 RID: 27317 RVA: 0x0042E9E8 File Offset: 0x0042CBE8
	public static LayerMask NamesToMask(params string[] layerNames)
	{
		LayerMask layerMask = 0;
		foreach (string layerName in layerNames)
		{
			layerMask |= 1 << LayerMask.NameToLayer(layerName);
		}
		return layerMask;
	}

	// Token: 0x06006AB6 RID: 27318 RVA: 0x0042EA2C File Offset: 0x0042CC2C
	public static LayerMask LayerNumbersToMask(params int[] layerNumbers)
	{
		LayerMask layerMask = 0;
		foreach (int num in layerNumbers)
		{
			layerMask |= 1 << num;
		}
		return layerMask;
	}

	// Token: 0x06006AB7 RID: 27319 RVA: 0x001BF22F File Offset: 0x001BD42F
	public static LayerMask Inverse(this LayerMask original)
	{
		return ~original;
	}

	// Token: 0x06006AB8 RID: 27320 RVA: 0x001BF23D File Offset: 0x001BD43D
	public static LayerMask AddToMask(this LayerMask original, params string[] layerNames)
	{
		return original | GClass1458.NamesToMask(layerNames);
	}

	// Token: 0x06006AB9 RID: 27321 RVA: 0x001BF256 File Offset: 0x001BD456
	public static LayerMask RemoveFromMask(this LayerMask original, params string[] layerNames)
	{
		return ~(~original | GClass1458.NamesToMask(layerNames));
	}

	// Token: 0x06006ABA RID: 27322 RVA: 0x0042EA68 File Offset: 0x0042CC68
	public static string[] MaskToNames(this LayerMask original)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < 32; i++)
		{
			int num = 1 << i;
			if ((original & num) == num)
			{
				string text = LayerMask.LayerToName(i);
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
		}
		return list.ToArray();
	}

	// Token: 0x06006ABB RID: 27323 RVA: 0x0042EAB8 File Offset: 0x0042CCB8
	public static int[] MaskToNumbers(this LayerMask original)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 32; i++)
		{
			int num = 1 << i;
			if ((original & num) == num)
			{
				list.Add(i);
			}
		}
		return list.ToArray();
	}

	// Token: 0x06006ABC RID: 27324 RVA: 0x001BF27B File Offset: 0x001BD47B
	public static string MaskToString(this LayerMask original)
	{
		return original.MaskToString(", ");
	}

	// Token: 0x06006ABD RID: 27325 RVA: 0x001BF288 File Offset: 0x001BD488
	public static string MaskToString(this LayerMask original, string delimiter)
	{
		return string.Join(delimiter, original.MaskToNames());
	}

	// Token: 0x06006ABE RID: 27326 RVA: 0x001BF296 File Offset: 0x001BD496
	public static LayerMask GetAllCollisionsLayerMask(string layerCollision)
	{
		return GClass1458.GetAllCollisionsLayerMask(LayerMask.NameToLayer(layerCollision));
	}

	// Token: 0x06006ABF RID: 27327 RVA: 0x0042EAF8 File Offset: 0x0042CCF8
	public static LayerMask GetAllCollisionsLayerMask(int layerCollision)
	{
		LayerMask layerMask = 0;
		for (int i = 0; i < 32; i++)
		{
			if (!Physics.GetIgnoreLayerCollision(i, layerCollision))
			{
				layerMask |= 1 << i;
			}
		}
		return layerMask;
	}

	// Token: 0x06006AC0 RID: 27328 RVA: 0x0042EB38 File Offset: 0x0042CD38
	public static void IgnoreLayerCollision(int someLayer, LayerMask layersMask, bool ignore = true)
	{
		for (int i = 0; i < 32; i++)
		{
			int num = 1 << i;
			if ((layersMask & num) == num && Physics.GetIgnoreLayerCollision(i, someLayer) != ignore)
			{
				Physics.IgnoreLayerCollision(i, someLayer, ignore);
			}
		}
	}
}
