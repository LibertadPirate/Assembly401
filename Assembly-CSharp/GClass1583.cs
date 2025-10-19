using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

// Token: 0x02001931 RID: 6449
public class GClass1583 : InventoryError
{
	// Token: 0x0600C848 RID: 51272 RVA: 0x001FC192 File Offset: 0x001FA392
	public GClass1583(Item item, IEnumerable<DestroyedItemsStruct> limitedItems)
	{
		this.Item_0 = item;
		this.LimitedItems = limitedItems;
	}

	// Token: 0x0600C849 RID: 51273 RVA: 0x00553028 File Offset: 0x00551228
	public override string GetLocalizedDescription()
	{
		DestroyedItemsStruct destroyedItemsStruct;
		if (!this.LimitedItems.Contains(this.Item_0, out destroyedItemsStruct))
		{
			return string.Format("InventoryError/DiscardLimitForContentReached{0}".Localized(null), this.Item_0.ShortName.Localized(null));
		}
		if (destroyedItemsStruct.NumberToDestroy > 0 && destroyedItemsStruct.NumberToPreserve > 0)
		{
			return "InventoryError/DiscardLimitForStackReached".Localized(null);
		}
		if (destroyedItemsStruct.NumberToDestroy > 0)
		{
			return string.Format("InventoryError/DiscardLimitReached{0}".Localized(null), this.Item_0.ShortName.Localized(null));
		}
		return string.Empty;
	}

	// Token: 0x0600C84A RID: 51274 RVA: 0x005530BC File Offset: 0x005512BC
	public static string GetFullLocalizedDescription(IEnumerable<DestroyedItemsStruct> limitedItems)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (DestroyedItemsStruct destroyedItemsStruct in limitedItems)
		{
			Item item;
			int num;
			destroyedItemsStruct.Deconstruct(out item, out num);
			Item item2 = item;
			int num2 = num;
			if (num2 != 0)
			{
				GClass3248 gclass = item2 as GClass3248;
				foreach (Item item3 in ((gclass != null) ? gclass.GetAllItemsFromCollection() : item2.ToEnumerable<Item>()))
				{
					string name = item3.Name;
					int num3 = (item3 == item2) ? num2 : item3.StackObjectsCount;
					int num4;
					dictionary[name] = (dictionary.TryGetValue(name, out num4) ? (num4 + num3) : num3);
				}
			}
		}
		string text = "InventoryWarning/ItemsWillBeDestroyed".Localized(null);
		foreach (KeyValuePair<string, int> keyValuePair in dictionary)
		{
			int num;
			string text2;
			keyValuePair.Deconstruct(out text2, out num);
			string id = text2;
			int num5 = num;
			text += string.Format("\r\n{0} ({1})", id.Localized(null), num5);
		}
		return text;
	}

	// Token: 0x04009CD6 RID: 40150
	public const string SHORT_WARNING = "InventoryWarning/ItemsToBeDestroyed";

	// Token: 0x04009CD7 RID: 40151
	[NonSerialized]
	public const string String_0 = "InventoryError/DiscardLimitReached{0}";

	// Token: 0x04009CD8 RID: 40152
	[NonSerialized]
	public const string String_1 = "InventoryError/DiscardLimitForContentReached{0}";

	// Token: 0x04009CD9 RID: 40153
	[NonSerialized]
	public const string String_2 = "InventoryError/DiscardLimitForStackReached";

	// Token: 0x04009CDA RID: 40154
	[NonSerialized]
	public const string String_3 = "InventoryWarning/ItemsWillBeDestroyed";

	// Token: 0x04009CDB RID: 40155
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009CDC RID: 40156
	public readonly IEnumerable<DestroyedItemsStruct> LimitedItems;
}
