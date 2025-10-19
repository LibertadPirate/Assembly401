using System;
using EFT.InventoryLogic;

// Token: 0x02001A84 RID: 6788
public interface IRaiseEvents : IRollback
{
	// Token: 0x0600CFBA RID: 53178
	void RaiseEvents(IItemOwner controller, CommandStatus status);

	// Token: 0x0600CFBB RID: 53179
	bool CanExecute(TraderControllerClass itemController);
}
