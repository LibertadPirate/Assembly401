using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001933 RID: 6451
public class GClass1585 : InventoryError
{
	// Token: 0x0600C84D RID: 51277 RVA: 0x001FC1BE File Offset: 0x001FA3BE
	public GClass1585(Item item, StackSlot stackSlot)
	{
		this.Item_0 = item;
		this.StackSlot_0 = stackSlot;
	}

	// Token: 0x0600C84E RID: 51278 RVA: 0x00553280 File Offset: 0x00551480
	public override string ToString()
	{
		string[] array = new string[6];
		array[0] = "No filter for ";
		int num = 1;
		Item item_ = this.Item_0;
		array[num] = ((item_ != null) ? item_.ToString() : null);
		array[2] = " in ";
		int num2 = 3;
		StackSlot stackSlot_ = this.StackSlot_0;
		array[num2] = ((stackSlot_ != null) ? stackSlot_.ToString() : null);
		array[4] = ".\nAcceptable filters:\n";
		array[5] = string.Join("\n", this.StackSlot_0.Filters.SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(GClass1585.Class2330.class2330_0.method_0)).Select(new Func<MongoID, string>(GClass1585.Class2330.class2330_0.method_1)).ToArray<string>());
		return string.Concat(array);
	}

	// Token: 0x0600C84F RID: 51279 RVA: 0x001FC1D4 File Offset: 0x001FA3D4
	public override string GetLocalizedDescription()
	{
		return "Inventory Errors/Item is incompatible".Localized(null);
	}

	// Token: 0x04009CDF RID: 40159
	[NonSerialized]
	public Item Item_0;

	// Token: 0x04009CE0 RID: 40160
	[NonSerialized]
	public StackSlot StackSlot_0;

	// Token: 0x02003120 RID: 12576
	[CompilerGenerated]
	[Serializable]
	public class Class2330
	{
		// Token: 0x06013ECE RID: 81614 RVA: 0x00250844 File Offset: 0x0024EA44
		public IEnumerable<MongoID> method_0(ItemFilter x)
		{
			return x.Filter;
		}

		// Token: 0x06013ECF RID: 81615 RVA: 0x0025084C File Offset: 0x0024EA4C
		public string method_1(MongoID x)
		{
			return (x + " Name").Localized(null);
		}

		// Token: 0x040109FA RID: 68090
		public static readonly GClass1585.Class2330 class2330_0 = new GClass1585.Class2330();

		// Token: 0x040109FB RID: 68091
		public static Func<ItemFilter, IEnumerable<MongoID>> func_0;

		// Token: 0x040109FC RID: 68092
		public static Func<MongoID, string> func_1;
	}
}
