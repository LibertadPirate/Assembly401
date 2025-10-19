using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;

// Token: 0x02001A8B RID: 6795
public abstract class GClass3399
{
	// Token: 0x0600CFCB RID: 53195 RVA: 0x00568884 File Offset: 0x00566A84
	public static bool Contains(this IEnumerable<DestroyedItemsStruct> limitedItems, Item item, out DestroyedItemsStruct numberToDestroy)
	{
		if (limitedItems != null)
		{
			using (IEnumerator<DestroyedItemsStruct> enumerator = limitedItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DestroyedItemsStruct destroyedItemsStruct = enumerator.Current;
					if (item == destroyedItemsStruct.Item)
					{
						numberToDestroy = destroyedItemsStruct;
						return true;
					}
				}
				goto IL_40;
			}
			bool result;
			return result;
		}
		IL_40:
		numberToDestroy = default(DestroyedItemsStruct);
		return false;
	}

	// Token: 0x0600CFCC RID: 53196 RVA: 0x005688EC File Offset: 0x00566AEC
	public static void RollBack<T>(this IReadOnlyList<GStruct154<T>> operationsList) where T : IRaiseEvents
	{
		for (int i = operationsList.Count - 1; i >= 0; i--)
		{
			GStruct154<T> gstruct = operationsList[i];
			T value = gstruct.Value;
			value.RollBack();
		}
	}

	// Token: 0x0600CFCD RID: 53197 RVA: 0x00568928 File Offset: 0x00566B28
	public static void RollBack<T>(this IReadOnlyList<T> operationsList) where T : IRaiseEvents
	{
		for (int i = operationsList.Count - 1; i >= 0; i--)
		{
			T t = operationsList[i];
			t.RollBack();
		}
	}

	// Token: 0x0600CFCE RID: 53198 RVA: 0x00568960 File Offset: 0x00566B60
	public static void RollBack<T>(this IEnumerable<T> operationsList) where T : IRaiseEvents
	{
		if (operationsList == null)
		{
			return;
		}
		foreach (T t in operationsList.Reverse<T>())
		{
			t.RollBack();
		}
	}

	// Token: 0x0600CFCF RID: 53199 RVA: 0x005689B8 File Offset: 0x00566BB8
	public static void RollBack(this IReadOnlyList<GStruct153> operationsList)
	{
		for (int i = operationsList.Count - 1; i >= 0; i--)
		{
			operationsList[i].Value.RollBack();
		}
	}
}
