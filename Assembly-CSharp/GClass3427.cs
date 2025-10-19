using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001AAD RID: 6829
public class GClass3427 : IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D096 RID: 53398 RVA: 0x00201308 File Offset: 0x001FF508
	public GClass3427(KeyComponent key, LockableComponent lockable, bool locked, [CanBeNull] InventoryController inventoryController)
	{
		this.Key = key;
		this.Lockable = lockable;
		this.Bool_0 = locked;
		this.InventoryController_0 = inventoryController;
	}

	// Token: 0x0600D097 RID: 53399 RVA: 0x0020132D File Offset: 0x001FF52D
	public GStruct153 Execute()
	{
		return this.Lockable.ApplyKey(this.Key, this.InventoryController_0, false);
	}

	// Token: 0x0600D098 RID: 53400 RVA: 0x0020134C File Offset: 0x001FF54C
	public void RollBack()
	{
		this.Lockable.Locked = !this.Bool_0;
	}

	// Token: 0x0600D099 RID: 53401 RVA: 0x00201362 File Offset: 0x001FF562
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (status != CommandStatus.Succeed)
		{
			return;
		}
		this.Key.Item.RaiseRefreshEvent(false, true);
		this.Lockable.Item.RaiseRefreshEvent(false, true);
	}

	// Token: 0x0600D09A RID: 53402 RVA: 0x00569B64 File Offset: 0x00567D64
	public bool CanExecute(TraderControllerClass controller)
	{
		return !this.Key.Item.CheckAction(null).Failed && !this.Lockable.Item.CheckAction(null).Failed && controller.Examined(this.Key.Item) && controller.Examined(this.Lockable.Item);
	}

	// Token: 0x0400A1D7 RID: 41431
	public readonly KeyComponent Key;

	// Token: 0x0400A1D8 RID: 41432
	public readonly LockableComponent Lockable;

	// Token: 0x0400A1D9 RID: 41433
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A1DA RID: 41434
	[CanBeNull]
	[NonSerialized]
	public InventoryController InventoryController_0;
}
