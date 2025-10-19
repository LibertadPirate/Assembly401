using System;
using EFT.InventoryLogic;

// Token: 0x02001AD4 RID: 6868
public class GClass3451<T> : ItemContextAbstractClass where T : Item
{
	// Token: 0x0600D140 RID: 53568 RVA: 0x00201E85 File Offset: 0x00200085
	public GClass3451(T item, EItemViewType viewType) : base(item, viewType, null)
	{
		this.CastItem = item;
	}

	// Token: 0x0600D141 RID: 53569 RVA: 0x00201E9C File Offset: 0x0020009C
	public GClass3451(T item, ItemContextAbstractClass source) : base(item, source.ViewType, source)
	{
		this.CastItem = item;
	}

	// Token: 0x0600D142 RID: 53570 RVA: 0x00201EB8 File Offset: 0x002000B8
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return GClass3453.CreateChildFrom(item, this);
	}

	// Token: 0x0400A272 RID: 41586
	public readonly T CastItem;
}
