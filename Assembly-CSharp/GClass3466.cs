using System;
using EFT.InventoryLogic;

// Token: 0x020020B3 RID: 8371
public class GClass3466 : ItemContextAbstractClass
{
	// Token: 0x06010588 RID: 66952 RVA: 0x00229D3D File Offset: 0x00227F3D
	public GClass3466(ItemClass item, ItemContextAbstractClass sourceContext) : base(item.Item, sourceContext.ViewType, sourceContext)
	{
		this.InsuredItem = item;
	}

	// Token: 0x06010589 RID: 66953 RVA: 0x00229D59 File Offset: 0x00227F59
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return GClass3453.CreateChildFrom(item, this);
	}

	// Token: 0x0400C966 RID: 51558
	public readonly ItemClass InsuredItem;
}
