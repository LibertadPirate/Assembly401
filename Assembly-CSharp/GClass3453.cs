using System;
using EFT.InventoryLogic;

// Token: 0x02001AD7 RID: 6871
public class GClass3453 : ItemContextAbstractClass
{
	// Token: 0x0600D14E RID: 53582 RVA: 0x00201F47 File Offset: 0x00200147
	public GClass3453(Item item, EItemViewType viewType) : base(item, viewType, null)
	{
	}

	// Token: 0x0600D14F RID: 53583 RVA: 0x00201F52 File Offset: 0x00200152
	public GClass3453(Item item, ItemContextAbstractClass source) : base(item, source.ViewType, source)
	{
	}

	// Token: 0x0600D150 RID: 53584 RVA: 0x00201F62 File Offset: 0x00200162
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return new GClass3453(item, this);
	}

	// Token: 0x0600D151 RID: 53585 RVA: 0x00201F6B File Offset: 0x0020016B
	public static GClass3453 CreateChildFrom(Item item, ItemContextAbstractClass sourceContext)
	{
		return new GClass3453(item, sourceContext);
	}
}
