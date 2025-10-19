using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;

// Token: 0x02001B28 RID: 6952
public class GClass3534 : IExecute, IRollback, GInterface424, IRaiseEvents
{
	// Token: 0x17002412 RID: 9234
	// (get) Token: 0x0600D314 RID: 54036 RVA: 0x00203823 File Offset: 0x00201A23
	public ItemAddress From { get; }

	// Token: 0x17002413 RID: 9235
	// (get) Token: 0x0600D315 RID: 54037 RVA: 0x0020382B File Offset: 0x00201A2B
	public Item Item
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x17002414 RID: 9236
	// (get) Token: 0x0600D316 RID: 54038 RVA: 0x00203833 File Offset: 0x00201A33
	public Item ResultItem
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x0600D317 RID: 54039 RVA: 0x0020383B File Offset: 0x00201A3B
	public GClass3534(InventoryController controller, Item item, EItemPinLockState state, EItemPinLockState oldState)
	{
		this.Item = item;
		this.From = this.Item.CurrentAddress;
		this.State = state;
		this.InventoryController_0 = controller;
		this.EitemPinLockState_0 = oldState;
	}

	// Token: 0x0600D318 RID: 54040 RVA: 0x0056DCB8 File Offset: 0x0056BEB8
	public bool CanExecute(TraderControllerClass itemController)
	{
		return this.Item.CheckAction(null).Succeeded;
	}

	// Token: 0x0600D319 RID: 54041 RVA: 0x00203871 File Offset: 0x00201A71
	public GStruct153 Execute()
	{
		return InteractionsHandlerClass.SetPinLockState(this.InventoryController_0, this.Item, this.State, false);
	}

	// Token: 0x0600D31A RID: 54042 RVA: 0x00203890 File Offset: 0x00201A90
	public void RaiseEvents(IItemOwner controller, CommandStatus status)
	{
		if (status == CommandStatus.Succeed)
		{
			this.Item.RaiseRefreshEvent(false, false);
		}
	}

	// Token: 0x0600D31B RID: 54043 RVA: 0x002038A3 File Offset: 0x00201AA3
	public void RollBack()
	{
		this.Item.PinLockState = this.EitemPinLockState_0;
	}

	// Token: 0x0400A328 RID: 41768
	public readonly Item Item;

	// Token: 0x0400A329 RID: 41769
	public readonly EItemPinLockState State;

	// Token: 0x0400A32A RID: 41770
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400A32B RID: 41771
	[NonSerialized]
	public EItemPinLockState EitemPinLockState_0;

	// Token: 0x0400A32C RID: 41772
	[CompilerGenerated]
	[NonSerialized]
	public ItemAddress ItemAddress_0;
}
