using System;
using EFT.InventoryLogic;

// Token: 0x02001ABE RID: 6846
public class GClass3443 : IRaiseEvents, IRollback
{
	// Token: 0x0600D0EB RID: 53483 RVA: 0x00201A08 File Offset: 0x001FFC08
	public GClass3443(IIdGenerator idGenerator)
	{
		this.IIdGenerator = idGenerator;
	}

	// Token: 0x0600D0EC RID: 53484 RVA: 0x00201A17 File Offset: 0x001FFC17
	public void RollBack()
	{
		this.IIdGenerator.RollBack();
	}

	// Token: 0x0600D0ED RID: 53485 RVA: 0x00201A24 File Offset: 0x001FFC24
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
	}

	// Token: 0x0600D0EE RID: 53486 RVA: 0x00201A26 File Offset: 0x001FFC26
	public bool CanExecute(TraderControllerClass itemController)
	{
		return true;
	}

	// Token: 0x0400A214 RID: 41492
	[NonSerialized]
	public IIdGenerator IIdGenerator;
}
