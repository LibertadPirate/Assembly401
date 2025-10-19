using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x0200190A RID: 6410
public class GClass3116 : StashGridClass
{
	// Token: 0x17002068 RID: 8296
	// (get) Token: 0x0600C795 RID: 51093 RVA: 0x001FB9A5 File Offset: 0x001F9BA5
	public override GClass3120 ItemCollection { get; } = new GClass3116.Class2317();

	// Token: 0x0600C796 RID: 51094 RVA: 0x00551D0C File Offset: 0x0054FF0C
	public GClass3116(string id, int gridWidth, int gridHeight, bool canStretchVertically, bool canStretchHorizontally, ItemFilter[] filters, CompoundItem parentItem, bool canAcceptItems = false) : base(id, gridWidth, gridHeight, canStretchVertically, canStretchHorizontally, filters, parentItem, -1)
	{
		this.Bool_2 = canAcceptItems;
	}

	// Token: 0x0600C797 RID: 51095 RVA: 0x00551D40 File Offset: 0x0054FF40
	public override GStruct154<GClass3413> RemoveInternal(Item item, bool simulate, bool ignoreRestrictions)
	{
		if (!base.Contains(item))
		{
			return new StashGridClass.GClass1546(item, this);
		}
		LocationInGrid location = this.ItemCollection[item];
		if (!simulate)
		{
			base.method_10(item, location, true);
		}
		return new GClass3413(item, this.CreateItemAddress(location), simulate);
	}

	// Token: 0x0600C798 RID: 51096 RVA: 0x001FB9AD File Offset: 0x001F9BAD
	public override GClass3393 CreateItemAddress(LocationInGrid location)
	{
		return new GClass3116.Class2459(this, location, this.Bool_2);
	}

	// Token: 0x04009C81 RID: 40065
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04009C82 RID: 40066
	[CompilerGenerated]
	[NonSerialized]
	public GClass3120 Gclass3120_1;

	// Token: 0x02003104 RID: 12548
	public class Class2459 : GClass3393
	{
		// Token: 0x06013E79 RID: 81529 RVA: 0x00250308 File Offset: 0x0024E508
		public Class2459(StashGridClass grid, LocationInGrid locationInGrid, bool canAcceptItems) : base(grid, locationInGrid)
		{
			this.Bool_0 = canAcceptItems;
		}

		// Token: 0x06013E7A RID: 81530 RVA: 0x00250319 File Offset: 0x0024E519
		public override GStruct155 CanAccept(Item item)
		{
			return this.Bool_0 ? null : new GClass1523();
		}

		// Token: 0x040109BE RID: 68030
		[NonSerialized]
		public bool Bool_0;
	}

	// Token: 0x02003105 RID: 12549
	public class Class2317 : GClass3120
	{
		// Token: 0x06013E7B RID: 81531 RVA: 0x00250330 File Offset: 0x0024E530
		public override void Add(Item item, StashGridClass grid, LocationInGrid location)
		{
			this.Dictionary_0[item] = location;
			this.List_0.Add(item);
		}

		// Token: 0x06013E7C RID: 81532 RVA: 0x0025034B File Offset: 0x0024E54B
		public override void Remove(Item item, StashGridClass grid)
		{
			this.Dictionary_0.Remove(item);
			this.List_0.Remove(item);
		}
	}
}
