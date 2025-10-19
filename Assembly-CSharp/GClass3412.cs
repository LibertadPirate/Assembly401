using System;
using EFT.InventoryLogic;

// Token: 0x02001A98 RID: 6808
public abstract class GClass3412 : IRaiseEvents, IRollback
{
	// Token: 0x0600D03C RID: 53308 RVA: 0x00200D12 File Offset: 0x001FEF12
	public GClass3412(Item item, ItemAddress address, bool simulated)
	{
		this.Item = item;
		this.Address = address;
		this.Bool_0 = simulated;
	}

	// Token: 0x0600D03D RID: 53309 RVA: 0x0056957C File Offset: 0x0056777C
	public void RollBack()
	{
		if (this.Bool_0)
		{
			throw new Exception(base.GetType().Name + ": Attempt to RollBack a simulated result.");
		}
		if (this.Bool_1)
		{
			throw new Exception(base.GetType().Name + ": Attempt to RollBack a result twice.");
		}
		this.Bool_1 = true;
		this.RollBackInternal();
	}

	// Token: 0x0600D03E RID: 53310 RVA: 0x00200D2F File Offset: 0x001FEF2F
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		this.RaiseEventsInternal(controller, status);
	}

	// Token: 0x0600D03F RID: 53311 RVA: 0x00200D39 File Offset: 0x001FEF39
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0600D040 RID: 53312
	public abstract void RaiseEventsInternal(IItemOwner controller, CommandStatus status);

	// Token: 0x0600D041 RID: 53313
	public abstract void RollBackInternal();

	// Token: 0x0400A1A3 RID: 41379
	public readonly Item Item;

	// Token: 0x0400A1A4 RID: 41380
	public readonly ItemAddress Address;

	// Token: 0x0400A1A5 RID: 41381
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A1A6 RID: 41382
	[NonSerialized]
	public bool Bool_1;
}
