using System;
using EFT.InventoryLogic;

// Token: 0x02001A9B RID: 6811
public class GClass3415 : GClass3414
{
	// Token: 0x0600D049 RID: 53321 RVA: 0x00200D96 File Offset: 0x001FEF96
	public GClass3415(StashGridClass grid, Item item, GClass3393 to, int itemsCount, GInterface407 resizeResult, bool simulated) : base(item, to, itemsCount, simulated)
	{
		this.Grid = grid;
		this.Address = to;
		this.Ginterface407_0 = resizeResult;
	}

	// Token: 0x0600D04A RID: 53322 RVA: 0x00200DBA File Offset: 0x001FEFBA
	public override void RollBackInternal()
	{
		base.RollBackInternal();
		this.Ginterface407_0.RollBack();
	}

	// Token: 0x0600D04B RID: 53323 RVA: 0x00200DCD File Offset: 0x001FEFCD
	public override void RaiseEventsInternal(IItemOwner controller, CommandStatus status)
	{
		base.RaiseEventsInternal(controller, status);
		this.Ginterface407_0.RaiseEvents(controller, status);
	}

	// Token: 0x0400A1A8 RID: 41384
	public readonly StashGridClass Grid;

	// Token: 0x0400A1A9 RID: 41385
	public new readonly GClass3393 Address;

	// Token: 0x0400A1AA RID: 41386
	[NonSerialized]
	public GInterface407 Ginterface407_0;
}
