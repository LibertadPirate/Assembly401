using System;
using EFT.InventoryLogic;

// Token: 0x02001A99 RID: 6809
public class GClass3413 : GClass3412
{
	// Token: 0x0600D042 RID: 53314 RVA: 0x00200D3C File Offset: 0x001FEF3C
	public GClass3413(Item item, ItemAddress from, bool simulated) : base(item, from, simulated)
	{
	}

	// Token: 0x0600D043 RID: 53315 RVA: 0x00200D47 File Offset: 0x001FEF47
	public override void RaiseEventsInternal(IItemOwner controller, CommandStatus status)
	{
		ItemAddress address = this.Address;
		if (address == null)
		{
			return;
		}
		address.RaiseRemoveEvent(this.Item, status, controller);
	}

	// Token: 0x0600D044 RID: 53316 RVA: 0x005695DC File Offset: 0x005677DC
	public override void RollBackInternal()
	{
		if (this.Address.AddWithoutRestrictions(this.Item).Failed)
		{
			throw new Exception(string.Format("ContainerRemoveResult: Rollback failed. {0}", this.Item));
		}
	}
}
