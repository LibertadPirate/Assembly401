using System;
using EFT.InventoryLogic;

// Token: 0x02001A40 RID: 6720
public readonly struct DestroyedItemsStruct
{
	// Token: 0x0600CD4D RID: 52557 RVA: 0x001FF348 File Offset: 0x001FD548
	public DestroyedItemsStruct(Item item, int numberToDestroy, int numberToPreserve)
	{
		this.Item = item;
		this.NumberToDestroy = numberToDestroy;
		this.NumberToPreserve = numberToPreserve;
	}

	// Token: 0x0600CD4E RID: 52558 RVA: 0x001FF35F File Offset: 0x001FD55F
	public void Deconstruct(out Item item, out int numberToDestroy)
	{
		item = this.Item;
		numberToDestroy = this.NumberToDestroy;
	}

	// Token: 0x0600CD4F RID: 52559 RVA: 0x001FF371 File Offset: 0x001FD571
	public void Deconstruct(out Item item, out int numberToDestroy, out int numberToPreserve)
	{
		item = this.Item;
		numberToDestroy = this.NumberToDestroy;
		numberToPreserve = this.NumberToPreserve;
	}

	// Token: 0x0600CD50 RID: 52560 RVA: 0x001FF38B File Offset: 0x001FD58B
	public GClass1955 Data()
	{
		return new GClass1955
		{
			ItemId = this.Item.Id,
			NumberToDestroy = this.NumberToDestroy,
			NumberToPreserve = this.NumberToPreserve
		};
	}

	// Token: 0x0600CD51 RID: 52561 RVA: 0x0055D4D0 File Offset: 0x0055B6D0
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}", new object[]
		{
			"Item",
			this.Item,
			"NumberToDestroy",
			this.NumberToDestroy,
			"NumberToPreserve",
			this.NumberToPreserve
		});
	}

	// Token: 0x0400A00F RID: 40975
	public readonly Item Item;

	// Token: 0x0400A010 RID: 40976
	public readonly int NumberToDestroy;

	// Token: 0x0400A011 RID: 40977
	public readonly int NumberToPreserve;
}
