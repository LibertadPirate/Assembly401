using System;
using EFT.InventoryLogic;

// Token: 0x02001A9A RID: 6810
public class GClass3414 : GClass3412
{
	// Token: 0x0600D045 RID: 53317 RVA: 0x00200D61 File Offset: 0x001FEF61
	public GClass3414(Item item, ItemAddress to, int itemsCount, bool simulated) : base(item, to, simulated)
	{
		this.Int_0 = itemsCount;
	}

	// Token: 0x0600D046 RID: 53318 RVA: 0x00200D74 File Offset: 0x001FEF74
	public override void RaiseEventsInternal(IItemOwner controller, CommandStatus status)
	{
		ItemAddress address = this.Address;
		if (address == null)
		{
			return;
		}
		address.RaiseAddEvent(this.Item, status, controller);
	}

	// Token: 0x0600D047 RID: 53319 RVA: 0x0056961C File Offset: 0x0056781C
	public override void RollBackInternal()
	{
		if (this.Address.RemoveWithoutRestrictions(this.Item).Failed)
		{
			throw new Exception(string.Format("ContainerAddResult: Rollback failed. {0}", this.Item));
		}
	}

	// Token: 0x0600D048 RID: 53320 RVA: 0x00200D8E File Offset: 0x001FEF8E
	public static implicit operator int(GClass3414 addResult)
	{
		return addResult.Int_0;
	}

	// Token: 0x0400A1A7 RID: 41383
	[NonSerialized]
	public int Int_0;
}
