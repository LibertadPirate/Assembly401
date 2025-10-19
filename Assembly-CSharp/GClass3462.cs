using System;
using EFT.InventoryLogic;

// Token: 0x02001ADF RID: 6879
public class GClass3462 : ItemContextAbstractClass
{
	// Token: 0x0600D18D RID: 53645 RVA: 0x0020234C File Offset: 0x0020054C
	public GClass3462(ItemContextAbstractClass sourceContext, RepairKitsItemClass repairKit) : base(sourceContext.Item, sourceContext.ViewType, sourceContext)
	{
		this.RepairKit = repairKit;
	}

	// Token: 0x0600D18E RID: 53646 RVA: 0x00202368 File Offset: 0x00200568
	public GClass3462(ItemContextAbstractClass sourceContext, Item item, RepairKitsItemClass repairKit) : base(item, sourceContext.ViewType, sourceContext)
	{
		this.RepairKit = repairKit;
	}

	// Token: 0x0600D18F RID: 53647 RVA: 0x0020237F File Offset: 0x0020057F
	public override ItemContextAbstractClass CreateChild(Item item)
	{
		return new GClass3462(this, item, this.RepairKit);
	}

	// Token: 0x0400A286 RID: 41606
	public readonly RepairKitsItemClass RepairKit;
}
