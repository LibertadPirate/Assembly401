using System;
using EFT.InventoryLogic;

// Token: 0x02001A83 RID: 6787
public class GClass3398 : GInterface443, GInterface438, GInterface445
{
	// Token: 0x1700233E RID: 9022
	// (get) Token: 0x0600CFB5 RID: 53173 RVA: 0x002008BB File Offset: 0x001FEABB
	public Item Item1
	{
		get
		{
			return this.Item_0;
		}
	}

	// Token: 0x1700233F RID: 9023
	// (get) Token: 0x0600CFB6 RID: 53174 RVA: 0x002008C3 File Offset: 0x001FEAC3
	public ItemAddress From1
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17002340 RID: 9024
	// (get) Token: 0x0600CFB7 RID: 53175 RVA: 0x002008C6 File Offset: 0x001FEAC6
	public ItemAddress To1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x17002341 RID: 9025
	// (get) Token: 0x0600CFB8 RID: 53176 RVA: 0x002008CE File Offset: 0x001FEACE
	public GInterface438 BaseInventoryOperation
	{
		get
		{
			return this.Ginterface438_0;
		}
	}

	// Token: 0x0600CFB9 RID: 53177 RVA: 0x002008D6 File Offset: 0x001FEAD6
	public GClass3398(Item item, ItemAddress to, GInterface438 baseInventoryOperation)
	{
		this.Item_0 = item;
		this.ItemAddress_0 = to;
		this.Ginterface438_0 = baseInventoryOperation;
	}

	// Token: 0x0400A165 RID: 41317
	[NonSerialized]
	public Item Item_0;

	// Token: 0x0400A166 RID: 41318
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A167 RID: 41319
	[NonSerialized]
	public GInterface438 Ginterface438_0;
}
