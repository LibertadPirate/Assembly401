using System;
using EFT.InventoryLogic;

// Token: 0x02001A82 RID: 6786
public class GClass3397 : GInterface443, GInterface438, GInterface445
{
	// Token: 0x1700233A RID: 9018
	// (get) Token: 0x0600CFB0 RID: 53168 RVA: 0x0020087E File Offset: 0x001FEA7E
	public Item Item1
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x1700233B RID: 9019
	// (get) Token: 0x0600CFB1 RID: 53169 RVA: 0x00200886 File Offset: 0x001FEA86
	public ItemAddress From1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x1700233C RID: 9020
	// (get) Token: 0x0600CFB2 RID: 53170 RVA: 0x0020088E File Offset: 0x001FEA8E
	public ItemAddress To1
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700233D RID: 9021
	// (get) Token: 0x0600CFB3 RID: 53171 RVA: 0x00200891 File Offset: 0x001FEA91
	public GInterface438 BaseInventoryOperation
	{
		get
		{
			return this.Ginterface438_0;
		}
	}

	// Token: 0x0600CFB4 RID: 53172 RVA: 0x00200899 File Offset: 0x001FEA99
	public GClass3397(Item item, GInterface438 baseInventoryOperation)
	{
		this.Item_0 = item;
		this.ItemAddress_0 = item.Parent;
		this.Ginterface438_0 = baseInventoryOperation;
	}

	// Token: 0x0400A162 RID: 41314
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A163 RID: 41315
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A164 RID: 41316
	[NonSerialized]
	public GInterface438 Ginterface438_0;
}
