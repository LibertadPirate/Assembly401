using System;
using EFT.InventoryLogic;

// Token: 0x02001AD3 RID: 6867
public class GClass3450 : ItemContextAbstractClass
{
	// Token: 0x170023A7 RID: 9127
	// (get) Token: 0x0600D13B RID: 53563 RVA: 0x00201E56 File Offset: 0x00200056
	public override bool IsPreviewHighlightAvailable
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600D13C RID: 53564 RVA: 0x00201E59 File Offset: 0x00200059
	public GClass3450() : base(null, EItemViewType.Empty, null)
	{
	}

	// Token: 0x0600D13D RID: 53565 RVA: 0x00201E64 File Offset: 0x00200064
	public GClass3450(EItemViewType viewType) : base(null, viewType, null)
	{
	}

	// Token: 0x0600D13E RID: 53566 RVA: 0x00201E6F File Offset: 0x0020006F
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		if (item == null)
		{
			return this;
		}
		return new GClass3453(item, this.ViewType);
	}

	// Token: 0x0600D13F RID: 53567 RVA: 0x00201E82 File Offset: 0x00200082
	public override bool IsDropAvailable(ItemContextClass itemContext)
	{
		return false;
	}
}
